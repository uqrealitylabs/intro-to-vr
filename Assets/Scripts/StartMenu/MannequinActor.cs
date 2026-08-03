using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace IntroToVR.Boxing
{
    /// <summary>
    /// Instantiates the AssetHunts mannequin prefab when imported; otherwise falls back
    /// to the procedural Superhot-style dummy so StartScene always plays.
    /// </summary>
    public class MannequinActor : MonoBehaviour
    {
        SuperhotMannequin m_Fallback;
        Animator m_Animator;
        static GameObject s_Prefab;

        public static MannequinActor Create(
            Transform parent, string name, Vector3 position, Color body, Color glove, AudioClip punch)
        {
            var root = new GameObject(name);
            root.transform.SetParent(parent, false);
            root.transform.position = position;
            MannequinActor actor = root.AddComponent<MannequinActor>();
            actor.Build(body, glove, punch);
            return actor;
        }

        void Build(Color body, Color glove, AudioClip punch)
        {
            GameObject prefab = ResolvePrefab();
            if (prefab != null)
            {
                GameObject instance = Object.Instantiate(prefab, transform, false);
                instance.name = "Mannequin";
                instance.transform.localPosition = Vector3.zero;
                instance.transform.localRotation = Quaternion.identity;
                TintRenderers(instance, body);
                m_Animator = instance.GetComponentInChildren<Animator>();
                // Gloves stay readable even on a grey kit mesh.
                CreateGloveHints(glove);
                return;
            }

            m_Fallback = SuperhotMannequin.Create(transform, "Fallback Dummy", Vector3.zero, body, glove, punch);
            m_Fallback.transform.localPosition = Vector3.zero;
        }

        public void Play(SuperhotMannequin.Clip clip)
        {
            if (m_Fallback != null)
            {
                m_Fallback.Play(clip);
                return;
            }

            // Kit animator: map clips to triggers when present, else root motion stub.
            if (m_Animator == null)
                return;

            m_Animator.speed = 1f;
            switch (clip)
            {
                case SuperhotMannequin.Clip.PunchBox:
                case SuperhotMannequin.Clip.FacePunch:
                    TrySetTrigger("Punch");
                    break;
                case SuperhotMannequin.Clip.ChickenDance:
                    TrySetTrigger("Dance");
                    break;
                default:
                    TrySetTrigger("Idle");
                    break;
            }
        }

        public void SetPlaybackSpeed(float speed)
        {
            if (m_Fallback != null)
                m_Fallback.SetPlaybackSpeed(speed);
            if (m_Animator != null)
                m_Animator.speed = Mathf.Max(0.05f, speed);
        }

        void TrySetTrigger(string trigger)
        {
            foreach (AnimatorControllerParameter p in m_Animator.parameters)
            {
                if (p.type == AnimatorControllerParameterType.Trigger && p.name == trigger)
                {
                    m_Animator.SetTrigger(trigger);
                    return;
                }
            }
        }

        void CreateGloveHints(Color glove)
        {
            // Small spheres near hands so blue/red reads even before kit materials are painted.
            for (int i = 0; i < 2; i++)
            {
                var sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                sphere.name = i == 0 ? "GloveHintL" : "GloveHintR";
                sphere.transform.SetParent(transform, false);
                sphere.transform.localPosition = new Vector3(i == 0 ? -0.35f : 0.35f, 1.1f, 0.25f);
                sphere.transform.localScale = Vector3.one * 0.14f;
                Object.Destroy(sphere.GetComponent<Collider>());
                Material mat = new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard"));
                if (mat.HasProperty("_BaseColor"))
                    mat.SetColor("_BaseColor", glove);
                else
                    mat.color = glove;
                sphere.GetComponent<Renderer>().sharedMaterial = mat;
            }
        }

        static void TintRenderers(GameObject root, Color body)
        {
            foreach (Renderer renderer in root.GetComponentsInChildren<Renderer>())
            {
                Material[] mats = renderer.materials;
                for (int i = 0; i < mats.Length; i++)
                {
                    if (mats[i].HasProperty("_BaseColor"))
                        mats[i].SetColor("_BaseColor", body);
                    else if (mats[i].HasProperty("_Color"))
                        mats[i].color = body;
                }

                renderer.materials = mats;
            }
        }

        static GameObject ResolvePrefab()
        {
            if (s_Prefab != null)
                return s_Prefab;

            s_Prefab = Resources.Load<GameObject>("StartMenu/Mannequin/Mannequin");
            if (s_Prefab != null)
                return s_Prefab;

#if UNITY_EDITOR
            string[] guids = AssetDatabase.FindAssets("t:Prefab Mannequin", new[]
            {
                "Assets/Prefabs/StartMenu",
                "Assets/ThirdParty/Mannequin",
                "Assets",
            });
            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (!path.ToLowerInvariant().Contains("mannequin"))
                    continue;
                // Prefer AssetHunts kit / Prefabs/StartMenu paths over unrelated hits.
                if (path.Contains("Scripts"))
                    continue;
                s_Prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                if (s_Prefab != null)
                    return s_Prefab;
            }
#endif
            return null;
        }
    }
}
