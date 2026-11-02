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
            ChangeState(transform.position.y < -9 ? PlayerState.Fall : currenctState);
        }
        
        private void GameOverAction()
        {
            AudioManager.instance.StopMusic();
            AudioManager.instance.Play(SoundType.GameOver);
            _animator.CrossFade("Die",0.5f);
            var deathEffect=  Instantiate(_dieFX, transform.position, quaternion.identity);
            deathEffect.Play();
            var main = deathEffect.main;
            Destroy(
                deathEffect.gameObject,
                main.duration + main.startLifetime.constantMax
            );
            _playerSprite.enabled = false;
            Invoke("ReLoad",main.duration + main.startLifetime.constantMax);
        }
        
        private void ReLoad()
        {
            _playerSprite.enabled = true;
            SceneManager.LoadScene(0);
        }
    }
