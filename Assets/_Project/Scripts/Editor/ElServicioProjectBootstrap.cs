using System.Collections.Generic;
using ElServicio.Data;
using ElServicio.Domain;
using ElServicio.Presentation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace ElServicio.Editor
{
    public static class ElServicioProjectBootstrap
    {
        private const string DataFolderPath = "Assets/_Project/Data";
        private const string LevelsFolderPath = "Assets/_Project/Data/Levels";
        private const string ApartmentsFolderPath = "Assets/_Project/Data/Apartments";
        private const string ScenesFolderPath = "Assets/_Project/Scenes";
        private const string PanelSettingsPath = "Assets/_Project/Data/ElServicioPanelSettings.asset";
        private const string HomeScenePath = "Assets/_Project/Scenes/ApartmentHome.unity";
        private const string EventLevel01ScenePath = "Assets/_Project/Scenes/EventLevel01_Family.unity";

        private static readonly string[] LevelFileNames =
        {
            "Level01_Family.asset",
            "Level02_Corporate.asset",
            "Level03_VipPremiere.asset",
            "Level04_Presidential.asset"
        };

        private static readonly string[] ApartmentFileNames =
        {
            "Apartment01_Chapinero.asset",
            "Apartment02_Teusaquillo.asset",
            "Apartment03_Usaquen.asset",
            "Apartment04_Rosales.asset"
        };

        [MenuItem("El Servicio/Setup/Create Default Data Assets")]
        public static void CreateDefaultDataAssets()
        {
            EnsureFolderExists(LevelsFolderPath);
            EnsureFolderExists(ApartmentsFolderPath);

            IReadOnlyList<EventLevelDefinition> levels = BogotaGameCatalog.GetAllLevels();
            int createdLevels = 0;

            for (int i = 0; i < levels.Count && i < LevelFileNames.Length; i++)
            {
                string path = $"{LevelsFolderPath}/{LevelFileNames[i]}";
                if (AssetDatabase.LoadAssetAtPath<EventLevelSO>(path) != null)
                {
                    continue;
                }

                EventLevelSO asset = ScriptableObject.CreateInstance<EventLevelSO>();
                asset.ApplyFromDomain(levels[i]);
                AssetDatabase.CreateAsset(asset, path);
                createdLevels++;
            }

            IReadOnlyList<ApartmentDefinition> apartments = BogotaGameCatalog.GetAllApartments();
            int createdApartments = 0;

            for (int i = 0; i < apartments.Count && i < ApartmentFileNames.Length; i++)
            {
                string path = $"{ApartmentsFolderPath}/{ApartmentFileNames[i]}";
                if (AssetDatabase.LoadAssetAtPath<ApartmentTierSO>(path) != null)
                {
                    continue;
                }

                ApartmentTierSO asset = ScriptableObject.CreateInstance<ApartmentTierSO>();
                asset.ApplyFromDomain(apartments[i]);
                AssetDatabase.CreateAsset(asset, path);
                createdApartments++;
            }

            if (createdLevels > 0 || createdApartments > 0)
            {
                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
            }

            Debug.Log($"[ElServicio] Data assets ready. Levels created: {createdLevels}, Apartments created: {createdApartments}.");
        }

        [MenuItem("El Servicio/Setup/Build Vertical Slice Scenes")]
        public static void BuildVerticalSliceScenes()
        {
            CreateDefaultDataAssets();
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
                AssetDatabase.SaveAssets();
            }

            BuildApartmentHomeScene(panelSettings);
            BuildEventLevel01TemplateScene();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            EnsureSceneOrderInBuildSettings(HomeScenePath, EventLevel01ScenePath);

            Debug.Log($"[ElServicio] Vertical Slice scenes saved at {HomeScenePath} and {EventLevel01ScenePath}.");
        }

        private static void BuildApartmentHomeScene(PanelSettings panelSettings)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            GameObject camObj = new GameObject("Main Camera");
            Camera cam = camObj.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 4.5f;
            cam.backgroundColor = new Color(0.08f, 0.09f, 0.12f, 1f);
            cam.clearFlags = CameraClearFlags.SolidColor;
            camObj.tag = "MainCamera";
            camObj.transform.position = new Vector3(0.4f, 0.2f, -10f);
            camObj.AddComponent<AudioListener>();
            PartyHardCameraController camController = camObj.AddComponent<PartyHardCameraController>();

            GameObject isoObj = new GameObject("ApartmentIsometricGrid");
            Grid grid = isoObj.AddComponent<Grid>();
            grid.cellSize = new Vector3(1f, 0.5f, 1f);
            grid.cellLayout = GridLayout.CellLayout.IsometricZAsY;
            ApartmentIsometricView isoView = isoObj.AddComponent<ApartmentIsometricView>();

            GameObject rootObj = new GameObject("ElServicioGameRoot");
            UIDocument uiDocument = rootObj.AddComponent<UIDocument>();
            uiDocument.panelSettings = panelSettings;
            SerializedObject serializedUi = new SerializedObject(uiDocument);
            SerializedProperty panelProp = serializedUi.FindProperty("m_PanelSettings");
            if (panelProp != null)
            {
                panelProp.objectReferenceValue = panelSettings;
                serializedUi.ApplyModifiedPropertiesWithoutUndo();
            }
            EditorUtility.SetDirty(uiDocument);

            ElServicioGameController gameController = rootObj.AddComponent<ElServicioGameController>();
            gameController.InitializeDependencies(uiDocument, camController, isoView);

            EditorSceneManager.SaveScene(scene, HomeScenePath);
        }

        private static void BuildEventLevel01TemplateScene()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            GameObject camObj = new GameObject("Main Camera");
            Camera cam = camObj.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 6.2f;
            cam.backgroundColor = new Color(0.09f, 0.08f, 0.10f, 1f);
            cam.clearFlags = CameraClearFlags.SolidColor;
            camObj.tag = "MainCamera";
            camObj.transform.position = new Vector3(0f, 0f, -10f);
            camObj.AddComponent<AudioListener>();
            camObj.AddComponent<PartyHardCameraController>();

            GameObject venueRoot = new GameObject("FamilyEventVenue");
            new GameObject("Floor").transform.SetParent(venueRoot.transform, false);
            new GameObject("SpawnZones").transform.SetParent(venueRoot.transform, false);
            new GameObject("BackpackHideout_ServiceRoom").transform.SetParent(venueRoot.transform, false);
            new GameObject("NpcPatrols").transform.SetParent(venueRoot.transform, false);
            new GameObject("SecurityCameras").transform.SetParent(venueRoot.transform, false);
            new GameObject("SecurityGuards").transform.SetParent(venueRoot.transform, false);
            new GameObject("WaiterTaskStations").transform.SetParent(venueRoot.transform, false);
            new GameObject("ExitDoor").transform.SetParent(venueRoot.transform, false);

            EditorSceneManager.SaveScene(scene, EventLevel01ScenePath);
        }

        private static void EnsureSceneOrderInBuildSettings(string primaryScene, string secondaryScene)
        {
            List<EditorBuildSettingsScene> updated = new List<EditorBuildSettingsScene>
            {
                new EditorBuildSettingsScene(primaryScene, true),
                new EditorBuildSettingsScene(secondaryScene, true)
            };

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
