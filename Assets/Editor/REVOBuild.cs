#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.Build;
using UnityEngine;

namespace RevoBattle.Editor
{
    public static class REVOBuild
    {
        private const string ProductName = "REVO BATTLE";
        private const string AndroidIdentifier = "com.rafathamed.revobattle";
        private const string IOSIdentifier = "com.rafathamed.revobattle";

        public static void BuildAndroid() => Build(BuildTarget.Android);
        public static void BuildIOS() => Build(BuildTarget.iOS);

        private static void Build(BuildTarget target)
        {
            Directory.CreateDirectory("Builds");
            REVOArenaGenerator.GenerateArenasForBuild();

            var allScenePaths = AssetDatabase.FindAssets("t:Scene", new[] { "Assets/Scenes" })
                .Select(AssetDatabase.GUIDToAssetPath)
                .Where(path => path.EndsWith(".unity", StringComparison.OrdinalIgnoreCase))
                .ToArray();
            var arenaScenePaths = allScenePaths
                .Where(path => Path.GetFileNameWithoutExtension(path).StartsWith("Arena_", StringComparison.Ordinal))
                .OrderBy(path => path, StringComparer.Ordinal)
                .ToArray();
            const string menuScenePath = "Assets/Scenes/REVO_MainMenu.unity";

            if (arenaScenePaths.Length != 6 || !File.Exists(menuScenePath))
                throw new BuildFailedException($"Expected a main menu and 6 generated arena scenes; found {arenaScenePaths.Length} arenas and menuExists={File.Exists(menuScenePath)}.");

            string[] scenePaths = new[] { menuScenePath }.Concat(arenaScenePaths).ToArray();
            EditorBuildSettings.scenes = scenePaths
                .Select(path => new EditorBuildSettingsScene(path, true))
                .ToArray();

            PlayerSettings.productName = ProductName;
            PlayerSettings.companyName = "RAFAT HAMED";
            PlayerSettings.bundleVersion = "0.1.0";
            PlayerSettings.SetApplicationIdentifier(
                target == BuildTarget.Android ? NamedBuildTarget.Android : NamedBuildTarget.iOS,
                target == BuildTarget.Android ? AndroidIdentifier : IOSIdentifier);

            string output;
            if (target == BuildTarget.Android)
            {
                EditorUserBuildSettings.buildAppBundle = false;
                EditorUserBuildSettings.androidBuildSystem = AndroidBuildSystem.Gradle;
                PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
                PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
                PlayerSettings.Android.minSdkVersion = MinimumAndroidSdk();
                output = "Builds/Android/REVO-Battle.apk";
            }
            else
            {
                PlayerSettings.SetScriptingBackend(NamedBuildTarget.iOS, ScriptingImplementation.IL2CPP);
                PlayerSettings.iOS.targetDevice = iOSTargetDevice.iPhoneAndiPad;
                output = "Builds/iOS";
            }

            Directory.CreateDirectory(Path.GetDirectoryName(output) ?? "Builds");
            var options = new BuildPlayerOptions
            {
                scenes = scenePaths,
                locationPathName = output,
                target = target,
                options = BuildOptions.StrictMode
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result != BuildResult.Succeeded)
                throw new BuildFailedException($"{target} build failed: {report.summary.result}; errors={report.summary.totalErrors}.");

            Debug.Log($"REVO BATTLE {target} build succeeded: {output}; size={report.summary.totalSize} bytes.");
        }

        private static AndroidSdkVersions MinimumAndroidSdk()
        {
            return AndroidSdkVersions.AndroidApiLevel26;
        }
    }
}
#endif
