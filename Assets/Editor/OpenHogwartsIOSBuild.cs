using System;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace OpenHogwarts.Editor
{
    // CI entry point: builds the real game scenes for iOS with the Unity Editor.
    public static class IOSBuild
    {
        public static void Build()
        {
            string[] candidates =
            {
                "Assets/Scenes/MainMenu.unity",
                "Assets/Scenes/Hogwarts.unity"
            };

            string[] scenes = candidates
                .Where(path => AssetDatabase.LoadAssetAtPath<SceneAsset>(path) != null)
                .ToArray();

            if (scenes.Length == 0)
                throw new Exception("No OpenHogwarts scenes found to build.");

            EditorBuildSettings.scenes = scenes
                .Select(path => new EditorBuildSettingsScene(path, true))
                .ToArray();

            PlayerSettings.productName = "OpenHogwarts";
            PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.iOS, "com.openhogwarts.hogwarts");
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;

            var options = new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = "build/iOS",
                target = BuildTarget.iOS,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result != BuildResult.Succeeded)
                throw new Exception("Unity iOS build failed: " + report.summary.result);

            Debug.Log("OpenHogwarts Xcode project written to build/iOS");
        }
    }
}
