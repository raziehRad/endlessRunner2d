using System;
using UnityEngine;
using Random = UnityEngine.Random;

    // Recycles ground objects and spawns new ones ahead of the player
    public class GroundRecycler : MonoBehaviour
    {
        [SerializeField] private Vector2 xSpacing;
        [SerializeField] private Vector2 yRange;
        private GroundSpawner _spawner;
        private void Awake()
        {
            _spawner = GetComponent<GroundSpawner>();
        }

        public void Tick()
        {
            if (_spawner.Grounds.Count==0)return;

            var first = _spawner.Grounds[0];
            var last = _spawner.Grounds[^1];

            var camera = Camera.main;
            if (camera == null)
                return;

            float rightEdge = camera.transform.position.x + camera.orthographicSize * camera.aspect;
            if (last.transform.position.x+ _spawner.GetWidth(last)/2 <rightEdge+ _spawner.GetWidth(_spawner.GroundPool.gameObject))
            {
                float spacing = Random.Range(xSpacing.x, xSpacing.y);
                float spawnX = last.transform.position.x + _spawner.GetWidth(last) + spacing;
                float y = Random.Range(yRange.x, yRange.y);
                
                _spawner.Recycle(first);
                _spawner.Spawn(spawnX, y, false);
            }
        }
    
}
