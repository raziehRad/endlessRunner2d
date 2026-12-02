using System;
using UnityEngine;

namespace DefaultNamespace
{
    public class Bullet : MonoBehaviour
    {
        private int _damage;
        private bool spent;
        private Action<Bullet> returnToPool;
        private Rigidbody2D body;
        private Collider2D hitbox;
        private bool hitboxEnabled;
        private float expiresAt;

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            hitbox = GetComponent<Collider2D>();
            hitboxEnabled = hitbox != null && hitbox.enabled;
        }

        public void Launch(Vector3 position, Quaternion rotation, float speed, int damage, Action<Bullet> returnBullet)
        {
            transform.SetPositionAndRotation(position, rotation);
            returnToPool = returnBullet;
            SetDamage(damage);
            spent = false;
            if (hitbox != null)
                hitbox.enabled = hitboxEnabled;

            gameObject.SetActive(true);
            body.position = position;
            body.rotation = rotation.eulerAngles.z;
            body.angularVelocity = 0f;
            body.linearVelocity = Vector2.right * speed;
            CancelInvoke(nameof(Despawn));
            expiresAt = Time.time + 1f;
            Invoke(nameof(Despawn), 1f);
        }

        public void SetDamage(int damage)
        {
            _damage = damage;
        }

        // Apply damage when the bullet hits a player or enemy
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (spent || HUDGameMenu.State != HUDGameMenu.RunState.Running)
                return;

            Enemy enemy = null;
            if (!other.CompareTag("Ground") &&
                (!other.CompareTag("Enemy") || !other.TryGetComponent(out enemy)))
                return;

            spent = true;
            if (hitbox != null)
                hitbox.enabled = false;
            CancelInvoke(nameof(Despawn));
            Invoke(nameof(Despawn), Mathf.Clamp(expiresAt - Time.time, 0f, 0.2f));
            if (enemy != null)
                enemy.TakeDamage(_damage);
        }

        private void OnEnable()
        {
            expiresAt = Time.time + 1f;
            Invoke(nameof(Despawn), 1f);
        }
        private void OnDisable() => CancelInvoke(nameof(Despawn));

        private void Despawn()
        {
            if (returnToPool == null)
                Destroy(gameObject);
            else
                returnToPool(this);
        }
    }
}
