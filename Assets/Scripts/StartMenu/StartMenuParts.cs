using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.UI;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace IntroToVR.Boxing
{
    /// <summary>Procedural sliced sprites for rounded liquid-glass panels.</summary>
    public static class LiquidGlassSprites
    {
        static Sprite s_Rounded;
        static Sprite s_Pill;
        static Sprite s_PillOutline;
        static Sprite s_Chevron;
        static Sprite s_ChevronNeon;

        public static Sprite RoundedPanel()
        {
            if (s_Rounded != null)
                return s_Rounded;
            s_Rounded = BuildRounded(128, 128, 36, 18);
            return s_Rounded;
        }

        public static Sprite Pill()
        {
            if (s_Pill != null)
                return s_Pill;
            s_Pill = BuildRounded(128, 64, 32, 16);
            return s_Pill;
        }

        /// <summary>Hollow pill ring — soft neon outline that follows the button curve.</summary>
        public static Sprite PillOutline()
        {
            if (s_PillOutline != null)
                return s_PillOutline;
            // Capsule ring: radius = half-height so corners match the pill face.
            s_PillOutline = BuildRoundedOutline(256, 128, 64, 5.5f, 32);
            return s_PillOutline;
        }

        /// <summary>Soft neon bloom of a ❯ chevron (flip X for left).</summary>
        public static Sprite ChevronNeon()
        {
            if (s_ChevronNeon != null)
                return s_ChevronNeon;
            s_ChevronNeon = BuildChevronStroke(192, 240, core: false);
            return s_ChevronNeon;
        }

        /// <summary>Bright filled ❯ core of the chevron.</summary>
        public static Sprite Chevron()
        {
            if (s_Chevron != null)
                return s_Chevron;
            s_Chevron = BuildChevronStroke(192, 240, core: true);
            return s_Chevron;
        }

        static Sprite BuildRounded(int width, int height, float radius, int border)
        {
            var tex = new Texture2D(width, height, TextureFormat.RGBA32, false)
            {
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear,
            };

            float r = radius;
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    float alpha = RoundedAlpha(x + 0.5f, y + 0.5f, width, height, r);
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                }
            }

            tex.Apply(false, true);
            return Sprite.Create(
                tex,
                new Rect(0, 0, width, height),
                new Vector2(0.5f, 0.5f),
                100f,
                0,
                SpriteMeshType.FullRect,
                new Vector4(border, border, border, border));
        }

        static float RoundedAlpha(float x, float y, int w, int h, float radius)
        {
            float ax = Mathf.Min(x, w - x);
            float ay = Mathf.Min(y, h - y);
            if (ax >= radius || ay >= radius)
                return 1f;

            float dx = radius - ax;
            float dy = radius - ay;
            float dist = Mathf.Sqrt(dx * dx + dy * dy);
            // Soft edge for liquid feel.
            return Mathf.Clamp01(1f - (dist - radius + 1.25f) / 1.25f);
        }

        static Sprite BuildRoundedOutline(int width, int height, float radius, float thickness, int border)
        {
            var tex = new Texture2D(width, height, TextureFormat.RGBA32, false)
            {
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear,
            };

            float halfW = width * 0.5f;
            float halfH = height * 0.5f;
            // Keep the tube inside the texture; radius capped to capsule ends.
            float inset = thickness * 1.6f + 4f;
            float boxW = halfW - inset;
            float boxH = halfH - inset;
            float r = Mathf.Min(radius, Mathf.Min(boxW, boxH));
            float coreSoft = 1.1f;
            float glowSoft = 5.5f;

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    float px = (x + 0.5f) - halfW;
                    float py = (y + 0.5f) - halfH;
                    float sd = SdRoundedBox(px, py, boxW, boxH, r);
                    float band = Mathf.Abs(sd) - thickness * 0.5f;
                    float core = 1f - Mathf.SmoothStep(-coreSoft, coreSoft, band);
                    float glow = (1f - Mathf.SmoothStep(-glowSoft, glowSoft, band)) * 0.55f;
                    float alpha = Mathf.Clamp01(Mathf.Max(core, glow));
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                }
            }

            tex.Apply(false, true);
            return Sprite.Create(
                tex,
                new Rect(0, 0, width, height),
                new Vector2(0.5f, 0.5f),
                100f,
                0,
                SpriteMeshType.FullRect,
                new Vector4(border, border, border, border));
        }

        // Signed distance to a rounded box centered at origin.
        static float SdRoundedBox(float px, float py, float halfW, float halfH, float radius)
        {
            float qx = Mathf.Abs(px) - halfW + radius;
            float qy = Mathf.Abs(py) - halfH + radius;
            float outside = Mathf.Sqrt(Mathf.Max(qx, 0f) * Mathf.Max(qx, 0f) + Mathf.Max(qy, 0f) * Mathf.Max(qy, 0f));
            float inside = Mathf.Min(Mathf.Max(qx, qy), 0f);
            return outside + inside - radius;
        }

        /// <param name="core">
        /// True = bright filled tube; false = soft outer bloom (same path, wider).
        /// Chunky on purpose — hairline strokes vanish at UI scale.
        /// </param>
        static Sprite BuildChevronStroke(int width, int height, bool core)
        {
            var tex = new Texture2D(width, height, TextureFormat.RGBA32, false)
            {
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear,
            };

            float halfW = width * 0.5f;
            float halfH = height * 0.5f;
            var tip = new Vector2(halfW * 0.46f, 0f);
            var top = new Vector2(-halfW * 0.4f, halfH * 0.68f);
            var bot = new Vector2(-halfW * 0.4f, -halfH * 0.68f);
            float tubeR = core ? 11f : 22f;
            float soft = core ? 2.2f : 10f;

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    var p = new Vector2((x + 0.5f) - halfW, (y + 0.5f) - halfH);
                    float d = Mathf.Min(SdSegment(p, tip, top), SdSegment(p, tip, bot));
                    float alpha = 1f - Mathf.SmoothStep(tubeR - soft, tubeR + soft, d);
                    if (!core)
                        alpha *= 0.7f;
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.Clamp01(alpha)));
                }
            }

            tex.Apply(false, true);
            return Sprite.Create(
                tex, new Rect(0, 0, width, height), new Vector2(0.5f, 0.5f), 100f, 0,
                SpriteMeshType.FullRect);
        }

        static float SdSegment(Vector2 p, Vector2 a, Vector2 b)
        {
            Vector2 pa = p - a;
            Vector2 ba = b - a;
            float h = Mathf.Clamp01(Vector2.Dot(pa, ba) / Vector2.Dot(ba, ba));
            return (pa - ba * h).magnitude;
        }
    }

    /// <summary>
    /// Soft neon pill outline on hover — follows the curved button edge.
    /// Tint follows menu mode (red Solo / blue Multi).
    /// </summary>
    public class ClockwiseBorderHighlight : MonoBehaviour
    {
        // Hug the pad so the tube tracks the pill curve.
        const float k_Outset = 5f;
        const float k_FadeSpeed = 7f;

        Image m_Ring;
        bool m_Active;
        float m_Alpha;
        Color m_Tint = Color.white;

        public static ClockwiseBorderHighlight Attach(RectTransform button, Sprite outline, Color tint)
        {
            var go = new GameObject("Neon Pill Outline", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(button, false);
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = new Vector2(-k_Outset, -k_Outset);
            rect.offsetMax = new Vector2(k_Outset, k_Outset);

            Image ring = go.GetComponent<Image>();
            ring.sprite = outline;
            ring.type = Image.Type.Sliced;
            ring.raycastTarget = false;
            ring.preserveAspect = false;
            ring.color = new Color(tint.r, tint.g, tint.b, 0f);

            ClockwiseBorderHighlight border = go.AddComponent<ClockwiseBorderHighlight>();
            border.m_Ring = ring;
            border.SetTint(tint);
            border.SetActive(false);
            return border;
        }

        public void SetTint(Color tint)
        {
            // Soft neon: keep hue, lift a touch toward white for glow.
            m_Tint = Color.Lerp(tint, Color.white, 0.14f);
            m_Tint.a = 1f;
            ApplyColor();
        }

        public void SetActive(bool active)
        {
            m_Active = active;
            gameObject.SetActive(true);
        }

        void Update()
        {
            if (m_Ring == null)
                return;
            float target = m_Active ? 1f : 0f;
            m_Alpha = Mathf.MoveTowards(m_Alpha, target, Time.unscaledDeltaTime * k_FadeSpeed);
            ApplyColor();
        }

        void ApplyColor()
        {
            if (m_Ring == null)
                return;
            float hum = 0.88f + 0.12f * Mathf.Sin(Time.unscaledTime * 3.4f);
            Color c = m_Tint;
            c.a = m_Alpha * 0.95f * hum;
            m_Ring.color = c;
        }
    }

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

    /// <summary>
    /// Soft scene capture behind the glass — visible blur, still readable (not mush).
    /// </summary>
    public class MenuSceneBlur : MonoBehaviour
    {
        // ~4× downsample ≈ light frosted glass; 8× was too muddy.
        const float k_Downsample = 4.25f;

        RawImage m_Image;
        Camera m_Source;
        Camera m_BlurCam;
        RenderTexture m_Rt;
        int m_W;
        int m_H;

        public static MenuSceneBlur Create(RectTransform host, Sprite roundedMask, Camera source)
        {
            var go = new GameObject("Scene Blur", typeof(RectTransform), typeof(Image), typeof(Mask));
            go.transform.SetParent(host, false);
            go.transform.SetAsFirstSibling();

            RectTransform rect = go.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            Image maskGraphic = go.GetComponent<Image>();
            maskGraphic.sprite = roundedMask;
            maskGraphic.type = Image.Type.Sliced;
            maskGraphic.color = Color.white;
            maskGraphic.raycastTarget = false;

            Mask mask = go.GetComponent<Mask>();
            mask.showMaskGraphic = false;

            var viewGo = new GameObject("Blur View", typeof(RectTransform), typeof(RawImage));
            viewGo.transform.SetParent(go.transform, false);
            RectTransform viewRect = viewGo.GetComponent<RectTransform>();
            viewRect.anchorMin = Vector2.zero;
            viewRect.anchorMax = Vector2.one;
            viewRect.offsetMin = Vector2.zero;
            viewRect.offsetMax = Vector2.zero;

            RawImage view = viewGo.GetComponent<RawImage>();
            view.raycastTarget = false;
            // Keep the fly-around readable through the glass.
            view.color = new Color(1f, 1f, 1f, 0.78f);

            MenuSceneBlur blur = go.AddComponent<MenuSceneBlur>();
            blur.m_Image = view;
            blur.m_Source = source;
            blur.EnsurePipeline();
            return blur;
        }

        public void SetSource(Camera source) => m_Source = source;

        void LateUpdate()
        {
            if (m_Source == null || !m_Source.isActiveAndEnabled)
            {
                JudgeDofRig rig = FindAnyObjectByType<JudgeDofRig>();
                if (rig != null)
                    m_Source = rig.ActiveCamera;
            }

            if (m_Source == null)
                return;

            EnsurePipeline();
            if (m_BlurCam == null)
                return;

            Transform src = m_Source.transform;
            m_BlurCam.transform.SetPositionAndRotation(src.position, src.rotation);
            m_BlurCam.fieldOfView = m_Source.fieldOfView;
            m_BlurCam.nearClipPlane = m_Source.nearClipPlane;
            m_BlurCam.farClipPlane = m_Source.farClipPlane;
            m_BlurCam.cullingMask = m_Source.cullingMask;
            m_BlurCam.backgroundColor = m_Source.backgroundColor;
            m_BlurCam.clearFlags = m_Source.clearFlags;
        }

        void EnsurePipeline()
        {
            int w = Mathf.Max(16, Mathf.RoundToInt(Screen.width / k_Downsample));
            int h = Mathf.Max(16, Mathf.RoundToInt(Screen.height / k_Downsample));
            if (m_Rt != null && m_W == w && m_H == h && m_BlurCam != null)
                return;

            ReleaseRt();
            m_W = w;
            m_H = h;
            m_Rt = new RenderTexture(w, h, 16, GraphicsFormat.R8G8B8A8_UNorm)
            {
                name = "MenuSceneBlurRT",
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp,
            };
            m_Rt.Create();

            if (m_BlurCam == null)
            {
                var camGo = new GameObject("Menu Blur Camera");
                camGo.transform.SetParent(transform, false);
                m_BlurCam = camGo.AddComponent<Camera>();
                m_BlurCam.depth = -100f;
                m_BlurCam.allowHDR = false;
                m_BlurCam.allowMSAA = false;
            }

            m_BlurCam.targetTexture = m_Rt;
            if (m_Image != null)
                m_Image.texture = m_Rt;
        }

        void OnDisable()
        {
            if (m_BlurCam != null)
                m_BlurCam.enabled = false;
        }

        void OnEnable()
        {
            if (m_BlurCam != null)
                m_BlurCam.enabled = true;
        }

        void OnDestroy() => ReleaseRt();

        void ReleaseRt()
        {
            if (m_BlurCam != null)
                m_BlurCam.targetTexture = null;
            if (m_Rt != null)
            {
                m_Rt.Release();
                Destroy(m_Rt);
                m_Rt = null;
            }
        }
    }

    /// <summary>
    /// Superhot-inspired mannequin built from primitives (white body, bold gloves).
    /// Plays punch / face-punch / chicken-dance loops driven entirely in code.
    /// </summary>
    public class SuperhotMannequin : MonoBehaviour
    {
        public enum Clip
        {
            Idle,
            PunchBox,
            FacePunch,
            ChickenDance,
        }

        Transform m_Torso;
        Transform m_Head;
        Transform m_LeftArm;
        Transform m_RightArm;
        Transform m_LeftFore;
        Transform m_RightFore;
        Transform m_LeftGlove;
        Transform m_RightGlove;
        Vector3 m_BaseLocalPos;
        Clip m_Clip = Clip.Idle;
        float m_Time;
        float m_Speed = 1f;
        AudioSource m_Audio;
        AudioClip m_PunchClip;
        bool m_PunchLatched;

        public static SuperhotMannequin Create(
            Transform parent, string name, Vector3 position, Color body, Color glove,
            AudioClip punchSound = null)
        {
            var root = new GameObject(name);
            root.transform.SetParent(parent, false);
            root.transform.position = position;
            SuperhotMannequin dummy = root.AddComponent<SuperhotMannequin>();
            dummy.m_BaseLocalPos = root.transform.localPosition;
            dummy.Build(body, glove);
            dummy.m_PunchClip = punchSound;
            dummy.m_Audio = root.AddComponent<AudioSource>();
            dummy.m_Audio.playOnAwake = false;
            dummy.m_Audio.spatialBlend = 0.85f;
            return dummy;
        }

        public void Play(Clip clip)
        {
            m_Clip = clip;
            m_Time = 0f;
            m_PunchLatched = false;
            ResetPose();
        }

        public void SetPlaybackSpeed(float speed) => m_Speed = Mathf.Max(0.05f, speed);

        void Update()
        {
            m_Time += Time.deltaTime * m_Speed;
            switch (m_Clip)
            {
                case Clip.PunchBox:
                    AnimatePunchBox();
                    break;
                case Clip.FacePunch:
                    AnimateFacePunch();
                    break;
                case Clip.ChickenDance:
                    AnimateChickenDance();
                    break;
                default:
                    AnimateIdle();
                    break;
            }
        }

        void Build(Color body, Color glove)
        {
            Material bodyMat = MakeLit(body, 0.05f, 0.35f);
            Material gloveMat = MakeLit(glove, 0.2f, 0.7f);
            Material jointMat = MakeLit(new Color(0.08f, 0.08f, 0.1f), 0.4f, 0.9f);

            m_Torso = Part("Torso", PrimitiveType.Capsule, new Vector3(0f, 1.05f, 0f),
                new Vector3(0.38f, 0.45f, 0.28f), bodyMat);
            m_Head = Part("Head", PrimitiveType.Sphere, new Vector3(0f, 1.72f, 0f),
                Vector3.one * 0.28f, bodyMat);

            m_LeftArm = Part("LeftArm", PrimitiveType.Capsule, new Vector3(-0.32f, 1.35f, 0f),
                new Vector3(0.12f, 0.22f, 0.12f), bodyMat);
            m_RightArm = Part("RightArm", PrimitiveType.Capsule, new Vector3(0.32f, 1.35f, 0f),
                new Vector3(0.12f, 0.22f, 0.12f), bodyMat);
            m_LeftFore = Part("LeftFore", PrimitiveType.Capsule, new Vector3(-0.38f, 1.05f, 0.05f),
                new Vector3(0.11f, 0.2f, 0.11f), bodyMat);
            m_RightFore = Part("RightFore", PrimitiveType.Capsule, new Vector3(0.38f, 1.05f, 0.05f),
                new Vector3(0.11f, 0.2f, 0.11f), bodyMat);

            m_LeftGlove = Part("LeftGlove", PrimitiveType.Sphere, new Vector3(-0.42f, 0.82f, 0.12f),
                new Vector3(0.18f, 0.16f, 0.2f), gloveMat);
            m_RightGlove = Part("RightGlove", PrimitiveType.Sphere, new Vector3(0.42f, 0.82f, 0.12f),
                new Vector3(0.18f, 0.16f, 0.2f), gloveMat);

            Part("Hips", PrimitiveType.Cube, new Vector3(0f, 0.72f, 0f),
                new Vector3(0.34f, 0.16f, 0.22f), jointMat);
            Part("LeftLeg", PrimitiveType.Capsule, new Vector3(-0.12f, 0.35f, 0f),
                new Vector3(0.14f, 0.32f, 0.14f), bodyMat);
            Part("RightLeg", PrimitiveType.Capsule, new Vector3(0.12f, 0.35f, 0f),
                new Vector3(0.14f, 0.32f, 0.14f), bodyMat);
        }

        Transform Part(string name, PrimitiveType type, Vector3 localPos, Vector3 scale, Material mat)
        {
            GameObject go = GameObject.CreatePrimitive(type);
            go.name = name;
            go.transform.SetParent(transform, false);
            go.transform.localPosition = localPos;
            go.transform.localScale = scale;
            Object.Destroy(go.GetComponent<Collider>());
            go.GetComponent<Renderer>().sharedMaterial = mat;
            return go.transform;
        }

        static Material MakeLit(Color color, float metallic, float smooth)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null)
                return new Material(Shader.Find("Standard")) { color = color };

            var mat = new Material(shader);
            mat.SetColor("_BaseColor", color);
            mat.SetFloat("_Metallic", metallic);
            mat.SetFloat("_Smoothness", smooth);
            return mat;
        }

        void ResetPose()
        {
            if (m_LeftArm == null)
                return;
            m_LeftArm.localRotation = Quaternion.identity;
            m_RightArm.localRotation = Quaternion.identity;
            m_LeftFore.localRotation = Quaternion.identity;
            m_RightFore.localRotation = Quaternion.identity;
            transform.localRotation = Quaternion.identity;
        }

        void AnimateIdle()
        {
            float bob = Mathf.Sin(m_Time * 2f) * 0.01f;
            m_Torso.localPosition = new Vector3(0f, 1.05f + bob, 0f);
        }

        void AnimatePunchBox()
        {
            // Wind-up then snap the right glove into a box in front.
            float cycle = Mathf.Repeat(m_Time, 1.4f);
            float punch = cycle < 0.55f
                ? Mathf.SmoothStep(0f, 1f, cycle / 0.35f)
                : Mathf.SmoothStep(1f, 0f, (cycle - 0.55f) / 0.85f);

            m_RightArm.localRotation = Quaternion.Euler(-20f - 50f * punch, 0f, -25f * punch);
            m_RightFore.localRotation = Quaternion.Euler(-10f - 30f * punch, 0f, 0f);
            m_RightGlove.localPosition = new Vector3(0.42f - 0.05f * punch, 0.82f, 0.12f + 0.55f * punch);

            if (cycle > 0.32f && cycle < 0.4f && !m_PunchLatched)
            {
                m_PunchLatched = true;
                PlayPunch();
            }

            if (cycle < 0.1f)
                m_PunchLatched = false;
        }

        void AnimateFacePunch()
        {
            float cycle = Mathf.Repeat(m_Time, 0.9f);
            float punch = cycle < 0.35f
                ? Mathf.SmoothStep(0f, 1f, cycle / 0.2f)
                : Mathf.SmoothStep(1f, 0f, (cycle - 0.35f) / 0.55f);

            // Alternate hands so two dummies trading shots still read clearly.
            bool left = Mathf.FloorToInt(m_Time / 0.9f) % 2 == 0;
            Transform arm = left ? m_LeftArm : m_RightArm;
            Transform fore = left ? m_LeftFore : m_RightFore;
            Transform glove = left ? m_LeftGlove : m_RightGlove;
            float side = left ? -1f : 1f;

            arm.localRotation = Quaternion.Euler(-30f - 40f * punch, 15f * side, -30f * side * punch);
            fore.localRotation = Quaternion.Euler(-20f * punch, 0f, 0f);
            glove.localPosition = new Vector3(0.42f * side, 0.95f, 0.12f + 0.7f * punch);

            if (punch > 0.85f && !m_PunchLatched)
            {
                m_PunchLatched = true;
                PlayPunch();
                // Tiny head recoil sells the hit.
                m_Head.localPosition = new Vector3(0.04f * side, 1.72f, -0.04f);
            }

            if (punch < 0.2f)
            {
                m_PunchLatched = false;
                m_Head.localPosition = new Vector3(0f, 1.72f, 0f);
            }
        }

        void AnimateChickenDance()
        {
            // Victory flap: wings out, knees bounce, head bob — pure celebration goofiness.
            float flap = Mathf.Sin(m_Time * 10f);
            float bounce = Mathf.Abs(Mathf.Sin(m_Time * 8f));

            transform.localPosition = new Vector3(
                m_BaseLocalPos.x,
                m_BaseLocalPos.y + bounce * 0.08f,
                m_BaseLocalPos.z);
            transform.localRotation = Quaternion.Euler(0f, flap * 12f, 0f);

            m_LeftArm.localRotation = Quaternion.Euler(-20f, 0f, 70f + flap * 35f);
            m_RightArm.localRotation = Quaternion.Euler(-20f, 0f, -70f - flap * 35f);
            m_LeftFore.localRotation = Quaternion.Euler(0f, 0f, 40f);
            m_RightFore.localRotation = Quaternion.Euler(0f, 0f, -40f);
            m_Head.localRotation = Quaternion.Euler(flap * 15f, 0f, flap * 10f);
        }

        void PlayPunch()
        {
            if (m_Audio != null && m_PunchClip != null)
                m_Audio.PlayOneShot(m_PunchClip, 0.7f);
        }
    }

    /// <summary>
    /// Procedural punch/idle on AssetHunts kit bones (empty AnimatorController left it in T-pose).
    /// </summary>
    public class KitMannequinPuppet : MonoBehaviour
    {
        Transform m_ArmL;
        Transform m_ArmR;
        Transform m_ForeL;
        Transform m_ForeR;
        Transform m_HandL;
        Transform m_HandR;
        Transform m_Head;
        Quaternion m_ArmL0, m_ArmR0, m_ForeL0, m_ForeR0, m_HandL0, m_HandR0, m_Head0;
        SuperhotMannequin.Clip m_Clip = SuperhotMannequin.Clip.FacePunch;
        float m_Time;
        float m_Speed = 1f;
        bool m_Ready;

        public static KitMannequinPuppet TryAttach(GameObject kitRoot)
        {
            Transform armR = FindBone(kitRoot.transform, "arm_stretch.r");
            Transform armL = FindBone(kitRoot.transform, "arm_stretch.l");
            if (armR == null || armL == null)
                return null;

            KitMannequinPuppet puppet = kitRoot.GetComponent<KitMannequinPuppet>()
                ?? kitRoot.AddComponent<KitMannequinPuppet>();
            puppet.Bind(kitRoot.transform);
            return puppet;
        }

        public void Play(SuperhotMannequin.Clip clip)
        {
            m_Clip = clip;
            m_Time = 0f;
        }

        public void SetPlaybackSpeed(float speed) => m_Speed = Mathf.Max(0.05f, speed);

        void Bind(Transform root)
        {
            m_ArmL = FindBone(root, "arm_stretch.l");
            m_ArmR = FindBone(root, "arm_stretch.r");
            m_ForeL = FindBone(root, "forearm_stretch.l");
            m_ForeR = FindBone(root, "forearm_stretch.r");
            m_HandL = FindBone(root, "hand.l");
            m_HandR = FindBone(root, "hand.r");
            m_Head = FindBone(root, "head.x");

            m_ArmL0 = m_ArmL.localRotation;
            m_ArmR0 = m_ArmR.localRotation;
            m_ForeL0 = m_ForeL != null ? m_ForeL.localRotation : Quaternion.identity;
            m_ForeR0 = m_ForeR != null ? m_ForeR.localRotation : Quaternion.identity;
            m_HandL0 = m_HandL != null ? m_HandL.localRotation : Quaternion.identity;
            m_HandR0 = m_HandR != null ? m_HandR.localRotation : Quaternion.identity;
            m_Head0 = m_Head != null ? m_Head.localRotation : Quaternion.identity;
            m_Ready = true;

            // Empty AssetHunts controller keeps T-pose — disable it so we own the pose.
            foreach (Animator animator in root.GetComponentsInChildren<Animator>())
                animator.enabled = false;
        }

        void Update()
        {
            if (!m_Ready)
                return;

            m_Time += Time.deltaTime * m_Speed;
            switch (m_Clip)
            {
                case SuperhotMannequin.Clip.PunchBox:
                    Punch(right: true, period: 1.25f);
                    break;
                case SuperhotMannequin.Clip.FacePunch:
                    Punch(right: Mathf.FloorToInt(m_Time / 0.85f) % 2 == 0, period: 0.85f);
                    break;
                case SuperhotMannequin.Clip.ChickenDance:
                    Dance();
                    break;
                default:
                    Idle();
                    break;
            }
        }

        void Idle()
        {
            float bob = Mathf.Sin(m_Time * 2.2f) * 4f;
            m_ArmL.localRotation = m_ArmL0 * Quaternion.Euler(bob, 0f, 8f);
            m_ArmR.localRotation = m_ArmR0 * Quaternion.Euler(-bob, 0f, -8f);
        }

        void Punch(bool right, float period)
        {
            float cycle = Mathf.Repeat(m_Time, period);
            float punch = cycle < period * 0.4f
                ? Mathf.SmoothStep(0f, 1f, cycle / (period * 0.25f))
                : Mathf.SmoothStep(1f, 0f, (cycle - period * 0.4f) / (period * 0.6f));

            Transform arm = right ? m_ArmR : m_ArmL;
            Transform fore = right ? m_ForeR : m_ForeL;
            Quaternion arm0 = right ? m_ArmR0 : m_ArmL0;
            Quaternion fore0 = right ? m_ForeR0 : m_ForeL0;
            float side = right ? 1f : -1f;

            // Resting guard on the idle arm.
            Transform otherArm = right ? m_ArmL : m_ArmR;
            Quaternion other0 = right ? m_ArmL0 : m_ArmR0;
            otherArm.localRotation = other0 * Quaternion.Euler(-25f, 10f * side, -20f * side);

            arm.localRotation = arm0 * Quaternion.Euler(-55f * punch - 15f, 12f * side, -35f * side * punch);
            if (fore != null)
                fore.localRotation = fore0 * Quaternion.Euler(-40f * punch, 0f, 0f);
            if (m_Head != null)
                m_Head.localRotation = m_Head0 * Quaternion.Euler(5f * punch, -8f * side * punch, 0f);
        }

        void Dance()
        {
            float flap = Mathf.Sin(m_Time * 10f);
            m_ArmL.localRotation = m_ArmL0 * Quaternion.Euler(-20f, 0f, 70f + flap * 35f);
            m_ArmR.localRotation = m_ArmR0 * Quaternion.Euler(-20f, 0f, -70f - flap * 35f);
            if (m_Head != null)
                m_Head.localRotation = m_Head0 * Quaternion.Euler(flap * 12f, 0f, flap * 8f);
        }

        static Transform FindBone(Transform root, string exactName)
        {
            foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
            {
                if (string.Equals(t.name, exactName, System.StringComparison.OrdinalIgnoreCase))
                    return t;
            }

            return null;
        }
    }

    /// <summary>
    /// Instantiates the AssetHunts mannequin (URP materials + bone puppet), else Superhot fallback.
    /// </summary>
    public class MannequinActor : MonoBehaviour
    {
        SuperhotMannequin m_Fallback;
        KitMannequinPuppet m_Puppet;
        static GameObject s_Prefab;
        static Material s_UrpBody;

        public static MannequinActor Create(
            Transform parent, string name, Vector3 position, Color body, Color glove, AudioClip punch)
        {
            var root = new GameObject(name);
            root.transform.SetParent(parent, false);
            root.transform.position = position;
            MannequinActor actor = root.AddComponent<MannequinActor>();
            actor.Build(body, glove, punch);
            return actor;
        }

        void Build(Color body, Color glove, AudioClip punch)
        {
            GameObject prefab = ResolvePrefab();
            if (prefab != null)
            {
                GameObject instance = Object.Instantiate(prefab, transform, false);
                instance.name = "Mannequin";
                instance.transform.localPosition = Vector3.zero;
                instance.transform.localRotation = Quaternion.identity;
                ApplyUrpMaterials(instance, body);
                m_Puppet = KitMannequinPuppet.TryAttach(instance);
                if (m_Puppet != null)
                {
                    CreateGloveHints(glove);
                    return;
                }
            }

            m_Fallback = SuperhotMannequin.Create(
                transform, "Fallback Dummy", Vector3.zero, body, glove, punch);
            m_Fallback.transform.localPosition = Vector3.zero;
        }

        public void Play(SuperhotMannequin.Clip clip)
        {
            if (m_Puppet != null)
                m_Puppet.Play(clip);
            else
                m_Fallback?.Play(clip);
        }

        public void SetPlaybackSpeed(float speed)
        {
            m_Puppet?.SetPlaybackSpeed(speed);
            m_Fallback?.SetPlaybackSpeed(speed);
        }

        void CreateGloveHints(Color glove)
        {
            for (int i = 0; i < 2; i++)
            {
                var sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                sphere.name = i == 0 ? "GloveHintL" : "GloveHintR";
                sphere.transform.SetParent(transform, false);
                sphere.transform.localPosition = new Vector3(i == 0 ? -0.28f : 0.28f, 1.05f, 0.35f);
                sphere.transform.localScale = Vector3.one * 0.12f;
                Object.Destroy(sphere.GetComponent<Collider>());
                Material mat = new Material(
                    Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard"));
                if (mat.HasProperty("_BaseColor"))
                    mat.SetColor("_BaseColor", glove);
                else
                    mat.color = glove;
                sphere.GetComponent<Renderer>().sharedMaterial = mat;
            }
        }

        static void ApplyUrpMaterials(GameObject root, Color tint)
        {
            Material urp = ResolveUrpBody();
            foreach (Renderer renderer in root.GetComponentsInChildren<Renderer>())
            {
                Material[] mats = renderer.sharedMaterials;
                for (int i = 0; i < mats.Length; i++)
                {
                    Material lit = urp != null ? new Material(urp) : MakeLitFallback(mats[i]);
                    if (lit.HasProperty("_BaseColor"))
                        lit.SetColor("_BaseColor", tint);
                    mats[i] = lit;
                }

                renderer.sharedMaterials = mats;
            }
        }

        static Material MakeLitFallback(Material source)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            var lit = new Material(shader);
            Texture albedo = null;
            if (source != null)
            {
                if (source.HasProperty("_BaseMap"))
                    albedo = source.GetTexture("_BaseMap");
                if (albedo == null && source.HasProperty("_MainTex"))
                    albedo = source.GetTexture("_MainTex");
            }

            if (albedo != null && lit.HasProperty("_BaseMap"))
                lit.SetTexture("_BaseMap", albedo);
            return lit;
        }

        static Material ResolveUrpBody()
        {
            if (s_UrpBody != null)
                return s_UrpBody;

            s_UrpBody = Resources.Load<Material>("StartMenu/Mannequin_Man");
#if UNITY_EDITOR
            if (s_UrpBody == null)
            {
                s_UrpBody = AssetDatabase.LoadAssetAtPath<Material>(
                    "Assets/ThirdParty/Mannequin/Material/Mannequin_Man.mat");
            }
#endif
            return s_UrpBody;
        }

        static GameObject ResolvePrefab()
        {
            if (s_Prefab != null)
                return s_Prefab;

            s_Prefab = Resources.Load<GameObject>("StartMenu/Mannequin/Mannequin");
#if UNITY_EDITOR
            if (s_Prefab == null)
            {
                s_Prefab = AssetDatabase.LoadAssetAtPath<GameObject>(
                    "Assets/ThirdParty/Mannequin/Asset/Mannequin_Man.prefab");
            }
#endif
            return s_Prefab;
        }
    }
}
