#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;

namespace IntroToVR.Boxing.Editor
{
    /// <summary>
    /// Phase 1: bake Max Parata's .vox (via exported OBJ) into a reusable Gym prefab.
    /// Mesh data is used as-is — no sculpting (CC BY-ND 4.0).
    /// Menu: IntroToVR → Bake Voxel Gym Prefab
    /// </summary>
    public static class VoxelGymBaker
    {
        const string k_Obj = "Assets/Art/StartMenu/VoxelGym/Baked/BoxingGym.obj";
        const string k_Palette = "Assets/Art/StartMenu/VoxelGym/Baked/BoxingGym_Palette.png";
        const string k_Material = "Assets/Art/StartMenu/VoxelGym/Baked/BoxingGym.mat";
        const string k_Prefab = "Assets/Prefabs/StartMenu/VoxelGym.prefab";
        const string k_ResourcesPrefab = "Assets/Resources/StartMenu/VoxelGym.prefab";

        [MenuItem("IntroToVR/Bake Voxel Gym Prefab")]
        public static void BakeFromMenu()
        {
            if (Bake())
                EditorUtility.DisplayDialog("Voxel Gym", "Baked " + k_Prefab, "OK");
            else
                EditorUtility.DisplayDialog("Voxel Gym", "Bake failed — see Console.", "OK");
        }

        /// <summary>Batchmode entry: -executeMethod IntroToVR.Boxing.Editor.VoxelGymBaker.BakeBatch</summary>
        public static void BakeBatch()
        {
            bool ok = Bake();
            EditorApplication.Exit(ok ? 0 : 1);
        }

        public static bool Bake()
        {
            if (!File.Exists(k_Obj))
            {
                Debug.LogError(
                    "Missing baked OBJ. Run tools/scripts/bake-voxel-gym (or MagicaVoxel export) first.");
                return false;
            }

            AssetDatabase.ImportAsset(k_Obj, ImportAssetOptions.ForceUpdate);
            AssetDatabase.ImportAsset(k_Palette, ImportAssetOptions.ForceUpdate);

            ConfigureObjImporter(k_Obj);
            ConfigurePaletteImporter(k_Palette);
            AssetDatabase.ImportAsset(k_Obj, ImportAssetOptions.ForceUpdate);
            AssetDatabase.ImportAsset(k_Palette, ImportAssetOptions.ForceUpdate);

            GameObject model = AssetDatabase.LoadAssetAtPath<GameObject>(k_Obj);
            if (model == null)
            {
                Debug.LogError("Unity failed to import " + k_Obj);
                return false;
            }

            Texture2D palette = AssetDatabase.LoadAssetAtPath<Texture2D>(k_Palette);
            Material mat = CreateOrUpdateMaterial(palette);

            Directory.CreateDirectory("Assets/Prefabs/StartMenu");
            Directory.CreateDirectory("Assets/Resources/StartMenu");

            GameObject instance = Object.Instantiate(model);
            instance.name = "VoxelGym";
            ApplyMaterial(instance, mat);
            // Colliders off — menu backdrop only.
            foreach (Collider col in instance.GetComponentsInChildren<Collider>())
                Object.DestroyImmediate(col);

            PrefabUtility.SaveAsPrefabAsset(instance, k_Prefab);
            PrefabUtility.SaveAsPrefabAsset(instance, k_ResourcesPrefab);
            Object.DestroyImmediate(instance);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("Voxel Gym prefab ready: " + k_Prefab);
            return true;
        }

        static void ConfigureObjImporter(string path)
        {
            var importer = AssetImporter.GetAtPath(path) as ModelImporter;
            if (importer == null)
                return;

            importer.materialImportMode = ModelImporterMaterialImportMode.None;
            importer.meshCompression = ModelImporterMeshCompression.Off;
            importer.isReadable = false;
            importer.SaveAndReimport();
        }

        static void ConfigurePaletteImporter(string path)
        {
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null)
                return;

            importer.textureType = TextureImporterType.Default;
            importer.sRGBTexture = true;
            importer.filterMode = FilterMode.Point;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.mipmapEnabled = false;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.SaveAndReimport();
        }

        static Material CreateOrUpdateMaterial(Texture2D palette)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Unlit")
                ?? Shader.Find("Unlit/Texture");
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(k_Material);
            if (mat == null)
            {
                mat = new Material(shader);
                AssetDatabase.CreateAsset(mat, k_Material);
            }

            mat.shader = shader;
            if (mat.HasProperty("_BaseMap"))
                mat.SetTexture("_BaseMap", palette);
            mat.mainTexture = palette;
            EditorUtility.SetDirty(mat);
            return mat;
        }

        static void ApplyMaterial(GameObject root, Material mat)
        {
            foreach (Renderer renderer in root.GetComponentsInChildren<Renderer>())
                renderer.sharedMaterial = mat;
        }
    }
}
#endif
