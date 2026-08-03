using UnityEngine;
using UnityEngine.UI;

namespace IntroToVR.Boxing
{
    /// <summary>Makes glass pills feel punchable — press-in on hover/click.</summary>
    public class PunchableGlassButton : MonoBehaviour
    {
        RectTransform m_Rect;
        Vector3 m_RestScale = Vector3.one;
        float m_Punch;

        public static PunchableGlassButton Attach(RectTransform button)
        {
            PunchableGlassButton punch = button.gameObject.AddComponent<PunchableGlassButton>();
            punch.m_Rect = button;
            punch.m_RestScale = button.localScale;
            return punch;
        }

        public void SetHighlighted(bool highlighted)
        {
            // Idle hover sits slightly proud; unhovered returns flat.
            m_Punch = highlighted ? -0.04f : 0f;
        }

        public void PulsePunch()
        {
            m_Punch = 0.12f;
        }

        void Update()
        {
            float dt = Time.unscaledDeltaTime;
            m_Punch = Mathf.MoveTowards(m_Punch, 0f, dt * 1.8f);
            float press = Mathf.Clamp01(m_Punch);
            // Squash into the glass like a physical pad.
            Vector3 scale = m_RestScale;
            scale.x *= 1f + (m_Punch < 0f ? 0.03f : -press * 0.06f);
            scale.y *= 1f + (m_Punch < 0f ? 0.04f : -press * 0.18f);
            scale.z = 1f;
            m_Rect.localScale = Vector3.Lerp(m_Rect.localScale, scale, 1f - Mathf.Exp(-dt * 18f));
        }
    }
}
