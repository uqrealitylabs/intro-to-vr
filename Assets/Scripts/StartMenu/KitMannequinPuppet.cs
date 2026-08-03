using UnityEngine;

namespace IntroToVR.Boxing
{
    /// <summary>
    /// Procedural punch/idle on AssetHunts kit bones (empty AnimatorController left it in T-pose).
    /// </summary>
    public class KitMannequinPuppet : MonoBehaviour
    {
        Transform m_ArmL;
        Transform m_ArmR;
        Transform m_ForeL;
        Transform m_ForeR;
        Transform m_HandL;
        Transform m_HandR;
        Transform m_Head;
        Quaternion m_ArmL0, m_ArmR0, m_ForeL0, m_ForeR0, m_HandL0, m_HandR0, m_Head0;
        SuperhotMannequin.Clip m_Clip = SuperhotMannequin.Clip.FacePunch;
        float m_Time;
        float m_Speed = 1f;
        bool m_Ready;

        public static KitMannequinPuppet TryAttach(GameObject kitRoot)
        {
            Transform armR = FindBone(kitRoot.transform, "arm_stretch.r");
            Transform armL = FindBone(kitRoot.transform, "arm_stretch.l");
            if (armR == null || armL == null)
                return null;

            KitMannequinPuppet puppet = kitRoot.GetComponent<KitMannequinPuppet>()
                ?? kitRoot.AddComponent<KitMannequinPuppet>();
            puppet.Bind(kitRoot.transform);
            return puppet;
        }

        public void Play(SuperhotMannequin.Clip clip)
        {
            m_Clip = clip;
            m_Time = 0f;
        }

        public void SetPlaybackSpeed(float speed) => m_Speed = Mathf.Max(0.05f, speed);

        void Bind(Transform root)
        {
            m_ArmL = FindBone(root, "arm_stretch.l");
            m_ArmR = FindBone(root, "arm_stretch.r");
            m_ForeL = FindBone(root, "forearm_stretch.l");
            m_ForeR = FindBone(root, "forearm_stretch.r");
            m_HandL = FindBone(root, "hand.l");
            m_HandR = FindBone(root, "hand.r");
            m_Head = FindBone(root, "head.x");

            m_ArmL0 = m_ArmL.localRotation;
            m_ArmR0 = m_ArmR.localRotation;
            m_ForeL0 = m_ForeL != null ? m_ForeL.localRotation : Quaternion.identity;
            m_ForeR0 = m_ForeR != null ? m_ForeR.localRotation : Quaternion.identity;
            m_HandL0 = m_HandL != null ? m_HandL.localRotation : Quaternion.identity;
            m_HandR0 = m_HandR != null ? m_HandR.localRotation : Quaternion.identity;
            m_Head0 = m_Head != null ? m_Head.localRotation : Quaternion.identity;
            m_Ready = true;

            // Empty AssetHunts controller keeps T-pose — disable it so we own the pose.
            foreach (Animator animator in root.GetComponentsInChildren<Animator>())
                animator.enabled = false;
        }

        void Update()
        {
            if (!m_Ready)
                return;

            m_Time += Time.deltaTime * m_Speed;
            switch (m_Clip)
            {
                case SuperhotMannequin.Clip.PunchBox:
                    Punch(right: true, period: 1.25f);
                    break;
                case SuperhotMannequin.Clip.FacePunch:
                    Punch(right: Mathf.FloorToInt(m_Time / 0.85f) % 2 == 0, period: 0.85f);
                    break;
                case SuperhotMannequin.Clip.ChickenDance:
                    Dance();
                    break;
                default:
                    Idle();
                    break;
            }
        }

        void Idle()
        {
            float bob = Mathf.Sin(m_Time * 2.2f) * 4f;
            m_ArmL.localRotation = m_ArmL0 * Quaternion.Euler(bob, 0f, 8f);
            m_ArmR.localRotation = m_ArmR0 * Quaternion.Euler(-bob, 0f, -8f);
        }

        void Punch(bool right, float period)
        {
            float cycle = Mathf.Repeat(m_Time, period);
            float punch = cycle < period * 0.4f
                ? Mathf.SmoothStep(0f, 1f, cycle / (period * 0.25f))
                : Mathf.SmoothStep(1f, 0f, (cycle - period * 0.4f) / (period * 0.6f));

            Transform arm = right ? m_ArmR : m_ArmL;
            Transform fore = right ? m_ForeR : m_ForeL;
            Quaternion arm0 = right ? m_ArmR0 : m_ArmL0;
            Quaternion fore0 = right ? m_ForeR0 : m_ForeL0;
            float side = right ? 1f : -1f;

            // Resting guard on the idle arm.
            Transform otherArm = right ? m_ArmL : m_ArmR;
            Quaternion other0 = right ? m_ArmL0 : m_ArmR0;
            otherArm.localRotation = other0 * Quaternion.Euler(-25f, 10f * side, -20f * side);

            arm.localRotation = arm0 * Quaternion.Euler(-55f * punch - 15f, 12f * side, -35f * side * punch);
            if (fore != null)
                fore.localRotation = fore0 * Quaternion.Euler(-40f * punch, 0f, 0f);
            if (m_Head != null)
                m_Head.localRotation = m_Head0 * Quaternion.Euler(5f * punch, -8f * side * punch, 0f);
        }

        void Dance()
        {
            float flap = Mathf.Sin(m_Time * 10f);
            m_ArmL.localRotation = m_ArmL0 * Quaternion.Euler(-20f, 0f, 70f + flap * 35f);
            m_ArmR.localRotation = m_ArmR0 * Quaternion.Euler(-20f, 0f, -70f - flap * 35f);
            if (m_Head != null)
                m_Head.localRotation = m_Head0 * Quaternion.Euler(flap * 12f, 0f, flap * 8f);
        }

        static Transform FindBone(Transform root, string exactName)
        {
            foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
            {
                if (string.Equals(t.name, exactName, System.StringComparison.OrdinalIgnoreCase))
                    return t;
            }

            return null;
        }
    }
}
