using UnityEngine;
using UnityEngine.SceneManagement;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace IntroToVR.Boxing
{
    /// <summary>Loads the Creed Rooftop Bar environment for StartMenu.</summary>
    public static class StartEnvironmentFactory
    {
        const string k_ResourcesPrefab = "StartMenu/CreedRooftop";
        const string k_PrefabAsset = "Assets/Prefabs/StartMenu/CreedRooftop.prefab";
        const string k_FbxAsset = "Assets/Art/StartMenu/CreedRooftop/CreedRooftop.fbx";

        public static GameObject Create(Transform parent)
        {
            GameObject sceneEnv = FindSceneEnvironment();
            if (sceneEnv != null)
                return AlignFloor(sceneEnv);

            var root = new GameObject("Start Environment");
            root.transform.SetParent(parent, false);
            root.AddComponent<StartEnvironmentRoot>();

            GameObject model = TryInstantiate(k_ResourcesPrefab, k_PrefabAsset, root.transform, "CreedRooftop");
            if (model == null)
                model = TryInstantiate(null, k_FbxAsset, root.transform, "CreedRooftop");
            if (model == null)
                model = BuildPlaceholder(root.transform);

            return AlignFloor(root);
        }

        static GameObject FindSceneEnvironment()
        {
            Scene scene = SceneManager.GetActiveScene();
            if (!scene.IsValid())
                return null;

            foreach (GameObject root in scene.GetRootGameObjects())
            {
                StartEnvironmentRoot marker = root.GetComponentInChildren<StartEnvironmentRoot>(true);
                if (marker != null)
                    return marker.gameObject;

                if (root.name == "CreedRooftop" || root.name == "Start Environment")
                {
                    if (root.GetComponent<StartEnvironmentRoot>() == null)
                        root.AddComponent<StartEnvironmentRoot>();
                    return root;
                }
            }

            return null;
        }

        static GameObject TryInstantiate(
            string resourcesPath, string assetPath, Transform parent, string name)
        {
            GameObject prefab = string.IsNullOrEmpty(resourcesPath)
                ? null
                : Resources.Load<GameObject>(resourcesPath);
#if UNITY_EDITOR
            if (prefab == null && !string.IsNullOrEmpty(assetPath))
                prefab = AssetDatabase.LoadAssetAtPath<GameObject>(assetPath);
#endif
            if (prefab == null)
                return null;

            GameObject instance = Object.Instantiate(prefab, parent, false);
            instance.name = name;
            instance.transform.localPosition = Vector3.zero;
            instance.transform.localRotation = Quaternion.identity;
            return instance;
        }

        static GameObject AlignFloor(GameObject root)
        {
            root.transform.position = Vector3.zero;
            Bounds bounds = CalculateBounds(root);
            Vector3 c = bounds.center;
            root.transform.position = new Vector3(-c.x, -bounds.min.y, -c.z);
            return root;
        }

        static GameObject BuildPlaceholder(Transform parent)
        {
            var root = new GameObject("Placeholder Rooftop");
            root.transform.SetParent(parent, false);
            GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            floor.name = "Floor";
            floor.transform.SetParent(root.transform, false);
            floor.transform.localScale = new Vector3(20f, 0.1f, 20f);
            Object.Destroy(floor.GetComponent<Collider>());
            return root;
        }

        static Bounds CalculateBounds(GameObject root)
        {
            Renderer[] renderers = root.GetComponentsInChildren<Renderer>();
            if (renderers.Length == 0)
                return new Bounds(root.transform.position, Vector3.one * 8f);
            Bounds bounds = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++)
                bounds.Encapsulate(renderers[i].bounds);
            return bounds;
        }
    }
}
