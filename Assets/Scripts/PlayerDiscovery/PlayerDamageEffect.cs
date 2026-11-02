using System;
using DG.Tweening;
using UnityEngine;

public class PlayerDamageEffect : MonoBehaviour
{
    [SerializeField] private SpriteRenderer _spriteRenderer;
    [SerializeField] private Color _damageColor = Color.red;
    [SerializeField] private float _flashDuration = 0.15f;

    private Tween _flashTween;
    private Color _originalColor;

    private void Awake()
    {
        _originalColor = _spriteRenderer.color;
    }

    private void OnEnable()
    {
        GameEvents.OnDamageEffect += PlayDamageEffect;
    }
    private void PlayDamageEffect()
    {
        _flashTween?.Kill();

        _spriteRenderer.color = _originalColor;

        _flashTween = _spriteRenderer.DOColor(
                _damageColor,
                _flashDuration
            )
            .SetLoops(2, LoopType.Yoyo)
            .SetEase(Ease.Linear);
    }

    private void OnDisable()
    {
        _flashTween?.Kill();
        _spriteRenderer.color = _originalColor;
        GameEvents.OnDamageEffect -= PlayDamageEffect;
    }
}