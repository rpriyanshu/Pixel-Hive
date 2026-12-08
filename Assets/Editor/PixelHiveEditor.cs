using System.IO;
using PixelHive.Core;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace PixelHive.EditorTools
{
    /// <summary>
    /// One-time project setup so the repo opens and builds with zero manual steps:
    /// creates the (empty) Main scene, registers it in Build Settings, sets portrait + Android identifiers.
    /// Everything in the game is created from code at runtime (see App.cs).
    /// </summary>
    [InitializeOnLoad]
    public static class ProjectSetup
    {
        private const string ScenePath = "Assets/Scenes/Main.unity";

        static ProjectSetup()
        {
            EditorApplication.delayCall += EnsureSetup;
        }

        /// <summary>
        /// Android settings for the widest device reach and smooth frame pacing: IL2CPP (fast AOT code),
        /// 32+64-bit ARM, Android 7.0+, Swappy frame pacing, engine code stripping.
        /// </summary>
        private static void ApplyAndroidSettings()
        {
            var android = UnityEditor.Build.NamedBuildTarget.Android;
            if (PlayerSettings.GetScriptingBackend(android) == ScriptingImplementation.IL2CPP
                && PlayerSettings.Android.targetArchitectures == (AndroidArchitecture.ARMv7 | AndroidArchitecture.ARM64)) return;

            PlayerSettings.SetScriptingBackend(android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARMv7 | AndroidArchitecture.ARM64;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel24;
            PlayerSettings.Android.optimizedFramePacing = true;
            PlayerSettings.SetManagedStrippingLevel(android, ManagedStrippingLevel.Low);
            PlayerSettings.stripEngineCode = true;
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            AssetDatabase.SaveAssets();
            Debug.Log("[Pixel Hive] Android settings applied (IL2CPP, ARMv7+ARM64, API 24+, frame pacing).");
        }

        [MenuItem("Pixel Hive/Re-run Project Setup")]
        public static void EnsureSetup()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;

            if (!File.Exists(ScenePath))
            {
                Directory.CreateDirectory("Assets/Scenes");
                var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                EditorSceneManager.SaveScene(scene, ScenePath);
                AssetDatabase.Refresh();
            }

            var scenes = EditorBuildSettings.scenes;
            if (scenes.Length == 0 || scenes[0].path != ScenePath)
                EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };

            if (PlayerSettings.productName != "Pixel Hive")
            {
                PlayerSettings.companyName = "PixelHive";
                PlayerSettings.productName = "Pixel Hive";
                PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Android, "com.pixelhive.game");
                PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
                PlayerSettings.allowedAutorotateToLandscapeLeft = false;
                PlayerSettings.allowedAutorotateToLandscapeRight = false;
                PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel24;
                PlayerSettings.bundleVersion = "1.0.0";
                AssetDatabase.SaveAssets();
                Debug.Log("[Pixel Hive] Project settings applied (portrait, com.pixelhive.game).");
            }

            ApplyAndroidSettings();

            // Open the main scene if nothing is open, so pressing Play just works.
            var active = EditorSceneManager.GetActiveScene();
            if (string.IsNullOrEmpty(active.path) && !active.isDirty) EditorSceneManager.OpenScene(ScenePath);
        }
    }

    public static class PixelHiveMenu
    {
        [MenuItem("Pixel Hive/Build Android APK")]
        public static void BuildApk()
        {
            ProjectSetup.EnsureSetup();
            Directory.CreateDirectory("Builds");
            EditorUserBuildSettings.buildAppBundle = false;
            var options = new BuildPlayerOptions
            {
                scenes = new[] { "Assets/Scenes/Main.unity" },
                locationPathName = "Builds/PixelHive.apk",
                target = BuildTarget.Android,
                options = BuildOptions.None,
            };
            var report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result == BuildResult.Succeeded)
            {
                Debug.Log($"[Pixel Hive] APK built: {Path.GetFullPath(options.locationPathName)} ({report.summary.totalSize / 1024 / 1024} MB)");
                EditorUtility.RevealInFinder(options.locationPathName);
            }
            else Debug.LogError($"[Pixel Hive] Build failed: {report.summary.result}. Is Android Build Support installed?");
        }

        /// <summary>Runs the solver over every level and logs solvability + difficulty.</summary>
        [MenuItem("Pixel Hive/Validate All Levels")]
        public static void ValidateLevels()
        {
            int ok = 0;
            for (int i = 1; i <= 30; i++)
            {
                var ta = Resources.Load<TextAsset>($"Levels/level_{i:00}");
                if (ta == null) { Debug.LogError($"Level {i} missing"); continue; }
                var level = JsonUtility.FromJson<LevelData>(ta.text);
                var r = Solver.Solve(level, 200000);
                float wr = Solver.GreedyWinRate(level, 60, i);
                if (r.Solvable) ok++;
                Debug.Log($"Level {i:00} {level.name,-12} solvable={r.Solvable} nodes={r.NodesExplored} greedyWinRate={wr:0.00}");
            }
            Debug.Log($"[Pixel Hive] {ok}/30 levels solvable with their slot count.");
        }

        [MenuItem("Pixel Hive/Reset Player Progress")]
        public static void ResetProgress()
        {
            PlayerPrefs.DeleteAll();
            Debug.Log("[Pixel Hive] Progress reset.");
        }
    }
}
