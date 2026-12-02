using System.Collections.Generic;
using System;
using System.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

public class ObjectPool : MonoBehaviour
{
    [SerializeField] private AssetReferenceGameObject[] prefabs;
    [SerializeField] private int poolSize = 2;

    private readonly Dictionary<GameObject, Entry> entries = new();
    private Queue<Entry>[] available;
    private Transform inactiveParent;
    private Task poolReadyTask;
    private bool disposed;

    public int PrefabCount => prefabs?.Length ?? 0;
    public bool IsReady { get; private set; }

    private void Awake()
    {
        var staging = new GameObject("Inactive Pool");
        staging.SetActive(false);
        staging.transform.SetParent(transform, false);
        inactiveParent = staging.transform;
        poolReadyTask = InitializePool();
    }

    private async Task InitializePool()
    {
        IsReady = false;
        available = new Queue<Entry>[PrefabCount];
        try
        {
            if (PrefabCount == 0 || poolSize <= 0)
                throw new InvalidOperationException("The pool has no configured instances.");

            for (int index = 0; index < PrefabCount; index++)
            {
                available[index] = new Queue<Entry>(poolSize);
                for (int i = 0; i < poolSize; i++)
                {
                    if (disposed)
                        return;
                    await Create(index);
                }
            }

            IsReady = !disposed;
        }
        catch (Exception exception)
        {
            if (!disposed)
                Debug.LogError($"Pool {name} failed to initialize: {exception.Message}", this);
            ReleaseEntries();
        }
    }

    public Task WaitUntilReady() => poolReadyTask;

    public void RetryIfFailed()
    {
        if (!disposed && !IsReady && poolReadyTask.IsCompleted)
            poolReadyTask = InitializePool();
    }

    private async Task Create(int prefabIndex)
    {
        var handle = Addressables.InstantiateAsync(prefabs[prefabIndex], inactiveParent, false);
        bool retained = false;
        try
        {
            var obj = await handle.Task;
            if (disposed)
                return;
            if (handle.Status != AsyncOperationStatus.Succeeded || obj == null)
                throw new InvalidOperationException($"Could not create prefab {prefabIndex}.", handle.OperationException);

            var entry = new Entry(obj, prefabIndex, handle);
            obj.SetActive(false);
            entries.Add(obj, entry);
            available[prefabIndex].Enqueue(entry);
            retained = true;
        }
        finally
        {
            if (!retained)
                Release(handle);
        }
    }

    public GameObject GetFromPool(int prefabIndex)
    {
        var obj = RentInactive(prefabIndex);
        if (obj != null)
            obj.SetActive(true);
        return obj;
    }

    public GameObject RentInactive(int prefabIndex)
    {
        if (!IsReady || prefabIndex < 0 || prefabIndex >= available.Length)
            return null;

        var queue = available[prefabIndex];
        while (queue.Count > 0)
        {
            var entry = queue.Dequeue();
            if (entry.Object == null)
                continue;

            entry.Rented = true;
            entry.Object.transform.SetParent(null, false);
            entry.Reset();
            return entry.Object;
        }

        return null;
    }

    public bool HasAvailable(int prefabIndex)
    {
        return IsReady && prefabIndex >= 0 && prefabIndex < available.Length &&
               available[prefabIndex].Count > 0;
    }

    public void ReturnToPool(GameObject obj)
    {
        TryReturn(obj);
    }

    public bool TryReturn(GameObject obj)
    {
        if (obj == null || !entries.TryGetValue(obj, out var entry))
            return false;
        if (!entry.Rented)
            return true;

        entry.Rented = false;
        obj.SetActive(false);
        entry.StopTweens();
        obj.transform.SetParent(inactiveParent, false);
        available[entry.Index].Enqueue(entry);
        return true;
    }

    private void OnDestroy()
    {
        disposed = true;
        IsReady = false;
        ReleaseEntries();
    }

    private void ReleaseEntries()
    {
        foreach (var entry in entries.Values)
            Release(entry.Handle);
        entries.Clear();
    }

    private static void Release(AsyncOperationHandle<GameObject> handle)
    {
        if (!handle.IsValid())
            return;
        if (handle.Status == AsyncOperationStatus.Succeeded)
            Addressables.ReleaseInstance(handle);
        else
            Addressables.Release(handle);
    }

    private sealed class Entry
    {
        public readonly GameObject Object;
        public readonly int Index;
        public readonly AsyncOperationHandle<GameObject> Handle;
        public bool Rented;
        private readonly TransformState[] transforms;
        private readonly Collider2D[] colliders;
        private readonly bool[] colliderStates;
        private readonly Rigidbody2D[] bodies;

        public Entry(GameObject obj, int index, AsyncOperationHandle<GameObject> handle)
        {
            Object = obj;
            Index = index;
            Handle = handle;
            var children = obj.GetComponentsInChildren<Transform>(true);
            transforms = new TransformState[children.Length];
            for (int i = 0; i < children.Length; i++)
                transforms[i] = new TransformState(children[i]);

            colliders = obj.GetComponentsInChildren<Collider2D>(true);
            colliderStates = new bool[colliders.Length];
            for (int i = 0; i < colliders.Length; i++)
                colliderStates[i] = colliders[i].enabled;

            bodies = obj.GetComponentsInChildren<Rigidbody2D>(true);
        }

        public void StopTweens()
        {
            foreach (var state in transforms)
                state.Transform.DOKill();
        }

        public void Reset()
        {
            for (int i = 0; i < transforms.Length; i++)
                transforms[i].Restore(i != 0);

            for (int i = 0; i < colliders.Length; i++)
                colliders[i].enabled = colliderStates[i];

            foreach (var body in bodies)
            {
                if (body.bodyType == RigidbodyType2D.Static)
                    continue;
                body.linearVelocity = Vector2.zero;
                body.angularVelocity = 0f;
            }
        }
    }

    private readonly struct TransformState
    {
        public readonly Transform Transform;
        private readonly Vector3 position;
        private readonly Quaternion rotation;
        private readonly Vector3 scale;
        private readonly bool active;

        public TransformState(Transform target)
        {
            Transform = target;
            position = target.localPosition;
            rotation = target.localRotation;
            scale = target.localScale;
            active = target.gameObject.activeSelf;
        }

        public void Restore(bool restoreActive)
        {
            Transform.localPosition = position;
            Transform.localRotation = rotation;
            Transform.localScale = scale;
            if (restoreActive)
                Transform.gameObject.SetActive(active);
        }
    }
}
