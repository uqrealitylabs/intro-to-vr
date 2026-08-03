using UnityEngine;
using UnityEngine.UI;

namespace IntroToVR.Boxing
{
    /// <summary>White border that draws clockwise around a button while hovered.</summary>
    public class ClockwiseBorderHighlight : MonoBehaviour
    {
        const float k_Thickness = 4f;
        const float k_Speed = 1.35f;

        Image m_Top;
        Image m_Right;
        Image m_Bottom;
        Image m_Left;
        bool m_Active;
        float m_Progress;

        public static ClockwiseBorderHighlight Attach(RectTransform button, Sprite white)
        {
            var go = new GameObject("Clockwise Border", typeof(RectTransform));
            go.transform.SetParent(button, false);
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = new Vector2(-8f, -8f);
            rect.offsetMax = new Vector2(8f, 8f);

            ClockwiseBorderHighlight border = go.AddComponent<ClockwiseBorderHighlight>();
            border.Build(white);
            border.SetActive(false);
            return border;
        }

        void Build(Sprite white)
        {
            m_Top = MakeEdge("Top", white, Image.FillMethod.Horizontal);
            m_Right = MakeEdge("Right", white, Image.FillMethod.Vertical);
            m_Bottom = MakeEdge("Bottom", white, Image.FillMethod.Horizontal);
            m_Left = MakeEdge("Left", white, Image.FillMethod.Vertical);

            Place(m_Top.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -k_Thickness), Vector2.zero);
            Place(m_Right.rectTransform, new Vector2(1f, 0f), new Vector2(1f, 1f), Vector2.zero, new Vector2(k_Thickness, 0f));
            Place(m_Bottom.rectTransform, new Vector2(0f, 0f), new Vector2(1f, 0f), Vector2.zero, new Vector2(0f, k_Thickness));
            Place(m_Left.rectTransform, new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(-k_Thickness, 0f), Vector2.zero);

            // Bottom draws right→left, left draws bottom→top.
            m_Bottom.fillOrigin = (int)Image.OriginHorizontal.Right;
            m_Left.fillOrigin = (int)Image.OriginVertical.Bottom;
            m_Top.fillOrigin = (int)Image.OriginHorizontal.Left;
            m_Right.fillOrigin = (int)Image.OriginVertical.Top;
        }

        Image MakeEdge(string name, Sprite white, Image.FillMethod method)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(transform, false);
            Image image = go.GetComponent<Image>();
            image.sprite = white;
            image.color = Color.white;
            image.type = Image.Type.Filled;
            image.fillMethod = method;
            image.fillAmount = 0f;
            image.raycastTarget = false;
            return image;
        }

        static void Place(
            RectTransform rect, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax)
        {
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.offsetMin = offsetMin;
            rect.offsetMax = offsetMax;
        }

        public void SetActive(bool active)
        {
            m_Active = active;
            if (!active)
            {
                m_Progress = 0f;
                ApplyProgress(0f);
            }

            gameObject.SetActive(true);
        }

        void Update()
        {
            if (!m_Active)
                return;
            m_Progress = (m_Progress + Time.unscaledDeltaTime * k_Speed) % 1.15f;
            ApplyProgress(Mathf.Clamp01(m_Progress));
        }

        void ApplyProgress(float p)
        {
            // Full loop: top → right → bottom → left.
            float seg = p * 4f;
            m_Top.fillAmount = Mathf.Clamp01(seg);
            m_Right.fillAmount = Mathf.Clamp01(seg - 1f);
            m_Bottom.fillAmount = Mathf.Clamp01(seg - 2f);
            m_Left.fillAmount = Mathf.Clamp01(seg - 3f);
        }
    }
}
