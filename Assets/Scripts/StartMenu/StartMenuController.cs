using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.XR;

namespace IntroToVR.Boxing
{
    /// <summary>
    /// Liquid-glass title menu over Creed Rooftop.
    /// Solo = bag practice @1×; Multi = slow-mo fight @0.5×. Confirm loads Solo/Multiplayer.
    /// </summary>
    public class StartMenuController : MonoBehaviour
    {
        public const string SoloSceneName = "Solo";
        public const string MultiplayerSceneName = "Multiplayer";

        const float k_MouseSwipePixels = 80f;
        const float k_StickSwipe = 0.65f;
        const float k_MultiTimeScale = 0.5f;

        static readonly List<XRDisplaySubsystem> s_XrDisplays = new();
        static Sprite s_WhiteSprite;
        static Sprite s_NoiseSprite;

        readonly ModeCarousel m_Carousel = new(GameMode.SinglePlayer, GameMode.LocalChallenge);

        Transform m_Head;
        JudgeDofRig m_Judge;
        GameObject m_Environment;
        GameObject m_SoloStaging;
        GameObject m_MultiStaging;
        MannequinActor m_SoloDummy;
        RectTransform m_Panel;
        RectTransform m_StartButton;
        Canvas m_Canvas;
        TMP_Text m_ModeLabel;
        TMP_Text m_DetailLabel;
        TMP_Text m_HintLabel;
        Image m_GlassFill;
        Image m_GlassBorder;
        Image m_StartImage;
        Image m_StartGlow;
        AiryMenuAnimator m_Airy;
        Vector2 m_DragStart;
        bool m_Dragging;
        bool m_StickLatched;
        bool m_XrConfirmHeld;
        bool m_Started;
        bool m_Hovering;

        public void Configure(Transform head) => m_Head = head;

        void Start()
        {
            if (m_Head == null && Camera.main != null)
                m_Head = Camera.main.transform;

            AudioClip punch = Resources.Load<AudioClip>("StartMenu/punch");
            m_Environment = StartEnvironmentFactory.Create(transform);
            m_Judge = JudgeDofRig.Create(transform, Camera.main);
            m_Judge.BindToGym(m_Environment);
            BuildStaging(punch);
            BuildUi();
            ApplyMode(instant: true);
            m_XrConfirmHeld = IsNodeButtonPressed(XRNode.RightHand)
                || IsNodeButtonPressed(XRNode.LeftHand);
        }

        void OnDisable() => Time.timeScale = 1f;

        void Update()
        {
            if (m_Started)
                return;

            ReadKeyboard();
            ReadMouseGesture();
            ReadXrStick();
            UpdateHoverHighlight();

            if (ReadConfirm())
                Confirm();
        }

        void BuildStaging(AudioClip punch)
        {
            const float ringY = 0.15f;

            m_SoloStaging = new GameObject("Staging Solo Bag Practice");
            m_SoloStaging.transform.SetParent(transform, false);
            Vector3 soloFeet = new(-1.8f, ringY, 0.6f);
            m_SoloDummy = MannequinActor.Create(
                m_SoloStaging.transform, "Solo Mannequin", soloFeet,
                Color.white, new Color(1f, 0.28f, 0.32f), punch);
            m_SoloDummy.transform.rotation = Quaternion.Euler(0f, 25f, 0f);
            m_SoloDummy.Play(SuperhotMannequin.Clip.PunchBox);
            CreateHeavyBag(m_SoloStaging.transform, soloFeet + new Vector3(0.85f, 0f, 0.55f));

            m_MultiStaging = new GameObject("Staging Multi SlowMo Fight");
            m_MultiStaging.transform.SetParent(transform, false);
            Color blue = new(0.55f, 0.72f, 1f);
            Color red = new(1f, 0.55f, 0.58f);
            MannequinActor blueDummy = MannequinActor.Create(
                m_MultiStaging.transform, "Blue Mannequin", new Vector3(-0.85f, ringY, 0.4f),
                blue, new Color(0.2f, 0.5f, 1f), punch);
            MannequinActor redDummy = MannequinActor.Create(
                m_MultiStaging.transform, "Red Mannequin", new Vector3(0.85f, ringY, 0.4f),
                red, new Color(1f, 0.22f, 0.3f), punch);
            blueDummy.transform.LookAt(redDummy.transform.position + Vector3.up * 1.2f);
            redDummy.transform.LookAt(blueDummy.transform.position + Vector3.up * 1.2f);
            blueDummy.Play(SuperhotMannequin.Clip.FacePunch);
            redDummy.Play(SuperhotMannequin.Clip.FacePunch);
        }

