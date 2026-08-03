using System.IO;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace IntroToVR.Boxing
{
    /// <summary>
    /// Loads the baked Voxel Gym prefab (Phase 1). Falls back to runtime .vox parse,
    /// then to a workshop placeholder if the official file is missing.
    /// </summary>
    public static class VoxelGymFactory
    {
        const string k_ResourcesPrefab = "StartMenu/VoxelGym";
        const string k_PrefabAsset = "Assets/Prefabs/StartMenu/VoxelGym.prefab";
        const string k_ArtVox = "Assets/Art/StartMenu/VoxelGym/BoxingGym.vox";
        const string k_ResourcesBytes = "StartMenu/VoxelGymBytes/gym";

        public static GameObject Create(Transform parent)
        {
            var root = new GameObject("Voxel Gym");
            root.transform.SetParent(parent, false);

            GameObject model = TryInstantiateBakedPrefab(root.transform);
            if (model == null)
                model = TryLoadOfficialVox(root.transform);
            if (model == null)
                model = BuildPlaceholderGym(root.transform);

            // Centre the gym on the ring for judge cameras.
            Bounds bounds = CalculateBounds(root);
            root.transform.position = -bounds.center + new Vector3(0f, bounds.extents.y * 0.05f, 0f);
            return root;
        }

        static GameObject TryInstantiateBakedPrefab(Transform parent)
        {
            GameObject prefab = Resources.Load<GameObject>(k_ResourcesPrefab);
#if UNITY_EDITOR
            if (prefab == null)
                prefab = AssetDatabase.LoadAssetAtPath<GameObject>(k_PrefabAsset);
#endif
            if (prefab == null)
                return null;

            GameObject instance = Object.Instantiate(prefab, parent, false);
            instance.name = "BoxingGym";
            instance.transform.localPosition = Vector3.zero;
            instance.transform.localRotation = Quaternion.identity;
            return instance;
        }

        static GameObject TryLoadOfficialVox(Transform parent)
        {
            TextAsset bytes = Resources.Load<TextAsset>(k_ResourcesBytes);
            if (bytes != null)
                return VoxMeshBuilder.BuildSceneFromBytes(bytes.bytes, parent, "BoxingGymVox", 0.06f);

            string absolute = Path.Combine(Application.dataPath, "Art/StartMenu/VoxelGym/BoxingGym.vox");
            if (File.Exists(absolute))
                return VoxMeshBuilder.BuildSceneFromFile(absolute, parent, 0.06f);

            string folder = Path.Combine(Application.dataPath, "Art/StartMenu/VoxelGym");
            if (!Directory.Exists(folder))
                return null;

            foreach (string path in Directory.GetFiles(folder, "*.vox"))
            {
                GameObject loaded = VoxMeshBuilder.BuildSceneFromFile(path, parent, 0.06f);
                if (loaded != null)
                    return loaded;
            }

            return null;
        }

        static GameObject BuildPlaceholderGym(Transform parent)
        {
            // Workshop stand-in (not Max Parata's mesh). Replace by baking the official .vox.
            var root = new GameObject("Placeholder Voxel Gym");
            root.transform.SetParent(parent, false);

            Material floor = Lit(new Color(0.25f, 0.22f, 0.2f));
            Material matRed = Lit(new Color(0.75f, 0.15f, 0.18f));
            Material matBlue = Lit(new Color(0.2f, 0.35f, 0.7f));
            Material matWood = Lit(new Color(0.45f, 0.32f, 0.22f));
            Material matSeat = Lit(new Color(0.35f, 0.35f, 0.38f));

            Box(root.transform, "Floor", new Vector3(0f, -0.05f, 2f), new Vector3(16f, 0.1f, 16f), floor);
            Box(root.transform, "Ring", new Vector3(0f, 0.05f, 2f), new Vector3(6f, 0.12f, 6f), matBlue);

            for (int i = 0; i < 4; i++)
            {
                float a = i * 90f * Mathf.Deg2Rad;
                Vector3 post = new(Mathf.Cos(a) * 2.9f, 1f, 2f + Mathf.Sin(a) * 2.9f);
                Box(root.transform, "Post", post, new Vector3(0.18f, 2f, 0.18f), matRed);
            }

            for (int row = 0; row < 4; row++)
            {
                Box(root.transform, "Bleacher",
                    new Vector3(0f, 0.4f + row * 0.45f, 6.5f + row * 0.7f),
                    new Vector3(12f + row, 0.35f, 0.6f), matSeat);
            }

            Box(root.transform, "Heavy Bag Mount", new Vector3(-3.5f, 2.2f, 0.5f),
                new Vector3(0.3f, 0.2f, 0.3f), matWood);
            var bag = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            bag.name = "Heavy Bag";
            bag.transform.SetParent(root.transform, false);
            bag.transform.position = new Vector3(-3.5f, 1.2f, 0.5f);
            bag.transform.localScale = new Vector3(0.55f, 0.9f, 0.55f);
            Object.Destroy(bag.GetComponent<Collider>());
            bag.GetComponent<Renderer>().sharedMaterial = matRed;

            return root;
        }

        static void Box(Transform parent, string name, Vector3 pos, Vector3 scale, Material mat)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            go.transform.localScale = scale;
            Object.Destroy(go.GetComponent<Collider>());
            go.GetComponent<Renderer>().sharedMaterial = mat;
        }

        static Material Lit(Color color)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            var mat = new Material(shader);
            if (mat.HasProperty("_BaseColor"))
                mat.SetColor("_BaseColor", color);
            else
                mat.color = color;
            return mat;
        }

        static Bounds CalculateBounds(GameObject root)
        {
            Renderer[] renderers = root.GetComponentsInChildren<Renderer>();
            if (renderers.Length == 0)
                return new Bounds(Vector3.zero, Vector3.one * 4f);

            Bounds bounds = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++)
                bounds.Encapsulate(renderers[i].bounds);
            return bounds;
        }
    }
}
