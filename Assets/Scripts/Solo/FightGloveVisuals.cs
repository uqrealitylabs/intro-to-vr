using UnityEngine;

namespace IntroToVR.Boxing
{
    /// <summary>
    /// Desktop fight club gloves you can see throwing punches at the plastic boxes.
    /// Left glove sits left of camera, right glove on the right. Keys shove them forward.
    /// </summary>
    public sealed class FightGloveVisuals : MonoBehaviour
    {
        public static FightGloveVisuals Instance { get; private set; }

        Transform m_Left;
        Transform m_Right;
        Vector3 m_LeftRest;
        Vector3 m_RightRest;
        float m_LeftPunch;
        float m_RightPunch;

        public static FightGloveVisuals Create(Transform parent, Camera camera)
        {
            var go = new GameObject("Fight Gloves");
            FightGloveVisuals visuals = go.AddComponent<FightGloveVisuals>();
            Transform cam = camera != null ? camera.transform : parent;
            visuals.Attach(cam);
            return visuals;
        }

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }

        void Attach(Transform camera)
        {
            transform.SetParent(camera, false);
            transform.localPosition = Vector3.zero;
            transform.localRotation = Quaternion.identity;
            Rebuild();
        }

        void Rebuild()
        {
            for (int i = transform.childCount - 1; i >= 0; i--)
                Destroy(transform.GetChild(i).gameObject);

            m_Left = SpawnGlove(
                "Left Glove", new Color(0.85f, 0.12f, 0.18f), new Vector3(-0.28f, -0.22f, 0.55f));
            m_Right = SpawnGlove(
                "Right Glove", new Color(0.15f, 0.35f, 0.95f), new Vector3(0.28f, -0.22f, 0.55f));
            m_LeftRest = m_Left.localPosition;
            m_RightRest = m_Right.localPosition;
        }

        Transform SpawnGlove(string name, Color colour, Vector3 localPos)
        {
            GameObject glove = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            glove.name = name;
            Object.Destroy(glove.GetComponent<Collider>());
            glove.transform.SetParent(transform, false);
            glove.transform.localPosition = localPos;
            glove.transform.localRotation = Quaternion.identity;
            glove.transform.localScale = new Vector3(0.14f, 0.12f, 0.16f);

            Renderer rend = glove.GetComponent<Renderer>();
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader != null)
            {
                var mat = new Material(shader);
                mat.SetColor("_BaseColor", colour);
                mat.SetFloat("_Smoothness", 0.45f);
                mat.EnableKeyword("_EMISSION");
                mat.SetColor("_EmissionColor", colour * 0.15f);
                rend.sharedMaterial = mat;
            }

            GameObject pad = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            pad.name = "Pad";
            Object.Destroy(pad.GetComponent<Collider>());
            pad.transform.SetParent(glove.transform, false);
            pad.transform.localPosition = new Vector3(0f, 0.05f, 0.35f);
            pad.transform.localScale = new Vector3(0.7f, 0.55f, 0.45f);
            if (rend.sharedMaterial != null)
                pad.GetComponent<Renderer>().sharedMaterial = rend.sharedMaterial;

            return glove.transform;
        }

        void Update()
        {
            if (m_Left == null || m_Right == null)
            {
                Rebuild();
                return;
            }

            // Headset on: real controller gloves own the view. Keyboard gloves step aside.
            bool xr = UnityEngine.XR.XRSettings.isDeviceActive;
            if (m_Left.gameObject.activeSelf == xr)
                m_Left.gameObject.SetActive(!xr);
            if (m_Right.gameObject.activeSelf == xr)
                m_Right.gameObject.SetActive(!xr);
            if (xr)
                return;

            m_LeftPunch = Mathf.MoveTowards(m_LeftPunch, 0f, Time.deltaTime * 3.2f);
            m_RightPunch = Mathf.MoveTowards(m_RightPunch, 0f, Time.deltaTime * 3.2f);

            m_Left.localPosition = m_LeftRest + Vector3.forward * (m_LeftPunch * 0.35f)
                + Vector3.up * (m_LeftPunch * 0.05f);
            m_Right.localPosition = m_RightRest + Vector3.forward * (m_RightPunch * 0.35f)
                + Vector3.up * (m_RightPunch * 0.05f);

            float leftRoll = Mathf.Lerp(8f, -12f, m_LeftPunch);
            float rightRoll = Mathf.Lerp(-8f, 12f, m_RightPunch);
            m_Left.localRotation = Quaternion.Euler(-m_LeftPunch * 25f, 0f, leftRoll);
            m_Right.localRotation = Quaternion.Euler(-m_RightPunch * 25f, 0f, rightRoll);
        }

        public void Punch(HandSide hand, PunchType punch)
        {
            float power = punch == PunchType.Uppercut ? 1f : punch == PunchType.Hook ? 0.85f : 0.7f;
            if (hand == HandSide.Left)
                m_LeftPunch = power;
            else
                m_RightPunch = power;
        }
    }
}
