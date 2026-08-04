using System.Collections.Generic;
using AiryUI;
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
    /// Solo = ring bag work from famous boxer moves; Multi = intense match. Confirm loads scenes.
    /// </summary>
    public class StartMenuController : MonoBehaviour
    {
        public const string SoloSceneName = "Solo";
        public const string MultiplayerSceneName = "Multiplayer";

        const float k_MouseSwipePixels = 80f;
        const float k_StickSwipe = 0.65f;
        const float k_Phi = 1.6180339887f;
        // Title-card type: 144pt scale, then −27.5%.
        const float k_TitleSize = 144f * 0.725f;
        const string k_TitleText = "FIGHT CLUB";
        static readonly float k_SubtitleSize = k_TitleSize / k_Phi;                 // ≈ 89
        // Detail / swipe stay on the prior +50% scale (not tied to title bump).
        static readonly float k_DetailSize = 96f / (k_Phi * k_Phi * k_Phi) * 1.5f;

        // Blood-red / electric-blue neon (high saturation).
        static readonly Color NeonRed = new(1f, 0.04f, 0.1f, 1f);
        static readonly Color NeonBlue = new(0.08f, 0.42f, 1f, 1f);
        // Soft title-card tints by mode.
        static readonly Color CardSoloPink = new(0.72f, 0.42f, 0.52f, 0.78f);
        static readonly Color CardMultiBlue = new(0.32f, 0.48f, 0.72f, 0.78f);
        static readonly Color GlassDark = new(0.08f, 0.09f, 0.12f, 0.86f);
        static readonly Color ButtonDark = new(0.14f, 0.15f, 0.19f, 0.96f);

        static Sprite s_WhiteSprite;

        readonly ModeCarousel m_Carousel = new(GameMode.SinglePlayer, GameMode.LocalChallenge);

        Transform m_Head;
        JudgeDofRig m_Judge;
        GameObject m_Environment;
        GameObject m_SoloStaging;
        GameObject m_MultiStaging;
        MannequinActor m_SoloDummy;
        MannequinActor m_BlueDummy;
        MannequinActor m_RedDummy;
        RingActionDirector m_SoloRing;
        RingActionDirector m_MatchRing;
        RectTransform m_Panel;
        RectTransform m_StartButton;
        RectTransform m_SettingsButton;
        RectTransform m_QuitButton;
        RectTransform m_SettingsSheet;
        Canvas m_Canvas;
        TMP_Text m_TitleLabel;
        TMP_Text m_ModeLabel;
        TMP_Text m_DetailLabel;
        RectTransform m_SwipeLeft;
        RectTransform m_SwipeRight;
        Image m_SwipeLeftBloom;
        Image m_SwipeLeftOutline;
        Image m_SwipeLeftLed;
        Image m_SwipeRightBloom;
        Image m_SwipeRightOutline;
        Image m_SwipeRightLed;
        Image m_GlassFill;
        Image m_GlassBorder;
        Image m_TitleCardPlate;
        Image m_StartImage;
        Image m_SettingsImage;
        Image m_QuitImage;
        Image m_StartGlow;
        Image m_SettingsGlow;
        Image m_QuitGlow;
        ClockwiseBorderHighlight m_StartBorder;
        ClockwiseBorderHighlight m_SettingsBorder;
        ClockwiseBorderHighlight m_QuitBorder;
        ClockwiseBorderHighlight m_BackBorder;
        PunchableGlassButton m_StartPunch;
        PunchableGlassButton m_SettingsPunch;
        PunchableGlassButton m_QuitPunch;
        PunchableGlassButton m_BackPunch;
        RectTransform m_MusicPrevButton;
        RectTransform m_MusicNextButton;
        RectTransform m_VolTrack;
        Image m_VolFill;
        RectTransform m_SwipeFeelTrack;
        Image m_SwipeFeelFill;
        RectTransform m_ConfirmButton;
        RectTransform m_MouseSwipeButton;
        RectTransform m_ArrowKeysButton;
        TMP_Text m_MusicTitle;
        TMP_Text m_MusicArtist;
        TMP_Text m_VolumeLabel;
        TMP_Text m_SwipeFeelLabel;
        TMP_Text m_ConfirmLabel;
        TMP_Text m_MouseSwipeLabel;
        TMP_Text m_ArrowKeysLabel;
        Image m_SettingsGlassBorder;
        Image m_SettingsGlassFill;
        bool m_DragVol;
        bool m_DragSwipeFeel;
        bool m_SliderAteClick;
        AnimatedElement m_Airy;
        static readonly Color SettingsBlue = new(0.08f, 0.42f, 1f, 1f);
        static readonly Color SettingsInk = new(0.96f, 0.97f, 1f, 1f);
        static readonly Color SettingsMuted = new(0.62f, 0.68f, 0.78f, 1f);
        readonly List<string> m_SoloDetails = new();
        readonly List<string> m_MultiDetails = new();
        readonly List<string> m_AnyDetails = new();
        Vector2 m_DragStart;
        bool m_Dragging;
        bool m_StickLatched;
        bool m_XrConfirmHeld;
        bool m_Started;
        bool m_SettingsOpen;
        // 0 none, 1 start, 2 settings, 3 quit, 4/5 chevrons,
        // 6/7 music, 8 vol, 9 swipe feel, 10 confirm, 11 mouse swipe, 12 arrows, 13 back
        int m_HoverButton;
        float m_NeonNextBurst;
        float m_NeonBurstEnd;
        float m_GlitchRepickAt;
        int m_GlitchCharA = -1;
        int m_GlitchCharB = -1;
        readonly List<int> m_TitleCharIndices = new();
        float m_DetailReveal;
        Vector3 m_DetailRestScale = Vector3.one;
        uint m_Rng;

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
            UpdateSettingsSliders();
            UpdateNeonFlicker();
            UpdateDetailFx();
            UpdateDetailAnim();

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
            // Creed ring canvas sits above the rooftop slab — old 0.15f put dummies under the apron.
            ResolveRingDeck(m_Environment, out Vector3 ringCenter, out float deckY);
            int seed = unchecked((int)(0xA11CE5u ^ (uint)System.Environment.TickCount));

            m_SoloStaging = new GameObject("Staging Solo Ring Work");
            m_SoloStaging.transform.SetParent(transform, false);
            Vector3 soloFeet = new(ringCenter.x - 1.5f, deckY, ringCenter.z + 0.4f);
            m_SoloDummy = MannequinActor.Create(
                m_SoloStaging.transform, "Solo Mannequin", soloFeet,
                Color.white, new Color(1f, 0.28f, 0.32f), punch, seed, faceAt: ringCenter);
            PlantUpright(m_SoloDummy.transform, deckY);
            m_SoloRing = RingActionDirector.AttachSolo(m_SoloDummy, seed);

            m_MultiStaging = new GameObject("Staging Multi Intense Match");
            m_MultiStaging.transform.SetParent(transform, false);
            Color blue = new(0.55f, 0.72f, 1f);
            Color red = new(1f, 0.55f, 0.58f);
            // Face-off on the ring centerline — yaw applied before retarget bind.
            Vector3 blueFeet = new(ringCenter.x - 1.05f, deckY, ringCenter.z);
            Vector3 redFeet = new(ringCenter.x + 1.05f, deckY, ringCenter.z);
            m_BlueDummy = MannequinActor.Create(
                m_MultiStaging.transform, "Blue Mannequin", blueFeet,
                blue, new Color(0.2f, 0.5f, 1f), punch, seed ^ 17, faceAt: redFeet);
            m_RedDummy = MannequinActor.Create(
                m_MultiStaging.transform, "Red Mannequin", redFeet,
                red, new Color(1f, 0.22f, 0.3f), punch, seed ^ 31, faceAt: blueFeet);
            PlantUpright(m_BlueDummy.transform, deckY);
            PlantUpright(m_RedDummy.transform, deckY);
            // LockFaceTo pins yaw every frame (Update + retarget LateUpdate) at the opponent.
            m_MatchRing = RingActionDirector.AttachMatch(
                m_BlueDummy, m_RedDummy, unchecked((int)((uint)seed ^ 0xF1A7u)));
        }

        /// <summary>Yaw-only facing — LookAt at chest height was pitching fighters into the canvas.</summary>
        static void FaceYaw(Transform t, Vector3 worldPoint)
        {
            if (t == null)
                return;
            Vector3 flat = worldPoint - t.position;
            flat.y = 0f;
            if (flat.sqrMagnitude < 1e-6f)
                return;
            t.rotation = Quaternion.LookRotation(flat.normalized, Vector3.up);
        }

        static void PlantUpright(Transform t, float deckY)
        {
            if (t == null)
                return;
            Vector3 p = t.position;
            p.y = deckY;
            t.position = p;
            t.rotation = Quaternion.Euler(0f, t.eulerAngles.y, 0f);
        }

        /// <summary>Top of the ring canvas / ring floor after CreedAlignFloor.</summary>
        static void ResolveRingDeck(GameObject environment, out Vector3 center, out float deckY)
        {
            center = Vector3.zero;
            deckY = 1.05f;
            if (environment == null)
                return;

            Bounds? deck = null;
            foreach (Renderer renderer in environment.GetComponentsInChildren<Renderer>())
            {
                string key = renderer.gameObject.name.ToLowerInvariant();
                bool isDeck = key.Contains("canvas")
                    || key.Contains("ring_floor")
                    || key.Contains("ringfloor")
                    || key.Contains("ring_mat")
                    || (key.Contains("ring") && key.Contains("floor"));
                if (!isDeck)
                    continue;
                if (deck == null)
                    deck = renderer.bounds;
                else
                {
                    Bounds b = deck.Value;
                    b.Encapsulate(renderer.bounds);
                    deck = b;
                }
            }

            if (deck == null)
            {
                Renderer[] all = environment.GetComponentsInChildren<Renderer>();
                if (all.Length == 0)
                    return;
                Bounds env = all[0].bounds;
                for (int i = 1; i < all.Length; i++)
                    env.Encapsulate(all[i].bounds);
                center = new Vector3(env.center.x, 0f, env.center.z);
                deckY = env.min.y + Mathf.Clamp(env.size.y * 0.12f, 0.85f, 1.6f);
                return;
            }

            center = new Vector3(deck.Value.center.x, 0f, deck.Value.center.z);
            deckY = deck.Value.max.y + 0.02f;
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
            m_Panel.sizeDelta = new Vector2(960f, 920f);
            m_Panel.anchoredPosition = Vector2.zero;

            MenuSceneBlur.Create(m_Panel, rounded, blurSource);
            BuildLiquidGlassShell(m_Panel, rounded, out m_GlassFill, out m_GlassBorder);

            m_Airy = BindAiry(panelGo);

            LoadDetailLines();

            // Title card −12% so neon type fits; everything centered on the panel.
            RectTransform titleCard = CreateTitleCard(m_Panel, rounded);
            const float titleWidth = 780f;
            CreateFightLabel(
                titleCard, "Eyebrow", k_TitleText, k_TitleSize, new Vector2(0f, 48f), out m_TitleLabel,
                titleWidth, NeonRed, 6f);
            StyleNeonText(m_TitleLabel, k_TitleText, k_TitleSize, NeonRed, 6f);
            m_Rng = 0xA5F152ADu ^ (uint)System.Environment.TickCount;
            m_NeonNextBurst = Time.unscaledTime + RngRange(1.2f, 2.8f);

            CreateFightLabel(
                titleCard, "Mode", "SOLO", k_SubtitleSize, new Vector2(0f, -56f), out m_ModeLabel,
                titleWidth, NeonRed, 2f);
            StyleNeonText(m_ModeLabel, "SOLO", k_SubtitleSize, NeonRed, 2f);

            CreateFightLabel(
                m_Panel, "Detail", string.Empty, k_DetailSize, new Vector2(0f, 8f), out m_DetailLabel,
                840f, new Color(0.9f, 0.92f, 0.96f), 2f);
            m_DetailLabel.richText = true;
            m_DetailRestScale = m_DetailLabel.rectTransform.localScale;

            // Vertical stack: Start → Settings → Quit (one line of padding above Start).
            const float btnX = 0f;
            const float btnStartY = -116f;
            const float btnStep = -130f;
            CreateGlassButton(
                m_Panel, pill, white, "Start", "START", new Vector2(btnX, btnStartY),
                out m_StartButton, out m_StartImage, out m_StartGlow, out m_StartBorder, out m_StartPunch);
            CreateGlassButton(
                m_Panel, pill, white, "Settings", "SETTINGS", new Vector2(btnX, btnStartY + btnStep),
                out m_SettingsButton, out m_SettingsImage, out m_SettingsGlow, out m_SettingsBorder,
                out m_SettingsPunch);
            CreateGlassButton(
                m_Panel, pill, white, "Quit", "QUIT", new Vector2(btnX, btnStartY + btnStep * 2f),
                out m_QuitButton, out m_QuitImage, out m_QuitGlow, out m_QuitBorder, out m_QuitPunch);
            m_QuitButton.name = "Quit Button";

            BuildSettingsSheet(canvasObject.transform, rounded, pill, white, blurSource);

            // Edge chevrons last so they draw above the panel / settings sheet.
            m_SwipeLeft = CreateNeonChevron(
                canvasObject.transform, "Swipe Left", pointLeft: true, new Vector2(0f, 0.5f),
                new Vector2(72f, 0f), out m_SwipeLeftBloom, out m_SwipeLeftOutline, out m_SwipeLeftLed);
            m_SwipeRight = CreateNeonChevron(
                canvasObject.transform, "Swipe Right", pointLeft: false, new Vector2(1f, 0.5f),
                new Vector2(-72f, 0f), out m_SwipeRightBloom, out m_SwipeRightOutline, out m_SwipeRightLed);
        }

        RectTransform CreateTitleCard(RectTransform host, Sprite rounded)
        {
            var cardGo = new GameObject("Title Card", typeof(RectTransform));
            cardGo.transform.SetParent(host, false);
            RectTransform card = cardGo.GetComponent<RectTransform>();
            card.anchorMin = card.anchorMax = new Vector2(0.5f, 0.5f);
            // At least 10% smaller than the prior 980×360 plate.
            card.sizeDelta = new Vector2(862f, 316f);
            card.anchoredPosition = new Vector2(0f, 250f);

            // Single plate — soft pink/blue swapped in ApplyMode.
            m_TitleCardPlate = AddImage(card, "Title Plate", rounded, CardSoloPink);
            m_TitleCardPlate.type = Image.Type.Sliced;
            Stretch(m_TitleCardPlate.rectTransform);
            return card;
        }

        static void BuildLiquidGlassShell(RectTransform host, Sprite rounded, out Image fill, out Image rim)
        {
            // One outer shell only — no extra top/bottom “cards”.
            Image shadow = AddImage(host, "Glass Shadow", rounded, new Color(0f, 0f, 0f, 0.4f));
            shadow.type = Image.Type.Sliced;
            Stretch(shadow.rectTransform);
            shadow.rectTransform.anchoredPosition = new Vector2(0f, -8f);
            shadow.rectTransform.offsetMin = new Vector2(-12f, -14f);
            shadow.rectTransform.offsetMax = new Vector2(12f, 4f);

            rim = AddImage(host, "Glass Rim", rounded, new Color(0.85f, 0.88f, 0.95f, 0.32f));
            rim.type = Image.Type.Sliced;
            Stretch(rim.rectTransform);
            rim.rectTransform.offsetMin = new Vector2(-6f, -6f);
            rim.rectTransform.offsetMax = new Vector2(6f, 6f);

            fill = AddImage(host, "Glass Fill", rounded, GlassDark);
            fill.type = Image.Type.Sliced;
            Stretch(fill.rectTransform);
        }

        void BuildSettingsSheet(
            Transform canvas, Sprite rounded, Sprite pill, Sprite white, Camera blurSource)
        {
            var sheetGo = new GameObject("Settings Sheet", typeof(RectTransform), typeof(CanvasGroup));
            sheetGo.transform.SetParent(canvas, false);
            m_SettingsSheet = sheetGo.GetComponent<RectTransform>();
            m_SettingsSheet.anchorMin = m_SettingsSheet.anchorMax = new Vector2(0.5f, 0.5f);
            m_SettingsSheet.sizeDelta = new Vector2(980f, 820f);
            m_SettingsSheet.anchoredPosition = Vector2.zero;
            sheetGo.SetActive(false);

            MenuSceneBlur.Create(m_SettingsSheet, rounded, blurSource);
            BuildLiquidGlassShell(m_SettingsSheet, rounded, out m_SettingsGlassFill, out m_SettingsGlassBorder);
            m_SettingsGlassBorder.color = new Color(SettingsBlue.r, SettingsBlue.g, SettingsBlue.b, 0.45f);
            m_SettingsGlassFill.color = new Color(0.06f, 0.08f, 0.14f, 0.92f);

            CreateFightLabel(
                m_SettingsSheet, "Sheet Title", "SETTINGS", 48f, new Vector2(0f, 340f), out _,
                860f, SettingsInk, 6f);
            CreateFightLabel(
                m_SettingsSheet, "Sheet Hint", "PC MENU  ·  ESC / BACK TO CLOSE", 16f,
                new Vector2(0f, 298f), out _, 860f, SettingsMuted, 2f);

            // —— Music row ——
            CreateSettingsSection(m_SettingsSheet, rounded, "Music Card", new Vector2(0f, 200f), 880f, 130f);
            CreateFightLabel(
                m_SettingsSheet, "Music Header", "MUSIC", 18f, new Vector2(-340f, 242f), out _,
                200f, SettingsBlue, 3f);
            CreateFightLabel(
                m_SettingsSheet, "Music Title", string.Empty, 28f, new Vector2(0f, 200f), out m_MusicTitle,
                520f, SettingsInk, 1f);
            CreateFightLabel(
                m_SettingsSheet, "Music Artist", string.Empty, 18f, new Vector2(0f, 164f), out m_MusicArtist,
                520f, SettingsMuted, 1f);
            CreateSettingsChip(
                m_SettingsSheet, pill, "Music Prev", "<", new Vector2(-380f, 190f), out m_MusicPrevButton,
                72f, 72f, SettingsBlue);
            CreateSettingsChip(
                m_SettingsSheet, pill, "Music Next", ">", new Vector2(380f, 190f), out m_MusicNextButton,
                72f, 72f, SettingsBlue);

            // —— Volume range ——
            CreateSettingsSection(m_SettingsSheet, rounded, "Volume Card", new Vector2(0f, 70f), 880f, 100f);
            CreateFightLabel(
                m_SettingsSheet, "Volume Header", "VOLUME", 18f, new Vector2(-340f, 100f), out _,
                200f, SettingsBlue, 3f);
            CreateFightLabel(
                m_SettingsSheet, "Volume Value", "50%", 22f, new Vector2(360f, 100f), out m_VolumeLabel,
                120f, SettingsInk, 1f);
            CreateRangeBar(
                m_SettingsSheet, pill, "Volume", new Vector2(0f, 48f), 720f,
                out m_VolTrack, out m_VolFill);

            // —— Swipe feel range ——
            CreateSettingsSection(m_SettingsSheet, rounded, "Swipe Card", new Vector2(0f, -50f), 880f, 100f);
            CreateFightLabel(
                m_SettingsSheet, "Swipe Header", "SWIPE FEEL", 18f, new Vector2(-300f, -20f), out _,
                240f, SettingsBlue, 3f);
            CreateFightLabel(
                m_SettingsSheet, "Swipe Value", "NORMAL", 22f, new Vector2(340f, -20f), out m_SwipeFeelLabel,
                160f, SettingsInk, 1f);
            CreateFightLabel(
                m_SettingsSheet, "Swipe Soft", "SOFT", 14f, new Vector2(-360f, -72f), out _,
                80f, SettingsMuted, 1f);
            CreateFightLabel(
                m_SettingsSheet, "Swipe Sharp", "SHARP", 14f, new Vector2(360f, -72f), out _,
                90f, SettingsMuted, 1f);
            CreateRangeBar(
                m_SettingsSheet, pill, "Swipe Feel", new Vector2(0f, -72f), 620f,
                out m_SwipeFeelTrack, out m_SwipeFeelFill);

            // —— PC controls (configurable) ——
            CreateSettingsSection(m_SettingsSheet, rounded, "Controls Card", new Vector2(0f, -210f), 880f, 160f);
            CreateFightLabel(
                m_SettingsSheet, "Controls Header", "CONTROLS  ·  PC", 18f, new Vector2(-280f, -148f),
                out _, 280f, SettingsBlue, 3f);
            CreateFightLabel(
                m_SettingsSheet, "Confirm Caption", "CONFIRM START", 18f, new Vector2(-220f, -196f), out _,
                280f, SettingsMuted, 1f);
            CreateSettingsChip(
                m_SettingsSheet, pill, "Confirm Key", "SPACE", new Vector2(260f, -196f),
                out m_ConfirmButton, 220f, 56f, SettingsBlue);
            m_ConfirmLabel = m_ConfirmButton.GetComponentInChildren<TMP_Text>();

            CreateFightLabel(
                m_SettingsSheet, "Mouse Caption", "MOUSE SWIPE", 18f, new Vector2(-220f, -258f), out _,
                280f, SettingsMuted, 1f);
            CreateSettingsChip(
                m_SettingsSheet, pill, "Mouse Swipe", "ON", new Vector2(100f, -258f),
                out m_MouseSwipeButton, 120f, 56f, SettingsBlue);
            m_MouseSwipeLabel = m_MouseSwipeButton.GetComponentInChildren<TMP_Text>();

            CreateFightLabel(
                m_SettingsSheet, "Arrows Caption", "ARROW KEYS", 18f, new Vector2(280f, -258f), out _,
                200f, SettingsMuted, 1f);
            CreateSettingsChip(
                m_SettingsSheet, pill, "Arrow Keys", "ON", new Vector2(420f, -258f),
                out m_ArrowKeysButton, 120f, 56f, SettingsBlue);
            m_ArrowKeysLabel = m_ArrowKeysButton.GetComponentInChildren<TMP_Text>();

            CreateGlassButton(
                m_SettingsSheet, pill, white, "Back", "BACK", new Vector2(0f, -340f),
                out RectTransform backButton, out Image backImage, out Image backGlow, out m_BackBorder,
                out m_BackPunch);
            backButton.name = "Back Button";
            backButton.sizeDelta = new Vector2(300f, 84f);
            TintModeButton(backImage, backGlow, backButton, SettingsBlue);

            RefreshSettingsLabels();
        }

        static void CreateSettingsSection(
            Transform parent, Sprite rounded, string name, Vector2 anchored, float width, float height)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = new Vector2(width, height);
            rect.anchoredPosition = anchored;
            Image img = go.GetComponent<Image>();
            img.sprite = rounded;
            img.type = Image.Type.Sliced;
            img.color = new Color(0.1f, 0.14f, 0.22f, 0.55f);
            img.raycastTarget = false;
        }

        static void CreateRangeBar(
            Transform parent, Sprite pill, string name, Vector2 anchored, float width,
            out RectTransform track, out Image fill)
        {
            var trackGo = new GameObject(name + " Track", typeof(RectTransform), typeof(Image));
            trackGo.transform.SetParent(parent, false);
            track = trackGo.GetComponent<RectTransform>();
            track.anchorMin = track.anchorMax = new Vector2(0.5f, 0.5f);
            track.sizeDelta = new Vector2(width, 18f);
            track.anchoredPosition = anchored;
            Image trackImg = trackGo.GetComponent<Image>();
            trackImg.sprite = pill;
            trackImg.type = Image.Type.Sliced;
            trackImg.color = new Color(0.12f, 0.16f, 0.24f, 0.95f);
            trackImg.raycastTarget = true;

            fill = AddImage(track, "Fill", pill, SettingsBlue);
            fill.type = Image.Type.Sliced;
            fill.raycastTarget = false;
            RectTransform fillRect = fill.rectTransform;
            fillRect.anchorMin = new Vector2(0f, 0.5f);
            fillRect.anchorMax = new Vector2(0f, 0.5f);
            fillRect.pivot = new Vector2(0f, 0.5f);
            fillRect.sizeDelta = new Vector2(width * 0.5f, 18f);
            fillRect.anchoredPosition = Vector2.zero;

            Image thumb = AddImage(track, "Thumb", pill, Color.white);
            thumb.type = Image.Type.Sliced;
            thumb.raycastTarget = false;
            RectTransform thumbRect = thumb.rectTransform;
            thumbRect.anchorMin = thumbRect.anchorMax = new Vector2(0f, 0.5f);
            thumbRect.pivot = new Vector2(0.5f, 0.5f);
            thumbRect.sizeDelta = new Vector2(28f, 28f);
            thumbRect.anchoredPosition = new Vector2(width * 0.5f, 0f);
        }

        static void SetRangeBar(RectTransform track, Image fill, float t01)
        {
            if (track == null || fill == null)
                return;
            t01 = Mathf.Clamp01(t01);
            float width = track.sizeDelta.x;
            fill.rectTransform.sizeDelta = new Vector2(Mathf.Max(18f, width * t01), 18f);
            Transform thumb = track.Find("Thumb");
            if (thumb is RectTransform thumbRect)
                thumbRect.anchoredPosition = new Vector2(width * t01, 0f);
        }

        static bool TrySetRangeFromPointer(RectTransform track, Vector2 screen, out float t01)
        {
            t01 = 0f;
            if (track == null)
                return false;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    track, screen, null, out Vector2 local))
                return false;
            float width = track.rect.width;
            t01 = Mathf.Clamp01((local.x + width * 0.5f) / width);
            return true;
        }

        static void CreateSettingsChip(
            Transform parent, Sprite pill, string name, string label, Vector2 anchored,
            out RectTransform button, float width, float height, Color accent)
        {
            var go = new GameObject(name + " Button", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            button = go.GetComponent<RectTransform>();
            button.anchorMin = button.anchorMax = new Vector2(0.5f, 0.5f);
            button.sizeDelta = new Vector2(width, height);
            button.anchoredPosition = anchored;
            Image image = go.GetComponent<Image>();
            image.sprite = pill;
            image.type = Image.Type.Sliced;
            Color face = Color.Lerp(new Color(0.1f, 0.12f, 0.18f, 0.96f), accent, 0.35f);
            face.a = 0.96f;
            image.color = face;
            image.raycastTarget = true;

            var labelGo = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
            labelGo.transform.SetParent(go.transform, false);
            TextMeshProUGUI tmp = labelGo.GetComponent<TextMeshProUGUI>();
            float font = height >= 68f ? 32f : (width > 160f ? 20f : 22f);
            StyleFightText(tmp, label, font, SettingsInk, 2f);
            tmp.raycastTarget = false;
            Stretch(tmp.rectTransform);
        }

        void RefreshSettingsLabels()
        {
            SoundCloudMusic.Track track = SoundCloudMusic.Current;
            if (m_MusicTitle != null)
            {
                StyleSettingsLine(m_MusicTitle, track.title ?? string.Empty, 28f, SettingsInk);
                m_MusicTitle.textWrappingMode = TextWrappingModes.NoWrap;
                m_MusicTitle.overflowMode = TextOverflowModes.Truncate;
                m_MusicTitle.rectTransform.sizeDelta = new Vector2(520f, 40f);
            }

            if (m_MusicArtist != null)
            {
                bool showArtist = !string.IsNullOrWhiteSpace(track.artist);
                m_MusicArtist.gameObject.SetActive(showArtist);
                if (showArtist)
                {
                    StyleSettingsLine(m_MusicArtist, track.artist, 18f, SettingsMuted);
                    m_MusicArtist.textWrappingMode = TextWrappingModes.NoWrap;
                    m_MusicArtist.overflowMode = TextOverflowModes.Truncate;
                    m_MusicArtist.rectTransform.sizeDelta = new Vector2(520f, 28f);
                }
            }

            if (m_VolumeLabel != null)
            {
                int pct = Mathf.RoundToInt(SoundCloudMusic.Volume * 100f);
                StyleSettingsLine(m_VolumeLabel, pct + "%", 22f, SettingsInk);
            }

            if (m_SwipeFeelLabel != null)
                StyleSettingsLine(m_SwipeFeelLabel, SoundCloudMusic.SwipeFeelLabel, 22f, SettingsInk);

            if (m_ConfirmLabel != null)
                StyleSettingsLine(m_ConfirmLabel, SoundCloudMusic.ConfirmKeyLabel, 20f, SettingsInk);
            if (m_MouseSwipeLabel != null)
                StyleSettingsLine(
                    m_MouseSwipeLabel, SoundCloudMusic.MouseSwipeEnabled ? "ON" : "OFF", 20f, SettingsInk);
            if (m_ArrowKeysLabel != null)
                StyleSettingsLine(
                    m_ArrowKeysLabel, SoundCloudMusic.ArrowKeysEnabled ? "ON" : "OFF", 20f, SettingsInk);

            SetRangeBar(m_VolTrack, m_VolFill, SoundCloudMusic.Volume);
            SetRangeBar(m_SwipeFeelTrack, m_SwipeFeelFill, SoundCloudMusic.SwipeFeel01);
        }

        static void StyleSettingsLine(TMP_Text tmp, string text, float size, Color color)
        {
            tmp.richText = false;
            tmp.text = (text ?? string.Empty).ToUpperInvariant();
            tmp.fontSize = size;
            tmp.fontStyle = FontStyles.Bold;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = color;
            tmp.characterSpacing = 1f;
            tmp.outlineWidth = 0.08f;
            tmp.outlineColor = new Color(0f, 0f, 0f, 0.45f);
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
            glow.color = new Color(NeonRed.r, NeonRed.g, NeonRed.b, 0.2f);
            glow.raycastTarget = false;
            RectTransform glowRect = glow.rectTransform;
            glowRect.anchorMin = glowRect.anchorMax = new Vector2(0.5f, 0.5f);
            glowRect.sizeDelta = new Vector2(304f, 108f);
            glowRect.anchoredPosition = anchored + new Vector2(0f, -6f);

            var buttonGo = new GameObject(name + " Button", typeof(RectTransform), typeof(Image));
            buttonGo.transform.SetParent(parent, false);
            button = buttonGo.GetComponent<RectTransform>();
            button.anchorMin = button.anchorMax = new Vector2(0.5f, 0.5f);
            button.sizeDelta = new Vector2(290f, 96f);
            button.anchoredPosition = anchored;
            image = buttonGo.GetComponent<Image>();
            image.sprite = pill;
            image.type = Image.Type.Sliced;
            image.color = ButtonDark;
            image.raycastTarget = true;

            // Idle neon rim so the pad isn't a flat gray slab.
            Image idleRim = AddImage(button, "Idle Rim", LiquidGlassSprites.PillOutline(), NeonRed);
            idleRim.type = Image.Type.Sliced;
            idleRim.raycastTarget = false;
            Stretch(idleRim.rectTransform);
            idleRim.rectTransform.offsetMin = new Vector2(-3f, -3f);
            idleRim.rectTransform.offsetMax = new Vector2(3f, 3f);
            idleRim.color = new Color(NeonRed.r, NeonRed.g, NeonRed.b, 0.28f);

            // Raised glass pad — highlight lip + inner face for 3D punch plate.
            Image lip = AddImage(button, "Pad Lip", pill, new Color(1f, 0.55f, 0.6f, 0.2f));
            lip.type = Image.Type.Sliced;
            Stretch(lip.rectTransform);
            lip.rectTransform.offsetMin = new Vector2(3f, 3f);
            lip.rectTransform.offsetMax = new Vector2(-3f, -3f);

            Image face = AddImage(button, "Pad Face", pill, new Color(0.32f, 0.1f, 0.14f, 0.55f));
            face.type = Image.Type.Sliced;
            Stretch(face.rectTransform);
            face.rectTransform.offsetMin = new Vector2(8f, 8f);
            face.rectTransform.offsetMax = new Vector2(-8f, -8f);

            var labelGo = new GameObject(name + " Label", typeof(RectTransform), typeof(TextMeshProUGUI));
            labelGo.transform.SetParent(buttonGo.transform, false);
            TextMeshProUGUI tmp = labelGo.GetComponent<TextMeshProUGUI>();
            StyleFightText(tmp, label, 36f, new Color(0.96f, 0.97f, 1f), 6f);
            tmp.raycastTarget = false;
            Stretch(tmp.rectTransform);

            // Soft neon capsule outline on hover (red/blue follows mode via SetTint).
            border = ClockwiseBorderHighlight.Attach(button, LiquidGlassSprites.PillOutline(), NeonRed);
            punch = PunchableGlassButton.Attach(button);
        }

        /// <summary>Mode-tinted liquid glass: deep neon shell, soft glow, idle rim.</summary>
        static void TintModeButton(
            Image shell, Image glow, RectTransform button, Color neon, bool danger = false)
        {
            if (shell != null)
            {
                Color c = danger
                    ? new Color(0.28f, 0.06f, 0.1f, 0.94f)
                    : Color.Lerp(new Color(0.1f, 0.1f, 0.14f, 0.96f), neon, 0.42f);
                c.a = 0.96f;
                shell.color = c;
            }

            if (glow != null)
            {
                Color g = neon;
                g.a = danger ? 0.28f : 0.24f;
                glow.color = g;
            }

            if (button == null)
                return;

            SetChildImageColor(button, "Idle Rim", new Color(neon.r, neon.g, neon.b, 0.32f));
            SetChildImageColor(
                button, "Pad Lip",
                Color.Lerp(new Color(1f, 1f, 1f, 0.18f), neon, 0.45f));
            Color face = Color.Lerp(new Color(0.16f, 0.17f, 0.22f, 0.55f), neon, 0.38f);
            face.a = 0.58f;
            SetChildImageColor(button, "Pad Face", face);
        }

        static void SetChildImageColor(Transform host, string childName, Color color)
        {
            Transform t = host.Find(childName);
            if (t == null)
                return;
            Image img = t.GetComponent<Image>();
            if (img != null)
                img.color = color;
        }


        void ApplyMode(bool instant)
        {
            bool solo = m_Carousel.Selected == GameMode.SinglePlayer;
            if (m_SoloStaging != null)
                m_SoloStaging.SetActive(solo);
            if (m_MultiStaging != null)
                m_MultiStaging.SetActive(!solo);
            if (m_Judge != null)
                m_Judge.SetSolo(solo, instant);

            // Keep realtime — intensity comes from RingActionDirector pace, not timeScale.
            Time.timeScale = 1f;
            m_SoloRing?.SetRunning(solo);
            m_MatchRing?.SetRunning(!solo);

            Color body = new(0.9f, 0.92f, 0.96f, 1f);
            Color modeNeon = solo ? NeonRed : NeonBlue;

            if (m_TitleCardPlate != null)
                m_TitleCardPlate.color = solo ? CardSoloPink : CardMultiBlue;

            // Title neon is always blood red; mode label follows Solo/Multi color.
            if (m_TitleLabel != null)
                StyleNeonText(m_TitleLabel, k_TitleText, k_TitleSize, NeonRed, 6f);

            if (m_ModeLabel != null)
            {
                float tracking = solo ? 3f : 0.5f;
                StyleNeonText(
                    m_ModeLabel, solo ? "SOLO" : "MULTIPLAYER", k_SubtitleSize, modeNeon, tracking);
                m_ModeLabel.textWrappingMode = TextWrappingModes.NoWrap;
                m_ModeLabel.overflowMode = TextOverflowModes.Overflow;
                m_ModeLabel.rectTransform.sizeDelta = new Vector2(780f, k_SubtitleSize + 32f);
            }

            if (m_DetailLabel != null)
            {
                string line = PickDetailLine(solo);
                StyleDetailText(m_DetailLabel, line, k_DetailSize, body, 1.5f);
                m_DetailLabel.textWrappingMode = TextWrappingModes.Normal;
                m_DetailLabel.overflowMode = TextOverflowModes.Truncate;
                m_DetailLabel.rectTransform.sizeDelta = new Vector2(840f, k_DetailSize * 2.8f);
                KickDetailFx();
            }

            RefreshModeChevrons(modeNeon);

            if (m_GlassBorder != null)
                m_GlassBorder.color = new Color(modeNeon.r, modeNeon.g, modeNeon.b, 0.4f);
            if (m_GlassFill != null)
                m_GlassFill.color = GlassDark;

            TintModeButton(m_StartImage, m_StartGlow, m_StartButton, modeNeon);
            TintModeButton(m_SettingsImage, m_SettingsGlow, m_SettingsButton, modeNeon);
            TintModeButton(m_QuitImage, m_QuitGlow, m_QuitButton, modeNeon, danger: true);

            // Settings chrome stays electric blue regardless of Solo/Multi.
            if (m_SettingsGlassBorder != null)
                m_SettingsGlassBorder.color = new Color(
                    SettingsBlue.r, SettingsBlue.g, SettingsBlue.b, 0.45f);
            RectTransform back = FindBackButton();
            Image backImg = back != null ? back.GetComponent<Image>() : null;
            TintModeButton(backImg, null, back, SettingsBlue);
            m_BackBorder?.SetTint(SettingsBlue);

            m_StartBorder?.SetTint(modeNeon);
            m_SettingsBorder?.SetTint(modeNeon);
            m_QuitBorder?.SetTint(NeonRed);

            if (!instant && m_Airy != null)
                m_Airy.ShowElement();
        }

        static AnimatedElement BindAiry(GameObject panel)
        {
            AnimatedElement airy = panel.GetComponent<AnimatedElement>() ?? panel.AddComponent<AnimatedElement>();
            airy.animateOnEnable = true;
            airy.showAnimationType = AnimationType.Scale;
            airy.hideAnimationType = AnimationType.Scale;
            airy.addBounciness = true;
            airy.bouncinessPower = 0.1f;
            airy.bouncinessDuration = 0.1f;
            airy.animationShowDuration = 0.32f;
            airy.animationHideDuration = 0.18f;
            airy.showTimeMode = TimeMode.NotTimeScaleDependent;
            airy.hideTimeMode = TimeMode.NotTimeScaleDependent;
            airy.ShowElement();
            return airy;
        }

        void LoadDetailLines()
        {
            m_SoloDetails.Clear();
            m_MultiDetails.Clear();
            m_AnyDetails.Clear();

            TextAsset asset = Resources.Load<TextAsset>("StartMenu/detail");
            if (asset == null || string.IsNullOrEmpty(asset.text))
            {
                m_AnyDetails.Add("Welcome to the club.");
                return;
            }

            string[] lines = asset.text.Split(new[] { '\n', '\r' }, System.StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < lines.Length; i++)
            {
                string raw = lines[i].Trim();
                if (raw.Length == 0 || raw.StartsWith("#"))
                    continue;

                if (raw.StartsWith("solo:", System.StringComparison.OrdinalIgnoreCase))
                    m_SoloDetails.Add(raw.Substring(5).Trim());
                else if (raw.StartsWith("multi:", System.StringComparison.OrdinalIgnoreCase))
                    m_MultiDetails.Add(raw.Substring(6).Trim());
                else if (raw.StartsWith("any:", System.StringComparison.OrdinalIgnoreCase))
                    m_AnyDetails.Add(raw.Substring(4).Trim());
                else
                    m_AnyDetails.Add(raw);
            }

            if (m_AnyDetails.Count == 0 && m_SoloDetails.Count == 0 && m_MultiDetails.Count == 0)
                m_AnyDetails.Add("Welcome to the club.");
        }

        string PickDetailLine(bool solo)
        {
            var pool = new List<string>(m_AnyDetails);
            pool.AddRange(solo ? m_SoloDetails : m_MultiDetails);
            if (pool.Count == 0)
                return solo ? "Practice punching before the big day." : "Showdown time.";
            return pool[RngInt(pool.Count)];
        }

        void KickDetailFx()
        {
            m_DetailReveal = 0f;
            if (m_DetailLabel == null)
                return;
            Color c = m_DetailLabel.color;
            c.a = 0f;
            m_DetailLabel.color = c;
            m_DetailLabel.rectTransform.localScale = m_DetailRestScale * 0.88f;
        }

        void UpdateDetailFx()
        {
            if (m_DetailLabel == null || m_DetailReveal >= 1f)
                return;

            float dt = Time.unscaledDeltaTime;
            m_DetailReveal = Mathf.Clamp01(m_DetailReveal + dt * 2.8f);
            float t = m_DetailReveal * m_DetailReveal * (3f - 2f * m_DetailReveal);
            Color c = m_DetailLabel.color;
            c.a = t;
            m_DetailLabel.color = c;
            // Pop in + tiny horizontal shimmer.
            float wobble = Mathf.Sin(t * Mathf.PI) * 0.04f;
            m_DetailLabel.rectTransform.localScale = m_DetailRestScale * (0.88f + 0.14f * t + wobble);
            m_DetailLabel.rectTransform.localRotation = Quaternion.Euler(0f, 0f, (1f - t) * 2.5f);
            if (m_DetailReveal >= 1f)
            {
                m_DetailLabel.rectTransform.localScale = m_DetailRestScale;
                m_DetailLabel.rectTransform.localRotation = Quaternion.identity;
            }
        }

        /// <summary>
        /// Mesh FX for detail.txt anim tags (&lt;wave&gt;, &lt;pulse&gt;, &lt;flicker&gt;, &lt;shake&gt;),
        /// converted to TMP &lt;link&gt; spans.
        /// </summary>
        void UpdateDetailAnim()
        {
            if (m_DetailLabel == null || m_DetailReveal < 1f)
                return;

            m_DetailLabel.ForceMeshUpdate(true);
            TMP_TextInfo info = m_DetailLabel.textInfo;
            if (info.linkCount == 0)
                return;

            float now = Time.unscaledTime;
            for (int li = 0; li < info.linkCount; li++)
            {
                TMP_LinkInfo link = info.linkInfo[li];
                string id = link.GetLinkID();
                if (string.IsNullOrEmpty(id))
                    continue;
                id = id.ToLowerInvariant();

                for (int c = 0; c < link.linkTextLength; c++)
                {
                    int charIndex = link.linkTextfirstCharacterIndex + c;
                    if (charIndex < 0 || charIndex >= info.characterCount)
                        continue;
                    TMP_CharacterInfo ch = info.characterInfo[charIndex];
                    if (!ch.isVisible)
                        continue;

                    int meshIndex = ch.materialReferenceIndex;
                    int vert = ch.vertexIndex;
                    Vector3[] verts = info.meshInfo[meshIndex].vertices;
                    Color32[] colors = info.meshInfo[meshIndex].colors32;

                    Vector3 mid = (verts[vert] + verts[vert + 2]) * 0.5f;
                    ApplyDetailCharAnim(id, c, now, mid, verts, colors, vert);
                }
            }

            m_DetailLabel.UpdateVertexData(TMP_VertexDataUpdateFlags.All);
        }

        static void ApplyDetailCharAnim(
            string id, int charInLink, float now, Vector3 mid,
            Vector3[] verts, Color32[] colors, int vert)
        {
            switch (id)
            {
                case "wave":
                {
                    float y = Mathf.Sin(now * 7.5f + charInLink * 0.55f) * 5.5f;
                    Vector3 d = new(0f, y, 0f);
                    verts[vert] += d;
                    verts[vert + 1] += d;
                    verts[vert + 2] += d;
                    verts[vert + 3] += d;
                    break;
                }
                case "pulse":
                {
                    float s = 1f + 0.14f * Mathf.Sin(now * 5.5f + charInLink * 0.35f);
                    for (int i = 0; i < 4; i++)
                        verts[vert + i] = mid + (verts[vert + i] - mid) * s;
                    break;
                }
                case "flicker":
                {
                    float n = Mathf.PerlinNoise(now * 22f + charInLink * 0.4f, 3.1f);
                    byte a = (byte)(n > 0.35f ? 255 : (n > 0.22f ? 90 : 25));
                    for (int i = 0; i < 4; i++)
                    {
                        Color32 col = colors[vert + i];
                        col.a = a;
                        colors[vert + i] = col;
                    }
                    break;
                }
                case "shake":
                {
                    float x = Mathf.Sin(now * 38f + charInLink * 1.7f) * 2.2f;
                    float y = Mathf.Cos(now * 31f + charInLink * 1.3f) * 1.6f;
                    Vector3 d = new(x, y, 0f);
                    verts[vert] += d;
                    verts[vert + 1] += d;
                    verts[vert + 2] += d;
                    verts[vert + 3] += d;
                    break;
                }
            }
        }

        void UpdateNeonFlicker()
        {
            if (m_TitleLabel == null)
                return;

            // Title tube is always blood red — mode color only on SOLO / MULTIPLAYER.
            Color neon = NeonRed;
            Color face = Color.Lerp(Color.white, neon, 0.06f);
            float now = Time.unscaledTime;

            if (now >= m_NeonNextBurst && m_NeonBurstEnd <= 0f)
            {
                m_NeonBurstEnd = now + RngRange(0.22f, 0.65f);
                m_NeonNextBurst = m_NeonBurstEnd + RngRange(1.4f, 4.8f);
                m_GlitchRepickAt = now;
            }

            bool bursting = now < m_NeonBurstEnd;
            if (!bursting)
            {
                m_NeonBurstEnd = 0f;
                m_GlitchCharA = -1;
                m_GlitchCharB = -1;
            }
            else if (now >= m_GlitchRepickAt)
            {
                PickGlitchChars();
                m_GlitchRepickAt = now + RngRange(0.045f, 0.1f);
            }

            float hum = bursting ? 1f : 0.94f + 0.06f * Mathf.Sin(now * 2.4f);
            m_TitleLabel.color = new Color(face.r * hum, face.g * hum, face.b * hum, 1f);
            m_TitleLabel.outlineColor = neon;
            SetNeonUnderlay(
                m_TitleLabel, neon, bursting ? 0.95f : 0.8f + 0.15f * Mathf.Sin(now * 1.7f));

            ApplyTitleCharGlitch(bursting, now);
        }

        void PickGlitchChars()
        {
            m_GlitchCharA = -1;
            m_GlitchCharB = -1;
            m_TitleLabel.ForceMeshUpdate(true);
            CollectVisibleTitleChars();
            int n = m_TitleCharIndices.Count;
            if (n == 0)
                return;

            m_GlitchCharA = m_TitleCharIndices[RngInt(n)];
            // Up to two characters at a time.
            if (n > 1 && RngNext() % 3u != 0u)
            {
                m_GlitchCharB = m_TitleCharIndices[RngInt(n)];
                if (m_GlitchCharB == m_GlitchCharA)
                    m_GlitchCharB = -1;
            }
        }

        void CollectVisibleTitleChars()
        {
            m_TitleCharIndices.Clear();
            TMP_TextInfo info = m_TitleLabel.textInfo;
            for (int i = 0; i < info.characterCount; i++)
            {
                TMP_CharacterInfo ch = info.characterInfo[i];
                if (!ch.isVisible || char.IsWhiteSpace(ch.character))
                    continue;
                m_TitleCharIndices.Add(i);
            }
        }

        void ApplyTitleCharGlitch(bool bursting, float now)
        {
            m_TitleLabel.ForceMeshUpdate(true);
            TMP_TextInfo info = m_TitleLabel.textInfo;
            Color32 lit = new Color32(255, 255, 255, 255);
            // Dead tube / spark on the glitched glyphs only.
            bool sparkOff = bursting && (Mathf.PerlinNoise(now * 55f, 1.7f) < 0.42f
                || (Mathf.FloorToInt(now * 48f) % 3) == 0);
            Color32 dead = sparkOff
                ? new Color32(40, 4, 8, 28)
                : new Color32(255, 60, 70, 220);

            for (int i = 0; i < info.characterCount; i++)
            {
                TMP_CharacterInfo ch = info.characterInfo[i];
                if (!ch.isVisible)
                    continue;

                int meshIndex = ch.materialReferenceIndex;
                int vert = ch.vertexIndex;
                Color32 c = lit;
                if (bursting && (i == m_GlitchCharA || i == m_GlitchCharB))
                    c = dead;

                Color32[] colors = info.meshInfo[meshIndex].colors32;
                colors[vert] = c;
                colors[vert + 1] = c;
                colors[vert + 2] = c;
                colors[vert + 3] = c;
            }

            m_TitleLabel.UpdateVertexData(TMP_VertexDataUpdateFlags.Colors32);
        }

        static void SetNeonUnderlay(TMP_Text tmp, Color neon, float alpha)
        {
            Material mat = tmp.fontMaterial;
            if (mat == null || !mat.HasProperty("_UnderlayColor"))
                return;
            mat.SetColor("_UnderlayColor", new Color(neon.r, neon.g, neon.b, Mathf.Clamp01(alpha)));
        }

        float RngRange(float min, float max) => min + (max - min) * (RngNext() / (float)uint.MaxValue);

        int RngInt(int maxExclusive)
        {
            if (maxExclusive <= 1)
                return 0;
            return (int)(RngNext() % (uint)maxExclusive);
        }

        uint RngNext()
        {
            uint x = m_Rng;
            x ^= x << 13;
            x ^= x >> 17;
            x ^= x << 5;
            m_Rng = x == 0 ? 0xA5F152ADu : x;
            return m_Rng;
        }

        void UpdateHoverHighlight()
        {
            m_HoverButton = ResolveHoverButton();
            m_StartBorder?.SetActive(m_HoverButton == 1);
            m_SettingsBorder?.SetActive(m_HoverButton == 2);
            m_QuitBorder?.SetActive(m_HoverButton == 3);
            m_BackBorder?.SetActive(m_HoverButton == 13);
            m_StartPunch?.SetHighlighted(m_HoverButton == 1);
            m_SettingsPunch?.SetHighlighted(m_HoverButton == 2);
            m_QuitPunch?.SetHighlighted(m_HoverButton == 3);
            m_BackPunch?.SetHighlighted(m_HoverButton == 13);
            if (m_StartGlow != null)
                m_StartGlow.rectTransform.localScale = Vector3.one * (m_HoverButton == 1 ? 1.08f : 1f);
            if (m_SettingsGlow != null)
                m_SettingsGlow.rectTransform.localScale = Vector3.one * (m_HoverButton == 2 ? 1.08f : 1f);
            if (m_QuitGlow != null)
                m_QuitGlow.rectTransform.localScale = Vector3.one * (m_HoverButton == 3 ? 1.08f : 1f);

            // Neon chevrons breathe brighter on hover.
            PulseChevron(
                m_SwipeLeft, m_SwipeLeftBloom, m_SwipeLeftOutline, m_SwipeLeftLed, m_HoverButton == 4);
            PulseChevron(
                m_SwipeRight, m_SwipeRightBloom, m_SwipeRightOutline, m_SwipeRightLed, m_HoverButton == 5);
        }

        void PulseChevron(RectTransform root, Image bloom, Image outline, Image led, bool hover)
        {
            if (root == null || !root.gameObject.activeSelf)
                return;
            float hum = 0.92f + 0.08f * Mathf.Sin(Time.unscaledTime * 3.2f);
            float scale = hover ? 1.14f : 1f;
            root.localScale = new Vector3(scale, scale, 1f);
            if (bloom != null)
            {
                Color c = bloom.color;
                c.a = hover ? 0.75f : 0.5f * hum;
                bloom.color = c;
            }

            if (outline != null)
            {
                Color c = outline.color;
                c.a = hover ? 1f : 0.92f * hum;
                outline.color = c;
            }

            TMP_Text glyph = root.GetComponentInChildren<TMP_Text>(true);
            if (glyph != null)
            {
                Color c = glyph.color;
                c.a = hover ? 1f : 0.9f * hum;
                glyph.color = c;
            }

            if (led != null && led.enabled)
            {
                Color c = led.color;
                c.a = hover ? 1f : 0.88f * hum;
                led.color = c;
            }
        }

        int ResolveHoverButton()
        {
            if (!TryScreenPointer(out Vector2 screen))
                return 0;

            if (m_SettingsOpen)
            {
                if (Hit(m_MusicPrevButton, screen))
                    return 6;
                if (Hit(m_MusicNextButton, screen))
                    return 7;
                if (Hit(m_VolTrack, screen))
                    return 8;
                if (Hit(m_SwipeFeelTrack, screen))
                    return 9;
                if (Hit(m_ConfirmButton, screen))
                    return 10;
                if (Hit(m_MouseSwipeButton, screen))
                    return 11;
                if (Hit(m_ArrowKeysButton, screen))
                    return 12;
                RectTransform back = FindBackButton();
                if (back != null && RectTransformUtility.RectangleContainsScreenPoint(back, screen, null))
                    return 13;
                return 0;
            }

            if (m_SwipeLeft != null && m_SwipeLeft.gameObject.activeSelf
                && RectTransformUtility.RectangleContainsScreenPoint(m_SwipeLeft, screen, null))
                return 4;
            if (m_SwipeRight != null && m_SwipeRight.gameObject.activeSelf
                && RectTransformUtility.RectangleContainsScreenPoint(m_SwipeRight, screen, null))
                return 5;
            if (m_StartButton != null
                && RectTransformUtility.RectangleContainsScreenPoint(m_StartButton, screen, null))
                return 1;
            if (m_SettingsButton != null
                && RectTransformUtility.RectangleContainsScreenPoint(m_SettingsButton, screen, null))
                return 2;
            if (m_QuitButton != null
                && RectTransformUtility.RectangleContainsScreenPoint(m_QuitButton, screen, null))
                return 3;
            return 0;
        }

        RectTransform FindBackButton()
        {
            if (m_SettingsSheet == null)
                return null;
            Transform t = m_SettingsSheet.Find("Back Button");
            return t != null ? t as RectTransform : null;
        }

        void UpdateSettingsSliders()
        {
            if (!m_SettingsOpen)
            {
                m_DragVol = false;
                m_DragSwipeFeel = false;
                return;
            }

            Mouse mouse = Mouse.current;
            if (mouse == null)
                return;

            Vector2 screen = mouse.position.ReadValue();
            bool held = mouse.leftButton.isPressed;
            if (mouse.leftButton.wasPressedThisFrame)
            {
                m_DragVol = Hit(m_VolTrack, screen);
                m_DragSwipeFeel = Hit(m_SwipeFeelTrack, screen);
                if (m_DragVol || m_DragSwipeFeel)
                    m_SliderAteClick = true;
            }

            if (!held)
            {
                m_DragVol = false;
                m_DragSwipeFeel = false;
                return;
            }

            if (m_DragVol && TrySetRangeFromPointer(m_VolTrack, screen, out float vol))
            {
                SoundCloudMusic.Volume = vol;
                RefreshSettingsLabels();
            }

            if (m_DragSwipeFeel && TrySetRangeFromPointer(m_SwipeFeelTrack, screen, out float feel))
            {
                SoundCloudMusic.SwipeFeel01 = feel;
                RefreshSettingsLabels();
            }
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
                    QuitApp();
                return;
            }

            if (m_SettingsOpen)
                return;

            if (SoundCloudMusic.ArrowKeysEnabled)
            {
                if (keyboard.leftArrowKey.wasPressedThisFrame)
                    Swipe(-1);
                else if (keyboard.rightArrowKey.wasPressedThisFrame)
                    Swipe(1);
            }

            if (keyboard.mKey.wasPressedThisFrame)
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
            // Don't treat range-bar drags as clicks / outside-close.
            if (m_SliderAteClick)
            {
                m_SliderAteClick = false;
                return;
            }

            float deltaX = mouse.position.ReadValue().x - m_DragStart.x;
            float swipePx = MouseSwipeThreshold();
            if (!m_SettingsOpen && SoundCloudMusic.MouseSwipeEnabled && Mathf.Abs(deltaX) >= swipePx)
            {
                Swipe(deltaX < 0f ? 1 : -1);
                return;
            }

            int hover = ResolveHoverButton();
            if (m_SettingsOpen)
            {
                if (hover == 13)
                {
                    m_BackPunch?.PulsePunch();
                    CloseSettings();
                }
                else if (hover == 6)
                {
                    SoundCloudMusic.Cycle(-1);
                    RefreshSettingsLabels();
                }
                else if (hover == 7)
                {
                    SoundCloudMusic.Cycle(1);
                    RefreshSettingsLabels();
                    SoundCloudMusic.RefreshTitleViaOEmbed(title =>
                    {
                        if (m_MusicTitle != null)
                            StyleSettingsLine(m_MusicTitle, title, 28f, SettingsInk);
                    });
                }
                else if (hover == 10)
                {
                    SoundCloudMusic.ConfirmKeyIndex = (SoundCloudMusic.ConfirmKeyIndex + 1) % 3;
                    RefreshSettingsLabels();
                }
                else if (hover == 11)
                {
                    SoundCloudMusic.MouseSwipeEnabled = !SoundCloudMusic.MouseSwipeEnabled;
                    RefreshSettingsLabels();
                }
                else if (hover == 12)
                {
                    SoundCloudMusic.ArrowKeysEnabled = !SoundCloudMusic.ArrowKeysEnabled;
                    RefreshSettingsLabels();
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
            else if (hover == 3)
            {
                m_QuitPunch?.PulsePunch();
                QuitApp();
            }
            else if (hover == 4)
                Swipe(-1);
            else if (hover == 5)
                Swipe(1);
        }

        static void QuitApp()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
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
            float stickThresh = StickSwipeThreshold();
            if (stick.x <= -stickThresh)
            {
                Swipe(1);
                m_StickLatched = true;
            }
            else if (stick.x >= stickThresh)
            {
                Swipe(-1);
                m_StickLatched = true;
            }
        }

        static float MouseSwipeThreshold() =>
            Mathf.Lerp(k_MouseSwipePixels * 1.4f, k_MouseSwipePixels * 0.65f, SoundCloudMusic.SwipeFeel01);

        static float StickSwipeThreshold() =>
            Mathf.Lerp(k_StickSwipe * 1.25f, k_StickSwipe * 0.7f, SoundCloudMusic.SwipeFeel01);

        static bool Hit(RectTransform rect, Vector2 screen) =>
            rect != null && RectTransformUtility.RectangleContainsScreenPoint(rect, screen, null);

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
            if (keyboard != null && ReadPcConfirmPressed(keyboard))
                return true;

            bool xrDown = IsNodeButtonPressed(XRNode.RightHand) || IsNodeButtonPressed(XRNode.LeftHand);
            bool xrPressed = xrDown && !m_XrConfirmHeld;
            m_XrConfirmHeld = xrDown;
            return xrPressed;
        }

        static bool ReadPcConfirmPressed(Keyboard keyboard)
        {
            return SoundCloudMusic.ConfirmKeyIndex switch
            {
                1 => keyboard.enterKey.wasPressedThisFrame,
                2 => keyboard.eKey.wasPressedThisFrame,
                _ => keyboard.spaceKey.wasPressedThisFrame,
            };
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
            if (m_SwipeLeft != null)
                m_SwipeLeft.gameObject.SetActive(false);
            if (m_SwipeRight != null)
                m_SwipeRight.gameObject.SetActive(false);
            RefreshSettingsLabels();
        }

        void CloseSettings()
        {
            m_SettingsOpen = false;
            Color modeNeon = m_Carousel.Selected == GameMode.SinglePlayer ? NeonRed : NeonBlue;
            RefreshModeChevrons(modeNeon);
            if (m_SettingsSheet != null)
                m_SettingsSheet.gameObject.SetActive(false);
            if (m_Panel != null)
                m_Panel.gameObject.SetActive(true);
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

        /// <summary>
        /// Screen-edge › : thick neon bloom + bright tube + TMP glyph (always readable).
        /// </summary>
        static RectTransform CreateNeonChevron(
            Transform canvas, string name, bool pointLeft, Vector2 anchor, Vector2 anchored,
            out Image bloom, out Image outline, out Image led)
        {
            var root = new GameObject(name, typeof(RectTransform), typeof(Image));
            root.transform.SetParent(canvas, false);
            RectTransform rect = root.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = anchor;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = anchored;
            rect.sizeDelta = new Vector2(120f, 180f);
            rect.localScale = Vector3.one;

            Image hit = root.GetComponent<Image>();
            hit.sprite = WhiteSprite();
            hit.color = new Color(1f, 1f, 1f, 0.001f);
            hit.raycastTarget = true;

            bloom = AddImage(rect, "Bloom", LiquidGlassSprites.ChevronNeon(), NeonRed);
            bloom.raycastTarget = false;
            Stretch(bloom.rectTransform);
            bloom.rectTransform.offsetMin = new Vector2(-16f, -16f);
            bloom.rectTransform.offsetMax = new Vector2(16f, 16f);
            bloom.color = new Color(NeonRed.r, NeonRed.g, NeonRed.b, 0.55f);
            bloom.rectTransform.localScale = new Vector3(pointLeft ? -1f : 1f, 1f, 1f);

            outline = AddImage(rect, "Tube", LiquidGlassSprites.Chevron(), NeonRed);
            outline.raycastTarget = false;
            Stretch(outline.rectTransform);
            outline.rectTransform.localScale = new Vector3(pointLeft ? -1f : 1f, 1f, 1f);

            // TMP glyph is the fail-safe visible mark (procedural stroke can vanish in some builds).
            var glyphGo = new GameObject("Glyph", typeof(RectTransform), typeof(TextMeshProUGUI));
            glyphGo.transform.SetParent(rect, false);
            TextMeshProUGUI glyph = glyphGo.GetComponent<TextMeshProUGUI>();
            glyph.raycastTarget = false;
            glyph.richText = false;
            // ASCII < > — guillemets often missing from LiberationSans SDF.
            glyph.text = pointLeft ? "<" : ">";
            glyph.fontSize = 128f;
            glyph.fontStyle = FontStyles.Bold;
            glyph.alignment = TextAlignmentOptions.Center;
            glyph.color = Color.white;
            glyph.textWrappingMode = TextWrappingModes.NoWrap;
            glyph.overflowMode = TextOverflowModes.Overflow;
            glyph.outlineWidth = 0.18f;
            glyph.outlineColor = new Color(NeonRed.r, NeonRed.g, NeonRed.b, 0.85f);
            Stretch(glyph.rectTransform);

            // Keep a white Image LED ref for PulseChevron tinting (hidden; glyph is the core).
            led = AddImage(rect, "LED", LiquidGlassSprites.Chevron(), Color.white);
            led.raycastTarget = false;
            led.enabled = false;
            Stretch(led.rectTransform);
            return rect;
        }

        void RefreshModeChevrons(Color modeNeon)
        {
            bool canPrev = m_Carousel.CanMove(-1);
            bool canNext = m_Carousel.CanMove(1);
            if (m_SwipeLeft != null)
                m_SwipeLeft.gameObject.SetActive(canPrev && !m_SettingsOpen);
            if (m_SwipeRight != null)
                m_SwipeRight.gameObject.SetActive(canNext && !m_SettingsOpen);

            TintChevron(m_SwipeLeft, m_SwipeLeftBloom, m_SwipeLeftOutline, modeNeon);
            TintChevron(m_SwipeRight, m_SwipeRightBloom, m_SwipeRightOutline, modeNeon);
        }

        static void TintChevron(RectTransform root, Image bloom, Image tube, Color modeNeon)
        {
            Color neon = modeNeon;
            neon.a = 1f;
            Color soft = modeNeon;
            soft.a = 0.55f;
            if (bloom != null)
                bloom.color = soft;
            if (tube != null)
                tube.color = neon;
            if (root == null)
                return;
            TMP_Text glyph = root.GetComponentInChildren<TMP_Text>(true);
            if (glyph == null)
                return;
            glyph.color = Color.white;
            glyph.outlineColor = new Color(modeNeon.r, modeNeon.g, modeNeon.b, 0.9f);
        }

        static void StyleFightText(TMP_Text tmp, string text, float size, Color color, float tracking)
        {
            tmp.richText = false;
            tmp.text = (text ?? string.Empty).ToUpperInvariant();
            tmp.fontSize = size;
            tmp.fontStyle = FontStyles.Bold;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = color;
            tmp.characterSpacing = tracking;
            tmp.textWrappingMode = TextWrappingModes.NoWrap;
            tmp.overflowMode = TextOverflowModes.Overflow;
            tmp.outlineWidth = 0.1f;
            tmp.outlineColor = new Color(0f, 0f, 0f, 0.55f);
            ApplyFightUnderlay(tmp);
        }

        /// <summary>Detail lines from detail.txt — rich text + anim tags preserved.</summary>
        static void StyleDetailText(TMP_Text tmp, string text, float size, Color color, float tracking)
        {
            tmp.richText = true;
            tmp.text = PrepareDetailMarkup(text);
            tmp.fontSize = size;
            tmp.fontStyle = FontStyles.Bold;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = color;
            tmp.characterSpacing = tracking;
            tmp.textWrappingMode = TextWrappingModes.Normal;
            tmp.overflowMode = TextOverflowModes.Truncate;
            tmp.outlineWidth = 0.1f;
            tmp.outlineColor = new Color(0f, 0f, 0f, 0.55f);
            ApplyFightUnderlay(tmp);
        }

        /// <summary>
        /// Maps &lt;wave&gt;/&lt;pulse&gt;/&lt;flicker&gt;/&lt;shake&gt; to TMP link spans, then uppercases copy.
        /// </summary>
        static string PrepareDetailMarkup(string text)
        {
            if (string.IsNullOrEmpty(text))
                return string.Empty;

            string marked = text;
            marked = WrapAnimAsLink(marked, "wave");
            marked = WrapAnimAsLink(marked, "pulse");
            marked = WrapAnimAsLink(marked, "flicker");
            marked = WrapAnimAsLink(marked, "shake");
            return UpperPreserveRichText(marked);
        }

        static string WrapAnimAsLink(string text, string anim)
        {
            // Case-insensitive <anim>...</anim> → <link="anim">...</link>
            string open = "<" + anim + ">";
            string close = "</" + anim + ">";
            var sb = new System.Text.StringBuilder(text.Length + 16);
            int i = 0;
            while (i < text.Length)
            {
                int start = IndexOfIgnoreCase(text, open, i);
                if (start < 0)
                {
                    sb.Append(text, i, text.Length - i);
                    break;
                }

                sb.Append(text, i, start - i);
                int content = start + open.Length;
                int end = IndexOfIgnoreCase(text, close, content);
                if (end < 0)
                {
                    sb.Append(text, start, text.Length - start);
                    break;
                }

                sb.Append("<link=\"").Append(anim).Append("\">");
                sb.Append(text, content, end - content);
                sb.Append("</link>");
                i = end + close.Length;
            }

            return sb.ToString();
        }

        static int IndexOfIgnoreCase(string haystack, string needle, int start)
        {
            return haystack.IndexOf(needle, start, System.StringComparison.OrdinalIgnoreCase);
        }

        static void ApplyFightUnderlay(TMP_Text tmp)
        {
            tmp.fontMaterial = tmp.fontMaterial;
            Material mat = tmp.fontMaterial;
            if (mat == null || !mat.HasProperty("_UnderlayColor"))
                return;
            mat.EnableKeyword("UNDERLAY_ON");
            mat.SetColor("_UnderlayColor", new Color(0f, 0f, 0f, 0.45f));
            mat.SetFloat("_UnderlayOffsetX", 0.3f);
            mat.SetFloat("_UnderlayOffsetY", -0.3f);
            mat.SetFloat("_UnderlayDilate", 0.15f);
            mat.SetFloat("_UnderlaySoftness", 0.2f);
        }

        /// <summary>Uppercase visible copy; leave TMP tags (&lt;color&gt;, &lt;b&gt;, …) intact.</summary>
        static string UpperPreserveRichText(string text)
        {
            if (string.IsNullOrEmpty(text))
                return string.Empty;

            var sb = new System.Text.StringBuilder(text.Length);
            bool inTag = false;
            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];
                if (c == '<')
                    inTag = true;
                sb.Append(inTag ? c : char.ToUpperInvariant(c));
                if (c == '>')
                    inTag = false;
            }

            return sb.ToString();
        }

        /// <summary>Neon sign — hot white core, blood-saturated tube color + bloom.</summary>
        static void StyleNeonText(TMP_Text tmp, string text, float size, Color neon, float tracking)
        {
            Color face = Color.Lerp(Color.white, neon, 0.06f);
            tmp.text = (text ?? string.Empty).ToUpperInvariant();
            tmp.fontSize = size;
            tmp.fontStyle = FontStyles.Bold;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = face;
            tmp.characterSpacing = tracking;
            tmp.textWrappingMode = TextWrappingModes.NoWrap;
            tmp.overflowMode = TextOverflowModes.Overflow;
            tmp.outlineWidth = 0.4f;
            tmp.outlineColor = neon;

            tmp.fontMaterial = tmp.fontMaterial;
            Material mat = tmp.fontMaterial;
            if (mat == null)
                return;

            if (mat.HasProperty("_UnderlayColor"))
            {
                mat.EnableKeyword("UNDERLAY_ON");
                mat.SetColor("_UnderlayColor", new Color(neon.r, neon.g, neon.b, 0.95f));
                mat.SetFloat("_UnderlayOffsetX", 0f);
                mat.SetFloat("_UnderlayOffsetY", -0.1f);
                mat.SetFloat("_UnderlayDilate", 1f);
                mat.SetFloat("_UnderlaySoftness", 0.75f);
            }

            if (mat.HasProperty("_GlowColor"))
            {
                mat.EnableKeyword("GLOW_ON");
                mat.SetColor("_GlowColor", neon * 1.35f);
                if (mat.HasProperty("_GlowPower"))
                    mat.SetFloat("_GlowPower", 0.95f);
                if (mat.HasProperty("_GlowOuter"))
                    mat.SetFloat("_GlowOuter", 0.65f);
                if (mat.HasProperty("_GlowInner"))
                    mat.SetFloat("_GlowInner", 0.05f);
            }
        }
    }
}
