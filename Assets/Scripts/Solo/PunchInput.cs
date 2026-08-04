using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR;

namespace IntroToVR.Boxing
{
    /// <summary>
    /// Desktop: ASD = left hand (jab/hook/uppercut), JKL = right hand.
    /// VR: glove contact + trigger, with limited reach. O any hand; &gt;/&lt; hand-locked; ^ upward.
    /// </summary>
    public sealed class PunchInput : MonoBehaviour
    {
        const float k_DesktopReach = 1.85f;
        const float k_VrReach = 1.35f;

        [SerializeField] float m_DesktopReach = k_DesktopReach;
        [SerializeField] float m_VrReach = k_VrReach;

        bool m_LeftTriggerHeld;
        bool m_RightTriggerHeld;
        float m_GloveRetry;

        public static PunchInput Create(Transform parent)
        {
            var go = new GameObject("Punch Input");
            go.transform.SetParent(parent, false);
            return go.AddComponent<PunchInput>();
        }

        void Update()
        {
            if (Time.timeScale <= 0f)
                return;

            RetryGloves();
            ReadDesktop();
            ReadVrTrigger(XRNode.LeftHand, HandSide.Left, ref m_LeftTriggerHeld);
            ReadVrTrigger(XRNode.RightHand, HandSide.Right, ref m_RightTriggerHeld);
        }

        void ReadDesktop()
        {
            Keyboard kb = Keyboard.current;
            if (kb == null)
                return;

            Vector3 origin = PunchOrigin();

            // Left hand cluster ASD. Right hand cluster JKL. No other punch keys.
            if (kb.aKey.wasPressedThisFrame)
                DesktopPunch(HandSide.Left, PunchType.Jab, origin);
            if (kb.sKey.wasPressedThisFrame)
                DesktopPunch(HandSide.Left, PunchType.Hook, origin);
            if (kb.dKey.wasPressedThisFrame)
                DesktopPunch(HandSide.Left, PunchType.Uppercut, origin);

            if (kb.jKey.wasPressedThisFrame)
                DesktopPunch(HandSide.Right, PunchType.Jab, origin);
            if (kb.kKey.wasPressedThisFrame)
                DesktopPunch(HandSide.Right, PunchType.Hook, origin);
            if (kb.lKey.wasPressedThisFrame)
                DesktopPunch(HandSide.Right, PunchType.Uppercut, origin);
        }

        void DesktopPunch(HandSide hand, PunchType punch, Vector3 origin)
        {
            FightGloveVisuals.Instance?.Punch(hand, punch);
            BlockHitDetector.TryDesktopPunch(hand, punch, origin, m_DesktopReach);
        }

        void ReadVrTrigger(XRNode node, HandSide hand, ref bool held)
        {
            UnityEngine.XR.InputDevice device =
                UnityEngine.XR.InputDevices.GetDeviceAtXRNode(node);
            if (!device.isValid)
            {
                held = false;
                return;
            }

            bool down = false;
            if (device.TryGetFeatureValue(UnityEngine.XR.CommonUsages.triggerButton, out bool trigger)
                && trigger)
                down = true;
            else if (device.TryGetFeatureValue(UnityEngine.XR.CommonUsages.trigger, out float amount)
                && amount > 0.75f)
                down = true;

            bool pressed = down && !held;
            held = down;
            if (!pressed)
                return;

            Vector3 origin = PunchOrigin();
            if (device.TryGetFeatureValue(UnityEngine.XR.CommonUsages.devicePosition, out Vector3 pos))
                origin = pos;

            PunchType punch = PunchType.Jab;
            if (device.TryGetFeatureValue(UnityEngine.XR.CommonUsages.deviceVelocity, out Vector3 vel)
                && vel.sqrMagnitude > 0.04f)
                punch = ClassifyVrVelocity(vel);

            FightGloveVisuals.Instance?.Punch(hand, punch);
            BlockHitDetector.TryDesktopPunch(hand, punch, origin, m_VrReach);
        }

        static PunchType ClassifyVrVelocity(Vector3 worldVelocity)
        {
            float mag = worldVelocity.magnitude;
            if (mag < 1e-4f)
                return PunchType.Jab;
            if (worldVelocity.y / mag > 0.45f && worldVelocity.y > 0.35f)
                return PunchType.Uppercut;
            Vector3 flat = worldVelocity;
            flat.y = 0f;
            if (flat.magnitude / mag > 0.4f)
                return PunchType.Hook;
            return PunchType.Jab;
        }

        static Vector3 PunchOrigin()
        {
            Camera cam = Camera.main;
            return cam != null
                ? cam.transform.position + cam.transform.forward * 0.25f
                : Vector3.zero;
        }

        void RetryGloves()
        {
            m_GloveRetry -= Time.unscaledDeltaTime;
            if (m_GloveRetry > 0f)
                return;
            m_GloveRetry = 1.5f;
            SoloBootstrap.InstallKnownRigGloves();
        }
    }
}