        static void CreateHeavyBag(Transform parent, Vector3 feet)
        {
            var mount = GameObject.CreatePrimitive(PrimitiveType.Cube);
            mount.name = "Heavy Bag Mount";
            mount.transform.SetParent(parent, false);
            mount.transform.position = feet + new Vector3(0f, 2.4f, 0f);
            mount.transform.localScale = new Vector3(0.4f, 0.12f, 0.4f);
            Object.Destroy(mount.GetComponent<Collider>());

            var bag = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            bag.name = "Heavy Bag";
            bag.transform.SetParent(parent, false);
            bag.transform.position = feet + new Vector3(0f, 1.3f, 0f);
            bag.transform.localScale = new Vector3(0.55f, 0.9f, 0.55f);
            Object.Destroy(bag.GetComponent<Collider>());

            Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            var mat = new Material(shader);
            Color leather = new(0.42f, 0.08f, 0.1f);
            if (mat.HasProperty("_BaseColor"))
                mat.SetColor("_BaseColor", leather);
            else
                mat.color = leather;
            bag.GetComponent<Renderer>().sharedMaterial = mat;
            mount.GetComponent<Renderer>().sharedMaterial = mat;
        }

        void BuildUi()
        {
            var canvasObject = new GameObject(
                "Start UI", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasObject.transform.SetParent(transform, false);
            m_Canvas = canvasObject.GetComponent<Canvas>();
            m_Canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            m_Canvas.sortingOrder = 100;
            CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);

            Sprite white = WhiteSprite();
            Sprite noise = NoiseSprite();

            var panelGo = new GameObject("Liquid Glass Panel", typeof(RectTransform), typeof(CanvasGroup));
            panelGo.transform.SetParent(canvasObject.transform, false);
            m_Panel = panelGo.GetComponent<RectTransform>();
            m_Panel.anchorMin = m_Panel.anchorMax = new Vector2(0.5f, 0.5f);
            m_Panel.sizeDelta = new Vector2(720f, 460f);
            m_Panel.anchoredPosition = new Vector2(0f, -90f);

            // Frosted layers: deep glass + noise sheen + neon border.
            m_GlassFill = AddImage(m_Panel, "Glass Fill", white, new Color(0.08f, 0.12f, 0.2f, 0.55f));
            Stretch(m_GlassFill.rectTransform);

            Image sheen = AddImage(m_Panel, "Glass Sheen", noise, new Color(1f, 1f, 1f, 0.07f));
            Stretch(sheen.rectTransform);

            m_GlassBorder = AddImage(m_Panel, "Glass Border", white, new Color(0.4f, 0.95f, 1f, 0.55f));
            RectTransform borderRect = m_GlassBorder.rectTransform;
            Stretch(borderRect);
            borderRect.offsetMin = new Vector2(-3f, -3f);
            borderRect.offsetMax = new Vector2(3f, 3f);
            m_GlassBorder.transform.SetAsFirstSibling();

            Image inner = AddImage(m_Panel, "Inner Plate", white, new Color(1f, 1f, 1f, 0.04f));
            RectTransform innerRect = inner.rectTransform;
            Stretch(innerRect);
            innerRect.offsetMin = new Vector2(14f, 14f);
            innerRect.offsetMax = new Vector2(-14f, -14f);

            m_Airy = panelGo.AddComponent<AiryMenuAnimator>();
            m_Airy.Bind(m_Panel);

            CreateLabel(m_Panel, "Eyebrow", "INTRO TO VR", 18f, new Vector2(0f, 175f), out TMP_Text eyebrow);
            eyebrow.color = new Color(0.7f, 0.95f, 1f, 0.85f);
            eyebrow.characterSpacing = 8f;

            CreateLabel(m_Panel, "Mode", "SOLO", 64f, new Vector2(0f, 95f), out m_ModeLabel);
            m_ModeLabel.fontStyle = FontStyles.Bold;

            CreateLabel(m_Panel, "Detail", string.Empty, 22f, new Vector2(0f, 25f), out m_DetailLabel);
            m_DetailLabel.color = new Color(0.85f, 0.92f, 1f, 0.9f);

            CreateLabel(m_Panel, "Hint", string.Empty, 18f, new Vector2(0f, -35f), out m_HintLabel);
            m_HintLabel.color = new Color(0.75f, 0.82f, 0.95f, 0.75f);

            CreateLabel(m_Panel, "Swipe", "‹  swipe  ›", 20f, new Vector2(0f, -80f), out TMP_Text swipe);
            swipe.color = new Color(1f, 1f, 1f, 0.45f);

            // Glow behind START.
            var glowGo = new GameObject("Start Glow", typeof(RectTransform), typeof(Image));
            glowGo.transform.SetParent(m_Panel, false);
            m_StartGlow = glowGo.GetComponent<Image>();
            m_StartGlow.sprite = white;
            m_StartGlow.color = new Color(1f, 0.35f, 0.5f, 0.25f);
            RectTransform glowRect = m_StartGlow.rectTransform;
            glowRect.anchorMin = glowRect.anchorMax = new Vector2(0.5f, 0.5f);
            glowRect.sizeDelta = new Vector2(340f, 100f);
            glowRect.anchoredPosition = new Vector2(0f, -155f);

            GameObject button = new GameObject("Start Button", typeof(RectTransform), typeof(Image));
            button.transform.SetParent(m_Panel, false);
            m_StartButton = button.GetComponent<RectTransform>();
            m_StartButton.anchorMin = m_StartButton.anchorMax = new Vector2(0.5f, 0.5f);
            m_StartButton.sizeDelta = new Vector2(300f, 78f);
            m_StartButton.anchoredPosition = new Vector2(0f, -155f);
            m_StartImage = button.GetComponent<Image>();
            m_StartImage.sprite = white;
            m_StartImage.color = new Color(1f, 0.3f, 0.45f, 0.85f);

            var labelGo = new GameObject("Start Label", typeof(RectTransform), typeof(TextMeshProUGUI));
            labelGo.transform.SetParent(button.transform, false);
            TextMeshProUGUI startLabel = labelGo.GetComponent<TextMeshProUGUI>();
            startLabel.text = "START";
            startLabel.fontSize = 36f;
            startLabel.fontStyle = FontStyles.Bold;
            startLabel.alignment = TextAlignmentOptions.Center;
            startLabel.color = Color.white;
            Stretch(startLabel.rectTransform);
        }

