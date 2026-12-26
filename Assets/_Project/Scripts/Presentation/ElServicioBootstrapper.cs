using UnityEngine;
using UnityEngine.UIElements;

namespace ElServicio.Presentation
{
    public static class ElServicioBootstrapper
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureGameRunning()
        {
            if (Object.FindFirstObjectByType<ElServicioGameController>() != null)
            {
                return;
            }

            Camera mainCam = Camera.main;
            if (mainCam == null)
            {
                GameObject camObj = new GameObject("Main Camera");
                mainCam = camObj.AddComponent<Camera>();
                mainCam.tag = "MainCamera";
                camObj.AddComponent<AudioListener>();
            }

            mainCam.orthographic = true;
            mainCam.clearFlags = CameraClearFlags.SolidColor;
            mainCam.backgroundColor = new Color(0.08f, 0.09f, 0.12f, 1f);
            PartyHardCameraController camController = mainCam.GetComponent<PartyHardCameraController>();
            if (camController == null)
            {
                camController = mainCam.gameObject.AddComponent<PartyHardCameraController>();
            }

            GameObject isoObj = new GameObject("ApartmentIsometricGrid");
            ApartmentIsometricView isoView = isoObj.AddComponent<ApartmentIsometricView>();
            isoView.EnsureGrid();

            GameObject rootObj = new GameObject("ElServicioVerticalSlice");
            PanelSettings panelSettings = ScriptableObject.CreateInstance<PanelSettings>();
            panelSettings.scaleMode = PanelScaleMode.ScaleWithScreenSize;
            panelSettings.referenceResolution = new Vector2Int(1280, 720);
            panelSettings.screenMatchMode = PanelScreenMatchMode.MatchWidthOrHeight;
            panelSettings.match = 0.5f;

            UIDocument uiDocument = rootObj.AddComponent<UIDocument>();
            uiDocument.panelSettings = panelSettings;

            ElServicioGameController controller = rootObj.AddComponent<ElServicioGameController>();
            controller.InitializeDependencies(uiDocument, camController, isoView);
        }
    }
}
