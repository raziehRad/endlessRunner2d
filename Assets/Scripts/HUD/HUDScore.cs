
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
        }
    /*    public void SetPlayerScore(int score)
        {
            AddScore(score);
            _playerScoretxt.text = _playerScore.ToString();
            CheckPrize(_playerScore);
        }*/
        public void SetPlayerScore(int score)
        {
            int previousScore = _playerScore;

            AddScore(score);

            _scoreTween?.Kill();

            _scoreTween = DOTween.To(
                () => previousScore,
                value =>
                {
                    _playerScoretxt.text = value.ToString();
                },
                _playerScore,
                0.5f
            ).SetEase(Ease.OutQuad);

            CheckPrize(_playerScore);
        }
        public void SetScore(int amount)
        {
            _playerScore = amount;
            _playerScoretxt.text = _playerScore.ToString();
            SaveManager.SaveHighScore(_playerScore);
        }
        private void AddScore(int amount)
        {
            _playerScore += amount;
            var highScore= SaveManager.LoadHighScore();
            if (_playerScore > highScore)
            {
                highScore = _playerScore;
                SaveManager.SaveHighScore(highScore);
                //  Debug.Log("New HighScore Saved: " + highScore);
                //FirebaseAnalytics.Instance.LogLevelComplete(highScore);
            }
        }
        
        // Display a reward message at specific score milestones
        private void CheckPrize(int score)
        {
            if (score%100==0)
            {
                _bonesTXT.text = "go on";
                _bonesTXT.gameObject.SetActive(true);
                _HUDAnimate. BonesScale();
            }

            if (score %1000==0)
            {
                _bonesTXT.text =" you're on fire";
                _bonesTXT.gameObject.SetActive(true);
                _HUDAnimate .BonesScale();
            }

            if (score % 10000 == 0)
            {
                _bonesTXT.text = "Legend";
                _bonesTXT.gameObject.SetActive(true);
                _HUDAnimate.BonesScale();
            }
            _HUDAnimate.BonesScale(_bonesTXT.transform);
        }
        private void SaveScore()
        {
            var highScore= SaveManager.LoadHighScore();
            if (_playerScore>highScore)
            {
                //PlayerPrefs.SetInt("Highscore",_playerScore);
               // _highScoreTxt.text = _playerScore.ToString();
                // FirebaseAnalytics.Instance.LogLevelComplete(highScore);
            }
        }
        public void SaveData(int reward)
        {
            var highscore = SaveManager.LoadHighScore();
            highscore += reward;
            // PlayerPrefs.SetInt("Highscore", highscore);
            //_highScoreTxt.text = highscore.ToString();
        }
    }
