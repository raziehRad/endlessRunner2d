using DG.Tweening;
using Unity.Mathematics;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


// Handles item pickup detection and coin collection effects
    public class PlayerPickHandler : MonoBehaviour
    {
        [SerializeField] private GameObject _coinFX;
        [SerializeField] private GameObject _floatingScorePrefab;
        [SerializeField] private Canvas _canvas;
        private Player _player;
        private const int RetainedEffects = 16;
        private static readonly WaitForSeconds CoinEffectLifetime = new WaitForSeconds(1f);
        private readonly Queue<ParticleSystem> freeParticles = new();
        private readonly Queue<FloatingScore> freeScores = new();
        private readonly HashSet<ParticleSystem> liveParticles = new();
        private readonly HashSet<FloatingScore> liveScores = new();
        private System.Action<FloatingScore> returnScore;
        private readonly Queue<(Vector3 Position, int Score)> coinEffects = new();

        private void Awake()
        {
            _player = GetComponent<Player>();
            returnScore = ReturnScore;
        }
        // Detect and collect items when the player enters their trigger
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (HUDGameMenu.State != HUDGameMenu.RunState.Running ||
                !other.gameObject.activeInHierarchy || !other.TryGetComponent(out Item item))
                return;
            item.Collect(_player, other);

            if (item.Data != null && item.Data.effect != ItemEffect.AddCoin && item.Data.effect != ItemEffect.Jump)
            {
                AudioManager.instance?.Play(SoundType.Pickup);
            }
        }
        
        public void SpawnCoinEffect(Collider2D other, int score)
        {
            if (other != null && isActiveAndEnabled)
                coinEffects.Enqueue((other.transform.position, score));
        }

        private void LateUpdate()
        {
            while (coinEffects.TryDequeue(out var effect))
                PresentCoinEffect(effect.Position, effect.Score);
        }

        private void PresentCoinEffect(Vector3 position, int score)
        {
            if (_coinFX != null)
                PlayCoinParticles(position);

            if (AudioManager.instance != null)
                AudioManager.instance.Play(SoundType.Coin);

            Camera camera = Camera.main;
            if (_floatingScorePrefab == null || _canvas == null || camera == null)
                return;

            FloatingScore floatingScore = null;
            while (floatingScore == null && freeScores.Count > 0)
                floatingScore = freeScores.Dequeue();
            if (floatingScore == null)
            {
                var instance = Instantiate(_floatingScorePrefab, _canvas.transform);
                if (!instance.TryGetComponent(out floatingScore))
                {
                    Destroy(instance);
                    return;
                }
            }

            var floatingRect = (RectTransform)floatingScore.transform;

            Vector2 screenPosition = camera.WorldToScreenPoint(position);

            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                _canvas.transform as RectTransform,
                screenPosition,
                _canvas.renderMode == RenderMode.ScreenSpaceOverlay
                    ? null
                    : _canvas.worldCamera,
                out Vector2 localPosition
            );

            floatingRect.anchoredPosition = localPosition;

            liveScores.Add(floatingScore);
            floatingRect.SetAsLastSibling();
            floatingScore.gameObject.SetActive(true);
            floatingScore.Show(score, returnScore);
        }

        private void ReturnScore(FloatingScore score)
        {
            if (score == null || !liveScores.Remove(score))
                return;

            if (freeScores.Count >= RetainedEffects)
            {
                Destroy(score.gameObject);
                return;
            }

            score.gameObject.SetActive(false);
            freeScores.Enqueue(score);
        }

        private void PlayCoinParticles(Vector3 position)
        {
            ParticleSystem particles = null;
            while (particles == null && freeParticles.Count > 0)
                particles = freeParticles.Dequeue();
            if (particles != null)
            {
                particles.transform.SetPositionAndRotation(position, Quaternion.identity);
                particles.gameObject.SetActive(true);
            }
            else
            {
                var effect = Instantiate(_coinFX, position, Quaternion.identity);
                if (!effect.TryGetComponent(out particles))
                {
                    Destroy(effect, 1f);
                    return;
                }
            }

            liveParticles.Add(particles);
            particles.Play(true);
            StartCoroutine(ReturnParticles(particles));
        }

        private IEnumerator ReturnParticles(ParticleSystem particles)
        {
            yield return CoinEffectLifetime;
            liveParticles.Remove(particles);
            if (particles == null)
                yield break;

            particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            if (freeParticles.Count >= RetainedEffects)
                Destroy(particles.gameObject);
            else
            {
                particles.gameObject.SetActive(false);
                freeParticles.Enqueue(particles);
            }
        }

        private void OnDisable()
        {
            coinEffects.Clear();
            StopAllCoroutines();
            foreach (var particles in liveParticles)
                if (particles != null)
                    Destroy(particles.gameObject);
            liveParticles.Clear();
            foreach (var score in liveScores)
                if (score != null)
                    Destroy(score.gameObject);
            liveScores.Clear();
        }

        private void OnDestroy()
        {
            foreach (var particles in freeParticles)
                if (particles != null)
                    Destroy(particles.gameObject);
            foreach (var score in freeScores)
                if (score != null)
                    Destroy(score.gameObject);
        }
    }
