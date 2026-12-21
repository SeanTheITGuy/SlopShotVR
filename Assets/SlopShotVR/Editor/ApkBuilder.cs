using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace SlopShotVR.Editor
{
    /// <summary>
    /// Builds the Android APK from batch mode:
    ///   Unity -batchmode -quit -projectPath &lt;project&gt; \
    ///          -executeMethod SlopShotVR.Editor.ApkBuilder.BuildAndroidApk
    /// Output path defaults to Builds/SlopShotVR.apk and can be overridden
    /// with the SLOPSHOT_APK_PATH environment variable.
    ///
    /// The APK is ARM64-only. Unity 6.7 removed x86_64 Android builds, so
    /// the x86_64 emulator cannot run it; an ARM64 emulator image can
    /// (smoke test only: no OpenXR runtime, so no head/controller
    /// tracking). See Tools/run_emulator.sh.
    /// </summary>
    public static class ApkBuilder
    {
        [MenuItem("Tools/SlopShotVR/Build Android APK")]
        public static void BuildAndroidApk()
        {
            Build("SlopShotVR.apk", AndroidArchitecture.ARM64);
        }

        static void Build(string defaultFileName, AndroidArchitecture architecture)
        {
            string outputPath = Environment.GetEnvironmentVariable("SLOPSHOT_APK_PATH");
            if (string.IsNullOrEmpty(outputPath))
                outputPath = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Builds", defaultFileName));

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            List<string> scenePaths = new List<string>();
            foreach (EditorBuildSettingsScene scene in EditorBuildSettings.scenes)
            {
                if (scene.enabled)
                    scenePaths.Add(scene.path);
            }

            // Force the requested architecture and persist it, so a
            // previous failed build cannot leave PlayerSettings in an
            // invalid state (e.g. "None").
            PlayerSettings.Android.targetArchitectures = architecture;
            EditorPrefs.SetBool("SlopShotVR.ApkBuilder.ArchitectureSet", true);

            BuildPlayerOptions options = new BuildPlayerOptions
            {
                scenes = scenePaths.ToArray(),
                locationPathName = outputPath,
                target = BuildTarget.Android,
                options = BuildOptions.Development,
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            BuildSummary summary = report.summary;

            if (summary.result == BuildResult.Succeeded)
            {
                UnityEngine.Debug.Log($"[SlopShotVR] APK built successfully: {outputPath} ({summary.totalErrors} errors)");
            }
            else
            {
                UnityEngine.Debug.LogError($"[SlopShotVR] APK build FAILED: {summary.result}, {summary.totalErrors} errors, {summary.totalWarnings} warnings");
                EditorApplication.Exit(1);
            }
        }
    }
}
