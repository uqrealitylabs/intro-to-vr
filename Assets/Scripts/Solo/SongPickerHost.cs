using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace IntroToVR.Boxing
{
    /// <summary>
    /// Pre-round mannequin + thought-bubble song menu (liquid-glass, home accents).
    /// </summary>
    public sealed class SongPickerHost : MonoBehaviour
    {
        const string k_MannequinResource = "Solo/Mannequin";

        static readonly Color NeonRed = new(1f, 0.04f, 0.1f, 1f);
        static readonly Color NeonBlue = new(0.08f, 0.42f, 1f, 1f);
        static readonly Color GlassDark = new(0.08f, 0.09f, 0.12f, 0.86f);
        static readonly Color ButtonDark = new(0.14f, 0.15f, 0.19f, 0.96f);
        static readonly Color Ink = new(0.96f, 0.97f, 1f, 1f);
        static readonly Color Muted = new(0.62f, 0.68f, 0.78f, 1f);

        SongChartCatalog m_Catalog;
        SongChartPlayer m_Player;
        BlockSpawner m_Spawner;
        GameSession m_Session;
        Transform m_Bubble;
        TMP_Text m_TitleText;
        TMP_Text m_MetaText;
        TMP_Text m_DiffLabel;
        Vector3 m_RingCenter;
        InputAction m_Prev;
        InputAction m_Next;
        InputAction m_Submit;
        int m_Index;
        bool m_Open = true;
        bool m_Exiting;

        public static SongPickerHost Create(
            Transform parent,
            Vector3 ringCenter,
            float deckY,
            SongChartCatalog catalog,
            SongChartPlayer player,
            BlockSpawner spawner,
            GameSession session)
        {
            var go = new GameObject("Song Picker");
            go.transform.SetParent(parent, false);
            SongPickerHost host = go.AddComponent<SongPickerHost>();
            host.m_Catalog = catalog;
            host.m_Player = player;
            host.m_Spawner = spawner;
            host.m_Session = session;
            host.m_RingCenter = ringCenter;
            host.BuildVisual(ringCenter, deckY);
            host.m_Index = SoundCloudMusic.Index;
            SoundCloudMusic.Select(host.m_Index);
            host.RefreshBubble();
            return host;
        }

        void OnEnable()
        {
            m_Prev = new InputAction("SongPrev", InputActionType.Button);
            m_Prev.AddBinding("<Keyboard>/leftArrow");
            m_Next = new InputAction("SongNext", InputActionType.Button);
            m_Next.AddBinding("<Keyboard>/rightArrow");
            m_Submit = new InputAction("SongSubmit", InputActionType.Button);
            m_Submit.AddBinding("<Keyboard>/enter");
            m_Submit.AddBinding("<Keyboard>/numpadEnter");
            m_Submit.AddBinding("<Keyboard>/space");
            m_Prev.Enable();
            m_Next.Enable();
            m_Submit.Enable();
        }

        void OnDisable()
        {
            m_Prev?.Disable();
            m_Next?.Disable();
            m_Submit?.Disable();
            m_Prev?.Dispose();
            m_Next?.Dispose();
            m_Submit?.Dispose();
            m_Prev = m_Next = m_Submit = null;
        }

        void BuildVisual(Vector3 ringCenter, float deckY)
        {
            transform.position = new Vector3(ringCenter.x + 0.35f, deckY, ringCenter.z + 0.9f);
            FaceCameraFlat();
            if (!TrySpawnMannequin())
                SpawnFallbackBody();
            BuildThoughtBubble();
        }

        bool TrySpawnMannequin()
        {
            GameObject prefab = Resources.Load<GameObject>(k_MannequinResource);
            if (prefab == null)
                return false;

            GameObject mannequin = Object.Instantiate(prefab, transform, false);
            mannequin.name = "Picker Mannequin";
            mannequin.transform.localPosition = Vector3.zero;
            mannequin.transform.localRotation = Quaternion.identity;
            mannequin.transform.localScale = Vector3.one;

            foreach (Animator animator in mannequin.GetComponentsInChildren<Animator>(true))
                animator.enabled = false;
            foreach (Collider col in mannequin.GetComponentsInChildren<Collider>(true))
                col.enabled = false;

            Material body = Resources.Load<Material>("StartMenu/Mannequin_Man");
            if (body != null)
            {
                foreach (Renderer renderer in mannequin.GetComponentsInChildren<Renderer>(true))
                {
                    Material[] mats = renderer.sharedMaterials;
                    for (int i = 0; i < mats.Length; i++)
                        mats[i] = body;
                    renderer.sharedMaterials = mats;
                }
            }

            mannequin.AddComponent<PickerFlex>();
            return true;
        }

        void SpawnFallbackBody()
        {
            GameObject body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            body.name = "Fallback Body";
            body.transform.SetParent(transform, false);
            body.transform.localPosition = new Vector3(0f, 0.95f, 0f);
            body.transform.localScale = new Vector3(0.5f, 0.9f, 0.5f);
            Object.Destroy(body.GetComponent<Collider>());
        }

        void BuildThoughtBubble()
        {
            Sprite panelSprite = PickerGlass.RoundedPanel();
            Sprite pillSprite = PickerGlass.Pill();

            var canvasObject = new GameObject(
                "Thought Bubble", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasObject.transform.SetParent(transform, false);
            canvasObject.transform.localPosition = new Vector3(0f, 2.4f, 0f);
            Canvas canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.worldCamera = Camera.main;
            canvasObject.GetComponent<RectTransform>().sizeDelta = new Vector2(920f, 420f);
            canvasObject.transform.localScale = Vector3.one * 0.0035f;
            m_Bubble = canvasObject.transform;

            // Shadow + rim + fill (home liquid glass).
            Image shadow = AddSliced(m_Bubble, "Glass Shadow", panelSprite, new Color(0f, 0f, 0f, 0.4f));
            Stretch(shadow.rectTransform, new Vector2(-14f, -16f), new Vector2(14f, 6f));
            shadow.rectTransform.anchoredPosition = new Vector2(0f, -8f);

            Image rim = AddSliced(m_Bubble, "Glass Rim", panelSprite, new Color(NeonRed.r, NeonRed.g, NeonRed.b, 0.38f));
            Stretch(rim.rectTransform, new Vector2(-6f, -6f), new Vector2(6f, 6f));

            Image fill = AddSliced(m_Bubble, "Glass Fill", panelSprite, GlassDark);
            Stretch(fill.rectTransform);

            // Thought-bubble tail (same glass fill).
            Image tail = AddSliced(m_Bubble, "Tail", panelSprite, GlassDark);
            RectTransform tailRt = tail.rectTransform;
            tailRt.anchorMin = tailRt.anchorMax = new Vector2(0.5f, 0f);
            tailRt.pivot = new Vector2(0.5f, 1f);
            tailRt.anchoredPosition = new Vector2(0f, 10f);
            tailRt.sizeDelta = new Vector2(48f, 40f);
            tailRt.localRotation = Quaternion.Euler(0f, 0f, 45f);

            Image tailRim = AddSliced(m_Bubble, "Tail Rim", panelSprite,
                new Color(NeonRed.r, NeonRed.g, NeonRed.b, 0.28f));
            RectTransform tailRimRt = tailRim.rectTransform;
            tailRimRt.anchorMin = tailRimRt.anchorMax = new Vector2(0.5f, 0f);
            tailRimRt.pivot = new Vector2(0.5f, 1f);
            tailRimRt.anchoredPosition = new Vector2(0f, 8f);
            tailRimRt.sizeDelta = new Vector2(56f, 48f);
            tailRimRt.localRotation = Quaternion.Euler(0f, 0f, 45f);
            tailRim.transform.SetSiblingIndex(tail.transform.GetSiblingIndex());

            m_TitleText = CreateInkLabel(m_Bubble, "Title", 42f, FontStyles.Bold);
            RectTransform titleRt = m_TitleText.rectTransform;
            titleRt.anchorMin = new Vector2(0.12f, 0.55f);
            titleRt.anchorMax = new Vector2(0.88f, 0.88f);
            titleRt.offsetMin = titleRt.offsetMax = Vector2.zero;
            m_TitleText.alignment = TextAlignmentOptions.Center;
            m_TitleText.characterSpacing = 2f;

            m_MetaText = CreateInkLabel(m_Bubble, "Meta", 22f, FontStyles.Normal);
            m_MetaText.color = Muted;
            RectTransform metaRt = m_MetaText.rectTransform;
            metaRt.anchorMin = new Vector2(0.12f, 0.38f);
            metaRt.anchorMax = new Vector2(0.88f, 0.55f);
            metaRt.offsetMin = metaRt.offsetMax = Vector2.zero;
            m_MetaText.alignment = TextAlignmentOptions.Center;

            // Home-style < > chevrons on the bubble.
            CreateChevron(m_Bubble, "Prev", "<", new Vector2(-390f, 20f), NeonBlue, () => Cycle(-1));
            CreateChevron(m_Bubble, "Next", ">", new Vector2(390f, 20f), NeonRed, () => Cycle(1));

            // Glass pills: DIFF + LET'S GO.
            m_DiffLabel = CreateGlassButton(
                m_Bubble, pillSprite, "Diff", DifficultySettings.Label,
                new Vector2(-110f, -130f), 200f, NeonBlue, CycleDifficulty);
            CreateGlassButton(
                m_Bubble, pillSprite, "Go", "LET'S GO",
                new Vector2(130f, -130f), 240f, NeonRed, Confirm);
        }

        void CreateChevron(
            Transform parent, string name, string glyph, Vector2 anchored, Color neon,
            UnityEngine.Events.UnityAction onClick)
        {
            var hit = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            hit.transform.SetParent(parent, false);
            RectTransform rt = hit.GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = anchored;
            rt.sizeDelta = new Vector2(110f, 160f);
            Image hitImage = hit.GetComponent<Image>();
            hitImage.color = new Color(1f, 1f, 1f, 0.001f);
            hit.GetComponent<Button>().onClick.AddListener(onClick);

            TMP_Text label = CreateInkLabel(hit.transform, "Glyph", 96f, FontStyles.Bold);
            label.text = glyph;
            label.color = Ink;
            label.outlineWidth = 0.22f;
            label.outlineColor = neon;
            Stretch(label.rectTransform);
            label.alignment = TextAlignmentOptions.Center;
            label.raycastTarget = false;
        }

        TMP_Text CreateGlassButton(
            Transform parent, Sprite pill, string name, string label, Vector2 anchored,
            float width, Color neon, UnityEngine.Events.UnityAction onClick)
        {
            var glowGo = new GameObject(name + " Glow", typeof(RectTransform), typeof(Image));
            glowGo.transform.SetParent(parent, false);
            Image glow = glowGo.GetComponent<Image>();
            glow.sprite = pill;
            glow.type = Image.Type.Sliced;
            glow.color = new Color(neon.r, neon.g, neon.b, 0.22f);
            glow.raycastTarget = false;
            RectTransform glowRt = glow.rectTransform;
            glowRt.anchorMin = glowRt.anchorMax = new Vector2(0.5f, 0.5f);
            glowRt.sizeDelta = new Vector2(width + 16f, 72f);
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
            shell.color = Color.Lerp(ButtonDark, neon, 0.42f);
            shell.color = new Color(shell.color.r, shell.color.g, shell.color.b, 0.96f);
            buttonGo.GetComponent<Button>().onClick.AddListener(onClick);

            Image lip = AddSliced(buttonGo.transform, "Pad Lip", pill,
                Color.Lerp(new Color(1f, 1f, 1f, 0.18f), neon, 0.45f));
            Stretch(lip.rectTransform, new Vector2(3f, 3f), new Vector2(-3f, -3f));

            Image face = AddSliced(buttonGo.transform, "Pad Face", pill,
                Color.Lerp(new Color(0.16f, 0.17f, 0.22f, 0.55f), neon, 0.38f));
            Stretch(face.rectTransform, new Vector2(8f, 8f), new Vector2(-8f, -8f));

            TMP_Text text = CreateInkLabel(buttonGo.transform, "Label", 26f, FontStyles.Bold);
            text.text = label;
            text.characterSpacing = 4f;
            Stretch(text.rectTransform);
            text.alignment = TextAlignmentOptions.Center;
            text.raycastTarget = false;
            return text;
        }

        void CycleDifficulty()
        {
            if (!m_Open || m_Exiting)
                return;
            DifficultySettings.Cycle(1);
            if (m_DiffLabel != null)
                m_DiffLabel.text = DifficultySettings.Label;
            RefreshBubble();
        }

        void Update()
        {
            if (m_Exiting)
                return;
            FaceCameraFlat();
            BillBoardBubble();
            if (!m_Open)
                return;
            if (m_Prev != null && m_Prev.WasPressedThisFrame())
                Cycle(-1);
            else if (m_Next != null && m_Next.WasPressedThisFrame())
                Cycle(1);
            else if (m_Submit != null && m_Submit.WasPressedThisFrame())
                Confirm();
        }

        void BillBoardBubble()
        {
            if (m_Bubble == null || Camera.main == null)
                return;
            Vector3 toCam = Camera.main.transform.position - m_Bubble.position;
            if (toCam.sqrMagnitude > 1e-4f)
                m_Bubble.rotation = Quaternion.LookRotation(-toCam.normalized, Vector3.up);
        }

        void Cycle(int delta)
        {
            if (!m_Open || m_Exiting)
                return;
            var tracks = SoundCloudMusic.Tracks;
            if (tracks.Count == 0)
                return;

            m_Index = ((m_Index + delta) % tracks.Count + tracks.Count) % tracks.Count;
            SoundCloudMusic.Select(m_Index);
            RefreshBubble();
        }

        SoundCloudMusic.Track SelectedTrack()
        {
            var tracks = SoundCloudMusic.Tracks;
            if (tracks.Count == 0)
                return SoundCloudMusic.Current;
            return tracks[Mathf.Clamp(m_Index, 0, tracks.Count - 1)];
        }

        void RefreshBubble()
        {
            var tracks = SoundCloudMusic.Tracks;
            if (tracks.Count == 0)
            {
                if (m_TitleText != null)
                    m_TitleText.text = "NO TRACKS";
                if (m_MetaText != null)
                    m_MetaText.text = "Press LET'S GO to start";
                return;
            }

            SoundCloudMusic.Track t = SelectedTrack();
            if (m_TitleText != null)
                m_TitleText.text = (t.title ?? "TRACK").ToUpperInvariant();
            if (m_MetaText != null)
            {
                m_MetaText.text =
                    $"{DifficultySettings.Label}   ·   CUES  O   >   <   ^";
            }

            if (m_DiffLabel != null)
                m_DiffLabel.text = DifficultySettings.Label;
        }

        void Confirm()
        {
            if (!m_Open || m_Exiting)
                return;
            m_Open = false;
            m_Exiting = true;
            StartCoroutine(PopJumpAndStart());
        }

        IEnumerator PopJumpAndStart()
        {
            SoundCloudMusic.Select(m_Index);
            SoundCloudMusic.Track track = SelectedTrack();

            // Optional JSON intro (first ~10s); the rest is song-seeded, not hardcoded per track.
            SongChartCatalog.TryLoadAuthored(track.url, track.title, out SongChart intro);
            SongChart chart = SongChartCatalog.BuildPlayableSession(
                track.url ?? "fallback", track.title, intro);

            m_Player?.StopPreview();
            m_Player?.Begin(chart, track);
            m_Spawner?.ConfigureChart(chart, m_Player, DifficultySettings.LeadTime);

            if (m_Bubble != null)
            {
                Vector3 bubbleScale = m_Bubble.localScale;
                float pop = 0f;
                while (pop < 1f)
                {
                    pop += Time.unscaledDeltaTime * 6f;
                    float squash = 1f + Mathf.Sin(Mathf.Clamp01(pop) * Mathf.PI) * 0.28f;
                    float shrink = pop < 0.4f ? 1f : Mathf.Clamp01(1f - (pop - 0.4f) * 2.4f);
                    m_Bubble.localScale = bubbleScale * squash * shrink;
                    yield return null;
                }

                m_Bubble.gameObject.SetActive(false);
            }

            Vector3 start = transform.position;
            Vector3 away = start - m_RingCenter;
            away.y = 0f;
            if (away.sqrMagnitude < 0.01f)
                away = Vector3.right;
            away.Normalize();
            Vector3 end = start + away * 5.5f + Vector3.up * 0.15f;

            float t = 0f;
            const float duration = 0.75f;
            while (t < duration)
            {
                t += Time.unscaledDeltaTime;
                float u = Mathf.Clamp01(t / duration);
                float arc = 2.6f * 4f * u * (1f - u);
                transform.position = Vector3.Lerp(start, end, u) + Vector3.up * arc;
                transform.Rotate(0f, 420f * Time.unscaledDeltaTime, 0f, Space.World);
                yield return null;
            }

            m_Session?.StartSession();
            Destroy(gameObject);
        }

        void FaceCameraFlat()
        {
            Camera cam = Camera.main;
            if (cam == null)
                return;
            Vector3 flat = cam.transform.position - transform.position;
            flat.y = 0f;
            if (flat.sqrMagnitude > 1e-4f)
                transform.rotation = Quaternion.LookRotation(flat.normalized, Vector3.up);
        }

        static TMP_Text CreateInkLabel(Transform parent, string name, float size, FontStyles style)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
            go.transform.SetParent(parent, false);
            var tmp = go.GetComponent<TextMeshProUGUI>();
            tmp.fontSize = size;
            tmp.fontStyle = style;
            tmp.color = Ink;
            tmp.textWrappingMode = TextWrappingModes.Normal;
            tmp.richText = true;
            tmp.raycastTarget = false;
            tmp.outlineWidth = 0.18f;
            tmp.outlineColor = new Color(0f, 0f, 0f, 0.55f);
            return tmp;
        }

        static Image AddSliced(Transform parent, string name, Sprite sprite, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            Image image = go.GetComponent<Image>();
            image.sprite = sprite;
            image.type = Image.Type.Sliced;
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        static void Stretch(RectTransform rt) =>
            Stretch(rt, Vector2.zero, Vector2.zero);

        static void Stretch(RectTransform rt, Vector2 min, Vector2 max)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.offsetMin = min;
            rt.offsetMax = max;
        }

        /// <summary>Minimal liquid-glass sprites (Solo can't reference StartMenu asmdef).</summary>
        static class PickerGlass
        {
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
        }

        sealed class PickerFlex : MonoBehaviour
        {
            Transform m_ArmL, m_ArmR, m_ForeL, m_ForeR;
            Quaternion m_ArmL0, m_ArmR0, m_ForeL0, m_ForeR0;
            float m_Time;
            bool m_Ready;

            void Start()
            {
                m_ArmL = FindBone("arm_stretch.l");
                m_ArmR = FindBone("arm_stretch.r");
                m_ForeL = FindBone("forearm_stretch.l");
                m_ForeR = FindBone("forearm_stretch.r");
                if (m_ArmL == null || m_ArmR == null)
                    return;
                m_ArmL0 = m_ArmL.localRotation;
                m_ArmR0 = m_ArmR.localRotation;
                m_ForeL0 = m_ForeL != null ? m_ForeL.localRotation : Quaternion.identity;
                m_ForeR0 = m_ForeR != null ? m_ForeR.localRotation : Quaternion.identity;
                m_Ready = true;
            }

            void LateUpdate()
            {
                if (!m_Ready)
                    return;
                m_Time += Time.deltaTime;
                float pulse = 0.5f + 0.5f * Mathf.Sin(m_Time * 3.2f);
                float big = 0.55f + 0.45f * Mathf.Sin(m_Time * 1.4f);
                m_ArmL.localRotation = m_ArmL0 * Quaternion.Euler(-55f * big, 0f, 35f * pulse);
                m_ArmR.localRotation = m_ArmR0 * Quaternion.Euler(-55f * big, 0f, -35f * pulse);
                if (m_ForeL != null)
                    m_ForeL.localRotation = m_ForeL0 * Quaternion.Euler(0f, 0f, -70f * big);
                if (m_ForeR != null)
                    m_ForeR.localRotation = m_ForeR0 * Quaternion.Euler(0f, 0f, 70f * big);
            }

            Transform FindBone(string exactName)
            {
                foreach (Transform t in GetComponentsInChildren<Transform>(true))
                {
                    if (string.Equals(t.name, exactName, System.StringComparison.OrdinalIgnoreCase))
                        return t;
                }

                return null;
            }
        }
    }
}
