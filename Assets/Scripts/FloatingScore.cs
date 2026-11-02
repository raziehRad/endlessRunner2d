using DG.Tweening;
using TMPro;
using UnityEngine;

public class FloatingScore : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _scoreText;
    [SerializeField] private float _moveDistance = 80f;
    [SerializeField] private float _duration = 0.8f;

    public void Show(int score)
    {
        _scoreText.text = $"+{score}";

        RectTransform rect = GetComponent<RectTransform>();

        Sequence sequence = DOTween.Sequence();

        sequence.Append(rect.DOAnchorPosY(
            rect.anchoredPosition.y + _moveDistance, _duration));

        sequence.Join(_scoreText.DOFade(0f, _duration));

        sequence.OnComplete(() => Destroy(gameObject));
    }
}