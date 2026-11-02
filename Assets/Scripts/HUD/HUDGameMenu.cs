
    using System;
    using System.Collections;
    using TMPro;
    using UnityEngine;

    public class HUDGameMenu : MonoBehaviour
    {
        [Header("Panels")]
        [SerializeField] private  GameObject _startPanel;
        [SerializeField] private  GameObject characterPanel;
       
        [Header("Buttons")]
        [SerializeField] private GameObject _continue;
        [SerializeField] private GameObject _rePlay;
        [SerializeField] private GameObject _play;
        [Header("UI")]
        [ SerializeField]private TextMeshProUGUI _playerScoretxt;
        [SerializeField] private TextMeshProUGUI _highScoreTxt;
        [SerializeField] private TextMeshProUGUI _ErorTxt;
        
        private bool canStart=false;
        private Coroutine _errorCoroutine;
        private void Awake()
        {
            InitializeMenu();
        }

        private void OnEnable()
        {
            GameEvents.OnStartGame += StartGame;
        }

        private void OnDisable()
        {
            GameEvents.OnStartGame -= StartGame;
        }
        private void StartGame()
        {
            canStart = true;
        }
        // Set the initial menu state and load saved data
        private void InitializeMenu()
        {
            Time.timeScale = 0f;

            int highScore = SaveManager.LoadHighScore();

            _highScoreTxt.text = highScore.ToString();
            GameEvents.OnSetScore?.Invoke(highScore);

            _continue.SetActive(highScore != 0);

            GameEvents.OnSetCharacter?.Invoke();
        }
        private bool CanEnterGame()
        {
            if (canStart)
                return true;

            ShowError();
            return false;
        }
        private void ShowError()
        {
            if (_errorCoroutine != null)
                StopCoroutine(_errorCoroutine);

            _errorCoroutine = StartCoroutine(SetErrorPanel());
        }
    
        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
                TogglePause();
        }
        private void TogglePause()
        {
            bool isPaused = _startPanel.activeInHierarchy;

            _startPanel.SetActive(!isPaused);
            Time.timeScale = isPaused ? 1f : 0f;

            if (isPaused)
                AudioManager.instance.PlayMusic();
            else
                AudioManager.instance.StopMusic();

            if (!isPaused)
                return;

            _rePlay.SetActive(true);
            _play.SetActive(false);
            _continue.SetActive(false);
        }
        public void OpenSelectPanel()
        {
            characterPanel.SetActive(true);
        }
      
        public void Play()
        {
            if (!CanEnterGame())
                return;

            SaveManager.SaveHighScore(0);

            GameEvents.OnSetScore?.Invoke(0);
            GameEvents.OnHealthChanged?.Invoke(100);
            GameEvents.OnSetCharacter?.Invoke();

            EnterGame();
        }
        private IEnumerator SetErrorPanel()
        {
            _ErorTxt.gameObject.SetActive(true);

            yield return new WaitForSecondsRealtime(0.5f);

            _ErorTxt.gameObject.SetActive(false);
            _errorCoroutine = null;
        }
        private void EnterGame()
        {
            AudioManager.instance.PlayMusic();
            _startPanel.SetActive(false);
            Time.timeScale = 1f;
        }
        public void Quit()
        {
            Application.Quit();
        }
      
        public void Continue()
        {
            if (!CanEnterGame())
                return;

            int highScore = SaveManager.LoadHighScore();

            _playerScoretxt.text = highScore.ToString();

            GameEvents.OnSetScore?.Invoke(highScore);
            GameEvents.OnHealthChanged?.Invoke(100);
            GameEvents.OnSetCharacter?.Invoke();

            EnterGame();
        }
       
        public void RePlay()
        {
            EnterGame();
        }
    }
    /*public void Play()
          {
              if (!canStart)
              {
                  StartCoroutine(SetErrorPanel());
                  return;
              }
              AudioManager.instance.PlayMusic();
              _startPanel.SetActive(false);
              Time.timeScale = 1;
              SaveManager.SaveHighScore(0);
              GameEvents.OnSetScore?.Invoke(0);
              GameEvents.OnSetCharacter?.Invoke();
              GameEvents.OnHealthChanged?.Invoke(100);
             // _playerHealthtxt.text =100.ToString();
          
          }
             /*
          private void StartSetting()
          {
              Time.timeScale = 0;
              var highScore =  SaveManager.LoadHighScore();
              _highScoreTxt.text = highScore.ToString();
              GameEvents.OnSetScore?.Invoke(highScore);
              _continue.SetActive(highScore != 0);
              GameEvents.OnSetCharacter?.Invoke();
          }
           /* public void Continue()
          {
              if (!canStart)
              {
                  StartCoroutine(SetErrorPanel());
                  return;
              }
              GameEvents.OnSetCharacter?.Invoke();
              AudioManager.instance.PlayMusic();
              var highScore =  SaveManager.LoadHighScore();
              _playerScoretxt.text = highScore.ToString();
              GameEvents.OnHealthChanged?.Invoke(100);
              GameEvents.OnSetScore?.Invoke(highScore);
              _startPanel.SetActive(false);
            
              Time.timeScale = 1;
          }*/
    /*
   public void RePlay()
   {
       AudioManager.instance.PlayMusic();
       _startPanel.SetActive(false);
       Time.timeScale = 1;
   }*/