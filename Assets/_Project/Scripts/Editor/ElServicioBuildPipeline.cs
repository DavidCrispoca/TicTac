using System.IO;
using ElServicio.Data;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace ElServicio.Editor
{
    public static class ElServicioBuildPipeline
    {
        private const string HomeScenePath = "Assets/_Project/Scenes/ApartmentHome.unity";
        private const string EventLevel01ScenePath = "Assets/_Project/Scenes/EventLevel01_Family.unity";
        private const string WindowsBuildPath = "Builds/Windows/ElServicio.exe";

        [MenuItem("El Servicio/Build/Build Windows x64")]
        public static void BuildWindowsX64()
        {
            if (!File.Exists(HomeScenePath) || !File.Exists(EventLevel01ScenePath))
            {
                ElServicioProjectBootstrap.BuildVerticalSliceScenes();
            }

            string directory = Path.GetDirectoryName(WindowsBuildPath);
            if (!string.IsNullOrWhiteSpace(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            BuildPlayerOptions options = new BuildPlayerOptions
            {
                scenes = new[] { HomeScenePath, EventLevel01ScenePath },
                locationPathName = WindowsBuildPath,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            BuildSummary summary = report.summary;

            if (summary.result == BuildResult.Succeeded)
            {
                Debug.Log($"[ElServicio] Windows x64 build succeeded: {WindowsBuildPath} ({summary.totalSize} bytes).");
            }
            else
            {
                Debug.LogError($"[ElServicio] Windows x64 build failed with result: {summary.result} ({summary.totalErrors} errors).");
            }
        }

        [MenuItem("El Servicio/Setup/Reset Local Save Data")]
        public static void ResetLocalSaveData()
        {
            JsonFileSaveRepository repo = new JsonFileSaveRepository();
            repo.DeleteSave();
            Debug.Log($"[ElServicio] Cleared local save data at: {repo.FilePath}");
        }
    }
}
