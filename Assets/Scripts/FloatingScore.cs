using DG.Tweening;
using TMPro;
using UnityEngine;

public class FloatingScore : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _scoreText;
    [SerializeField] private float _moveDistance = 80f;
    [SerializeField] private float _duration = 0.8f;

    private Sequence animation;
    private float initialAlpha;
    private bool capturedAlpha;

    public void Show(int score) => Show(score, null);

    internal void Show(int score, System.Action<FloatingScore> complete)
    {
        if (_scoreText == null)
        {
            if (complete != null)
                complete(this);
            else
                Destroy(gameObject);
            return;
        }

        animation?.Kill();
        if (!capturedAlpha)
        {
            initialAlpha = _scoreText.alpha;
            capturedAlpha = true;
        }

        _scoreText.alpha = initialAlpha;
        _scoreText.text = $"+{score}";
        var rect = (RectTransform)transform;

        animation = DOTween.Sequence().SetLink(gameObject);
        animation.Append(rect.DOAnchorPosY(rect.anchoredPosition.y + _moveDistance, _duration));
        var label = _scoreText;
        float alpha = initialAlpha;
        animation.Join(DOTween.To(() => alpha, value =>
        {
            alpha = value;
            if (label != null)
                label.alpha = value;
        }, 0f, _duration));
        animation.OnComplete(() =>
        {
            animation = null;
            if (complete != null)
                complete(this);
            else
                Destroy(gameObject);
        });
    }

    private void OnDisable()
    {
        animation?.Kill();
        animation = null;
    }
}
