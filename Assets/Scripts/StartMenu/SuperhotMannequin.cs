using UnityEngine;

namespace IntroToVR.Boxing
{
    /// <summary>
    /// Superhot-inspired mannequin built from primitives (white body, bold gloves).
    /// Plays punch / face-punch / chicken-dance loops driven entirely in code.
    /// </summary>
    public class SuperhotMannequin : MonoBehaviour
    {
        public enum Clip
        {
            Idle,
            PunchBox,
            FacePunch,
            ChickenDance,
        }

        Transform m_Torso;
        Transform m_Head;
        Transform m_LeftArm;
        Transform m_RightArm;
        Transform m_LeftFore;
        Transform m_RightFore;
        Transform m_LeftGlove;
        Transform m_RightGlove;
        Vector3 m_BaseLocalPos;
        Clip m_Clip = Clip.Idle;
        float m_Time;
        float m_Speed = 1f;
        AudioSource m_Audio;
        AudioClip m_PunchClip;
        bool m_PunchLatched;

        public static SuperhotMannequin Create(
            Transform parent, string name, Vector3 position, Color body, Color glove,
            AudioClip punchSound = null)
        {
            var root = new GameObject(name);
            root.transform.SetParent(parent, false);
            root.transform.position = position;
            SuperhotMannequin dummy = root.AddComponent<SuperhotMannequin>();
            dummy.m_BaseLocalPos = root.transform.localPosition;
            dummy.Build(body, glove);
            dummy.m_PunchClip = punchSound;
            dummy.m_Audio = root.AddComponent<AudioSource>();
            dummy.m_Audio.playOnAwake = false;
            dummy.m_Audio.spatialBlend = 0.85f;
            return dummy;
        }

        public void Play(Clip clip)
        {
            m_Clip = clip;
            m_Time = 0f;
            m_PunchLatched = false;
            ResetPose();
        }

        public void SetPlaybackSpeed(float speed) => m_Speed = Mathf.Max(0.05f, speed);

        void Update()
        {
            m_Time += Time.deltaTime * m_Speed;
            switch (m_Clip)
            {
                case Clip.PunchBox:
                    AnimatePunchBox();
                    break;
                case Clip.FacePunch:
                    AnimateFacePunch();
                    break;
                case Clip.ChickenDance:
                    AnimateChickenDance();
                    break;
                default:
                    AnimateIdle();
                    break;
            }
        }

        void Build(Color body, Color glove)
        {
            Material bodyMat = MakeLit(body, 0.05f, 0.35f);
            Material gloveMat = MakeLit(glove, 0.2f, 0.7f);
            Material jointMat = MakeLit(new Color(0.08f, 0.08f, 0.1f), 0.4f, 0.9f);

            m_Torso = Part("Torso", PrimitiveType.Capsule, new Vector3(0f, 1.05f, 0f),
                new Vector3(0.38f, 0.45f, 0.28f), bodyMat);
            m_Head = Part("Head", PrimitiveType.Sphere, new Vector3(0f, 1.72f, 0f),
                Vector3.one * 0.28f, bodyMat);

            m_LeftArm = Part("LeftArm", PrimitiveType.Capsule, new Vector3(-0.32f, 1.35f, 0f),
                new Vector3(0.12f, 0.22f, 0.12f), bodyMat);
            m_RightArm = Part("RightArm", PrimitiveType.Capsule, new Vector3(0.32f, 1.35f, 0f),
                new Vector3(0.12f, 0.22f, 0.12f), bodyMat);
            m_LeftFore = Part("LeftFore", PrimitiveType.Capsule, new Vector3(-0.38f, 1.05f, 0.05f),
                new Vector3(0.11f, 0.2f, 0.11f), bodyMat);
            m_RightFore = Part("RightFore", PrimitiveType.Capsule, new Vector3(0.38f, 1.05f, 0.05f),
                new Vector3(0.11f, 0.2f, 0.11f), bodyMat);

            m_LeftGlove = Part("LeftGlove", PrimitiveType.Sphere, new Vector3(-0.42f, 0.82f, 0.12f),
                new Vector3(0.18f, 0.16f, 0.2f), gloveMat);
            m_RightGlove = Part("RightGlove", PrimitiveType.Sphere, new Vector3(0.42f, 0.82f, 0.12f),
                new Vector3(0.18f, 0.16f, 0.2f), gloveMat);

            Part("Hips", PrimitiveType.Cube, new Vector3(0f, 0.72f, 0f),
                new Vector3(0.34f, 0.16f, 0.22f), jointMat);
            Part("LeftLeg", PrimitiveType.Capsule, new Vector3(-0.12f, 0.35f, 0f),
                new Vector3(0.14f, 0.32f, 0.14f), bodyMat);
            Part("RightLeg", PrimitiveType.Capsule, new Vector3(0.12f, 0.35f, 0f),
                new Vector3(0.14f, 0.32f, 0.14f), bodyMat);
        }

