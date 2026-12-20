using System.Collections.Generic;
using TicTac.Data;
using TicTac.Domain;
using TicTac.Presentation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace TicTac.Editor
{
    public static class TicTacProjectBootstrap
    {
        private const string ActsFolderPath = "Assets/_Project/Data/Acts";
        private const string DataFolderPath = "Assets/_Project/Data";
        private const string ScenesFolderPath = "Assets/_Project/Scenes";
        private const string PanelSettingsPath = "Assets/_Project/Data/TicTacPanelSettings.asset";
        private const string VerticalSliceScenePath = "Assets/_Project/Scenes/VerticalSlice.unity";

        private static readonly string[] AssetFileNames =
        {
            "Act01_Spring.asset",
            "Act02_Summer.asset",
            "Act03_Autumn.asset",
            "Act04_Winter.asset"
        };

        [MenuItem("TicTac/Setup/Create Default Act Assets")]
        public static void CreateDefaultActAssets()
        {
            EnsureFolderExists(ActsFolderPath);

            IReadOnlyList<ActConfiguration> defaults = ActConfiguration.CreateDefaultActs();
            int createdCount = 0;

            for (int i = 0; i < defaults.Count && i < AssetFileNames.Length; i++)
            {
                string assetPath = $"{ActsFolderPath}/{AssetFileNames[i]}";
                ActConfigSO existing = AssetDatabase.LoadAssetAtPath<ActConfigSO>(assetPath);
                if (existing != null)
                {
                    continue;
                }

                ActConfigSO asset = ScriptableObject.CreateInstance<ActConfigSO>();
                asset.ApplyFromDomain(defaults[i]);
                AssetDatabase.CreateAsset(asset, assetPath);
                createdCount++;
            }

            if (createdCount > 0)
            {
                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
            }

            Debug.Log($"[TicTac] Default act assets ready. Newly created: {createdCount}.");
        }

        [MenuItem("TicTac/Setup/Build Vertical Slice Scene")]
        public static void BuildVerticalSliceScene()
        {
            CreateDefaultActAssets();
            EnsureFolderExists(DataFolderPath);
            EnsureFolderExists(ScenesFolderPath);

            PanelSettings panelSettings = AssetDatabase.LoadAssetAtPath<PanelSettings>(PanelSettingsPath);
            if (panelSettings == null)
            {
                panelSettings = ScriptableObject.CreateInstance<PanelSettings>();
                panelSettings.scaleMode = PanelScaleMode.ScaleWithScreenSize;
                panelSettings.referenceResolution = new Vector2Int(1280, 720);
                panelSettings.screenMatchMode = PanelScreenMatchMode.MatchWidthOrHeight;
                panelSettings.match = 0.5f;
                AssetDatabase.CreateAsset(panelSettings, PanelSettingsPath);
            }

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            GameObject camObj = new GameObject("Main Camera");
            Camera cam = camObj.AddComponent<Camera>();
            cam.orthographic = true;
            cam.backgroundColor = new Color(0.11f, 0.09f, 0.08f, 1f);
            cam.clearFlags = CameraClearFlags.SolidColor;
            camObj.tag = "MainCamera";
            camObj.AddComponent<AudioListener>();

            GameObject rootObj = new GameObject("TicTacVerticalSlice");
            UIDocument uiDocument = rootObj.AddComponent<UIDocument>();
            uiDocument.panelSettings = panelSettings;

            AudioTickController audioController = rootObj.AddComponent<AudioTickController>();
            DeskGameController gameController = rootObj.AddComponent<DeskGameController>();
            gameController.InitializeDependencies(uiDocument, audioController);

            EditorSceneManager.SaveScene(scene, VerticalSliceScenePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            EnsureSceneInBuildSettings(VerticalSliceScenePath);
            Debug.Log($"[TicTac] Vertical Slice scene saved at {VerticalSliceScenePath}.");
        }

        private static void EnsureSceneInBuildSettings(string scenePath)
        {
            EditorBuildSettingsScene[] existing = EditorBuildSettings.scenes;
            for (int i = 0; i < existing.Length; i++)
            {
                if (existing[i].path == scenePath)
                {
                    return;
                }
            }

            List<EditorBuildSettingsScene> updated = new List<EditorBuildSettingsScene>(existing.Length + 1);
            updated.Add(new EditorBuildSettingsScene(scenePath, true));
            for (int i = 0; i < existing.Length; i++)
            {
                updated.Add(existing[i]);
            }

            EditorBuildSettings.scenes = updated.ToArray();
        }

        private static void EnsureFolderExists(string folderPath)
        {
            if (AssetDatabase.IsValidFolder(folderPath))
            {
                return;
            }

            string[] parts = folderPath.Split('/');
            string current = parts[0];
            for (int i = 1; i < parts.Length; i++)
            {
                string next = $"{current}/{parts[i]}";
                if (!AssetDatabase.IsValidFolder(next))
                {
                    AssetDatabase.CreateFolder(current, parts[i]);
                }

                current = next;
            }
        }
    }
}
