using ElServicio.Domain;
using UnityEngine;

namespace ElServicio.Presentation
{
    public static class GameSettingsApplier
    {
        public static void Apply(GameSettingsData settings, PartyHardCameraController cameraController)
        {
            if (settings == null)
            {
                return;
            }

            settings.Sanitize();

            AudioListener.volume = settings.masterVolume;
            QualitySettings.vSyncCount = settings.vSyncEnabled ? 1 : 0;
            Application.targetFrameRate = settings.vSyncEnabled ? -1 : settings.targetFrameRate;

            if (!Application.isEditor)
            {
                (int width, int height) = settings.GetResolutionDimensions();
                FullScreenMode mode = ToUnityFullScreenMode(settings.GetDisplayMode());
                Screen.SetResolution(width, height, mode);
            }

            if (cameraController != null)
            {
                cameraController.SetSmoothSpeed(settings.cameraSmoothness);
            }
        }

        private static FullScreenMode ToUnityFullScreenMode(DisplayWindowMode mode)
        {
            return mode switch
            {
                DisplayWindowMode.Fullscreen => FullScreenMode.ExclusiveFullScreen,
                DisplayWindowMode.Borderless => FullScreenMode.FullScreenWindow,
                DisplayWindowMode.Windowed => FullScreenMode.Windowed,
                _ => FullScreenMode.FullScreenWindow
            };
        }
    }
}
