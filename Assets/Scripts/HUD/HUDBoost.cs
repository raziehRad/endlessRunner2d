
    using System;
    using System.Collections;
    using TMPro;
    using UnityEngine;
    using UnityEngine.UI;

    public class HUDBoost : MonoBehaviour
    {
        [SerializeField] protected Image shieldTimerImage;
        [SerializeField] protected Image powerUpTimerImage;
        [SerializeField] protected Image flyingTimerImage;
        [SerializeField] protected TextMeshProUGUI _boostedItem; 
        private HUDAnimation _HUDAnimate;

        private void Awake()
        {
            _HUDAnimate = GetComponent<HUDAnimation>();
        }

        internal void FlyingBoosted(float itemDuration) => StartTimer(flyingTimerImage, itemDuration);
        internal void PowerUpBoosted(float itemDuration) => StartTimer(powerUpTimerImage, itemDuration);
        internal void ShieldBoosted(float itemDuration) => StartTimer(shieldTimerImage, itemDuration);

        private void StartTimer(Image image, float duration)
        {
            if (image != null && isActiveAndEnabled && duration > 0f)
                StartCoroutine(ShowTimer(image, duration));
        }

        private static IEnumerator ShowTimer(Image image, float duration)
        {
            image.gameObject.SetActive(true);
            float remaining = duration;
            while (remaining > 0 && image != null)
            {
                remaining -= Time.deltaTime;
                image.fillAmount = remaining / duration;
                yield return null;
            }

            Hide(image);
        }

        private static void Hide(Image image)
        {
            if (image != null)
                image.gameObject.SetActive(false);
        }

        private void OnDisable()
        {
            StopAllCoroutines();
            Hide(shieldTimerImage);
            Hide(powerUpTimerImage);
            Hide(flyingTimerImage);
        }

        internal void SwitchBoosted(bool isBoosted)
        {
            if (_boostedItem == null || !isActiveAndEnabled)
                return;

            _boostedItem.gameObject.SetActive(isBoosted);
            if (isBoosted && _HUDAnimate != null)
                _HUDAnimate.ScaleBounce(_boostedItem.transform);
        }
    }
