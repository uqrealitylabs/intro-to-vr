using UnityEngine;
using UnityEngine.UI;

namespace IntroToVR.Boxing
{
    /// <summary>
    /// Red vignette when boxes clip you. Soft pulse on each life lost.
    /// After three hits (zero lives) the world stays blood red and you look properly hurt.
    /// </summary>
    public sealed class InjuryFeedback : MonoBehaviour
    {
        public static InjuryFeedback Instance { get; private set; }

        Image m_Veil;
        float m_Pulse;
        float m_BaseAlpha;
        bool m_KnockedOut;

        public static InjuryFeedback Create(Transform parent)
        {
            var go = new GameObject(
                "Injury Overlay",
                typeof(Canvas),
                typeof(CanvasScaler),
                typeof(GraphicRaycaster),
                typeof(InjuryFeedback));
            go.transform.SetParent(parent, false);

            Canvas canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 80;

            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);

            InjuryFeedback feedback = go.GetComponent<InjuryFeedback>();
            feedback.BuildVeil();
            return feedback;
        }

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(this);
                return;
            }

            Instance = this;
        }

        void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }

        void BuildVeil()
        {
            var veilGo = new GameObject("Hurt Veil", typeof(RectTransform), typeof(Image));
            veilGo.transform.SetParent(transform, false);
            RectTransform rect = veilGo.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            m_Veil = veilGo.GetComponent<Image>();
            m_Veil.raycastTarget = false;
            m_Veil.color = new Color(0.55f, 0.02f, 0.05f, 0f);
        }

        void Update()
        {
            if (m_Veil == null)
                return;

            if (m_Pulse > 0f)
                m_Pulse = Mathf.Max(0f, m_Pulse - Time.unscaledDeltaTime * 1.6f);

            float alpha = m_BaseAlpha + m_Pulse * 0.45f;
            if (m_KnockedOut)
                alpha = Mathf.Max(alpha, 0.62f + 0.08f * Mathf.Sin(Time.unscaledTime * 3.5f));

            Color c = m_Veil.color;
            c.a = Mathf.Clamp01(alpha);
            // Deeper crimson as you get more hurt.
            c.r = Mathf.Lerp(0.45f, 0.75f, m_BaseAlpha / 0.55f);
            m_Veil.color = c;
        }

        /// <summary>
        /// livesRemaining is 2 after first clip, 1 after second, 0 after the third KO hit.
        /// </summary>
        public void OnLifeLost(int livesRemaining)
        {
            m_Pulse = 1f;
            int taken = Mathf.Max(0, ScoreState.DefaultLives - livesRemaining);
            m_BaseAlpha = taken switch
            {
                0 => 0f,
                1 => 0.16f,
                2 => 0.34f,
                _ => 0.55f,
            };
            m_KnockedOut = livesRemaining <= 0;
        }

        public void ResetVisual()
        {
            m_Pulse = 0f;
            m_BaseAlpha = 0f;
            m_KnockedOut = false;
            if (m_Veil != null)
            {
                Color c = m_Veil.color;
                c.a = 0f;
                m_Veil.color = c;
            }
        }
    }
}
