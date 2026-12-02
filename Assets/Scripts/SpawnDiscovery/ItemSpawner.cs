using System;
using DG.Tweening;
using UnityEngine;
using Random = UnityEngine.Random;
// Handles spawning and recycling of items and enemies
    public class ItemSpawner : MonoBehaviour
    {
        [SerializeField] private ObjectPool itemPool;
        [SerializeField] private ObjectPool enemyPool;

        private GroundSpawner _spawner;

        private int _lastItemIndex = -1;
        private int _lastEnemyIndex = -1;

        private void OnEnable()
        {
            GameEvents.OnReleaseItem += ReleaseItem;
        }

        private void OnDisable()
        {
            GameEvents.OnReleaseItem -= ReleaseItem;
        }

        private void Awake() => _spawner = GetComponent<GroundSpawner>();

        public ObjectPool ItemPool => itemPool;
        public ObjectPool EnemyPool => enemyPool;

        public void SpawnItem(GameObject ground, bool safeSpawn) => SpawnItems(ground, safeSpawn);

        // Calculate a random horizontal position on the ground
        private float SetXPosition(GameObject ground)
        {
            var chancePos = Random.Range(0f, 1f);
            float xpos = ground.transform.position.x;
            if (chancePos < 0.35) xpos = ground.transform.position.x; //middle
            else if (chancePos > 0.35 && chancePos < 0.7)
                xpos = ground.transform.position.x + (_spawner.GetWidth(ground) / 2f) - 2; //left
            else if (chancePos > 0.7) xpos = ground.transform.position.x - (_spawner.GetWidth(ground) / 2f) + 2; //right
            return xpos;
        }
    public void SpawnItems(GameObject ground, bool safeSpawn)
    {
        SpawnItem(ground);

        if (!safeSpawn)
        {
            SpawnEnemy(ground);
        }
    }

    private void SpawnItem(GameObject ground)
    {
        if (Random.value > 0.5f)
            return;

        int itemIndex = GetDifferentIndex(
            itemPool,
            _lastItemIndex
        );

        _lastItemIndex = itemIndex;

        var item = itemPool.RentInactive(itemIndex);

        if (item == null)
            return;

        item.transform.SetParent(ground.transform);

        var itemComponent = item.GetComponent<Item>();

        if (itemComponent == null)
        {
            item.transform.position = new Vector3(SetXPosition(ground), ground.transform.position.y, 0);
            item.SetActive(true);
            return;
        }

        if (itemComponent.Data == null)
        {
            itemPool.ReturnToPool(item);
            return;
        }

        float xpos = SetXPosition(ground);
        item.transform.position = new Vector3(
            xpos,
            ground.transform.position.y + itemComponent.Data.yPos,
            0
        );

        item.transform.localScale = itemComponent.Data.scale;
        item.SetActive(true);
    }

    private void SpawnEnemy(GameObject ground)
    {
        if (Random.value > 0.5f)
            return;

        int enemyIndex = GetDifferentIndex(
            enemyPool,
            _lastEnemyIndex
        );

        _lastEnemyIndex = enemyIndex;

        var enemy = enemyPool.RentInactive(enemyIndex);

        if (enemy == null)
            return;

        enemy.transform.SetParent(ground.transform);

        if (!enemy.TryGetComponent(out FlyingDamage flyingDamage) || flyingDamage.Data == null)
        {
            enemyPool.ReturnToPool(enemy);
            return;
        }

        float xpos = _spawner.ClearLandingEdge(ground, enemy, SetXPosition(ground));

        enemy.transform.position = new Vector3(
            xpos,
            ground.transform.position.y + flyingDamage.Data.ypos,
            0
        );
        enemy.SetActive(true);
    }

    private int GetDifferentIndex(ObjectPool pool, int lastIndex)
    {
        int index;

        do
        {
            index = Random.Range(0, pool.PrefabCount);
        }
        while (pool.PrefabCount > 1 && index == lastIndex);

        return index;
    }

        public void ReturnSpawnedContent(GameObject ground)
        {
            for (int i = ground.transform.childCount - 1; i >= 0; i--)
            {
                var child = ground.transform.GetChild(i);
                if (child.CompareTag("GroundItem"))
                    continue;

                if (!itemPool.TryReturn(child.gameObject) && !enemyPool.TryReturn(child.gameObject))
                {
                    child.DOKill();
                    child.gameObject.SetActive(false);
                    child.SetParent(null);
                }
            }
        }

        private void ReleaseItem(GameObject obj)
        {
            if (!itemPool.TryReturn(obj) && obj != null)
            {
                obj.transform.DOKill();
                obj.SetActive(false);
            }
        }
    }
