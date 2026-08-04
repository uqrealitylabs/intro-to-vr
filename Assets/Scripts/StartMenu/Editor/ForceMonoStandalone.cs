#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace IntroToVR.Boxing.Editor
{
    /// <summary>
    /// This Editor install only has Mono Standalone players (no Mac IL2CPP module).
    /// Unity sometimes flips Standalone back to IL2CPP and Build And Run then fails.
    /// Force Mono whenever the Editor loads or a Standalone build starts.
    /// Android / Quest stays IL2CPP via ProjectSettings.
    /// </summary>
    [InitializeOnLoad]
    public sealed class ForceMonoStandalone : IPreprocessBuildWithReport
    {
        public int callbackOrder => -10000;

        static ForceMonoStandalone()
        {
            EditorApplication.delayCall += EnsureStandaloneUsesMonoIfNeeded;
        }

        public void OnPreprocessBuild(BuildReport report)
        {
            if (!IsStandalone(report.summary.platform))
                return;
            EnsureStandaloneUsesMonoIfNeeded();
        }

        [MenuItem("IntroToVR/Fix Standalone Backend (Mono)", false, 50)]
        public static void EnsureStandaloneUsesMonoIfNeeded()
        {
            if (HasMacStandaloneIl2Cpp())
                return;

            NamedBuildTarget named = NamedBuildTarget.Standalone;
            // Always write Mono when IL2CPP is unavailable. Unity sometimes keeps an
            // in-memory IL2CPP choice that disagrees with ProjectSettings.
            PlayerSettings.SetScriptingBackend(named, ScriptingImplementation.Mono2x);
#pragma warning disable CS0618
            PlayerSettings.SetScriptingBackend(BuildTargetGroup.Standalone, ScriptingImplementation.Mono2x);
#pragma warning restore CS0618
            Debug.Log(
                "IntroToVR: Standalone scripting backend forced to Mono " +
                "(Mac IL2CPP module is not installed).");
        }

        static bool IsStandalone(BuildTarget target) =>
            target == BuildTarget.StandaloneOSX
            || target == BuildTarget.StandaloneWindows
            || target == BuildTarget.StandaloneWindows64
            || target == BuildTarget.StandaloneLinux64;

        static bool HasMacStandaloneIl2Cpp()
        {
            // Hub layout: .../Editor/<ver>/PlaybackEngines/MacStandaloneSupport/Variations
            string app = EditorApplication.applicationContentsPath; // .../Unity.app/Contents
            string variations = Path.GetFullPath(Path.Combine(
                app, "..", "..", "PlaybackEngines", "MacStandaloneSupport", "Variations"));
            if (!Directory.Exists(variations))
                return false;

            foreach (string dir in Directory.GetDirectories(variations))
            {
                if (Path.GetFileName(dir).IndexOf("il2cpp", System.StringComparison.OrdinalIgnoreCase) >= 0)
                    return true;
            }

            return false;
        }
    }
}
#endif