        void ApplyMode(bool instant)
        {
            bool solo = m_Carousel.Selected == GameMode.SinglePlayer;
            if (m_SoloStaging != null)
                m_SoloStaging.SetActive(solo);
            if (m_MultiStaging != null)
                m_MultiStaging.SetActive(!solo);
            if (m_Judge != null)
                m_Judge.SetSolo(solo);

            // Multi fight runs at 0.5×; UI uses unscaled time via Airy TimeMode + Input System.
            Time.timeScale = solo ? 1f : k_MultiTimeScale;

            if (solo && m_SoloDummy != null)
                m_SoloDummy.Play(SuperhotMannequin.Clip.PunchBox);

            Color accent = solo
                ? new Color(1f, 0.35f, 0.5f, 1f)
                : new Color(0.25f, 0.95f, 1f, 1f);

            if (m_ModeLabel != null)
            {
                m_ModeLabel.text = solo ? "SOLO" : "MULTIPLAYER";
                m_ModeLabel.color = accent;
            }

            if (m_DetailLabel != null)
            {
                m_DetailLabel.text = solo
                    ? "Practice punching the bag on the rooftop"
                    : "Two boxers in a slow-motion fight · 0.5×";
            }

            if (m_HintLabel != null)
            {
                m_HintLabel.text = IsXrRunning()
                    ? "Stick ← → · Trigger to play"
                    : "Swipe / ← → · Click or Space to play";
            }

            if (m_GlassBorder != null)
                m_GlassBorder.color = new Color(accent.r, accent.g, accent.b, 0.55f);
            if (m_StartImage != null)
                m_StartImage.color = new Color(accent.r, accent.g, accent.b, 0.88f);
            if (m_StartGlow != null)
                m_StartGlow.color = new Color(accent.r, accent.g, accent.b, 0.28f);

            if (!instant)
                m_Airy?.Pulse();
        }

        void UpdateHoverHighlight()
        {
            m_Hovering = IsHoveringStartButton();
            if (m_StartButton != null)
                m_StartButton.localScale = Vector3.one * (m_Hovering ? 1.08f : 1f);
            if (m_StartGlow != null)
                m_StartGlow.rectTransform.localScale = Vector3.one * (m_Hovering ? 1.12f : 1f);
        }

        bool IsHoveringStartButton()
        {
            if (m_StartButton == null)
                return false;

            Vector2 screen;
            if (Mouse.current != null)
                screen = Mouse.current.position.ReadValue();
            else if (m_Judge != null && m_Judge.ActiveCamera != null)
                screen = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
            else
                return false;

            return RectTransformUtility.RectangleContainsScreenPoint(m_StartButton, screen, null);
        }

