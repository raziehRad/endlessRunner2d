
    using DG.Tweening;
    using TMPro;
    using UnityEngine;

    public class HUDScore : MonoBehaviour
    {
        [SerializeField]protected TextMeshProUGUI _playerScoretxt;
        [SerializeField] protected TextMeshProUGUI _bonesTXT;
      
        private int _playerScore;
        private HUDAnimation _HUDAnimate;
        private Tween _scoreTween;
        private void Awake()
        {
            _HUDAnimate = GetComponent<HUDAnimation>();
        }
        private void OnDisable()
        {
            _scoreTween?.Kill();
            _scoreTween = null;
            if (_HUDAnimate != null)
                _HUDAnimate.CancelNotice(_bonesTXT);
        }
        public void SetPlayerScore(int score)
        {
            GameEvents.OnScoreChanged?.Invoke(score);
        }

        public void DisplayRunScore(int score)
        {
            int previousScore = _playerScore;
            _playerScore = score;
            _scoreTween?.Kill();
            _scoreTween = null;

            var label = _playerScoretxt;
            if (label != null && isActiveAndEnabled)
            {
                int displayedScore = int.TryParse(label.text, out int visible) ? visible : previousScore;
                _scoreTween = DOTween.To(() => displayedScore, value =>
                {
                    displayedScore = value;
                    if (label != null)
                        label.text = value.ToString();
                }, score, 0.5f).SetEase(Ease.OutQuad).SetLink(label.gameObject)
                    .OnKill(() => _scoreTween = null);
            }

            if (score / 10000 > previousScore / 10000)
                ShowMilestone("Legend");
            else if (score / 1000 > previousScore / 1000)
                ShowMilestone(" you're on fire");
            else if (score / 100 > previousScore / 100)
                ShowMilestone("go on");
        }

        public void SetScore(int amount)
        {
            _scoreTween?.Kill();
            _playerScore = amount;
            _scoreTween = null;
            if (_playerScoretxt != null)
                _playerScoretxt.text = amount.ToString();
        }

        private void ShowMilestone(string message)
        {
            if (isActiveAndEnabled && _HUDAnimate != null)
                _HUDAnimate.ShowNotice(_bonesTXT, message, true);
        }

        public void SaveData(int reward)
        {
            // Retained for compatibility with the dormant reward UI.
        }
    }
