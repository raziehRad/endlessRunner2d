using System;
using UnityEngine;

// Manages the player's health and damage system
    public class PlayerHealth : MonoBehaviour ,IDamageable
    {
        [SerializeField] private int maxHealth = 100;
        private int currentHealth;
        private bool isShieldOn;

        private void Awake()
        {
            currentHealth = Mathf.Max(0, maxHealth);
        }

        public void SetShield(bool value)
        {
            isShieldOn = value;
        }
        public void TakeDamage(int damage)
        {
            if (isShieldOn || currentHealth == 0 || damage <= 0 ||
                HUDGameMenu.State != HUDGameMenu.RunState.Running)
                return;
            
            currentHealth = Mathf.Max(0, currentHealth - damage);
            AudioManager.instance?.Play(SoundType.PlayerDamage);
            GameEvents.OnDamageEffect?.Invoke();
            GameEvents.OnHitEnemy?.Invoke(damage);
            GameEvents.OnHealthChanged?.Invoke(currentHealth);
            if (currentHealth<=0)
            {
                GameEvents.OnPlayerDied?.Invoke(PlayerState.Die);
            }
        }

        // Restore the player's health up to the maximum value
        public void Heal(int itemValue)
        {
            if (currentHealth <= 0 || currentHealth >= maxHealth || itemValue <= 0 ||
                HUDGameMenu.State != HUDGameMenu.RunState.Running)
                return;
            currentHealth += Mathf.Min(itemValue, maxHealth - currentHealth);
            GameEvents.OnHealthChanged?.Invoke(currentHealth);
        }
    }
