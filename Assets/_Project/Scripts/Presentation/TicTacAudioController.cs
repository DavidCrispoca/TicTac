using System;
using ElServicio.Domain;
using UnityEngine;

namespace ElServicio.Presentation
{
    public sealed class TicTacAudioController : MonoBehaviour
    {
        private AudioSource _tickSource;
        private AudioSource _subSource;
        private AudioClip _ticClip;
        private AudioClip _tacClip;
        private AudioClip _subClip;

        private bool _active;
        private bool _nextIsTic = true;
        private float _currentBpm = 40f;
        private float _targetBpm = 40f;
        private float _tickTimer;
        private float _musicVolume = 0.7f;
        private float _masterGainScale = 1.0f;

        public event Action<bool> OnTickBeat;

        public bool IsActive => _active;
        public float CurrentBpm => _currentBpm;
        public float AnxietyFactor => TicTacTempoCalculator.CalculateAnxietyFactor(_currentBpm);

        private void Awake()
        {
            EnsureSources();
            EnsureClips();
        }

        private void Update()
        {
            if (!_active)
            {
                return;
            }

            _currentBpm = Mathf.MoveTowards(_currentBpm, _targetBpm, 22f * Time.deltaTime);
            _tickTimer -= Time.deltaTime;
            if (_tickTimer > 0f)
            {
                return;
            }

            EnsureSources();
            EnsureClips();

            float anxiety = TicTacTempoCalculator.CalculateAnxietyFactor(_currentBpm);
            float tickVolume = Mathf.Lerp(0.20f, 0.56f, anxiety) * _musicVolume * _masterGainScale;
            float basePitch = Mathf.Lerp(0.98f, 1.08f, anxiety);
            _tickSource.pitch = basePitch + UnityEngine.Random.Range(-0.01f, 0.01f);

            AudioClip clip = _nextIsTic ? _ticClip : _tacClip;
            if (clip != null && tickVolume > 0.001f)
            {
                _tickSource.PlayOneShot(clip, tickVolume);
            }

            if (_nextIsTic && anxiety > 0.30f && _subClip != null)
            {
                float subNorm = Mathf.Clamp01((anxiety - 0.30f) / 0.70f);
                float subVolume = Mathf.Lerp(0.08f, 0.42f, subNorm) * _musicVolume * _masterGainScale;
                if (subVolume > 0.001f)
                {
                    _subSource.pitch = Mathf.Lerp(0.96f, 1.06f, subNorm);
                    _subSource.PlayOneShot(_subClip, subVolume);
                }
            }

            OnTickBeat?.Invoke(_nextIsTic);
            _nextIsTic = !_nextIsTic;
            _tickTimer = TicTacTempoCalculator.BpmToIntervalSeconds(_currentBpm);
        }

        public void StartTicking(float initialBpm, GameSettingsData settings, float gainScale = 1.0f)
        {
            EnsureSources();
            EnsureClips();
            UpdateVolumes(settings);

            _masterGainScale = Mathf.Clamp(gainScale, 0f, 1.5f);
            _currentBpm = Mathf.Clamp(initialBpm, 28f, 165f);
            _targetBpm = _currentBpm;
            _nextIsTic = true;
            _tickTimer = 0.25f;
            _active = true;
        }

        public void SetTargetBpm(float targetBpm)
        {
            _targetBpm = Mathf.Clamp(targetBpm, 28f, 165f);
        }

        public void UpdateVolumes(GameSettingsData settings)
        {
            _musicVolume = settings != null ? Mathf.Clamp01(settings.musicVolume) : 0.7f;
        }

        public void StopTicking()
        {
            _active = false;
            _tickTimer = 0f;
            if (_tickSource != null && _tickSource.isPlaying)
            {
                _tickSource.Stop();
            }

            if (_subSource != null && _subSource.isPlaying)
            {
                _subSource.Stop();
            }
        }

        private void EnsureSources()
        {
            if (_tickSource == null)
            {
                _tickSource = gameObject.AddComponent<AudioSource>();
                _tickSource.playOnAwake = false;
                _tickSource.loop = false;
            }

            if (_subSource == null)
            {
                _subSource = gameObject.AddComponent<AudioSource>();
                _subSource.playOnAwake = false;
                _subSource.loop = false;
            }
        }

        private void EnsureClips()
        {
            if (_ticClip == null)
            {
                _ticClip = Resources.Load<AudioClip>("Audio/Cutscenes/sfx_tic");
            }

            if (_tacClip == null)
            {
                _tacClip = Resources.Load<AudioClip>("Audio/Cutscenes/sfx_tac");
            }

            if (_subClip == null)
            {
                _subClip = Resources.Load<AudioClip>("Audio/Cutscenes/sfx_tictac_sub");
            }
        }
    }
}
