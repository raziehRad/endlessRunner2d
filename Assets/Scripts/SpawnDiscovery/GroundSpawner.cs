
using System.Collections.Generic;

using UnityEngine;
using Random = UnityEngine.Random;

// Manages ground spawning, initialization, and recycling
    public class GroundSpawner : MonoBehaviour
    {
        [SerializeField] private int initialGround = 5;
        [SerializeField] private Vector2 xSpacing;
        [SerializeField] private Vector2 yRange;
        private BackgroundManager _background;
        private ObjectPool groundPool;
        private ItemSpawner _itemSpawner;
        private PlayerMovement playerMovement;
        private PlayerSpeed worldSpeed;
        private const float LandingReactionSeconds = 0.2f;
        private readonly List<GameObject> grounds = new();
        public IReadOnlyList<GameObject> Grounds => grounds;
        public ObjectPool GroundPool => groundPool;
        public bool Initialized { get; private set; }

        private void Awake()
        {
            _background = GetComponent<BackgroundManager>();
            groundPool = GetComponent<ObjectPool>();
            _itemSpawner = GetComponent<ItemSpawner>();
            worldSpeed = GetComponent<PlayerSpeed>();
        }

        public void Initialize()
        {
            playerMovement = FindAnyObjectByType<PlayerMovement>();
            float spawnX = 0f;
            for (int i = 0; i < initialGround; i++)
            {
                var go = Spawn(spawnX, Random.Range(yRange.x, yRange.y), true);
                if (go == null)
                {
                    while (grounds.Count > 0)
                        Recycle(grounds[^1]);
                    _background.Clear();
                    return;
                }
                spawnX = go.transform.position.x + GetWidth(go) + Random.Range(xSpacing.x, xSpacing.y);
            }

            Initialized = true;
            GameEvents.OnStartGame?.Invoke();
        }
        // Spawn a ground segment and its related objects
        public GameObject Spawn(float x, float y, bool safeSpawn)
        {
            int index = Random.Range(0, groundPool.PrefabCount);
            if (!groundPool.HasAvailable(index))
            {
                for (int i = 0; i < groundPool.PrefabCount; i++)
                {
                    if (groundPool.HasAvailable(i))
                    {
                        index = i;
                        break;
                    }
                }
            }

            var ground = groundPool.RentInactive(index);
            if (ground == null) return null;
            ground.transform.position = new Vector3(x, y, 0);
            LimitGap(ground);
            ground.SetActive(true);
            grounds.Add(ground);

            _background.Spawn(ground.transform.position.x, ground.transform.position.y);
            _itemSpawner.SpawnItems(ground, safeSpawn);
            return ground;
        }

        private void LimitGap(GameObject ground)
        {
            if (grounds.Count == 0 || playerMovement == null || worldSpeed == null ||
                worldSpeed.MinimumSpeed <= 0f ||
                !TryGetGroundBounds(grounds[^1], out var previous) ||
                !TryGetGroundBounds(ground, out var next))
                return;

            var position = ground.transform.position;
            float rise = next.max.y - previous.max.y;
            float airTime = playerMovement.LandingTime(rise);
            if (airTime <= Time.fixedDeltaTime && rise > 0f)
            {
                position.y -= rise;
                airTime = playerMovement.LandingTime(0f);
            }

            // Require a center-to-edge landing without relying on capsule overhang.
            float maxGap = worldSpeed.MinimumSpeed * Mathf.Max(0f, airTime - Time.fixedDeltaTime);
            position.x -= Mathf.Max(0f, next.min.x - previous.max.x - maxGap);
            ground.transform.position = position;
        }

        internal float ClearLandingEdge(GameObject ground, GameObject enemy, float proposedX)
        {
            if (playerMovement == null || worldSpeed == null ||
                !TryGetGroundBounds(ground, out var surface))
                return proposedX;

            float leftOverhang = 0f;
            foreach (var collider in enemy.GetComponents<Collider2D>())
            {
                if (!collider.enabled)
                    continue;

                Vector2 size = collider switch
                {
                    BoxCollider2D box => box.size,
                    CapsuleCollider2D capsule => capsule.size,
                    _ => Vector2.zero
                };
                if (size != Vector2.zero)
                {
                    float left = GetBounds(collider, size).min.x;
                    leftOverhang = Mathf.Max(leftOverhang, enemy.transform.position.x - left);
                }
            }

            float minimumX = surface.min.x + leftOverhang + playerMovement.HalfWidth +
                             worldSpeed.MaximumSpeed * LandingReactionSeconds;
            return Mathf.Max(proposedX, Mathf.Min(minimumX, surface.center.x));
        }

        private static bool TryGetGroundBounds(GameObject ground, out Bounds bounds)
        {
            if (ground.TryGetComponent(out BoxCollider2D box) && box.enabled && !box.isTrigger)
            {
                bounds = GetBounds(box, box.size);
                return true;
            }

            bounds = default;
            return false;
        }

        private static Bounds GetBounds(Collider2D collider, Vector2 size)
        {
            // Derive the world bounds even while the rented object is inactive.
            var transform = collider.transform;
            Vector3 x = transform.TransformVector(Vector3.right * size.x);
            Vector3 y = transform.TransformVector(Vector3.up * size.y);
            return new Bounds(transform.TransformPoint(collider.offset),
                new Vector3(Mathf.Abs(x.x) + Mathf.Abs(y.x), Mathf.Abs(x.y) + Mathf.Abs(y.y), 0f));
        }

        public void Recycle(GameObject ground)
        {
            _itemSpawner.ReturnSpawnedContent(ground);
            groundPool.ReturnToPool(ground);
            grounds.Remove(ground);
        }

       public float GetWidth(GameObject obj)
        {
            var g = obj.GetComponent<Ground>();
            return g != null ? g.Data.width : 10f;
        }
    }
