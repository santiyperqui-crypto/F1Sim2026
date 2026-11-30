using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace F1Sim.Editor
{
    public static class ApkBuilder
    {
        private const string ScenePath = "Assets/F1Sim2026/Prototype.unity";

        private static string OutputDirectory
        {
            get
            {
                string configured = Environment.GetEnvironmentVariable("F1SIM_OUTPUT_DIR");
                return string.IsNullOrEmpty(configured)
                    ? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads")
                    : configured;
            }
        }

        [MenuItem("F1Sim/Build Android APK (Debug)")]
        public static void BuildDebug()
        {
            Build(false);
        }

        [MenuItem("F1Sim/Build Android APK (Release)")]
        public static void BuildRelease()
        {
            Build(true);
        }

        public static void BuildFromCommandLine()
        {
            bool release = false;
            foreach (string argument in Environment.GetCommandLineArgs())
            {
                if (argument == "-f1Release")
                {
                    release = true;
                }
                else if (argument == "-f1Debug")
                {
                    release = false;
                }
            }

            Build(release);
        }

        private static void Build(bool release)
        {
            if (!File.Exists(ScenePath))
            {
                PrototypeSceneBuilder.Build();
            }

            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);

            PlayerSettings.applicationIdentifier = "com.f1sim.prototype";
            PlayerSettings.productName = "F1Sim 2026 Prototype";
            PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel24;

            string keystore = Environment.GetEnvironmentVariable("F1SIM_KEYSTORE");
            string keystorePass = Environment.GetEnvironmentVariable("F1SIM_KEYSTORE_PASS");
            string alias = Environment.GetEnvironmentVariable("F1SIM_KEY_ALIAS");
            string aliasPass = Environment.GetEnvironmentVariable("F1SIM_KEY_PASS");
            bool signed = release && !string.IsNullOrEmpty(keystore) && !string.IsNullOrEmpty(keystorePass) && !string.IsNullOrEmpty(alias) && !string.IsNullOrEmpty(aliasPass);

            if (signed)
            {
                PlayerSettings.Android.useCustomKeystore = true;
                PlayerSettings.Android.keystoreName = keystore;
                PlayerSettings.Android.keystorePass = keystorePass;
                PlayerSettings.Android.keyaliasName = alias;
                PlayerSettings.Android.keyaliasPass = aliasPass;
            }
            else
            {
                if (release)
                {
                    Debug.LogWarning("F1SIM_* signing variables not found; building an unsigned/debug APK instead.");
                }

                PlayerSettings.Android.useCustomKeystore = false;
            }

            string directory = OutputDirectory;
            Directory.CreateDirectory(directory);
            string apkPath = Path.Combine(directory, signed ? "F1Sim2026_release.apk" : "F1Sim2026_debug.apk");

            BuildPlayerOptions options = new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = apkPath,
                target = BuildTarget.Android,
                options = signed ? BuildOptions.None : BuildOptions.Development
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result != BuildResult.Succeeded)
            {
                throw new Exception("Android build failed: " + report.summary.result);
            }

            Debug.Log("APK ready: " + apkPath);
        }
    }
}
