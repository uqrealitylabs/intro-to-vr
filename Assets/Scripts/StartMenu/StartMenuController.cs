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

        static Sprite s_WhiteSprite;

        readonly ModeCarousel m_Carousel = new(GameMode.SinglePlayer, GameMode.LocalChallenge);

        Transform m_Head;
        JudgeDofRig m_Judge;
        GameObject m_Environment;
        GameObject m_SoloStaging;
        GameObject m_MultiStaging;
        MannequinActor m_SoloDummy;
        RectTransform m_Panel;
        RectTransform m_StartButton;
        RectTransform m_SettingsButton;
        RectTransform m_SettingsSheet;
        Canvas m_Canvas;
        TMP_Text m_ModeLabel;
        TMP_Text m_DetailLabel;
        TMP_Text m_SwipeLabel;
        Image m_GlassFill;
        Image m_GlassBorder;
        Image m_StartImage;
        Image m_SettingsImage;
        Image m_StartGlow;
        Image m_SettingsGlow;
        ClockwiseBorderHighlight m_StartBorder;
        ClockwiseBorderHighlight m_SettingsBorder;
        ClockwiseBorderHighlight m_QuitBorder;
        PunchableGlassButton m_StartPunch;
        PunchableGlassButton m_SettingsPunch;
        PunchableGlassButton m_QuitPunch;
        AiryMenuAnimator m_Airy;
        Vector2 m_DragStart;
        bool m_Dragging;
        bool m_StickLatched;
        bool m_XrConfirmHeld;
        bool m_Started;
        bool m_SettingsOpen;
        int m_HoverButton; // 0 none, 1 start, 2 settings, 3 quit

        public void Configure(Transform head) => m_Head = head;

        void Start()
        {
            if (m_Head == null && Camera.main != null)
                m_Head = Camera.main.transform;

            AudioClip punch = Resources.Load<AudioClip>("StartMenu/punch");
            m_Environment = StartEnvironmentFactory.Create(transform);
            CreedMaterialPolish.Apply(m_Environment);
            LedFixtureDressing.Apply(m_Environment);
            m_Judge = JudgeDofRig.Create(transform, Camera.main);
            m_Judge.BindToGym(m_Environment);
            GymAtmosphere atmosphere = FindAnyObjectByType<GymAtmosphere>();
            if (atmosphere != null)
                atmosphere.BindToEnvironment(m_Environment);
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
            {
                if (m_SettingsOpen)
                    CloseSettings();
                else
                    Confirm();
            }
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
            Sprite rounded = LiquidGlassSprites.RoundedPanel();
            Sprite pill = LiquidGlassSprites.Pill();
            Camera blurSource = m_Judge != null ? m_Judge.ActiveCamera : Camera.main;

            var panelGo = new GameObject("Liquid Glass Panel", typeof(RectTransform), typeof(CanvasGroup));
            panelGo.transform.SetParent(canvasObject.transform, false);
            m_Panel = panelGo.GetComponent<RectTransform>();
            m_Panel.anchorMin = m_Panel.anchorMax = new Vector2(0.5f, 0.5f);
            m_Panel.sizeDelta = new Vector2(920f, 560f);
            m_Panel.anchoredPosition = new Vector2(0f, -70f);

            MenuSceneBlur.Create(m_Panel, rounded, blurSource);
            BuildLiquidGlassShell(m_Panel, rounded, out m_GlassFill, out m_GlassBorder);

            m_Airy = panelGo.AddComponent<AiryMenuAnimator>();
            m_Airy.Bind(m_Panel);

            CreateFightLabel(
                m_Panel, "Eyebrow", "INTRO TO VR", 20f, new Vector2(0f, 210f), out TMP_Text eyebrow,
                840f, new Color(1f, 0.85f, 0.2f), 14f);
            CreateFightLabel(
                m_Panel, "Mode", "SOLO", 92f, new Vector2(0f, 115f), out m_ModeLabel,
                840f, new Color(1f, 0.2f, 0.45f), 18f);
            CreateFightLabel(
                m_Panel, "Detail", string.Empty, 28f, new Vector2(0f, 30f), out m_DetailLabel,
                840f, new Color(0.95f, 0.95f, 0.98f), 6f);
            CreateFightLabel(
                m_Panel, "Swipe", "< SWIPE >", 22f, new Vector2(0f, -45f), out m_SwipeLabel,
                840f, new Color(0.7f, 1f, 1f), 10f);

            CreateGlassButton(
                m_Panel, pill, white, "Start", "START", new Vector2(-190f, -175f),
                out m_StartButton, out m_StartImage, out m_StartGlow, out m_StartBorder, out m_StartPunch);
            CreateGlassButton(
                m_Panel, pill, white, "Settings", "SETTINGS", new Vector2(190f, -175f),
                out m_SettingsButton, out m_SettingsImage, out m_SettingsGlow, out m_SettingsBorder,
                out m_SettingsPunch);

            BuildSettingsSheet(canvasObject.transform, rounded, pill, white, blurSource);
        }

        static void BuildLiquidGlassShell(RectTransform host, Sprite rounded, out Image fill, out Image rim)
        {
            // Clean liquid glass — no noise grain. Soft rim + clear body + top highlight.
            rim = AddImage(host, "Glass Rim", rounded, new Color(1f, 1f, 1f, 0.45f));
            rim.type = Image.Type.Sliced;
            Stretch(rim.rectTransform);
            rim.rectTransform.offsetMin = new Vector2(-6f, -6f);
            rim.rectTransform.offsetMax = new Vector2(6f, 6f);

            fill = AddImage(host, "Glass Fill", rounded, new Color(0.55f, 0.75f, 0.95f, 0.1f));
            fill.type = Image.Type.Sliced;
            Stretch(fill.rectTransform);

            Image depth = AddImage(host, "Glass Depth", rounded, new Color(0.05f, 0.08f, 0.14f, 0.18f));
            depth.type = Image.Type.Sliced;
            Stretch(depth.rectTransform);
            depth.rectTransform.offsetMin = new Vector2(8f, 8f);
            depth.rectTransform.offsetMax = new Vector2(-8f, -8f);

            Image sheen = AddImage(host, "Glass Sheen", rounded, new Color(1f, 1f, 1f, 0.22f));
            sheen.type = Image.Type.Sliced;
            RectTransform sheenRect = sheen.rectTransform;
            sheenRect.anchorMin = new Vector2(0.05f, 0.58f);
            sheenRect.anchorMax = new Vector2(0.95f, 0.96f);
            sheenRect.offsetMin = Vector2.zero;
            sheenRect.offsetMax = Vector2.zero;
        }

        void BuildSettingsSheet(
            Transform canvas, Sprite rounded, Sprite pill, Sprite white, Camera blurSource)
        {
            var sheetGo = new GameObject("Settings Sheet", typeof(RectTransform), typeof(CanvasGroup));
            sheetGo.transform.SetParent(canvas, false);
            m_SettingsSheet = sheetGo.GetComponent<RectTransform>();
            m_SettingsSheet.anchorMin = m_SettingsSheet.anchorMax = new Vector2(0.5f, 0.5f);
            m_SettingsSheet.sizeDelta = new Vector2(520f, 340f);
            m_SettingsSheet.anchoredPosition = Vector2.zero;
            sheetGo.SetActive(false);

            MenuSceneBlur.Create(m_SettingsSheet, rounded, blurSource);
            BuildLiquidGlassShell(m_SettingsSheet, rounded, out _, out _);

            CreateFightLabel(
                m_SettingsSheet, "Sheet Title", "SETTINGS", 52f, new Vector2(0f, 100f), out TMP_Text title,
                480f, new Color(1f, 0.85f, 0.2f), 12f);
            CreateFightLabel(
                m_SettingsSheet, "Sheet Hint", "ESC TO CLOSE", 18f, new Vector2(0f, 40f), out _,
                480f, new Color(0.75f, 0.9f, 1f), 8f);

            CreateGlassButton(
                m_SettingsSheet, pill, white, "Quit", "QUIT", new Vector2(0f, -70f),
                out RectTransform quitButton, out Image quitImage, out Image _, out m_QuitBorder,
                out m_QuitPunch);
            quitButton.name = "Quit Button";
            quitImage.color = new Color(1f, 0.25f, 0.4f, 0.32f);
            quitButton.sizeDelta = new Vector2(300f, 90f);
        }

        static void CreateGlassButton(
            Transform parent, Sprite pill, Sprite white, string name, string label, Vector2 anchored,
            out RectTransform button, out Image image, out Image glow, out ClockwiseBorderHighlight border,
            out PunchableGlassButton punch)
        {
            var glowGo = new GameObject(name + " Glow", typeof(RectTransform), typeof(Image));
            glowGo.transform.SetParent(parent, false);
            glow = glowGo.GetComponent<Image>();
            glow.sprite = pill;
            glow.type = Image.Type.Sliced;
            glow.color = new Color(1f, 1f, 1f, 0.14f);
            glow.raycastTarget = false;
            RectTransform glowRect = glow.rectTransform;
            glowRect.anchorMin = glowRect.anchorMax = new Vector2(0.5f, 0.5f);
            glowRect.sizeDelta = new Vector2(310f, 118f);
            glowRect.anchoredPosition = anchored;

            var buttonGo = new GameObject(name + " Button", typeof(RectTransform), typeof(Image));
            buttonGo.transform.SetParent(parent, false);
            button = buttonGo.GetComponent<RectTransform>();
            button.anchorMin = button.anchorMax = new Vector2(0.5f, 0.5f);
            button.sizeDelta = new Vector2(290f, 96f);
            button.anchoredPosition = anchored;
            image = buttonGo.GetComponent<Image>();
            image.sprite = pill;
            image.type = Image.Type.Sliced;
            image.color = new Color(0.7f, 0.9f, 1f, 0.26f);
            image.raycastTarget = true;

            // Raised glass pad lip so it reads as a punchable plate on the panel.
            Image lip = AddImage(button, "Pad Lip", pill, new Color(1f, 1f, 1f, 0.2f));
            lip.type = Image.Type.Sliced;
            Stretch(lip.rectTransform);
            lip.rectTransform.offsetMin = new Vector2(4f, 4f);
            lip.rectTransform.offsetMax = new Vector2(-4f, -4f);

            var labelGo = new GameObject(name + " Label", typeof(RectTransform), typeof(TextMeshProUGUI));
            labelGo.transform.SetParent(buttonGo.transform, false);
            TextMeshProUGUI tmp = labelGo.GetComponent<TextMeshProUGUI>();
            StyleFightText(tmp, label, 40f, Color.white, 10f);
            tmp.raycastTarget = false;
            Stretch(tmp.rectTransform);

            border = ClockwiseBorderHighlight.Attach(button, white);
            punch = PunchableGlassButton.Attach(button);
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
                    ? "Practice Punching before the big day"
                    : "Showdown time";
            }

            if (m_SwipeLabel != null)
                m_SwipeLabel.text = "< SWIPE >";

            if (m_ModeLabel != null)
                StyleFightText(m_ModeLabel, m_ModeLabel.text, m_ModeLabel.fontSize, accent, 18f);
            if (m_DetailLabel != null)
            {
                StyleFightText(
                    m_DetailLabel, m_DetailLabel.text, m_DetailLabel.fontSize,
                    new Color(0.95f, 0.95f, 0.98f), 6f);
            }

            if (m_GlassBorder != null)
                m_GlassBorder.color = new Color(accent.r, accent.g, accent.b, 0.55f);
            if (m_GlassFill != null)
                m_GlassFill.color = new Color(
                    Mathf.Lerp(0.55f, accent.r, 0.35f),
                    Mathf.Lerp(0.75f, accent.g, 0.35f),
                    Mathf.Lerp(0.95f, accent.b, 0.35f),
                    0.12f);

            if (m_StartImage != null)
                m_StartImage.color = new Color(accent.r, accent.g, accent.b, 0.34f);
            if (m_StartGlow != null)
                m_StartGlow.color = new Color(accent.r, accent.g, accent.b, 0.2f);
            if (m_SettingsImage != null)
                m_SettingsImage.color = new Color(0.55f, 0.9f, 1f, 0.28f);
            if (m_SettingsGlow != null)
                m_SettingsGlow.color = new Color(0.6f, 1f, 1f, 0.12f);

            if (!instant)
                m_Airy?.Pulse();
        }

        void UpdateHoverHighlight()
        {
            m_HoverButton = ResolveHoverButton();
            m_StartBorder?.SetActive(m_HoverButton == 1);
            m_SettingsBorder?.SetActive(m_HoverButton == 2);
            m_QuitBorder?.SetActive(m_HoverButton == 3);
            m_StartPunch?.SetHighlighted(m_HoverButton == 1);
            m_SettingsPunch?.SetHighlighted(m_HoverButton == 2);
            m_QuitPunch?.SetHighlighted(m_HoverButton == 3);
            if (m_StartGlow != null)
                m_StartGlow.rectTransform.localScale = Vector3.one * (m_HoverButton == 1 ? 1.08f : 1f);
            if (m_SettingsGlow != null)
                m_SettingsGlow.rectTransform.localScale = Vector3.one * (m_HoverButton == 2 ? 1.08f : 1f);
        }

        int ResolveHoverButton()
        {
            if (!TryScreenPointer(out Vector2 screen))
                return 0;

            if (m_SettingsOpen)
            {
                RectTransform quit = FindQuitButton();
                if (quit != null && RectTransformUtility.RectangleContainsScreenPoint(quit, screen, null))
                    return 3;
                return 0;
            }

            if (m_StartButton != null
                && RectTransformUtility.RectangleContainsScreenPoint(m_StartButton, screen, null))
                return 1;
            if (m_SettingsButton != null
                && RectTransformUtility.RectangleContainsScreenPoint(m_SettingsButton, screen, null))
                return 2;
            return 0;
        }

        RectTransform FindQuitButton()
        {
            if (m_SettingsSheet == null)
                return null;
            Transform t = m_SettingsSheet.Find("Quit Button");
            return t != null ? t as RectTransform : null;
        }

        static bool TryScreenPointer(out Vector2 screen)
        {
            screen = default;
            if (Mouse.current != null)
            {
                screen = Mouse.current.position.ReadValue();
                return true;
            }

            return false;
        }

        void ReadKeyboard()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null)
                return;

            if (keyboard.escapeKey.wasPressedThisFrame)
            {
                if (m_SettingsOpen)
                    CloseSettings();
                else
                    OpenSettings();
                return;
            }

            if (m_SettingsOpen)
                return;

            if (keyboard.leftArrowKey.wasPressedThisFrame)
                Swipe(-1);
            else if (keyboard.rightArrowKey.wasPressedThisFrame)
                Swipe(1);
            else if (keyboard.mKey.wasPressedThisFrame)
                OpenSettings();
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
            if (!m_SettingsOpen && Mathf.Abs(deltaX) >= k_MouseSwipePixels)
            {
                Swipe(deltaX < 0f ? 1 : -1);
                return;
            }

            int hover = ResolveHoverButton();
            if (m_SettingsOpen)
            {
                if (hover == 3)
                {
                    m_QuitPunch?.PulsePunch();
                    QuitApp();
                }
                else if (hover == 0)
                    CloseSettings();
                return;
            }

            if (hover == 1)
            {
                m_StartPunch?.PulsePunch();
                Confirm();
            }
            else if (hover == 2)
            {
                m_SettingsPunch?.PulsePunch();
                OpenSettings();
            }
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
            if (m_SettingsOpen)
                return;
            m_Carousel.Move(direction);
            ApplyMode(instant: false);
        }

        void OpenSettings()
        {
            if (m_Started || m_SettingsSheet == null)
                return;
            m_SettingsOpen = true;
            m_SettingsSheet.gameObject.SetActive(true);
            if (m_Panel != null)
                m_Panel.gameObject.SetActive(false);
        }

        void CloseSettings()
        {
            m_SettingsOpen = false;
            if (m_SettingsSheet != null)
                m_SettingsSheet.gameObject.SetActive(false);
            if (m_Panel != null)
                m_Panel.gameObject.SetActive(true);
        }

        static void QuitApp()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        void Confirm()
        {
            if (m_Started || m_SettingsOpen)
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

        static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        static void CreateFightLabel(
            Transform parent, string name, string text, float size, Vector2 anchored, out TMP_Text label,
            float width, Color neon, float tracking)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
            go.transform.SetParent(parent, false);
            TextMeshProUGUI tmp = go.GetComponent<TextMeshProUGUI>();
            StyleFightText(tmp, text, size, neon, tracking);
            RectTransform rect = tmp.rectTransform;
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = anchored;
            rect.sizeDelta = new Vector2(width, size + 36f);
            label = tmp;
        }

        static void StyleFightText(TMP_Text tmp, string text, float size, Color neon, float tracking)
        {
            tmp.text = (text ?? string.Empty).ToUpperInvariant();
            tmp.fontSize = size;
            tmp.fontStyle = FontStyles.Bold;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = neon;
            tmp.characterSpacing = tracking;
            tmp.enableWordWrapping = true;
            tmp.overflowMode = TextOverflowModes.Overflow;
            tmp.outlineWidth = 0.22f;
            tmp.outlineColor = new Color(0f, 0f, 0f, 0.85f);
            // Heavy black underlay + colored face = Fight Club poster / neon club card.
            tmp.fontMaterial = tmp.fontMaterial;
            Material mat = tmp.fontMaterial;
            if (mat != null && mat.HasProperty("_UnderlayColor"))
            {
                mat.EnableKeyword("UNDERLAY_ON");
                mat.SetColor("_UnderlayColor", new Color(neon.r, neon.g, neon.b, 0.55f));
                mat.SetFloat("_UnderlayOffsetX", 0.6f);
                mat.SetFloat("_UnderlayOffsetY", -0.6f);
                mat.SetFloat("_UnderlayDilate", 0.4f);
                mat.SetFloat("_UnderlaySoftness", 0.35f);
            }
        }
    }
}
