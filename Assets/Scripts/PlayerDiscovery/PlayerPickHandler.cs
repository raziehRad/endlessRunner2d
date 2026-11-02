using DG.Tweening;
using Unity.Mathematics;
using UnityEngine;


// Handles item pickup detection and coin collection effects
    public class PlayerPickHandler : MonoBehaviour
    {
        [SerializeField] private GameObject _coinFX;
        [SerializeField] private GameObject _floatingScorePrefab;
        [SerializeField] private Canvas _canvas;
        private Player _player;

        private void Awake()
        {
            _player = GetComponent<Player>();
        }
        // Detect and collect items when the player enters their trigger
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.TryGetComponent(out Item item))
                return;
            item.Collect(_player, other);

            if (item.Data.effect != ItemEffect.AddCoin && item.Data.effect != ItemEffect.Jump)
            {
                AudioManager.instance.Play(SoundType.Pickup);
            }
        }
        
        public void SpawnCoinEffect(Collider2D other, int score)
        {
            // Play particle effect
            var fx = Instantiate(
                _coinFX,
                other.transform.position,
                Quaternion.identity
            );

            fx.GetComponent<ParticleSystem>().Play();

            // Update score and play coin sound
            GameEvents.OnScoreChanged?.Invoke(other.GetComponent<Item>().Data.value);
            AudioManager.instance.Play(SoundType.Coin);

            // Spawn floating score
            var floatingScore = Instantiate(
                _floatingScorePrefab,
                _canvas.transform
            );

            RectTransform floatingRect = floatingScore.GetComponent<RectTransform>();

            Vector2 screenPosition = Camera.main.WorldToScreenPoint(other.transform.position);

            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                _canvas.transform as RectTransform,
                screenPosition,
                _canvas.renderMode == RenderMode.ScreenSpaceOverlay
                    ? null
                    : _canvas.worldCamera,
                out Vector2 localPosition
            );

            floatingRect.anchoredPosition = localPosition;

            floatingScore.GetComponent<FloatingScore>()
                .Show(other.GetComponent<Item>().Data.value);

            // Animate item collection
            Sequence sequence = DOTween.Sequence();

            sequence.Append(
                other.transform.DOScale(Vector3.one * 0.7f, 0.15f)
                    .SetEase(Ease.OutQuad)
            );

            sequence.Append(
                other.transform.DOScale(Vector3.zero, 0.2f)
                    .SetEase(Ease.InBack)
            );

            sequence.OnComplete(() =>
            {
                other.gameObject.SetActive(false);
                other.transform.localScale = new Vector3(0.3f, 0.6f, 0.3f);
            });

            GameEvents.OnSpeedAddCoin?.Invoke(1);

            Destroy(fx, 1f);
        }
    }
