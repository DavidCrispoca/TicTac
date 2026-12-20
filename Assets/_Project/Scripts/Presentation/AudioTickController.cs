using System;
using TicTac.Domain;
using UnityEngine;

namespace TicTac.Presentation
{
    public sealed class AudioTickController : MonoBehaviour
    {
        private const string MutePrefKey = "TicTac_AudioMuted";

        private AudioSource _springMusicSource;
        private AudioSource _winterMusicSource;
        private AudioSource _sfxSource;

        private AudioClip _themeClip;
        private AudioClip _winterThemeClip;
        private AudioClip _tickClip;
        private AudioClip _tockClip;
        private AudioClip _paperSlideClip;
        private AudioClip _stampThudClip;
        private AudioClip _stampErrorClip;
        private AudioClip _dayChimeClip;
        private AudioClip _windowVisitClip;
        private AudioClip _actTransitionClip;

        private float _tickInterval = 1.15f;
        private float _tickTimer;
        private bool _nextIsTick = true;
        private bool _isTickingEnabled = true;
        private bool _isTimeStopped;
        private float _targetSpringVolume = 0.28f;
        private float _targetWinterVolume;
        private float _tickVolume = 0.16f;

        public bool IsMuted { get; private set; }
        public event Action OnTickBeat;

        private void Awake()
        {
            EnsureAudioListener();
            IsMuted = PlayerPrefs.GetInt(MutePrefKey, 0) == 1;

            _springMusicSource = CreateMusicSource();
            _winterMusicSource = CreateMusicSource();

            _sfxSource = gameObject.AddComponent<AudioSource>();
            _sfxSource.loop = false;
            _sfxSource.playOnAwake = false;
            _sfxSource.spatialBlend = 0f;

            _themeClip = Resources.Load<AudioClip>("Audio/Music/theme_nostalgic");
            _winterThemeClip = Resources.Load<AudioClip>("Audio/Music/theme_winter_sparse");
            _tickClip = Resources.Load<AudioClip>("Audio/SFX/clock_tick");
            _tockClip = Resources.Load<AudioClip>("Audio/SFX/clock_tock");
            _paperSlideClip = Resources.Load<AudioClip>("Audio/SFX/paper_slide");
            _stampThudClip = Resources.Load<AudioClip>("Audio/SFX/stamp_thud");
            _stampErrorClip = Resources.Load<AudioClip>("Audio/SFX/stamp_error");
            _dayChimeClip = Resources.Load<AudioClip>("Audio/SFX/day_chime");
            _windowVisitClip = Resources.Load<AudioClip>("Audio/SFX/window_visit");
            _actTransitionClip = Resources.Load<AudioClip>("Audio/SFX/act_transition");

            if (_themeClip != null)
            {
                _springMusicSource.clip = _themeClip;
                _springMusicSource.volume = IsMuted ? 0f : _targetSpringVolume;
                _springMusicSource.Play();
            }

            if (_winterThemeClip != null)
            {
                _winterMusicSource.clip = _winterThemeClip;
                _winterMusicSource.volume = 0f;
                _winterMusicSource.Play();
            }
        }

        private void Update()
        {
            float fadeStep = Time.unscaledDeltaTime * 0.28f;
            float springTarget = (_isTimeStopped || IsMuted) ? 0f : _targetSpringVolume;
            float winterTarget = (_isTimeStopped || IsMuted) ? 0f : _targetWinterVolume;

            if (_springMusicSource != null)
            {
                _springMusicSource.volume = Mathf.MoveTowards(_springMusicSource.volume, springTarget, fadeStep);
            }

            if (_winterMusicSource != null)
            {
                _winterMusicSource.volume = Mathf.MoveTowards(_winterMusicSource.volume, winterTarget, fadeStep);
            }

            if (_isTimeStopped || !_isTickingEnabled)
            {
                return;
            }

            _tickTimer += Time.unscaledDeltaTime;
            if (_tickTimer >= _tickInterval)
            {
                _tickTimer -= _tickInterval;
                AudioClip clip = _nextIsTick ? _tickClip : _tockClip;
                _nextIsTick = !_nextIsTick;

                PlayOneShot(clip, _tickVolume);
                OnTickBeat?.Invoke();
            }
        }

