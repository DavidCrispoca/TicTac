using UnityEngine;
using UnityEngine.UIElements;

namespace TicTac.Presentation
{
    public static class VerticalSliceBootstrapper
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureVerticalSliceRunning()
        {
            if (Object.FindFirstObjectByType<DeskGameController>() != null)
            {
                return;
            }

            GameObject rootObj = new GameObject("TicTacVerticalSlice");

            PanelSettings panelSettings = ScriptableObject.CreateInstance<PanelSettings>();
            panelSettings.scaleMode = PanelScaleMode.ScaleWithScreenSize;
            panelSettings.referenceResolution = new Vector2Int(1280, 720);
            panelSettings.screenMatchMode = PanelScreenMatchMode.MatchWidthOrHeight;
            panelSettings.match = 0.5f;

            UIDocument uiDocument = rootObj.AddComponent<UIDocument>();
            uiDocument.panelSettings = panelSettings;

            AudioTickController audioController = rootObj.AddComponent<AudioTickController>();
            DeskGameController gameController = rootObj.AddComponent<DeskGameController>();
            gameController.InitializeDependencies(uiDocument, audioController);
        }
    }
}
