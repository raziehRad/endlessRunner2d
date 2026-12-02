using System;
using UnityEngine;

// The runner stays in place. This speed drives the scrolling world.
public class PlayerSpeed : MonoBehaviour
{
    [Header("Speed")]
    [SerializeField] private float baseSpeed = 5f;
    [SerializeField] private float speedPerLevel = 0.5f;
    [SerializeField, Min(1)] private int pointsPerLevel = 50;
    [SerializeField] private float minSpeed = 5f;
    [SerializeField] private float maxSpeed = 15f;

    [Header("Temporary Damage Slowdown")]
    [SerializeField, Min(0f)] private float penaltyPerHit = 0.5f;
    [SerializeField, Min(0f)] private float maximumPenalty = 1.5f;
    [SerializeField, Min(0f)] private float recoverySeconds = 3f;

    // Retain the old serialized fields for compatibility with the published scene.
#pragma warning disable CS0414
    [SerializeField, HideInInspector] private int coinsPerLevel = 10;
    [SerializeField, HideInInspector] private float speedIncreasePercent = 1f;
    [SerializeField, HideInInspector] private int scorePerSpeedIncrease = 10;
    [SerializeField, HideInInspector] private int damageThreshold = 10;
#pragma warning restore CS0414

    private int sessionPoints;
    private float penaltyAtLastHit;
    private float recoveryRemaining;
    private float currentSpeed = float.NaN;

    public float StartingSpeed => Mathf.Clamp(baseSpeed, MinimumSpeed, MaximumSpeed);
    internal float MinimumSpeed => Mathf.Max(0f, minSpeed);
    internal float MaximumSpeed => Mathf.Max(MinimumSpeed, maxSpeed);
    private float CurrentPenalty => recoverySeconds > 0f
        ? penaltyAtLastHit * Mathf.Clamp01(recoveryRemaining / recoverySeconds)
        : 0f;
    private float EarnedSpeed => Mathf.Clamp(StartingSpeed +
        (sessionPoints / Mathf.Max(1, pointsPerLevel)) * Mathf.Max(0f, speedPerLevel),
        MinimumSpeed, MaximumSpeed);

    private void OnEnable()
    {
        GameEvents.OnSessionPointsChanged += SetSessionPoints;
        GameEvents.OnHitEnemy += HitEnemy;
    }

    private void OnDisable()
    {
        GameEvents.OnSessionPointsChanged -= SetSessionPoints;
        GameEvents.OnHitEnemy -= HitEnemy;
    }

    private void Start() => UpdateSpeed();

    private void SetSessionPoints(int points)
    {
        sessionPoints = Mathf.Max(0, points);
        if (sessionPoints == 0)
        {
            penaltyAtLastHit = 0f;
            recoveryRemaining = 0f;
        }
        UpdateSpeed();
    }

    private void HitEnemy(int damage)
    {
        if (damage <= 0 || recoverySeconds <= 0f ||
            HUDGameMenu.State != HUDGameMenu.RunState.Running)
            return;

        float penalty = Mathf.Min(Mathf.Max(0f, maximumPenalty),
            CurrentPenalty + Mathf.Max(0f, penaltyPerHit));
        if (penalty <= 0f)
            return;

        penaltyAtLastHit = penalty;
        recoveryRemaining = recoverySeconds;
        UpdateSpeed();
    }

    private void Update()
    {
        if (recoveryRemaining <= 0f || HUDGameMenu.State != HUDGameMenu.RunState.Running)
            return;

        recoveryRemaining = Mathf.Max(0f, recoveryRemaining - Time.deltaTime);
        UpdateSpeed();
    }

    private void UpdateSpeed()
    {
        float speed = Mathf.Clamp(EarnedSpeed - CurrentPenalty, MinimumSpeed, MaximumSpeed);
        if (speed == currentSpeed)
            return;

        currentSpeed = speed;
        GameEvents.OnSpeedChanged?.Invoke(speed);
    }
}
