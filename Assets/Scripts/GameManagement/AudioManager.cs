
    using System;
    using System.Collections.Generic;
    using UnityEngine;
    using UnityEngine.AddressableAssets;
    using UnityEngine.ResourceManagement.AsyncOperations;
    using UnityEngine.UI;

    // Manages game audio and loads AudioClips through Addressables.
// Loaded clips are cached to avoid loading the same asset multiple times.
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager instance;

        [SerializeField] private AssetReferenceT<AudioClip> _jumpClip;
        [SerializeField] private AssetReferenceT<AudioClip> _coinClip;
        [SerializeField] private AssetReferenceT<AudioClip> _pickupClip;
        [SerializeField] private AssetReferenceT<AudioClip> _gameoveClip;
        [SerializeField] private AssetReferenceT<AudioClip> _gunClip;
        [SerializeField] private AssetReferenceT<AudioClip> _enemyDieClip;
        [SerializeField] private AssetReferenceT<AudioClip> _PlayerDamageClip;
        [SerializeField] private AudioSource _musicSource;
        [SerializeField] private AssetReferenceT<AudioClip> _backgroundMusic;
        private AudioSource _audioSource;

        private const string MusicMuteKey = "MusicMuted";
        private const string SFXMuteKey = "SFXMuted";

        private bool _isMusicMuted;
        private bool _isSFXMuted;
        private bool musicRequested;
        private bool musicLoadFinished;
        private bool gameOverSoundRequested;
        private bool gameOverSoundLoadFinished;
        private bool disposing;
        private readonly List<AsyncOperationHandle<AudioClip>> clipHandles = new();
        // Keeps already loaded clips in memory for quick playback.
        private readonly Dictionary<AssetReferenceT<AudioClip>, AudioClip> _loadedClips = new();
        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }

            instance = this;
            foreach (var source in GetComponents<AudioSource>())
            {
                if (source == _musicSource)
                    continue;
                _audioSource = source;
                break;
            }
            _isMusicMuted = PlayerPrefs.GetInt(MusicMuteKey, 0) == 1;
            _isSFXMuted = PlayerPrefs.GetInt(SFXMuteKey, 0) == 1;

            if (_musicSource != null)
                _musicSource.mute = _isMusicMuted;
            if (_audioSource != null)
                _audioSource.mute = _isSFXMuted;
        }
        private void Start()
        {
            foreach (var toggle in FindObjectsByType<Toggle>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (toggle.gameObject.scene != gameObject.scene)
                    continue;
                for (int i = 0; i < toggle.onValueChanged.GetPersistentEventCount(); i++)
                {
                    if (toggle.onValueChanged.GetPersistentTarget(i) != this)
                        continue;
                    string method = toggle.onValueChanged.GetPersistentMethodName(i);
                    if (method == nameof(SetMusicMute))
                        toggle.SetIsOnWithoutNotify(_isMusicMuted);
                    else if (method == nameof(SetSFXMute))
                        toggle.SetIsOnWithoutNotify(_isSFXMuted);
                }
            }

            // Preload all required audio clips at startup.
            LoadClip(_jumpClip);
            LoadClip(_coinClip);
            LoadClip(_pickupClip);
            gameOverSoundLoadFinished = _gameoveClip == null || !_gameoveClip.RuntimeKeyIsValid();
            LoadClip(_gameoveClip);
            LoadClip(_gunClip);
            musicLoadFinished = _backgroundMusic == null || !_backgroundMusic.RuntimeKeyIsValid();
            LoadClip(_backgroundMusic);
            LoadClip(_enemyDieClip);
            LoadClip(_PlayerDamageClip);
        }
        public void SetMusicMute(bool isMuted)
        {
            _isMusicMuted = isMuted;
            if (_musicSource != null)
                _musicSource.mute = isMuted;

            PlayerPrefs.SetInt(MusicMuteKey, isMuted ? 1 : 0);
            PlayerPrefs.Save();
        }

        public void SetSFXMute(bool isMuted)
        {
            _isSFXMuted = isMuted;
            if (_audioSource != null)
                _audioSource.mute = isMuted;

            PlayerPrefs.SetInt(SFXMuteKey, isMuted ? 1 : 0);
            PlayerPrefs.Save();
        }

        public bool IsMusicMuted => _isMusicMuted;
        public bool IsSFXMuted => _isSFXMuted;
        private void LoadClip(AssetReferenceT<AudioClip> reference)
        {
            if (reference == null || !reference.RuntimeKeyIsValid())
                return;

            var operation = Addressables.LoadAssetAsync<AudioClip>(reference);
            clipHandles.Add(operation);
            operation.Completed += handle =>
            {
                if (disposing || this == null)
                    return;
                if (reference == _backgroundMusic)
                    musicLoadFinished = true;
                if (handle.Status == AsyncOperationStatus.Succeeded)
                {
                    _loadedClips[reference] = handle.Result;
                    if (reference == _backgroundMusic && musicRequested)
                        PlayMusic();
                }
                else
                {
                    Debug.LogWarning($"Failed to load audio: {reference.RuntimeKey}", this);
                    clipHandles.Remove(handle);
                    Addressables.Release(handle);
                    if (reference == _backgroundMusic && musicRequested)
                        PlayMusic();
                }

                if (reference == _gameoveClip)
                {
                    gameOverSoundLoadFinished = true;
                    if (gameOverSoundRequested && HUDGameMenu.State == HUDGameMenu.RunState.GameOver)
                        PlaySound(_gameoveClip);
                    gameOverSoundRequested = false;
                }
            };
        }
      
        private void PlaySound(AssetReferenceT<AudioClip> reference)
        {
            if (reference == null || _audioSource == null || _isSFXMuted)
                return;

            // Play the cached clip instead of loading it again.
            if (_loadedClips.TryGetValue(reference, out AudioClip clip))
            {
                _audioSource.PlayOneShot(clip);
            }
        }
        public void PlayMusic()
        {
            musicRequested = true;
            if (_musicSource == null)
                return;

            if (_backgroundMusic != null && _loadedClips.TryGetValue(_backgroundMusic, out AudioClip clip))
            {
                _musicSource.clip = clip;
                _musicSource.Play();
            }
            else if (musicLoadFinished && _musicSource.clip != null)
            {
                _musicSource.Play();
            }
        }

        public void StopMusic()
        {
            musicRequested = false;
            if (_musicSource != null)
                _musicSource.Stop();
        }
        private void OnDestroy()
        {
            disposing = true;
            if (instance == this)
            {
                StopMusic();
                if (_audioSource != null)
                    _audioSource.Stop();
                instance = null;
            }

            foreach (var operation in clipHandles)
                if (operation.IsValid())
                    Addressables.Release(operation);
            clipHandles.Clear();
            _loadedClips.Clear();
        }

        // Provides a single entry point for playing different game sounds.
        public void Play(SoundType sound)
        {
            switch (sound)
            {
                case SoundType.Jump:
                    PlaySound(_jumpClip);
                    break;
                case SoundType.gun:
                    PlaySound(_gunClip);
                    break;
                case SoundType.Coin:
                    PlaySound(_coinClip);
                    break;

                case SoundType.Pickup:
                    PlaySound(_pickupClip);
                    break;

                case SoundType.GameOver:
                    if (gameOverSoundLoadFinished)
                        PlaySound(_gameoveClip);
                    else
                        gameOverSoundRequested = true;
                    break;
                case SoundType.enemyDie:
                    PlaySound(_enemyDieClip);
                    break;
                case SoundType.PlayerDamage:
                    PlaySound(_PlayerDamageClip);
                    break;
            }
        }
    }
    public enum SoundType
    {
        Jump,
        Coin,
        Pickup,
        GameOver,gun,enemyDie,PlayerDamage
    }
