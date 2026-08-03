using AiryUI;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace IntroToVR.Boxing
{
    /// <summary>Thin wrapper: Airy scale-bounce on the liquid-glass panel.</summary>
    public class AiryMenuAnimator : MonoBehaviour
    {
        AnimatedElement m_Airy;

        public void Bind(RectTransform panel)
        {
            m_Airy = panel.GetComponent<AnimatedElement>();
            if (m_Airy == null)
                m_Airy = panel.gameObject.AddComponent<AnimatedElement>();

            m_Airy.animateOnEnable = true;
            m_Airy.showAnimationType = AnimationType.Scale;
            m_Airy.hideAnimationType = AnimationType.Scale;
            m_Airy.addBounciness = true;
            m_Airy.bouncinessPower = 0.1f;
            m_Airy.bouncinessDuration = 0.1f;
            m_Airy.animationShowDuration = 0.32f;
            m_Airy.animationHideDuration = 0.18f;
            m_Airy.showTimeMode = TimeMode.NotTimeScaleDependent;
            m_Airy.hideTimeMode = TimeMode.NotTimeScaleDependent;
            m_Airy.ShowElement();
        }

        public void Pulse()
        {
            if (m_Airy == null)
                return;
            m_Airy.ShowElement();
        }
    }
}
