using System;

namespace ElServicio.Domain
{
    [Serializable]
    public sealed class GameSettingsData
    {
        public static readonly (int Width, int Height)[] ResolutionPresets =
        {
            (1280, 720),
            (1600, 900),
            (1920, 1080),
            (2560, 1440)
        };

        private static readonly int[] ValidFrameRates = { 30, 60, 120, -1 };

        public float masterVolume = 0.8f;
        public float musicVolume = 0.7f;
        public float sfxVolume = 0.85f;
        public int displayMode = (int)DisplayWindowMode.Fullscreen;
        public int resolutionIndex = 2;
        public bool vSyncEnabled = true;
        public int targetFrameRate = 60;
        public bool showControlHints = true;
        public float cameraSmoothness = 7f;
        public bool extendedMinigameTime = false;

        public static GameSettingsData CreateDefault()
        {
            return new GameSettingsData();
        }

        public GameSettingsData Clone()
        {
            return new GameSettingsData
            {
                masterVolume = masterVolume,
                musicVolume = musicVolume,
                sfxVolume = sfxVolume,
                displayMode = displayMode,
                resolutionIndex = resolutionIndex,
                vSyncEnabled = vSyncEnabled,
                targetFrameRate = targetFrameRate,
                showControlHints = showControlHints,
                cameraSmoothness = cameraSmoothness,
                extendedMinigameTime = extendedMinigameTime
            };
        }

        public void Sanitize()
        {
            masterVolume = Clamp(masterVolume, 0f, 1f);
            musicVolume = Clamp(musicVolume, 0f, 1f);
            sfxVolume = Clamp(sfxVolume, 0f, 1f);
            cameraSmoothness = Clamp(cameraSmoothness, 4f, 12f);

            if (resolutionIndex < 0)
            {
                resolutionIndex = 0;
            }
            else if (resolutionIndex >= ResolutionPresets.Length)
            {
                resolutionIndex = ResolutionPresets.Length - 1;
            }

            if (!Enum.IsDefined(typeof(DisplayWindowMode), displayMode))
            {
                displayMode = (int)DisplayWindowMode.Fullscreen;
            }

            bool validFps = false;
            for (int i = 0; i < ValidFrameRates.Length; i++)
            {
                if (ValidFrameRates[i] == targetFrameRate)
                {
                    validFps = true;
                    break;
                }
            }

            if (!validFps)
            {
                targetFrameRate = 60;
            }
        }

        public DisplayWindowMode GetDisplayMode()
        {
            return Enum.IsDefined(typeof(DisplayWindowMode), displayMode)
                ? (DisplayWindowMode)displayMode
                : DisplayWindowMode.Fullscreen;
        }

        public (int width, int height) GetResolutionDimensions()
        {
            int idx = resolutionIndex;
            if (idx < 0 || idx >= ResolutionPresets.Length)
            {
                idx = 2;
            }

            return ResolutionPresets[idx];
        }

        public float GetMinigameTimeMultiplier()
        {
            return extendedMinigameTime ? 1.25f : 1.0f;
        }

        private static float Clamp(float value, float min, float max)
        {
            if (float.IsNaN(value) || float.IsInfinity(value))
            {
                return min;
            }

            if (value < min)
            {
                return min;
            }

            if (value > max)
            {
                return max;
            }

            return value;
        }
    }
}
