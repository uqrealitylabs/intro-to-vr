using UnityEngine;

namespace IntroToVR.Boxing
{
    /// <summary>
    /// Loads the Creed rooftop into playable Solo/Multi scenes and plants the player.
    /// </summary>
    public static class ArenaEnvironment
    {
        const string k_ResourcesPrefab = "StartMenu/CreedRooftop";

        public static GameObject EnsureCreed(Transform parent, out Vector3 ringCenter, out float deckY)
        {
            ringCenter = Vector3.zero;
            deckY = 1.05f;

            GameObject existing = FindSceneObject("CreedRooftop") ?? FindSceneObject("Play Arena");

            GameObject root;
            if (existing != null)
            {
                root = existing;
            }
            else
            {
                GameObject prefab = Resources.Load<GameObject>(k_ResourcesPrefab);
                if (prefab == null)
                {
                    Debug.LogWarning("ArenaEnvironment: CreedRooftop prefab missing under Resources/StartMenu.");
                    return null;
                }

                root = Object.Instantiate(prefab, parent, false);
                root.name = "CreedRooftop";
            }

            ResolveRingDeck(root, out ringCenter, out deckY);
            // Same material/LED dressing as StartMenu so Solo/Multi aren't untextured flats.
            CreedMaterialPolish.Apply(root);
            LedFixtureDressing.Apply(root);
            return root;
        }

        public static void PlantCamera(Camera camera, Vector3 ringCenter, float deckY)
        {
            if (camera == null)
                return;

            Vector3 feet = new(ringCenter.x, deckY, ringCenter.z - 1.6f);
            camera.transform.position = feet + Vector3.up * 1.6f;
            Vector3 look = ringCenter + Vector3.up * 1.35f;
            Vector3 flat = look - camera.transform.position;
            flat.y = 0f;
            if (flat.sqrMagnitude > 1e-6f)
                camera.transform.rotation = Quaternion.LookRotation(flat.normalized, Vector3.up);
        }

        public static void ResolveRingDeck(GameObject environment, out Vector3 center, out float deckY)
        {
            center = Vector3.zero;
            deckY = 1.05f;
            if (environment == null)
                return;

            Bounds? deck = null;
            foreach (Renderer renderer in environment.GetComponentsInChildren<Renderer>())
            {
                string key = renderer.gameObject.name.ToLowerInvariant();
                bool isDeck = key.Contains("canvas")
                    || key.Contains("ring_floor")
                    || key.Contains("ringfloor")
                    || key.Contains("ring_mat")
                    || (key.Contains("ring") && key.Contains("floor"));
                if (!isDeck)
                    continue;
                if (deck == null)
                    deck = renderer.bounds;
                else
                {
                    Bounds b = deck.Value;
                    b.Encapsulate(renderer.bounds);
                    deck = b;
                }
            }

            if (deck == null)
            {
                Renderer[] all = environment.GetComponentsInChildren<Renderer>();
                if (all.Length == 0)
                    return;
                Bounds env = all[0].bounds;
                for (int i = 1; i < all.Length; i++)
                    env.Encapsulate(all[i].bounds);
                center = new Vector3(env.center.x, 0f, env.center.z);
                deckY = env.min.y + Mathf.Clamp(env.size.y * 0.12f, 0.85f, 1.6f);
                return;
            }

            center = new Vector3(deck.Value.center.x, 0f, deck.Value.center.z);
            deckY = deck.Value.max.y + 0.02f;
        }

        static GameObject FindSceneObject(string objectName)
        {
            Transform[] transforms = Object.FindObjectsByType<Transform>(FindObjectsInactive.Include);
            for (int i = 0; i < transforms.Length; i++)
            {
                Transform t = transforms[i];
                if (t != null && t.name == objectName)
                    return t.gameObject;
            }

            return null;
        }
    }
}