        public void SetMuted(bool muted)
        {
            IsMuted = muted;
            PlayerPrefs.SetInt(MutePrefKey, muted ? 1 : 0);
            PlayerPrefs.Save();

            if (muted)
            {
                if (_springMusicSource != null)
                {
                    _springMusicSource.volume = 0f;
                }

                if (_winterMusicSource != null)
                {
                    _winterMusicSource.volume = 0f;
                }
            }
        }

        public bool ToggleMute()
        {
            SetMuted(!IsMuted);
            return IsMuted;
        }

        public void ConfigureForAct(SeasonAct act, bool isTimeStopped)
        {
            _isTimeStopped = isTimeStopped;
            if (isTimeStopped)
            {
                _isTickingEnabled = false;
                _targetSpringVolume = 0f;
                _targetWinterVolume = 0f;
                return;
            }

            _isTickingEnabled = true;
            switch (act)
            {
                case SeasonAct.Spring:
                    _tickInterval = 1.15f;
                    _targetSpringVolume = 0.28f;
                    _targetWinterVolume = 0f;
                    _tickVolume = 0.16f;
                    break;
                case SeasonAct.Summer:
                    _tickInterval = 0.90f;
                    _targetSpringVolume = 0.22f;
                    _targetWinterVolume = 0.04f;
                    _tickVolume = 0.24f;
                    break;
                case SeasonAct.Autumn:
                    _tickInterval = 0.62f;
                    _targetSpringVolume = 0.05f;
                    _targetWinterVolume = 0.22f;
                    _tickVolume = 0.34f;
                    break;
                case SeasonAct.Winter:
                    _tickInterval = 0.48f;
                    _targetSpringVolume = 0f;
                    _targetWinterVolume = 0.14f;
                    _tickVolume = 0.40f;
                    break;
            }

            if (_springMusicSource != null && _themeClip != null && !_springMusicSource.isPlaying)
            {
                _springMusicSource.Play();
            }

            if (_winterMusicSource != null && _winterThemeClip != null && !_winterMusicSource.isPlaying)
            {
                _winterMusicSource.Play();
            }
        }

        public void PlayPaperSlide()
        {
            PlayOneShot(_paperSlideClip, 0.55f);
        }

        public void PlayStamp()
        {
            PlayOneShot(_stampThudClip, 0.72f);
        }

        public void PlayStampError()
        {
            PlayOneShot(_stampErrorClip, 0.70f);
        }

        public void PlayDayChime()
        {
            PlayOneShot(_dayChimeClip, 0.45f);
        }

        public void PlayWindowVisit()
        {
            PlayOneShot(_windowVisitClip, 0.55f);
        }

        public void PlayActTransition()
        {
            PlayOneShot(_actTransitionClip, 0.62f);
        }

        private AudioSource CreateMusicSource()
        {
            AudioSource source = gameObject.AddComponent<AudioSource>();
            source.loop = true;
            source.playOnAwake = false;
            source.spatialBlend = 0f;
            return source;
        }

        private void PlayOneShot(AudioClip clip, float volume)
        {
            if (IsMuted)
            {
                return;
            }

            if (_sfxSource != null && clip != null)
            {
                _sfxSource.PlayOneShot(clip, volume);
            }
        }

        private static void EnsureAudioListener()
        {
            if (FindFirstObjectByType<AudioListener>() != null)
            {
                return;
            }

            Camera mainCamera = Camera.main;
            if (mainCamera != null)
            {
                mainCamera.gameObject.AddComponent<AudioListener>();
            }
        }
    }
}
