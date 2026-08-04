#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace IntroToVR.Boxing.Editor
{
    /// <summary>
    /// Creed Rooftop prefab tools.
    /// Prefer Refresh Dressing after hand-edits; full FBX rebuild wipes them.
    /// </summary>
    public static class CreedRooftopBaker
    {
        const string k_Fbx = "Assets/Art/StartMenu/CreedRooftop/CreedRooftop.fbx";
        const string k_Prefab = "Assets/Prefabs/StartMenu/CreedRooftop.prefab";
        const string k_ResourcesPrefab = "Assets/Resources/StartMenu/CreedRooftop.prefab";
        const string k_StartMenuScene = "Assets/Scenes/StartMenu.unity";
        const string k_SoloScene = "Assets/Scenes/Solo.unity";
        const string k_MultiScene = "Assets/Scenes/Multiplayer.unity";
        const string k_Request = "Temp/creed-rooftop-bake.request";
        const string k_Done = "Temp/creed-rooftop-bake.done";
        [InitializeOnLoadMethod]
        static void AutoBakeFromRequest()
        {
            EditorApplication.delayCall += TryAutoBake;
        }

        static void TryAutoBake()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                return;

            bool requested = File.Exists(k_Request);
            bool missingPrefab = !File.Exists(k_Prefab) || !File.Exists(k_ResourcesPrefab);
            if (!requested && !missingPrefab)
                return;
            if (!File.Exists(k_Fbx))
                return;

            try
            {
                AssetDatabase.Refresh();
                // Keep hand-edits: refresh dressing when prefab exists; full FBX only if missing.
                bool ok = missingPrefab ? BakeFromFbx() : RefreshDressing();
                if (File.Exists(k_Request))
                    File.Delete(k_Request);
                File.WriteAllText(k_Done, ok
                    ? "ok " + DateTime.UtcNow.ToString("o")
                    : "fail " + DateTime.UtcNow.ToString("o"));
                Debug.Log(ok
                    ? "Creed Rooftop auto-bake finished."
                    : "Creed Rooftop auto-bake failed — see Console.");
            }
            catch (Exception ex)
            {
                File.WriteAllText(k_Done, "fail " + ex.Message);
                Debug.LogException(ex);
            }
        }

        // Prefab reload + Build Scene are available from any open scene (no Validate gate).

        [MenuItem("IntroToVR/Partial Prefab Reload", false, 10)]
        public static void RefreshDressingFromMenu()
        {
            if (RefreshDressing())
                EditorUtility.DisplayDialog(
                    "Partial Prefab Reload",
                    "Refreshed LED lights on existing CreedRooftop prefab.\nHand-edits kept.\n\n"
                    + k_Prefab,
                    "OK");
            else
                EditorUtility.DisplayDialog("Partial Prefab Reload", "Reload failed — see Console.", "OK");
        }

        [MenuItem("IntroToVR/Full Prefab Reload", false, 11)]
        public static void BakeFromMenu()
        {
            if (!EditorUtility.DisplayDialog(
                    "Full Prefab Reload?",
                    "This deletes the current CreedRooftop prefab and rebuilds it from the FBX.\n\n"
                    + "Your hand-edits (materials, ArenaRing_RopesPads, etc.) will be lost.\n\n"
                    + "Use “Partial Prefab Reload” if you only need LED lights.",
                    "Reload anyway",
                    "Cancel"))
                return;

            if (BakeFromFbx())
                EditorUtility.DisplayDialog("Full Prefab Reload", "Rebuilt " + k_Prefab, "OK");
            else
                EditorUtility.DisplayDialog("Full Prefab Reload", "Reload failed — see Console.", "OK");
        }

        [MenuItem("IntroToVR/Build Scene/Active Scene", false, 20)]
        public static void BuildActiveSceneFromMenu()
        {
            string active = SceneManager.GetActiveScene().path;
            if (BuildWorkshopScene(active, preferActive: true, out string wrote))
                EditorUtility.DisplayDialog("Build Scene", "Wrote " + wrote, "OK");
            else
                EditorUtility.DisplayDialog("Build Scene", "Build failed — see Console.", "OK");
        }

        [MenuItem("IntroToVR/Build Scene/Start Menu", false, 21)]
        public static void BuildStartMenuSceneMenu()
        {
            if (BuildStartMenuScene())
                EditorUtility.DisplayDialog("Build Scene", "Wrote " + k_StartMenuScene, "OK");
            else
                EditorUtility.DisplayDialog("Build Scene", "Build failed — see Console.", "OK");
        }

        [MenuItem("IntroToVR/Build Scene/Solo", false, 22)]
        public static void BuildSoloSceneMenu()
        {
            if (BuildPlayableScene(k_SoloScene, typeof(SoloBootstrap)))
                EditorUtility.DisplayDialog("Build Scene", "Wrote " + k_SoloScene, "OK");
            else
                EditorUtility.DisplayDialog("Build Scene", "Build failed — see Console.", "OK");
        }

        [MenuItem("IntroToVR/Build Scene/Multiplayer", false, 23)]
        public static void BuildMultiSceneMenu()
        {
            if (BuildPlayableScene(k_MultiScene, typeof(MultiplayerBootstrap)))
                EditorUtility.DisplayDialog("Build Scene", "Wrote " + k_MultiScene, "OK");
            else
                EditorUtility.DisplayDialog("Build Scene", "Build failed — see Console.", "OK");
        }

        public static void BakeBatch()
        {
            bool ok = BakeFromFbx()
                && BuildStartMenuScene()
                && BuildPlayableScene(k_SoloScene, typeof(SoloBootstrap))
                && BuildPlayableScene(k_MultiScene, typeof(MultiplayerBootstrap));
            EditorApplication.Exit(ok ? 0 : 1);
        }

        /// <summary>Legacy batch entry used by older docs/scripts.</summary>
        public static void BuildBatch() => BakeBatch();

        /// <summary>
        /// Safe rebake: keep mesh/material hand-edits; refresh LED lights; strip Ring Boundary.
        /// </summary>
        public static bool RefreshDressing()
        {
            if (!File.Exists(k_Prefab))
            {
                Debug.LogWarning("No prefab yet — running full FBX rebuild.");
                return BakeFromFbx();
            }

            GameObject root = PrefabUtility.LoadPrefabContents(k_Prefab);
            try
            {
                if (root.GetComponent<StartEnvironmentRoot>() == null)
                    root.AddComponent<StartEnvironmentRoot>();

                StripRingBoundary(root);
                LedFixtureDressing.Apply(root);

                PrefabUtility.SaveAsPrefabAsset(root, k_Prefab);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }

            Directory.CreateDirectory("Assets/Resources/StartMenu");
            if (!AssetDatabase.CopyAsset(k_Prefab, k_ResourcesPrefab))
            {
                // CopyAsset fails if destination exists — replace.
                AssetDatabase.DeleteAsset(k_ResourcesPrefab);
                if (!AssetDatabase.CopyAsset(k_Prefab, k_ResourcesPrefab))
                {
                    Debug.LogError("Failed to sync " + k_ResourcesPrefab);
                    return false;
                }
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("Creed Rooftop dressing refreshed (hand-edits kept): " + k_Prefab);
            return true;
        }

        /// <summary>Destructive: instantiate FBX from scratch.</summary>
        public static bool BakeFromFbx()
        {
            if (!File.Exists(k_Fbx))
            {
                Debug.LogError("Missing " + k_Fbx + " — run tools/scripts/export_creed_rooftop.py first.");
                return false;
            }

            AssetDatabase.ImportAsset(k_Fbx, ImportAssetOptions.ForceUpdate);
            ConfigureFbxImporter(k_Fbx);
            AssetDatabase.ImportAsset(k_Fbx, ImportAssetOptions.ForceUpdate);

            GameObject model = AssetDatabase.LoadAssetAtPath<GameObject>(k_Fbx);
            if (model == null)
            {
                Debug.LogError("Unity failed to import " + k_Fbx);
                return false;
            }

            Directory.CreateDirectory("Assets/Prefabs/StartMenu");
            Directory.CreateDirectory("Assets/Resources/StartMenu");

            GameObject instance = UnityEngine.Object.Instantiate(model);
            instance.name = "CreedRooftop";
            if (instance.GetComponent<StartEnvironmentRoot>() == null)
                instance.AddComponent<StartEnvironmentRoot>();

            foreach (Collider col in instance.GetComponentsInChildren<Collider>())
                UnityEngine.Object.DestroyImmediate(col);

            // Geometry extras only — never CreedMaterialPolish (pinks the prefab).
            LedFixtureDressing.Apply(instance);

            PrefabUtility.SaveAsPrefabAsset(instance, k_Prefab);
            PrefabUtility.SaveAsPrefabAsset(instance, k_ResourcesPrefab);
            UnityEngine.Object.DestroyImmediate(instance);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("Creed Rooftop prefab rebuilt from FBX: " + k_Prefab);
            return true;
        }

        // Back-compat for older call sites / request file.
        public static bool Bake() => BakeFromFbx();

        /// <summary>Legacy entry — builds Start Menu scene.</summary>
        public static bool BuildScene() => BuildStartMenuScene();

        static bool BuildWorkshopScene(string activePath, bool preferActive, out string wrote)
        {
            wrote = k_StartMenuScene;
            if (preferActive)
            {
                if (string.Equals(activePath, k_SoloScene, StringComparison.OrdinalIgnoreCase))
                {
                    wrote = k_SoloScene;
                    return BuildPlayableScene(k_SoloScene, typeof(SoloBootstrap));
                }

                if (string.Equals(activePath, k_MultiScene, StringComparison.OrdinalIgnoreCase))
                {
                    wrote = k_MultiScene;
                    return BuildPlayableScene(k_MultiScene, typeof(MultiplayerBootstrap));
                }

                if (string.Equals(activePath, k_StartMenuScene, StringComparison.OrdinalIgnoreCase)
                    || string.IsNullOrEmpty(activePath))
                {
                    wrote = k_StartMenuScene;
                    return BuildStartMenuScene();
                }
            }

            // Unknown scene open — still rebuild Start Menu (shared tool).
            wrote = k_StartMenuScene;
            return BuildStartMenuScene();
        }

        public static bool BuildStartMenuScene()
        {
            // Keep ThirdParty fighting packs tidy + refresh mocap catalog used by ring staging.
            FightingPackImporter.ReorganizeIntoThirdParty();
            FightingPackImporter.BakeCatalog();

            if (!EnsureCreedPrefab())
                return false;

            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(k_Prefab);
            if (prefab == null)
                return false;

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            ApplyGymRenderSettings();

            GameObject env = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            env.name = "CreedRooftop";
            env.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);

            var atmosphere = new GameObject("Gym Atmosphere");
            atmosphere.AddComponent<GymAtmosphere>();

            CreateMainCamera(
                new Vector3(8f, 6.5f, -10f),
                new Vector3(0f, 1.2f, 0f),
                40f);

            var bootstrap = new GameObject("Bootstrap");
            bootstrap.AddComponent<StartMenuBootstrap>();

            Directory.CreateDirectory("Assets/Scenes");
            bool saved = EditorSceneManager.SaveScene(scene, k_StartMenuScene);
            AssetDatabase.SaveAssets();
            return saved;
        }

        /// <summary>
        /// Rebuild Solo / Multiplayer skeleton (works from any open scene).
        /// Creed ring + song picker + charts are spawned at runtime by <see cref="SoloBootstrap"/>.
        /// </summary>
        public static bool BuildPlayableScene(string scenePath, Type bootstrapType)
        {
            if (bootstrapType == null || !typeof(MonoBehaviour).IsAssignableFrom(bootstrapType))
            {
                Debug.LogError("BuildPlayableScene needs a MonoBehaviour bootstrap type.");
                return false;
            }

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            ApplyGymRenderSettings();

            var lightGo = new GameObject("Directional Light", typeof(Light));
            lightGo.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            Light light = lightGo.GetComponent<Light>();
            light.type = LightType.Directional;
            light.color = new Color(1f, 0.96f, 0.9f);
            light.intensity = 1.1f;

            // Placeholder cam; SoloBootstrap.ArenaEnvironment replants onto the Creed deck.
            CreateMainCamera(new Vector3(0f, 1.6f, -2.5f), new Vector3(0f, 1.2f, 0f), 60f);

            var bootstrap = new GameObject("Bootstrap");
            bootstrap.AddComponent(bootstrapType);

            Directory.CreateDirectory("Assets/Scenes");
            bool saved = EditorSceneManager.SaveScene(scene, scenePath);
            AssetDatabase.SaveAssets();
            return saved;
        }

        static bool EnsureCreedPrefab()
        {
            if (!File.Exists(k_Prefab) && !BakeFromFbx())
                return false;
            return RefreshDressing();
        }

        static void ApplyGymRenderSettings()
        {
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.12f, 0.09f, 0.08f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = new Color(0.04f, 0.035f, 0.04f);
            RenderSettings.fogDensity = 0.014f;
        }

        static void CreateMainCamera(Vector3 position, Vector3 lookAt, float fov)
        {
            var camGo = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
            camGo.tag = "MainCamera";
            camGo.transform.SetPositionAndRotation(
                position,
                Quaternion.LookRotation((lookAt - position).normalized, Vector3.up));
            Camera cam = camGo.GetComponent<Camera>();
            cam.fieldOfView = fov;
            cam.nearClipPlane = 0.1f;
            cam.farClipPlane = 120f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.02f, 0.025f, 0.04f);
        }

        static void StripRingBoundary(GameObject root)
        {
            Transform existing = root.transform.Find("Ring Boundary");
            if (existing != null)
                UnityEngine.Object.DestroyImmediate(existing.gameObject);
        }

        static void ConfigureFbxImporter(string path)
        {
            var importer = AssetImporter.GetAtPath(path) as ModelImporter;
            if (importer == null)
                return;

            importer.materialImportMode = ModelImporterMaterialImportMode.ImportViaMaterialDescription;
            importer.materialLocation = ModelImporterMaterialLocation.InPrefab;
            importer.meshCompression = ModelImporterMeshCompression.Off;
            importer.isReadable = false;
            importer.animationType = ModelImporterAnimationType.None;
            importer.importAnimation = false;
            importer.SaveAndReimport();
        }
    }
}
#endif
