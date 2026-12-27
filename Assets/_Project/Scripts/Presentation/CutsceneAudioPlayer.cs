using ElServicio.Domain;
using UnityEngine;

namespace ElServicio.Presentation
{
    public sealed class CutsceneAudioPlayer : MonoBehaviour
    {
        private AudioSource _ambientSource;
        private AudioSource _voiceSource;
        private AudioSource _sfxSource;

        private float _targetAmbientVolume;
        private float _ambientFadeSpeed = 1.6f;

        public bool IsVoicePlaying => _voiceSource != null && _voiceSource.isPlaying;
        public bool IsSfxPlaying => _sfxSource != null && _sfxSource.isPlaying;

        private void Awake()
        {
            EnsureSources();
        }

        private void Update()
        {
            if (_ambientSource == null)
            {
                return;
            }

            float current = _ambientSource.volume;
            if (!Mathf.Approximately(current, _targetAmbientVolume))
            {
                _ambientSource.volume = Mathf.MoveTowards(current, _targetAmbientVolume, _ambientFadeSpeed * Time.deltaTime);
                if (_ambientSource.volume <= 0.001f && _targetAmbientVolume <= 0f && _ambientSource.isPlaying)
                {
                    _ambientSource.Stop();
                }
            }
        }

        public void BeginCutscene(string ambientResourcePath, GameSettingsData settings)
        {
            EnsureSources();
            UpdateVolumes(settings);

            if (!string.IsNullOrWhiteSpace(ambientResourcePath))
            {
                AudioClip ambient = Resources.Load<AudioClip>(ambientResourcePath);
                if (ambient != null)
                {
                    _ambientSource.clip = ambient;
                    _ambientSource.loop = true;
                    _ambientSource.volume = 0f;
                    _ambientSource.Play();
                }
            }

            PlaySfx("Audio/Cutscenes/sfx_noir_sting", out _);
        }

        public bool PlayVoice(string resourcePath, out float clipLength)
        {
            clipLength = 0f;
            EnsureSources();

            if (string.IsNullOrWhiteSpace(resourcePath))
            {
                return false;
            }

            AudioClip clip = Resources.Load<AudioClip>(resourcePath);
            if (clip == null)
            {
                return false;
            }

            _voiceSource.Stop();
            _voiceSource.clip = clip;
            _voiceSource.Play();
            clipLength = clip.length;
            return true;
        }

        public bool PlaySfx(string resourcePath, out float clipLength)
        {
            clipLength = 0f;
            EnsureSources();

            if (string.IsNullOrWhiteSpace(resourcePath))
            {
                return false;
            }

            AudioClip clip = Resources.Load<AudioClip>(resourcePath);
            if (clip == null)
            {
                return false;
            }

            _sfxSource.PlayOneShot(clip);
            clipLength = clip.length;
            return true;
        }

        public void StopVoice()
        {
            if (_voiceSource != null && _voiceSource.isPlaying)
            {
                _voiceSource.Stop();
            }
        }

        public void UpdateVolumes(GameSettingsData settings)
        {
            EnsureSources();
            float musicVol = settings != null ? Mathf.Clamp01(settings.musicVolume) : 0.7f;
            float sfxVol = settings != null ? Mathf.Clamp01(settings.sfxVolume) : 0.85f;

            _targetAmbientVolume = musicVol * 0.42f;
            _voiceSource.volume = sfxVol;
            _sfxSource.volume = sfxVol * 0.85f;
        }

        public void StopAll()
        {
            _targetAmbientVolume = 0f;
            if (_voiceSource != null && _voiceSource.isPlaying)
            {
                _voiceSource.Stop();
            }

            if (_sfxSource != null && _sfxSource.isPlaying)
            {
                _sfxSource.Stop();
            }
        }

        private void EnsureSources()
        {
            if (_ambientSource == null)
            {
                _ambientSource = gameObject.AddComponent<AudioSource>();
                _ambientSource.playOnAwake = false;
                _ambientSource.loop = true;
            }

            if (_voiceSource == null)
            {
                _voiceSource = gameObject.AddComponent<AudioSource>();
                _voiceSource.playOnAwake = false;
                _voiceSource.loop = false;
            }

            if (_sfxSource == null)
            {
                _sfxSource = gameObject.AddComponent<AudioSource>();
                _sfxSource.playOnAwake = false;
                _sfxSource.loop = false;
            }
        }
    }
}
