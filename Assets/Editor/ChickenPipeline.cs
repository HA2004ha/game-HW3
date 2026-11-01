using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace ChickenStorm.EditorTools
{
    /// <summary>
    /// Project-level switches and the build entry points. One menu item
    /// regenerates the whole game; the batch entry is what the shell
    /// scripts call to produce the delivery players.
    /// </summary>
    public static class ChickenPipeline
    {
        private static readonly string[] StageTags =
            { "EnemyBody", "EnemyShot", "Projectile", "Pickup", "Asteroid", "Boss" };

        [MenuItem("ChickenStorm/Setup Project (everything)")]
        public static void Setup()
        {
            ApplyProjectSettings();
            ChickenArt.BuildAll();
            ChickenAudio.BuildAll();
            ChickenData.BuildAll();
            ChickenPrefabs.BuildAll();
            ChickenScenes.BuildAll();
            ApplyBuildScenes();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[chickenstorm] setup complete");
        }

        [MenuItem("ChickenStorm/Stage 1 - Apply Settings")]
        public static void ApplySettingsMenu()
        {
            ApplyProjectSettings();
            ApplyBuildScenes();
        }

        [MenuItem("ChickenStorm/Stage 2 - Build Linux Player")]
        public static void BuildLinux()
        {
            ApplyProjectSettings();
            ApplyBuildScenes();

            var dir = Path.GetFullPath("Build/Linux");
            Directory.CreateDirectory(dir);
            var opts = new BuildPlayerOptions
            {
                scenes = ScenePaths(),
                locationPathName = dir + "/ChickenStorm",
                target = BuildTarget.StandaloneLinux64,
                options = BuildOptions.None
            };

            var report = BuildPipeline.BuildPlayer(opts);
            Debug.Log("[chickenstorm] linux build: " + report.summary.result);
        }

        /// <summary>
        /// The homework asks for a Windows x86_64 player. The target is only
        /// available when the Windows Build Support module is installed; if
        /// it is missing we log the verdict instead of failing the run.
        /// </summary>
        [MenuItem("ChickenStorm/Stage 3 - Try Build Windows Player")]
        public static bool BuildWindows()
        {
            if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Standalone,
                    BuildTarget.StandaloneWindows64))
            {
                Debug.Log("[chickenstorm] windows build: NOT AVAILABLE (module missing)");
                return false;
            }

            ApplyProjectSettings();
            ApplyBuildScenes();

            var dir = Path.GetFullPath("Build/Windows");
            Directory.CreateDirectory(dir);
            var opts = new BuildPlayerOptions
            {
                scenes = ScenePaths(),
                locationPathName = dir + "/ChickenStorm.exe",
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            };

            var report = BuildPipeline.BuildPlayer(opts);
            Debug.Log("[chickenstorm] windows build: " + report.summary.result);
            return report.summary.result == UnityEditor.Build.Reporting.BuildResult.Succeeded;
        }

        /// <summary>Batch entry: settings, scenes, linux build, windows attempt.</summary>
        public static void BuildFromBatch()
        {
            BuildLinux();
            BuildWindows();
        }

        // ------------------------------------------------------------------ settings

        private static void ApplyProjectSettings()
        {
            PlayerSettings.companyName = "IUST";
            PlayerSettings.productName = "Chicken Storm";
            PlayerSettings.defaultScreenWidth = 1280;
            PlayerSettings.defaultScreenHeight = 720;
            PlayerSettings.runInBackground = true;

            EnsureTags();

            var urp = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(
                "Assets/Settings/UniversalRP.asset");
            if (urp != null)
            {
                GraphicsSettings.defaultRenderPipeline = urp;
                QualitySettings.renderPipeline = urp;
            }
        }

        private static void EnsureTags()
        {
            var so = new SerializedObject(
                AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
            var tags = so.FindProperty("tags") ?? so.FindProperty("m_Tags");
            if (tags == null)
            {
                Debug.LogWarning("[chickenstorm] TagManager has no tags array; using default tags only");
                return;
            }

            foreach (var tag in StageTags)
            {
                var found = false;
                for (var i = 0; i < tags.arraySize; i++)
                {
                    if (tags.GetArrayElementAtIndex(i).stringValue == tag)
                    {
                        found = true;
                        break;
                    }
                }

                if (!found)
                {
                    tags.arraySize += 1;
                    tags.GetArrayElementAtIndex(tags.arraySize - 1).stringValue = tag;
                }
            }

            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static string[] ScenePaths()
        {
            return new[]
            {
                ChickenScenes.SceneRoot + "/MainMenu.unity",
                ChickenScenes.SceneRoot + "/Level1.unity",
                ChickenScenes.SceneRoot + "/Level2.unity",
                ChickenScenes.SceneRoot + "/Level3.unity"
            };
        }

        private static void ApplyBuildScenes()
        {
            var list = new List<EditorBuildSettingsScene>();
            foreach (var path in ScenePaths())
            {
                list.Add(new EditorBuildSettingsScene(path, true));
            }

            EditorBuildSettings.scenes = list.ToArray();
        }
    }
}
