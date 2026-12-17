using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace SignalState.Editor
{
    /// <summary>Purpose: one-command, versioned Windows builds (Production Roadmap, Phase F and P5).</summary>
    /// <remarks>Usage: Tools > Signal State > Build > Windows (Development | Release), or from the command line:
    /// Unity.exe -batchmode -quit -projectPath &lt;path&gt; -executeMethod SignalState.Editor.BuildScript.BuildWindowsReleaseCli
    /// Notes: output goes to Builds/Windows/&lt;version&gt;_&lt;timestamp&gt;_&lt;dev|release&gt;/ (git-ignored); uses the enabled scenes in Build Settings and skips any scene whose name starts with "Test_".
    /// Never runs by itself: nothing is built unless a person or tool calls it.</remarks>
    public static class BuildScript
    {
        private const string ExeName = "SignalState.exe";

        [MenuItem("Tools/Signal State/Build/Windows (Development)")]
        public static void BuildWindowsDevelopment() => BuildWindows(development: true);

        [MenuItem("Tools/Signal State/Build/Windows (Release)")]
        public static void BuildWindowsRelease() => BuildWindows(development: false);

        /// <summary>Purpose: command-line entry point for batch-mode release builds; exits with code 1 on failure.</summary>
        public static void BuildWindowsReleaseCli()
        {
            bool ok = BuildWindows(development: false);
            if (Application.isBatchMode) EditorApplication.Exit(ok ? 0 : 1);
        }

        /// <summary>Purpose: build a Windows 64-bit player.</summary>
        /// <param name="development">Development build (debugging, profiler, "-dev" version label) or release.</param>
        /// <returns>True if the build succeeded.</returns>
        public static bool BuildWindows(bool development)
        {
            string[] scenes = EditorBuildSettings.scenes
                .Where(s => s.enabled && !Path.GetFileNameWithoutExtension(s.path).StartsWith("Test_", StringComparison.Ordinal))
                .Select(s => s.path)
                .ToArray();
            if (scenes.Length == 0)
            {
                Debug.LogError("[Build] No enabled scenes in Build Settings.");
                return false;
            }

            string projectRoot = Directory.GetParent(Application.dataPath).FullName;
            string folder = $"{PlayerSettings.bundleVersion}_{DateTime.Now:yyyyMMdd-HHmm}_{(development ? "dev" : "release")}";
            string outDir = Path.Combine(projectRoot, "Builds", "Windows", folder);

            var options = new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = Path.Combine(outDir, ExeName),
                target = BuildTarget.StandaloneWindows64,
                targetGroup = BuildTargetGroup.Standalone,
                options = development ? BuildOptions.Development : BuildOptions.None,
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            BuildSummary summary = report.summary;
            if (summary.result == BuildResult.Succeeded)
            {
                Debug.Log($"[Build] Succeeded: {outDir} ({summary.totalSize / (1024f * 1024f):0.0} MB, {summary.totalTime.TotalSeconds:0}s)");
                return true;
            }

            Debug.LogError($"[Build] {summary.result}: {summary.totalErrors} errors. See the Console for details.");
            return false;
        }
    }
}