        void ReadKeyboard()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null)
                return;
            if (keyboard.leftArrowKey.wasPressedThisFrame)
                Swipe(-1);
            else if (keyboard.rightArrowKey.wasPressedThisFrame)
                Swipe(1);
        }

        void ReadMouseGesture()
        {
            Mouse mouse = Mouse.current;
            if (mouse == null)
                return;
            if (mouse.leftButton.wasPressedThisFrame)
            {
                m_Dragging = true;
                m_DragStart = mouse.position.ReadValue();
            }

            if (!m_Dragging || !mouse.leftButton.wasReleasedThisFrame)
                return;

            m_Dragging = false;
            float deltaX = mouse.position.ReadValue().x - m_DragStart.x;
            if (Mathf.Abs(deltaX) >= k_MouseSwipePixels)
            {
                Swipe(deltaX < 0f ? 1 : -1);
                return;
            }

            if (m_Hovering)
                Confirm();
        }

        void ReadXrStick()
        {
            if (!TryReadStick(out Vector2 stick))
                return;
            if (Mathf.Abs(stick.x) < 0.35f)
            {
                m_StickLatched = false;
                return;
            }

            if (m_StickLatched)
                return;
            if (stick.x <= -k_StickSwipe)
            {
                Swipe(1);
                m_StickLatched = true;
            }
            else if (stick.x >= k_StickSwipe)
            {
                Swipe(-1);
                m_StickLatched = true;
            }
        }

        static bool TryReadStick(out Vector2 stick)
        {
            stick = Vector2.zero;
            if (ReadNodeStick(XRNode.RightHand, out stick))
                return true;
            return ReadNodeStick(XRNode.LeftHand, out stick);
        }

        static bool ReadNodeStick(XRNode node, out Vector2 stick)
        {
            stick = Vector2.zero;
            UnityEngine.XR.InputDevice device = InputDevices.GetDeviceAtXRNode(node);
            return device.isValid
                && device.TryGetFeatureValue(UnityEngine.XR.CommonUsages.primary2DAxis, out stick);
        }

        bool ReadConfirm()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null &&
                (keyboard.spaceKey.wasPressedThisFrame || keyboard.enterKey.wasPressedThisFrame))
                return true;

            bool xrDown = IsNodeButtonPressed(XRNode.RightHand) || IsNodeButtonPressed(XRNode.LeftHand);
            bool xrPressed = xrDown && !m_XrConfirmHeld;
            m_XrConfirmHeld = xrDown;
            return xrPressed;
        }

        static bool IsNodeButtonPressed(XRNode node)
        {
            UnityEngine.XR.InputDevice device = InputDevices.GetDeviceAtXRNode(node);
            if (!device.isValid)
                return false;
            if (device.TryGetFeatureValue(UnityEngine.XR.CommonUsages.triggerButton, out bool trigger)
                && trigger)
                return true;
            return device.TryGetFeatureValue(UnityEngine.XR.CommonUsages.primaryButton, out bool primary)
                && primary;
        }

        void Swipe(int direction)
        {
            m_Carousel.Move(direction);
            ApplyMode(instant: false);
        }

        void Confirm()
        {
            if (m_Started)
                return;

            m_Started = true;
            Time.timeScale = 1f;
            PlayerPrefs.SetInt(SessionDescriptor.ModePrefsKey, (int)m_Carousel.Selected);
            PlayerPrefs.Save();
            string scene = m_Carousel.Selected == GameMode.SinglePlayer
                ? SoloSceneName
                : MultiplayerSceneName;
            SceneManager.LoadScene(scene);
        }

        static bool IsXrRunning()
        {
            s_XrDisplays.Clear();
            SubsystemManager.GetSubsystems(s_XrDisplays);
            foreach (XRDisplaySubsystem display in s_XrDisplays)
            {
                if (display.running)
                    return true;
            }

            return false;
        }

        static Image AddImage(Transform parent, string name, Sprite sprite, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            Image image = go.GetComponent<Image>();
            image.sprite = sprite;
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        static Sprite WhiteSprite()
        {
            if (s_WhiteSprite != null)
                return s_WhiteSprite;
            var tex = new Texture2D(4, 4, TextureFormat.RGBA32, false);
            Color[] pixels = new Color[16];
            for (int i = 0; i < pixels.Length; i++)
                pixels[i] = Color.white;
            tex.SetPixels(pixels);
            tex.Apply(false, true);
            s_WhiteSprite = Sprite.Create(tex, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f), 100f);
            return s_WhiteSprite;
        }

        static Sprite NoiseSprite()
        {
            if (s_NoiseSprite != null)
                return s_NoiseSprite;
            const int size = 64;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Repeat,
            };
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float n = Mathf.PerlinNoise(x * 0.35f, y * 0.35f);
                    tex.SetPixel(x, y, new Color(n, n, n, 1f));
                }
            }

            tex.Apply(false, true);
            s_NoiseSprite = Sprite.Create(
                tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
            return s_NoiseSprite;
        }

        static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        static void CreateLabel(
            Transform parent, string name, string text, float size, Vector2 anchored, out TMP_Text label)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
            go.transform.SetParent(parent, false);
            TextMeshProUGUI tmp = go.GetComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = size;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = Color.white;
            RectTransform rect = tmp.rectTransform;
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = anchored;
            rect.sizeDelta = new Vector2(660f, 80f);
            label = tmp;
        }
    }
}
