
using System.Collections.Generic;
using UnityEngine;

public class HUDManager : MonoBehaviour
{
    private enum UpdateKind { Health, Score, ResetScore, Speed, Boosted, Shield, PowerUp, Flying }

    private readonly Queue<(UpdateKind Kind, int Number, float Value)> pending = new();
    private HUDPlayer player;
    private HUDScore score;
    private HUDBoost boosts;

    private void Awake()
    {
        player = GetComponent<HUDPlayer>();
        score = GetComponent<HUDScore>();
        boosts = GetComponent<HUDBoost>();
    }

    private void OnEnable()
    {
        GameEvents.OnHealthChanged += QueueHealth;
        GameEvents.OnRunScoreChanged += QueueScore;
        GameEvents.OnSetScore += QueueReset;
        GameEvents.OnSpeedChanged += QueueSpeed;
        GameEvents.OnSwitchBoosted += QueueBoosted;
        GameEvents.OnShieldBoosted += QueueShield;
        GameEvents.OnPowerUp += QueuePowerUp;
        GameEvents.OnFlyingBoosted += QueueFlying;

        if (HUDGameMenu.State == HUDGameMenu.RunState.Running ||
            HUDGameMenu.State == HUDGameMenu.RunState.Paused)
            QueueReset(PlayerScore.CurrentTotal);
    }

    private void OnDisable()
    {
        GameEvents.OnHealthChanged -= QueueHealth;
        GameEvents.OnRunScoreChanged -= QueueScore;
        GameEvents.OnSetScore -= QueueReset;
        GameEvents.OnSpeedChanged -= QueueSpeed;
        GameEvents.OnSwitchBoosted -= QueueBoosted;
        GameEvents.OnShieldBoosted -= QueueShield;
        GameEvents.OnPowerUp -= QueuePowerUp;
        GameEvents.OnFlyingBoosted -= QueueFlying;
        pending.Clear();
    }

    // Static event handlers only record data. Present it outside the gameplay call stack.
    private void QueueHealth(int value) => Enqueue(UpdateKind.Health, value);
    private void QueueScore(int value) => Enqueue(UpdateKind.Score, value);
    private void QueueReset(int value) => Enqueue(UpdateKind.ResetScore, value);
    private void QueueSpeed(float value) => Enqueue(UpdateKind.Speed, value: value);
    private void QueueBoosted(bool value) => Enqueue(UpdateKind.Boosted, value ? 1 : 0);
    private void QueueShield(float value) => Enqueue(UpdateKind.Shield, value: value);
    private void QueuePowerUp(float value) => Enqueue(UpdateKind.PowerUp, value: value);
    private void QueueFlying(float value) => Enqueue(UpdateKind.Flying, value: value);

    private void Enqueue(UpdateKind kind, int number = 0, float value = 0)
    {
        if (this != null && isActiveAndEnabled)
            pending.Enqueue((kind, number, value));
    }

    private void LateUpdate()
    {
        while (pending.TryDequeue(out var update))
        {
            switch (update.Kind)
            {
                case UpdateKind.Health:
                    if (player != null && player.isActiveAndEnabled) player.SetPlayerHealth(update.Number);
                    break;
                case UpdateKind.Score:
                    if (score != null && score.isActiveAndEnabled) score.DisplayRunScore(update.Number);
                    break;
                case UpdateKind.ResetScore:
                    if (score != null && score.isActiveAndEnabled) score.SetScore(update.Number);
                    break;
                case UpdateKind.Speed:
                    if (player != null && player.isActiveAndEnabled) player.SpeedTxt(update.Value);
                    break;
                case UpdateKind.Boosted:
                    if (boosts != null && boosts.isActiveAndEnabled) boosts.SwitchBoosted(update.Number != 0);
                    break;
                case UpdateKind.Shield:
                    if (boosts != null && boosts.isActiveAndEnabled) boosts.ShieldBoosted(update.Value);
                    break;
                case UpdateKind.PowerUp:
                    if (boosts != null && boosts.isActiveAndEnabled) boosts.PowerUpBoosted(update.Value);
                    break;
                case UpdateKind.Flying:
                    if (boosts != null && boosts.isActiveAndEnabled) boosts.FlyingBoosted(update.Value);
                    break;
            }
        }
    }
}
