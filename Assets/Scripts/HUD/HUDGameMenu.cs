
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
        
        public enum RunState { Loading, Ready, Running, Paused, GameOver }

        public static RunState State { get; private set; }
        private static bool startFreshAfterReload;
        private bool reloadRequested;
        private bool applicationPaused;
        private bool applicationFocused;
        private bool CanAcceptInput => applicationFocused && !applicationPaused;
        private Coroutine _errorCoroutine;

        private void Awake()
        {
            State = RunState.Loading;
            applicationFocused = Application.isFocused;
            Time.timeScale = 0f;
            _highScoreTxt.text = SaveManager.LoadHighScore().ToString();
            SetMenuButtons(false);
        }

        private void OnEnable() => GameEvents.OnStartGame += StartGame;
        private void OnDisable() => GameEvents.OnStartGame -= StartGame;

        private void StartGame()
        {
            if (State != RunState.Loading || reloadRequested)
                return;

            State = RunState.Ready;
            SetMenuButtons(false);
            TryStartPendingReplay();
        }

        private void TryStartPendingReplay()
        {
            if (startFreshAfterReload && State == RunState.Ready && CanAcceptInput)
            {
                startFreshAfterReload = false;
                Play();
            }
        }

        private void SetMenuButtons(bool paused)
        {
            _play.SetActive(!paused);
            _rePlay.SetActive(paused);
            _continue.SetActive(paused || SaveManager.LoadContinuationScore() > 0);
        }

        private bool CanEnterGame()
        {
            if (!CanAcceptInput)
                return false;

            if (State == RunState.Ready && !reloadRequested)
                return true;

            if (State == RunState.Loading && !reloadRequested)
            {
                if (_errorCoroutine != null)
                    StopCoroutine(_errorCoroutine);
                if (_ErorTxt != null)
                    _errorCoroutine = StartCoroutine(SetErrorPanel());
                GameEvents.OnRetryLoading?.Invoke();
            }
            return false;
        }

        private void Update()
        {
            SaveManager.FlushIfDue();
            if (!Input.GetKeyDown(KeyCode.Escape))
                return;

            if (characterPanel != null && characterPanel.activeInHierarchy)
            {
                characterPanel.SetActive(false);
                return;
            }

            TogglePause();
        }

        private void TogglePause()
        {
            if (State == RunState.Paused && !reloadRequested && CanAcceptInput)
            {
                EnterGame();
                return;
            }
            if (State != RunState.Running)
                return;

            State = RunState.Paused;
            _highScoreTxt.text = SaveManager.LoadHighScore().ToString();
            _playerScoretxt.text = PlayerScore.CurrentTotal.ToString();
            _startPanel.SetActive(true);
            SetMenuButtons(true);
            Time.timeScale = 0f;
            AudioManager.instance?.StopMusic();
            SaveManager.Flush();
        }

        private void OnApplicationPause(bool paused)
        {
            applicationPaused = paused;
            if (paused)
                HandleInterruption();
            else
                TryStartPendingReplay();
        }

        private void OnApplicationFocus(bool focused)
        {
            applicationFocused = focused;
            if (!focused)
                HandleInterruption();
            else
                TryStartPendingReplay();
        }

        private void HandleInterruption()
        {
            if (State == RunState.Running)
                TogglePause();
            else
                SaveManager.Flush();
            PlayerPrefs.Save();
        }

        private void OnApplicationQuit() => SaveManager.Flush();

        public static bool BeginGameOver()
        {
            if (State != RunState.Running)
                return false;

            State = RunState.GameOver;
            SaveManager.Flush();
            return true;
        }

        public void OpenSelectPanel()
        {
            if (characterPanel != null && CanAcceptInput)
                characterPanel.SetActive(true);
        }

        public void Play()
        {
            if (!CanEnterGame())
                return;

            GameEvents.OnSetScore?.Invoke(0);
            GameEvents.OnHealthChanged?.Invoke(100);
            GameEvents.OnSetCharacter?.Invoke();
            EnterGame();
        }

        private IEnumerator SetErrorPanel()
        {
            _ErorTxt.gameObject.SetActive(true);
            yield return new WaitForSecondsRealtime(2f);
            _ErorTxt.gameObject.SetActive(false);
            _errorCoroutine = null;
        }

        private void EnterGame()
        {
            State = RunState.Running;
            if (_ErorTxt != null)
                _ErorTxt.gameObject.SetActive(false);
            _startPanel.SetActive(false);
            Time.timeScale = 1f;
            AudioManager.instance?.PlayMusic();
        }

        public void Quit()
        {
            SaveManager.Flush();
            PlayerPrefs.Save();
            Application.Quit();
        }

        public void Continue()
        {
            if (State == RunState.Paused && !reloadRequested)
            {
                EnterGame();
                return;
            }
            if (!CanEnterGame())
                return;

            int continuation = SaveManager.LoadContinuationScore();
            _playerScoretxt.text = continuation.ToString();
            GameEvents.OnSetScore?.Invoke(continuation);
            GameEvents.OnHealthChanged?.Invoke(100);
            GameEvents.OnSetCharacter?.Invoke();
            EnterGame();
        }

        public void RePlay()
        {
            if (State != RunState.Paused || reloadRequested || !CanAcceptInput)
                return;

            reloadRequested = true;
            State = RunState.Loading;
            startFreshAfterReload = true;
            SaveManager.Flush();
            UnityEngine.SceneManagement.SceneManager.LoadScene(0);
        }
    }