        Transform Part(string name, PrimitiveType type, Vector3 localPos, Vector3 scale, Material mat)
        {
            GameObject go = GameObject.CreatePrimitive(type);
            go.name = name;
            go.transform.SetParent(transform, false);
            go.transform.localPosition = localPos;
            go.transform.localScale = scale;
            Object.Destroy(go.GetComponent<Collider>());
            go.GetComponent<Renderer>().sharedMaterial = mat;
            return go.transform;
        }

        static Material MakeLit(Color color, float metallic, float smooth)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null)
                return new Material(Shader.Find("Standard")) { color = color };

            var mat = new Material(shader);
            mat.SetColor("_BaseColor", color);
            mat.SetFloat("_Metallic", metallic);
            mat.SetFloat("_Smoothness", smooth);
            return mat;
        }

        void ResetPose()
        {
            if (m_LeftArm == null)
                return;
            m_LeftArm.localRotation = Quaternion.identity;
            m_RightArm.localRotation = Quaternion.identity;
            m_LeftFore.localRotation = Quaternion.identity;
            m_RightFore.localRotation = Quaternion.identity;
            transform.localRotation = Quaternion.identity;
        }

        void AnimateIdle()
        {
            float bob = Mathf.Sin(m_Time * 2f) * 0.01f;
            m_Torso.localPosition = new Vector3(0f, 1.05f + bob, 0f);
        }

        void AnimatePunchBox()
        {
            // Wind-up then snap the right glove into a box in front.
            float cycle = Mathf.Repeat(m_Time, 1.4f);
            float punch = cycle < 0.55f
                ? Mathf.SmoothStep(0f, 1f, cycle / 0.35f)
                : Mathf.SmoothStep(1f, 0f, (cycle - 0.55f) / 0.85f);

            m_RightArm.localRotation = Quaternion.Euler(-20f - 50f * punch, 0f, -25f * punch);
            m_RightFore.localRotation = Quaternion.Euler(-10f - 30f * punch, 0f, 0f);
            m_RightGlove.localPosition = new Vector3(0.42f - 0.05f * punch, 0.82f, 0.12f + 0.55f * punch);

            if (cycle > 0.32f && cycle < 0.4f && !m_PunchLatched)
            {
                m_PunchLatched = true;
                PlayPunch();
            }

            if (cycle < 0.1f)
                m_PunchLatched = false;
        }

        void AnimateFacePunch()
        {
            float cycle = Mathf.Repeat(m_Time, 0.9f);
            float punch = cycle < 0.35f
                ? Mathf.SmoothStep(0f, 1f, cycle / 0.2f)
                : Mathf.SmoothStep(1f, 0f, (cycle - 0.35f) / 0.55f);

            // Alternate hands so two dummies trading shots still read clearly.
            bool left = Mathf.FloorToInt(m_Time / 0.9f) % 2 == 0;
            Transform arm = left ? m_LeftArm : m_RightArm;
            Transform fore = left ? m_LeftFore : m_RightFore;
            Transform glove = left ? m_LeftGlove : m_RightGlove;
            float side = left ? -1f : 1f;

            arm.localRotation = Quaternion.Euler(-30f - 40f * punch, 15f * side, -30f * side * punch);
            fore.localRotation = Quaternion.Euler(-20f * punch, 0f, 0f);
            glove.localPosition = new Vector3(0.42f * side, 0.95f, 0.12f + 0.7f * punch);

            if (punch > 0.85f && !m_PunchLatched)
            {
                m_PunchLatched = true;
                PlayPunch();
                // Tiny head recoil sells the hit.
                m_Head.localPosition = new Vector3(0.04f * side, 1.72f, -0.04f);
            }

            if (punch < 0.2f)
            {
                m_PunchLatched = false;
                m_Head.localPosition = new Vector3(0f, 1.72f, 0f);
            }
        }

        void AnimateChickenDance()
        {
            // Victory flap: wings out, knees bounce, head bob — pure celebration goofiness.
            float flap = Mathf.Sin(m_Time * 10f);
            float bounce = Mathf.Abs(Mathf.Sin(m_Time * 8f));

            transform.localPosition = new Vector3(
                m_BaseLocalPos.x,
                m_BaseLocalPos.y + bounce * 0.08f,
                m_BaseLocalPos.z);
            transform.localRotation = Quaternion.Euler(0f, flap * 12f, 0f);

            m_LeftArm.localRotation = Quaternion.Euler(-20f, 0f, 70f + flap * 35f);
            m_RightArm.localRotation = Quaternion.Euler(-20f, 0f, -70f - flap * 35f);
            m_LeftFore.localRotation = Quaternion.Euler(0f, 0f, 40f);
            m_RightFore.localRotation = Quaternion.Euler(0f, 0f, -40f);
            m_Head.localRotation = Quaternion.Euler(flap * 15f, 0f, flap * 10f);
        }

        void PlayPunch()
        {
            if (m_Audio != null && m_PunchClip != null)
                m_Audio.PlayOneShot(m_PunchClip, 0.7f);
        }
    }
}
