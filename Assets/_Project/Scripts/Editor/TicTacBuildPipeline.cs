using System.IO;
using TicTac.Data;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace TicTac.Editor
{
    public static class TicTacBuildPipeline
    {
        private const string VerticalSliceScenePath = "Assets/_Project/Scenes/VerticalSlice.unity";
        private const string WindowsBuildPath = "Builds/Windows/TicTac.exe";

        [MenuItem("TicTac/Build/Build Windows x64")]
        public static void BuildWindowsX64()
        {
            if (!File.Exists(VerticalSliceScenePath))
            {
                TicTacProjectBootstrap.BuildVerticalSliceScene();
            }

            string directory = Path.GetDirectoryName(WindowsBuildPath);
            if (!string.IsNullOrWhiteSpace(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            BuildPlayerOptions options = new BuildPlayerOptions
            {
                scenes = new[] { VerticalSliceScenePath },
                locationPathName = WindowsBuildPath,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            BuildSummary summary = report.summary;

            if (summary.result == BuildResult.Succeeded)
            {
                Debug.Log($"[TicTac] Windows x64 build succeeded: {WindowsBuildPath} ({summary.totalSize} bytes).");
            }
            else
            {
                Debug.LogError($"[TicTac] Windows x64 build failed with result: {summary.result} ({summary.totalErrors} errors).");
            }
        }

        [MenuItem("TicTac/Setup/Reset Local Save Data")]
        public static void ResetLocalSaveData()
        {
            JsonFileSaveRepository repo = new JsonFileSaveRepository();
            repo.DeleteSave();
            Debug.Log($"[TicTac] Cleared local save data at: {repo.FilePath}");
        }
    }
}
