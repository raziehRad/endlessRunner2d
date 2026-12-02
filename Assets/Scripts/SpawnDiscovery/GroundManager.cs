using System;
using System.Threading.Tasks;
using UnityEngine;
// Coordinates ground and background systems
public class GroundManager : MonoBehaviour
{
    private GroundSpawner _spawner;
    private GroundMover _mover;
    private GroundRecycler _recycler;
    private BackgroundManager _background;
    private bool initializing;

    private void Awake()
    {
        _spawner = GetComponent<GroundSpawner>();
        _mover = GetComponent<GroundMover>();
        _recycler = GetComponent<GroundRecycler>();
        _background = GetComponent<BackgroundManager>();
    }

    private void OnEnable() => GameEvents.OnRetryLoading += Start;
    private void OnDisable() => GameEvents.OnRetryLoading -= Start;

    private async void Start()
    {
        if (initializing || _spawner.Initialized)
            return;

        initializing = true;
        try
        {
            var itemSpawner = GetComponent<ItemSpawner>();
            var pools = new[] { _spawner.GroundPool, _background.Pool, itemSpawner.ItemPool, itemSpawner.EnemyPool };
            var readyTasks = new Task[pools.Length];
            for (int i = 0; i < pools.Length; i++)
            {
                pools[i].RetryIfFailed();
                readyTasks[i] = pools[i].WaitUntilReady();
            }

            await Task.WhenAll(readyTasks);
            if (this == null || !isActiveAndEnabled)
                return;
            foreach (var pool in pools)
                if (!pool.IsReady)
                    return;

            _spawner.Initialize();
        }
        catch (Exception exception)
        {
            if (this != null)
                Debug.LogError($"Could not initialize the run: {exception.Message}", this);
        }
        finally
        {
            initializing = false;
        }
    }

    private void Update()
    {
        if (HUDGameMenu.State != HUDGameMenu.RunState.Running)
            return;

        _mover.Tick();
        _background.Tick();
        _recycler.Tick();
    }
    
}

