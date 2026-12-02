
    using System;
    using DG.Tweening;
    using TMPro;
    using UnityEngine;

    public class HUDPlayer : MonoBehaviour
    {
        [SerializeField] protected TextMeshProUGUI _playerHealthtxt;
        [SerializeField] protected GameObject _playerItemPic;
        [SerializeField] protected TextMeshProUGUI _playerItemtxt;
        [SerializeField] protected TextMeshProUGUI _bonesTXT;
        private HUDAnimation _HUDAnimate;
        private Tween _healthTween;
        private int displayedSpeed = int.MinValue;
        private void Awake()
        {
            _HUDAnimate = GetComponent<HUDAnimation>();
        }
        private void OnDisable()
        {
            _healthTween?.Kill();
            _healthTween = null;
        }
        public void SetPlayerHealth(int health)
        {
            _healthTween?.Kill();

            var label = _playerHealthtxt;
            if (label == null || !isActiveAndEnabled)
                return;

            int currentDisplayedHealth = int.TryParse(
                label.text,
                out int current
            ) ? current : health;

            _healthTween = DOTween.To(
                () => currentDisplayedHealth,
                value =>
                {
                    currentDisplayedHealth = value;
                    if (label != null)
                        label.text = value.ToString();
                },
                health,
                0.4f
            ).SetEase(Ease.OutQuad).SetLink(label.gameObject).OnKill(() => _healthTween = null);

          //  _HUDAnimate.ScaleBounce(_playerHealthtxt.transform);
        }
        public void SpeedTxt(float speed)
        {
            int wholeSpeed = (int)speed;
            if (wholeSpeed == displayedSpeed)
                return;

            displayedSpeed = wholeSpeed;
            if (isActiveAndEnabled && _HUDAnimate != null)
                _HUDAnimate.ShowNotice(_bonesTXT, wholeSpeed + "X", false);
        }
    }
