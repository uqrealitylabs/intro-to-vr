using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace IntroToVR.Boxing
{
    /// <summary>
    /// Instantiates the AssetHunts mannequin (URP materials + bone puppet), else Superhot fallback.
    /// </summary>
    public class MannequinActor : MonoBehaviour
    {
        SuperhotMannequin m_Fallback;
        KitMannequinPuppet m_Puppet;
        static GameObject s_Prefab;
        static Material s_UrpBody;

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
                ApplyUrpMaterials(instance, body);
                m_Puppet = KitMannequinPuppet.TryAttach(instance);
                if (m_Puppet != null)
                {
                    CreateGloveHints(glove);
                    return;
                }
            }

            m_Fallback = SuperhotMannequin.Create(
                transform, "Fallback Dummy", Vector3.zero, body, glove, punch);
            m_Fallback.transform.localPosition = Vector3.zero;
        }

        public void Play(SuperhotMannequin.Clip clip)
        {
            if (m_Puppet != null)
                m_Puppet.Play(clip);
            else
                m_Fallback?.Play(clip);
        }

        public void SetPlaybackSpeed(float speed)
        {
            m_Puppet?.SetPlaybackSpeed(speed);
            m_Fallback?.SetPlaybackSpeed(speed);
        }

        void CreateGloveHints(Color glove)
        {
            for (int i = 0; i < 2; i++)
            {
                var sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                sphere.name = i == 0 ? "GloveHintL" : "GloveHintR";
                sphere.transform.SetParent(transform, false);
                sphere.transform.localPosition = new Vector3(i == 0 ? -0.28f : 0.28f, 1.05f, 0.35f);
                sphere.transform.localScale = Vector3.one * 0.12f;
                Object.Destroy(sphere.GetComponent<Collider>());
                Material mat = new Material(
                    Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard"));
                if (mat.HasProperty("_BaseColor"))
                    mat.SetColor("_BaseColor", glove);
                else
                    mat.color = glove;
                sphere.GetComponent<Renderer>().sharedMaterial = mat;
            }
        }

        static void ApplyUrpMaterials(GameObject root, Color tint)
        {
            Material urp = ResolveUrpBody();
            foreach (Renderer renderer in root.GetComponentsInChildren<Renderer>())
            {
                Material[] mats = renderer.sharedMaterials;
                for (int i = 0; i < mats.Length; i++)
                {
                    Material lit = urp != null ? new Material(urp) : MakeLitFallback(mats[i]);
                    if (lit.HasProperty("_BaseColor"))
                        lit.SetColor("_BaseColor", tint);
                    mats[i] = lit;
                }

                renderer.sharedMaterials = mats;
            }
        }

        static Material MakeLitFallback(Material source)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            var lit = new Material(shader);
            Texture albedo = null;
            if (source != null)
            {
                if (source.HasProperty("_BaseMap"))
                    albedo = source.GetTexture("_BaseMap");
                if (albedo == null && source.HasProperty("_MainTex"))
                    albedo = source.GetTexture("_MainTex");
            }

            if (albedo != null && lit.HasProperty("_BaseMap"))
                lit.SetTexture("_BaseMap", albedo);
            return lit;
        }

        static Material ResolveUrpBody()
        {
            if (s_UrpBody != null)
                return s_UrpBody;

            s_UrpBody = Resources.Load<Material>("StartMenu/Mannequin_Man");
#if UNITY_EDITOR
            if (s_UrpBody == null)
            {
                s_UrpBody = AssetDatabase.LoadAssetAtPath<Material>(
                    "Assets/ThirdParty/Mannequin/Material/Mannequin_Man.mat");
            }
#endif
            return s_UrpBody;
        }

        static GameObject ResolvePrefab()
        {
            if (s_Prefab != null)
                return s_Prefab;

            s_Prefab = Resources.Load<GameObject>("StartMenu/Mannequin/Mannequin");
#if UNITY_EDITOR
            if (s_Prefab == null)
            {
                s_Prefab = AssetDatabase.LoadAssetAtPath<GameObject>(
                    "Assets/ThirdParty/Mannequin/Asset/Mannequin_Man.prefab");
            }
#endif
            return s_Prefab;
        }
    }
}
