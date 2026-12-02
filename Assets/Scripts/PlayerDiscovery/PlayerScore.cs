using System;
using DefaultNamespace;
using UnityEngine;

public class PlayerScore : MonoBehaviour
{
    [SerializeField] private int score;
    [SerializeField] private int coins;
    private PlayerPickHandler _pickHandler;
    private int continuationBase;
    public static int CurrentTotal { get; private set; }

    private void Awake()
    {
        _pickHandler = GetComponent<PlayerPickHandler>();
        CurrentTotal = 0;
    }

    private void OnEnable()
    {
        GameEvents.OnScoreChanged += AddScore;
        GameEvents.OnSetScore += StartAt;
    }

    private void OnDisable()
    {
        GameEvents.OnScoreChanged -= AddScore;
        GameEvents.OnSetScore -= StartAt;
    }

    public void AddScore(int value)
    {
        if (value <= 0 || HUDGameMenu.State != HUDGameMenu.RunState.Running)
            return;

        score = (int)Math.Min(int.MaxValue, (long)score + value);
        CurrentTotal = (int)Math.Min(int.MaxValue, (long)continuationBase + score);
        SaveManager.SaveProgress(CurrentTotal, score);
        GameEvents.PublishSessionPoints(score);
        GameEvents.OnRunScoreChanged?.Invoke(CurrentTotal);
    }

    public void AddCoin(int value, Collider2D other)
    {
        if (value <= 0 || HUDGameMenu.State != HUDGameMenu.RunState.Running)
            return;

        coins = (int)Math.Min(int.MaxValue, (long)coins + value);
        GameEvents.OnSpeedAddCoin?.Invoke(1);
        GameEvents.OnScoreChanged?.Invoke(value);
        GameEvents.OnCoinChanged?.Invoke(coins);
        _pickHandler.SpawnCoinEffect(other, value);
    }

    private void StartAt(int amount)
    {
        Reset();
        continuationBase = Math.Max(0, amount);
        CurrentTotal = continuationBase;
    }

    public void Reset()
    {
        score = 0;
        coins = 0;
        continuationBase = 0;
        CurrentTotal = 0;
        GameEvents.PublishSessionPoints(0);
    }
}
