using DG.Tweening;
using TMPro;
using UnityEngine;
    public class HUDAnimation : MonoBehaviour
    {
        [SerializeField] protected TextMeshProUGUI _bonesTXT;
        
        private Sequence notice;
        private Transform noticeTarget;
        private bool showingMilestone;
        private Sequence bounce;

        public void ScaleBounce(Transform target)
        {
            if (target == null || !isActiveAndEnabled)
                return;

            bounce?.Kill();
            bounce = DOTween.Sequence()
                .SetLink(target.gameObject)
                .Append(target.DOScale(new Vector3(1.2f, 1.2f, 1f), 0.3f).SetEase(Ease.OutBack))
                .Append(target.DOScale(Vector3.one, 0.2f).SetEase(Ease.InOutSine))
                .OnKill(() => bounce = null);
        }

        internal void ShowNotice(TextMeshProUGUI label, string message, bool milestone)
        {
            if (label == null || !isActiveAndEnabled)
                return;
            if (!milestone && showingMilestone && noticeTarget == label.transform)
                return;

            label.text = message;
            BonesScale(label.transform);
            showingMilestone = milestone;
        }

        public void BonesScale(Transform target)
        {
            if (target == null || !isActiveAndEnabled)
                return;

            StopNotice();
            noticeTarget = target;
            target.localScale = Vector3.zero;
            target.gameObject.SetActive(true);

            notice = DOTween.Sequence()
                .SetLink(target.gameObject)
                .Append(target.DOScale(1.2f, 0.6f).SetEase(Ease.OutBack))
                .Append(target.DOScale(1f, 0.2f))
                .AppendInterval(0.5f)
                .Append(target.DOScale(0, 0.3f).SetEase(Ease.InBack))
                .OnComplete(() =>
                {
                    if (target != null)
                        target.gameObject.SetActive(false);
                })
                .OnKill(() =>
                {
                    notice = null;
                    noticeTarget = null;
                    showingMilestone = false;
                });
        }

        public void BonesScale()
        {
            if (_bonesTXT != null)
                BonesScale(_bonesTXT.transform);
        }

        internal void CancelNotice(TextMeshProUGUI label)
        {
            if (label != null && noticeTarget == label.transform)
                StopNotice();
        }

        private void StopNotice()
        {
            var target = noticeTarget;
            notice?.Kill();
            if (target != null)
                target.gameObject.SetActive(false);
        }

        private void OnDisable()
        {
            StopNotice();
            bounce?.Kill();
        }
    }
