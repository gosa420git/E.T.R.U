using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Etru.EditorTools
{
    /// <summary>One-click browser build. The output folder can be zipped and uploaded to itch.io.</summary>
    public static class WebBuild
    {
        private const string OutputPath = "Builds/Web";

        [MenuItem("E.T.R.U/2. Build and Run in Browser", priority = 2)]
        public static void BuildAndRun()
        {
            if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.WebGL, BuildTarget.WebGL))
            {
                EditorUtility.DisplayDialog("E.T.R.U",
                    "Web Build Support is not installed.\n\nUnity Hub > Installs > gear icon > Add modules.", "OK");
                return;
            }

            ApplyPlayerSettings();

            BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = EditorBuildSettings.scenes.Where(scene => scene.enabled).Select(scene => scene.path).ToArray(),
                locationPathName = OutputPath,
                target = BuildTarget.WebGL,
                targetGroup = BuildTargetGroup.WebGL,
                options = BuildOptions.AutoRunPlayer
            });

            BuildSummary summary = report.summary;
            Debug.Log($"E.T.R.U: web build {summary.result}, "
                + $"{summary.totalSize / (1024f * 1024f):F1} MB, {summary.totalTime.TotalMinutes:F1} min.");
        }

        private static void ApplyPlayerSettings()
        {
            PlayerSettings.companyName = "GoskezGames";
            PlayerSettings.productName = "E.T.R.U";
            PlayerSettings.SetManagedStrippingLevel(NamedBuildTarget.WebGL, ManagedStrippingLevel.Low);
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;

            // Keeps the build working even if the host does not send the right compression headers.
            PlayerSettings.WebGL.decompressionFallback = true;
        }
    }
}
