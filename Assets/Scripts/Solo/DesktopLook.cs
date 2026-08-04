using UnityEngine;
using UnityEngine.InputSystem;

namespace IntroToVR.Boxing
{
    /// <summary>Mouse look for desktop 360° viewing in Solo / Multiplayer.</summary>
    public sealed class DesktopLook : MonoBehaviour
    {
        [SerializeField] float m_Sensitivity = 0.12f;
        [SerializeField] float m_MinPitch = -85f;
        [SerializeField] float m_MaxPitch = 85f;

        float m_Yaw;
        float m_Pitch;
        bool m_Locked;

        public static DesktopLook Attach(Camera camera)
        {
            if (camera == null)
                return null;
            DesktopLook look = camera.GetComponent<DesktopLook>()
                ?? camera.gameObject.AddComponent<DesktopLook>();
            Vector3 euler = camera.transform.eulerAngles;
            look.m_Yaw = euler.y;
            look.m_Pitch = euler.x > 180f ? euler.x - 360f : euler.x;
            return look;
        }

        public void SetLocked(bool locked) => m_Locked = locked;

        void Update()
        {
            if (m_Locked || Time.timeScale <= 0f)
                return;

            Mouse mouse = Mouse.current;
            if (mouse == null)
                return;

            // Hold right mouse, or left when not over UI-heavy menus.
            bool aiming = mouse.rightButton.isPressed
                || (mouse.leftButton.isPressed && !mouse.rightButton.isPressed);
            if (!aiming)
                return;

            Vector2 delta = mouse.delta.ReadValue();
            m_Yaw += delta.x * m_Sensitivity;
            m_Pitch = Mathf.Clamp(m_Pitch - delta.y * m_Sensitivity, m_MinPitch, m_MaxPitch);
            transform.rotation = Quaternion.Euler(m_Pitch, m_Yaw, 0f);
        }
    }
}
