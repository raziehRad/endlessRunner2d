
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
        private void Awake()
        {
            _HUDAnimate = GetComponent<HUDAnimation>();
        }
        private void OnDisable()
        {
            _healthTween?.Kill();
        }
        public void SetPlayerHealth(int health)
        {
            _healthTween?.Kill();

            int currentDisplayedHealth = int.TryParse(
                _playerHealthtxt.text,
                out int current
            ) ? current : health;

            _healthTween = DOTween.To(
                () => currentDisplayedHealth,
                value =>
                {
                    currentDisplayedHealth = value;
                    _playerHealthtxt.text = value.ToString();
                },
                health,
                0.4f
            ).SetEase(Ease.OutQuad);

          //  _HUDAnimate.ScaleBounce(_playerHealthtxt.transform);
        }
        public void SpeedTxt(float speed)
        {
           // if (speed==_playerSpeed) return;
           _bonesTXT.text =(int) speed+"X";
            _bonesTXT.gameObject.SetActive(true);
            _HUDAnimate.BonesScale(_bonesTXT.transform);
            _HUDAnimate. BonesScale();
        }
    }
