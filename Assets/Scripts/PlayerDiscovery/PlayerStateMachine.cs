using System;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.SceneManagement;

// Manages the player's states and state transitions
    public class PlayerStateMachine : MonoBehaviour
    {
        [SerializeField] private ParticleSystem _dieFX;
        [SerializeField] private SpriteRenderer _playerSprite;
        public PlayerState currenctState { get; private set; }
        private Animator _animator;
        private PlayerMovement _movement;
        private bool gameOver;
        private void Awake()
        {
            _movement = GetComponent<PlayerMovement>();
            _animator = GetComponent<Animator>();
        }

        private void OnEnable()
        {
            GameEvents.OnPlayerDied+= ChangeState;
        }
        private void OnDisable()
        {
            GameEvents.OnPlayerDied-= ChangeState;
        }
        void Start()
        {
            currenctState = PlayerState.Ideal;
        }
// Change the player's current state and execute its behavior
        public void ChangeState(PlayerState newState)
        {
            if (gameOver || HUDGameMenu.State != HUDGameMenu.RunState.Running)
                return;

            currenctState = newState;
            switch (newState)
            {
                case PlayerState.Jump:
                    _movement.Jump();
                    break;
                case PlayerState.Die:
                    GameOverAction();
                    break;
                case PlayerState.Fall:
                    GameOverAction();
                    break;
            }
        }

        public void Tick()
        {
            if (transform.position.y < -9)
                ChangeState(PlayerState.Fall);
        }
        
        private void GameOverAction()
        {
            if (gameOver || !HUDGameMenu.BeginGameOver())
                return;

            gameOver = true;
            GetComponent<PlayerBoost>()?.ResetBoosts();
            if (TryGetComponent(out Rigidbody2D body))
                body.simulated = false;
            AudioManager.instance?.StopMusic();
            AudioManager.instance?.Play(SoundType.GameOver);
            if (_animator != null)
                _animator.CrossFade("Die", 0.5f);
            float delay = 0.5f;
            if (_dieFX != null)
            {
                var deathEffect = Instantiate(_dieFX, transform.position, quaternion.identity);
                deathEffect.Play();
                var main = deathEffect.main;
                delay = main.duration + main.startLifetime.constantMax;
                Destroy(deathEffect.gameObject, delay);
            }

            if (_playerSprite != null)
                _playerSprite.enabled = false;
            Invoke(nameof(ReLoad), delay);
        }
        
        private void ReLoad()
        {
            SceneManager.LoadScene(0);
        }
    }
