using System;
using UnityEngine;
// Manages the player's speed progression based on collected coins
    public class PlayerSpeed  : MonoBehaviour
    {
        [Header("Speed")]
        [SerializeField] private float baseSpeed = 5f;
        [SerializeField] private float speedPerLevel = 0.5f;
        [SerializeField] private int coinsPerLevel = 10;
        [SerializeField] private float speedIncreasePercent = 1f;
        [SerializeField] private int scorePerSpeedIncrease = 10;
        [SerializeField] private float minSpeed = 5f;
        [SerializeField] private float maxSpeed = 15f;
        private int coinCount;
        private int speedLevel;
        [Header("Damage Settings")]
        [SerializeField] private int damageThreshold = 10;
        private int totalScore;
        private float currentSpeed;
        private void OnEnable()
        {
            GameEvents.OnHitEnemy += HitEnemy;
            GameEvents.OnSpeedAddCoin += AddCoin;
        }
        private void OnDisable()
        {
            GameEvents.OnHitEnemy -= HitEnemy;
            GameEvents.OnSpeedAddCoin -= AddCoin;
        }
        private void Start()
        {
            currentSpeed = baseSpeed;
            UpdateSpeed();
        }
        // Increase the speed level based on collected coins
        private void AddCoin(int amount)
        {
            if (amount <= 0)
                return;

            totalScore += amount;

            float increaseSteps = (float)amount / scorePerSpeedIncrease;
            float multiplier = 1f + speedIncreasePercent / 100f;

            currentSpeed *= Mathf.Pow(multiplier, increaseSteps);
            currentSpeed = Mathf.Min(currentSpeed, maxSpeed);

            UpdateSpeed();
        }
        private void HitEnemy(int damage)
        {
            if (totalScore < damageThreshold)
                return;

            currentSpeed -= damage;
            currentSpeed = Mathf.Max(currentSpeed, minSpeed);

            UpdateSpeed();
        }
   private void UpdateSpeed()
        {
            GameEvents.OnSpeedChanged?.Invoke(currentSpeed);
        }
    }
