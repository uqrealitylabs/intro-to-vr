using System.IO;
using UnityEngine;

namespace IntroToVR.Boxing
{
    /// <summary>
    /// Loads Max Parata's Voxel Boxing Gym .vox when present; otherwise builds a
    /// placeholder voxel-style gym so judge-POV work is unblocked.
    /// </summary>
    public static class VoxelGymFactory
    {
        const string k_ArtVox = "Assets/Art/StartMenu/VoxelGym/BoxingGym.vox";
        const string k_ResourcesBytes = "StartMenu/VoxelGym/gym";

        public static GameObject Create(Transform parent)
        {
            var root = new GameObject("Voxel Gym");
            root.transform.SetParent(parent, false);

            GameObject model = TryLoadOfficialVox(root.transform);
            if (model == null)
                model = BuildPlaceholderGym(root.transform);

            // Centre the gym on the ring for judge cameras.
            Bounds bounds = CalculateBounds(root);
            root.transform.position = -bounds.center + new Vector3(0f, bounds.extents.y * 0.05f, 0f);
            return root;
        }

        static GameObject TryLoadOfficialVox(Transform parent)
        {
            TextAsset bytes = Resources.Load<TextAsset>(k_ResourcesBytes);
            if (bytes != null)
                return VoxMeshBuilder.BuildFromBytes(bytes.bytes, parent, "BoxingGymVox", 0.06f);

            if (File.Exists(k_ArtVox))
                return VoxMeshBuilder.BuildFromFile(k_ArtVox, parent, 0.06f);

            // Any .vox dropped in the Art folder.
            string folder = Path.Combine(Application.dataPath, "Art/StartMenu/VoxelGym");
            if (Directory.Exists(folder))
            {
                foreach (string path in Directory.GetFiles(folder, "*.vox"))
                {
                    GameObject loaded = VoxMeshBuilder.BuildFromFile(path, parent, 0.06f);
                    if (loaded != null)
                        return loaded;
                }
            }

            return null;
        }

        static GameObject BuildPlaceholderGym(Transform parent)
        {
            // Workshop stand-in (not Max Parata's mesh). Replace by dropping the official .vox.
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

            // Bleachers behind the ring.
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
