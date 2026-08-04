using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace IntroToVR.Boxing
{
    /// <summary>Shared liquid-glass + neon HUD helpers for Solo (no StartMenu asmdef ref).</summary>
    public static class SoloGlassUi
    {
        public static readonly Color NeonRed = new(1f, 0.18f, 0.32f, 1f);
        public static readonly Color NeonBlue = new(0.25f, 0.75f, 1f, 1f);
        public static readonly Color GlassDark = new(0.08f, 0.09f, 0.12f, 0.86f);
        public static readonly Color PauseGrey = new(0.42f, 0.43f, 0.46f, 0.9f);
        public static readonly Color ButtonDark = new(0.1f, 0.11f, 0.14f, 0.94f);

        static Sprite s_Panel;
        static Sprite s_Pill;

        public static Sprite RoundedPanel()
        {
            if (s_Panel != null)
                return s_Panel;
            s_Panel = BuildRounded(128, 128, 36f, 18);
            return s_Panel;
        }

        public static Sprite Pill()
        {
            if (s_Pill != null)
                return s_Pill;
            s_Pill = BuildRounded(128, 64, 32f, 16);
            return s_Pill;
        }

        public static RectTransform BuildPanel(
            Transform parent, string name, Vector2 size, Color rimNeon, Color? fill = null)
        {
            Sprite panel = RoundedPanel();
            var root = new GameObject(name, typeof(RectTransform));
            root.transform.SetParent(parent, false);
            RectTransform rt = root.GetComponent<RectTransform>();
            rt.sizeDelta = size;

            AddSliced(rt, "Glass Shadow", panel, new Color(0f, 0f, 0f, 0.4f),
                new Vector2(-6f, -10f), new Vector2(6f, 2f));
            AddSliced(rt, "Glass Rim", panel, new Color(rimNeon.r, rimNeon.g, rimNeon.b, 0.4f),
                Vector2.zero, Vector2.zero);
            AddSliced(rt, "Glass Fill", panel, fill ?? GlassDark, new Vector2(3f, 3f),
                new Vector2(-3f, -3f));
            return rt;
        }

        public static TMP_Text StyleNeon(TMP_Text tmp, string text, float size, Color neon, float tracking)
        {
            tmp.text = text;
            tmp.fontSize = size;
            tmp.fontStyle = FontStyles.Bold;
            tmp.color = Color.white;
            tmp.characterSpacing = tracking;
            if (tmp.font != null)
            {
                tmp.outlineWidth = 0.28f;
                tmp.outlineColor = neon;
            }

            tmp.enableVertexGradient = true;
            tmp.colorGradient = new VertexGradient(
                Color.white, Color.white,
                Color.Lerp(neon, Color.white, 0.35f), Color.Lerp(neon, Color.white, 0.35f));
            return tmp;
        }

        public static Button CreateNeonButton(
            Transform parent, string name, string label, Vector2 anchored, float width,
            Color neon, UnityEngine.Events.UnityAction onClick)
        {
            Sprite pill = Pill();
            var glowGo = new GameObject(name + " Glow", typeof(RectTransform), typeof(Image));
            glowGo.transform.SetParent(parent, false);
            Image glow = glowGo.GetComponent<Image>();
            glow.sprite = pill;
            glow.type = Image.Type.Sliced;
            glow.color = new Color(neon.r, neon.g, neon.b, 0.2f);
            glow.raycastTarget = false;
            RectTransform glowRt = glow.rectTransform;
            glowRt.anchorMin = glowRt.anchorMax = new Vector2(0.5f, 0.5f);
            glowRt.sizeDelta = new Vector2(width + 18f, 74f);
            glowRt.anchoredPosition = anchored + new Vector2(0f, -4f);

            var buttonGo = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            buttonGo.transform.SetParent(parent, false);
            RectTransform buttonRt = buttonGo.GetComponent<RectTransform>();
            buttonRt.anchorMin = buttonRt.anchorMax = new Vector2(0.5f, 0.5f);
            buttonRt.sizeDelta = new Vector2(width, 64f);
            buttonRt.anchoredPosition = anchored;

            Image shell = buttonGo.GetComponent<Image>();
            shell.sprite = pill;
            shell.type = Image.Type.Sliced;
            Color face = Color.Lerp(ButtonDark, neon, 0.4f);
            shell.color = new Color(face.r, face.g, face.b, 0.96f);

            Button button = buttonGo.GetComponent<Button>();
            button.onClick.AddListener(onClick);
            ColorBlock colors = button.colors;
            colors.highlightedColor = Color.Lerp(shell.color, neon, 0.55f);
            colors.selectedColor = colors.highlightedColor;
            colors.pressedColor = Color.Lerp(shell.color, neon, 0.75f);
            colors.fadeDuration = 0.08f;
            button.colors = colors;

            var hover = buttonGo.AddComponent<NeonHoverGlow>();
            hover.Configure(glow, shell, neon);

            TMP_Text text = CreateLabel(buttonGo.transform, "Label", 26f);
            StyleNeon(text, label, 26f, neon, 4f);
            Stretch(text.rectTransform);
            text.alignment = TextAlignmentOptions.Center;
            text.raycastTarget = false;
            return button;
        }

        public static TMP_Text CreateLabel(Transform parent, string name, float size)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
            go.transform.SetParent(parent, false);
            TextMeshProUGUI tmp = go.GetComponent<TextMeshProUGUI>();
            tmp.fontSize = size;
            tmp.color = Color.white;
            return tmp;
        }

        public static Image AddSliced(
            Transform parent, string name, Sprite sprite, Color color, Vector2 min, Vector2 max)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            Image image = go.GetComponent<Image>();
            image.sprite = sprite;
            image.type = Image.Type.Sliced;
            image.color = color;
            image.raycastTarget = false;
            Stretch(image.rectTransform, min, max);
            return image;
        }

        public static void Stretch(RectTransform rt) => Stretch(rt, Vector2.zero, Vector2.zero);

        public static void Stretch(RectTransform rt, Vector2 min, Vector2 max)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.offsetMin = min;
            rt.offsetMax = max;
        }

        static Sprite BuildRounded(int width, int height, float radius, int border)
        {
            var tex = new Texture2D(width, height, TextureFormat.RGBA32, false)
            {
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear,
            };
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    float ax = Mathf.Min(x + 0.5f, width - (x + 0.5f));
                    float ay = Mathf.Min(y + 0.5f, height - (y + 0.5f));
                    float alpha = 1f;
                    if (ax < radius && ay < radius)
                    {
                        float dx = radius - ax;
                        float dy = radius - ay;
                        float dist = Mathf.Sqrt(dx * dx + dy * dy);
                        alpha = Mathf.Clamp01(1f - (dist - radius + 1.25f) / 1.25f);
                    }

                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                }
            }

            tex.Apply(false, true);
            return Sprite.Create(
                tex, new Rect(0, 0, width, height), new Vector2(0.5f, 0.5f), 100f, 0,
                SpriteMeshType.FullRect, new Vector4(border, border, border, border));
        }

        sealed class NeonHoverGlow : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
        {
            Image m_Glow;
            Image m_Shell;
            Color m_Neon;
            Color m_ShellIdle;
            bool m_Hover;

            public void Configure(Image glow, Image shell, Color neon)
            {
                m_Glow = glow;
                m_Shell = shell;
                m_Neon = neon;
                m_ShellIdle = shell.color;
            }

            public void OnPointerEnter(PointerEventData eventData) => m_Hover = true;

            public void OnPointerExit(PointerEventData eventData) => m_Hover = false;

            void Update()
            {
                if (m_Glow == null || m_Shell == null)
                    return;
                float pulse = m_Hover ? 0.55f + 0.25f * Mathf.Sin(Time.unscaledTime * 8f) : 0.2f;
                m_Glow.color = new Color(m_Neon.r, m_Neon.g, m_Neon.b, pulse);
                m_Shell.color = m_Hover
                    ? Color.Lerp(m_ShellIdle, m_Neon, 0.5f)
                    : m_ShellIdle;
            }
        }
    }
}
