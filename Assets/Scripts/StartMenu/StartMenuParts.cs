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
            Jab,
            Hook,
            Uppercut,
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
        HandSide m_Hand = HandSide.Right;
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

        public void PlayCue(PunchCue cue)
        {
            m_Hand = cue.Hand;
            m_Clip = cue.Punch switch
            {
                PunchType.Hook => Clip.Hook,
                PunchType.Uppercut => Clip.Uppercut,
                _ => Clip.Jab,
            };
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
                case Clip.Jab:
                    AnimateTypedPunch(0.7f, high: false);
                    break;
                case Clip.Hook:
                    AnimateTypedPunch(0.85f, high: true);
                    break;
                case Clip.Uppercut:
                    AnimateTypedPunch(0.95f, high: true, uppercut: true);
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

        /// <summary>Procedural satin shorts for Solo bag-work dummy.</summary>
        public void WearBoxingShorts(Color shorts, Color trim)
        {
            Material shortMat = MakeLit(shorts, 0.15f, 0.75f);
            Material trimMat = MakeLit(trim, 0.05f, 0.55f);
            Part("Shorts", PrimitiveType.Cube, new Vector3(0f, 0.78f, 0f),
                new Vector3(0.42f, 0.28f, 0.26f), shortMat);
            Part("Waistband", PrimitiveType.Cube, new Vector3(0f, 0.9f, 0f),
                new Vector3(0.44f, 0.06f, 0.27f), trimMat);
            Part("StripeL", PrimitiveType.Cube, new Vector3(-0.2f, 0.76f, 0.12f),
                new Vector3(0.04f, 0.24f, 0.02f), trimMat);
            Part("StripeR", PrimitiveType.Cube, new Vector3(0.2f, 0.76f, 0.12f),
                new Vector3(0.04f, 0.24f, 0.02f), trimMat);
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
            Shader shader = UrpShaders.Lit;
            if (shader == null)
                return new Material(Shader.Find("Sprites/Default")) { color = color };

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
            // Keep root facing (LookAt / staging yaw) — only reset limbs.
            m_LeftArm.localRotation = Quaternion.identity;
            m_RightArm.localRotation = Quaternion.identity;
            m_LeftFore.localRotation = Quaternion.identity;
            m_RightFore.localRotation = Quaternion.identity;
        }

        void AnimateIdle()
        {
            // Boxing guard — hands up, slight weave.
            float bob = Mathf.Sin(m_Time * 2.4f);
            m_Torso.localPosition = new Vector3(bob * 0.02f, 1.05f + Mathf.Abs(bob) * 0.01f, 0f);
            ApplyGuard(bob);
        }

        void ApplyGuard(float weave)
        {
            m_LeftArm.localRotation = Quaternion.Euler(-55f + weave * 4f, 18f, 35f);
            m_RightArm.localRotation = Quaternion.Euler(-55f - weave * 4f, -18f, -35f);
            m_LeftFore.localRotation = Quaternion.Euler(-40f, 0f, 15f);
            m_RightFore.localRotation = Quaternion.Euler(-40f, 0f, -15f);
            m_LeftGlove.localPosition = new Vector3(-0.28f, 1.28f, 0.32f);
            m_RightGlove.localPosition = new Vector3(0.28f, 1.28f, 0.32f);
            m_Head.localPosition = new Vector3(0f, 1.72f, 0f);
            m_Head.localRotation = Quaternion.Euler(6f, 0f, 0f);
        }

        void AnimatePunchBox()
        {
            // Classic bag work: guard → straight right into the bag → recover.
            float cycle = Mathf.Repeat(m_Time, 1.15f);
            float punch = cycle < 0.42f
                ? Mathf.SmoothStep(0f, 1f, cycle / 0.28f)
                : Mathf.SmoothStep(1f, 0f, (cycle - 0.42f) / 0.73f);
            ApplyGuard(Mathf.Sin(m_Time * 2f) * (1f - punch));

            m_RightArm.localRotation = Quaternion.Euler(-55f - 25f * punch, -8f, -20f * punch);
            m_RightFore.localRotation = Quaternion.Euler(-40f - 25f * punch, 0f, 0f);
            m_RightGlove.localPosition = new Vector3(0.22f - 0.04f * punch, 1.2f - 0.05f * punch, 0.32f + 0.55f * punch);

            if (cycle > 0.26f && cycle < 0.34f && !m_PunchLatched)
            {
                m_PunchLatched = true;
                PlayPunch();
            }

            if (cycle < 0.08f)
                m_PunchLatched = false;
        }

        void AnimateFacePunch()
        {
            float cycle = Mathf.Repeat(m_Time, 0.95f);
            float punch = cycle < 0.38f
                ? Mathf.SmoothStep(0f, 1f, cycle / 0.22f)
                : Mathf.SmoothStep(1f, 0f, (cycle - 0.38f) / 0.57f);

            bool left = Mathf.FloorToInt(m_Time / 0.95f) % 2 == 0;
            ApplyGuard(Mathf.Sin(m_Time * 2f) * (1f - punch));
            AnimateGloveStrike(left, punch, high: true, uppercut: false);

            if (punch > 0.85f && !m_PunchLatched)
            {
                m_PunchLatched = true;
                PlayPunch();
                float side = left ? -1f : 1f;
                m_Head.localPosition = new Vector3(0.03f * side, 1.72f, -0.03f);
            }

            if (punch < 0.2f)
            {
                m_PunchLatched = false;
                m_Head.localPosition = new Vector3(0f, 1.72f, 0f);
            }
        }

        void AnimateTypedPunch(float period, bool high, bool uppercut = false)
        {
            float cycle = Mathf.Repeat(m_Time, period);
            float punch = cycle < period * 0.36f
                ? Mathf.SmoothStep(0f, 1f, cycle / (period * 0.2f))
                : Mathf.SmoothStep(1f, 0f, (cycle - period * 0.36f) / (period * 0.64f));

            bool left = m_Hand == HandSide.Left;
            ApplyGuard(Mathf.Sin(m_Time * 2f) * (1f - punch));
            AnimateGloveStrike(left, punch, high, uppercut);

            if (punch > 0.82f && !m_PunchLatched)
            {
                m_PunchLatched = true;
                PlayPunch();
            }

            if (punch < 0.15f)
                m_PunchLatched = false;
        }

        void AnimateGloveStrike(bool left, float punch, bool high, bool uppercut)
        {
            Transform arm = left ? m_LeftArm : m_RightArm;
            Transform fore = left ? m_LeftFore : m_RightFore;
            Transform glove = left ? m_LeftGlove : m_RightGlove;
            float side = left ? -1f : 1f;
            float lift = high ? 1.22f : 1.15f;
            if (uppercut)
                lift = 1.05f + 0.25f * punch;

            // Straight-ish extension from guard, not a flailing windmill.
            arm.localRotation = Quaternion.Euler(
                -55f - (uppercut ? 15f : 30f) * punch,
                12f * side * (1f - 0.5f * punch),
                28f * side * (1f - punch) - 8f * side * punch);
            fore.localRotation = Quaternion.Euler(-40f - 30f * punch, 0f, 10f * side * (1f - punch));
            glove.localPosition = new Vector3(
                0.22f * side * (1f - 0.35f * punch),
                lift,
                0.32f + (uppercut ? 0.35f : 0.58f) * punch);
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
            // Don't touch root rotation — staging yaw must stay upright on the ring.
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
        SuperhotMannequin.Clip m_Clip = SuperhotMannequin.Clip.Idle;
        HandSide m_Hand = HandSide.Right;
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

        public void PlayCue(PunchCue cue)
        {
            m_Hand = cue.Hand;
            m_Clip = cue.Punch switch
            {
                PunchType.Hook => SuperhotMannequin.Clip.Hook,
                PunchType.Uppercut => SuperhotMannequin.Clip.Uppercut,
                _ => SuperhotMannequin.Clip.Jab,
            };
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
                    // Straight right into the bag — slower, cleaner than sparring flurries.
                    Punch(right: true, period: 1.15f, uppercut: false, hook: false);
                    break;
                case SuperhotMannequin.Clip.FacePunch:
                    Punch(
                        right: Mathf.FloorToInt(m_Time / 0.85f) % 2 == 0, period: 0.85f,
                        uppercut: false);
                    break;
                case SuperhotMannequin.Clip.Jab:
                    Punch(right: m_Hand == HandSide.Right, period: 0.7f, uppercut: false);
                    break;
                case SuperhotMannequin.Clip.Hook:
                    Punch(right: m_Hand == HandSide.Right, period: 0.85f, uppercut: false, hook: true);
                    break;
                case SuperhotMannequin.Clip.Uppercut:
                    Punch(right: m_Hand == HandSide.Right, period: 0.95f, uppercut: true);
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
            // Peek-a-boo / orthodox guard — both gloves up covering the chin.
            float weave = Mathf.Sin(m_Time * 2.6f);
            ApplyGuard(weave);
        }

        void ApplyGuard(float weave)
        {
            m_ArmL.localRotation = m_ArmL0 * Quaternion.Euler(-70f + weave * 5f, 25f, 40f);
            m_ArmR.localRotation = m_ArmR0 * Quaternion.Euler(-70f - weave * 5f, -25f, -40f);
            if (m_ForeL != null)
                m_ForeL.localRotation = m_ForeL0 * Quaternion.Euler(-55f, 10f, 20f);
            if (m_ForeR != null)
                m_ForeR.localRotation = m_ForeR0 * Quaternion.Euler(-55f, -10f, -20f);
            if (m_HandL != null)
                m_HandL.localRotation = m_HandL0 * Quaternion.Euler(0f, 0f, 25f);
            if (m_HandR != null)
                m_HandR.localRotation = m_HandR0 * Quaternion.Euler(0f, 0f, -25f);
            if (m_Head != null)
                m_Head.localRotation = m_Head0 * Quaternion.Euler(8f, weave * 3f, 0f);
        }

        void Punch(bool right, float period, bool uppercut, bool hook = false)
        {
            float cycle = Mathf.Repeat(m_Time, period);
            float punch = cycle < period * 0.36f
                ? Mathf.SmoothStep(0f, 1f, cycle / (period * 0.2f))
                : Mathf.SmoothStep(1f, 0f, (cycle - period * 0.36f) / (period * 0.64f));

            // Always hold guard, then extend one hand.
            ApplyGuard(Mathf.Sin(m_Time * 2f) * (1f - punch));

            Transform arm = right ? m_ArmR : m_ArmL;
            Transform fore = right ? m_ForeR : m_ForeL;
            Transform hand = right ? m_HandR : m_HandL;
            Quaternion arm0 = right ? m_ArmR0 : m_ArmL0;
            Quaternion fore0 = right ? m_ForeR0 : m_ForeL0;
            Quaternion hand0 = right ? m_HandR0 : m_HandL0;
            float side = right ? 1f : -1f;

            float pitch = uppercut ? -40f : (hook ? -50f : -35f);
            float yaw = hook ? 32f * side : 6f * side;
            float roll = hook ? -25f * side : -10f * side;
            arm.localRotation = arm0 * Quaternion.Euler(
                -70f + pitch * punch, -25f * side + yaw * punch, -40f * side + roll * punch);
            if (fore != null)
                fore.localRotation = fore0 * Quaternion.Euler(-55f - 35f * punch, 0f, 0f);
            if (hand != null)
                hand.localRotation = hand0 * Quaternion.Euler(10f * punch, 0f, -15f * side);
            if (m_Head != null)
                m_Head.localRotation = m_Head0 * Quaternion.Euler(8f + 4f * punch, -6f * side * punch, 0f);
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
    /// Prefers Humanoid fighters + Asset Store mocap; else AssetHunts kit puppet; else Superhot primitives.
    /// </summary>
    [DefaultExecutionOrder(-200)]
    public class MannequinActor : MonoBehaviour
    {
        SuperhotMannequin m_Fallback;
        KitMannequinPuppet m_Puppet;
        HumanoidMocapPuppet m_Mocap;
        FightingMannequinAdapter m_Adapter;
        FightingMotionCatalog m_Catalog;
        Transform m_FaceLock;
        int m_Seed;
        int m_Strike;
        float m_LastShotLen = 0.85f;
        static GameObject s_Prefab;
        static Material s_UrpBody;

        public bool UsesMocap =>
            (m_Adapter != null && m_Adapter.IsReady)
            || (m_Mocap != null && m_Catalog != null && m_Catalog.HasMotions);

        /// <summary>True when fighting-pack catalog drives staging cues (mocap or kit puppet).</summary>
        public bool UsesFightingCatalog => m_Catalog != null && m_Catalog.HasMotions;

        public static MannequinActor Create(
            Transform parent, string name, Vector3 position, Color body, Color glove, AudioClip punch,
            int seed = 0, Vector3? faceAt = null)
        {
            var root = new GameObject(name);
            root.transform.SetParent(parent, false);
            root.transform.position = position;
            // Face before Build — adapter bind poses are world-space and must match final yaw.
            if (faceAt.HasValue)
                ApplyYaw(root.transform, faceAt.Value);

            MannequinActor actor = root.AddComponent<MannequinActor>();
            actor.m_Seed = seed;
            actor.Build(body, glove, punch);
            return actor;
        }

        /// <summary>Every frame, yaw toward target so clips cannot turn them away (multi face-off).</summary>
        public void LockFaceTo(Transform other)
        {
            m_FaceLock = other;
            ApplyFaceLock();
            m_Adapter?.SetFaceTarget(other);
            m_Adapter?.RecaptureBindPoses();
        }

        public void RecaptureRetargetBinds() => m_Adapter?.RecaptureBindPoses();

        void Update() => ApplyFaceLock();

        void ApplyFaceLock()
        {
            if (m_FaceLock == null)
                return;
            ApplyYaw(transform, m_FaceLock.position);
        }

        static void ApplyYaw(Transform t, Vector3 worldPoint)
        {
            if (t == null)
                return;
            // Visual forward on this mannequin/donor stack is opposite Unity forward.
            Vector3 flat = t.position - worldPoint;
            flat.y = 0f;
            if (flat.sqrMagnitude < 1e-6f)
                return;
            t.rotation = Quaternion.LookRotation(flat.normalized, Vector3.up);
        }

        void Build(Color body, Color glove, AudioClip punch)
        {
            // Always render AssetHunts mannequin. Retarget fighting-pack Humanoid clips onto it.
            m_Catalog = FightingMotionCatalog.Load();

            GameObject prefab = ResolvePrefab();
            if (prefab != null)
            {
                GameObject instance = Object.Instantiate(prefab, transform, false);
                instance.name = "Mannequin";
                instance.transform.localPosition = Vector3.zero;
                instance.transform.localRotation = Quaternion.identity;
                instance.transform.localScale = Vector3.one;
                ApplyUrpMaterials(instance, body);

                if (m_Catalog != null && m_Catalog.HasMotions)
                {
                    m_Adapter = FightingMannequinAdapter.TryAttach(transform, instance, m_Catalog, m_Seed);
                    if (m_Adapter != null && m_Adapter.IsReady)
                        return;
                    m_Adapter = null;
                }

                // Rare: mannequin itself is Humanoid with a valid Avatar.
                m_Mocap = HumanoidMocapPuppet.Attach(instance);
                if (m_Mocap != null && m_Catalog != null && m_Catalog.HasMotions)
                {
                    AnimationClip guard = m_Catalog.PickGuard(m_Seed);
                    if (guard != null)
                        m_Mocap.PlayLoop(guard);
                    return;
                }

                m_Mocap = null;
                m_Puppet = KitMannequinPuppet.TryAttach(instance);
                if (m_Puppet != null)
                {
                    m_Puppet.Play(SuperhotMannequin.Clip.Idle);
                    return;
                }
            }

            m_Fallback = SuperhotMannequin.Create(
                transform, "Fallback Dummy", Vector3.zero, body, glove, punch);
            m_Fallback.transform.localPosition = Vector3.zero;
            m_Fallback.Play(SuperhotMannequin.Clip.Idle);
        }

        public void WearBoxingShorts(Color shorts, Color trim)
        {
            if (m_Fallback != null)
            {
                m_Fallback.WearBoxingShorts(shorts, trim);
                return;
            }

            // Procedural shorts on kit root (no clothing mesh in the AssetHunts pack).
            Material shortMat = MakeActorLit(shorts, 0.15f, 0.75f);
            Material trimMat = MakeActorLit(trim, 0.05f, 0.55f);
            AttachPart("Shorts", PrimitiveType.Cube, new Vector3(0f, 0.95f, 0.02f),
                new Vector3(0.48f, 0.32f, 0.3f), shortMat);
            AttachPart("Waistband", PrimitiveType.Cube, new Vector3(0f, 1.1f, 0.02f),
                new Vector3(0.5f, 0.07f, 0.31f), trimMat);
            AttachPart("StripeL", PrimitiveType.Cube, new Vector3(-0.22f, 0.93f, 0.14f),
                new Vector3(0.045f, 0.26f, 0.02f), trimMat);
            AttachPart("StripeR", PrimitiveType.Cube, new Vector3(0.22f, 0.93f, 0.14f),
                new Vector3(0.045f, 0.26f, 0.02f), trimMat);
        }

        void AttachPart(string name, PrimitiveType type, Vector3 localPos, Vector3 scale, Material mat)
        {
            GameObject go = GameObject.CreatePrimitive(type);
            go.name = name;
            go.transform.SetParent(transform, false);
            go.transform.localPosition = localPos;
            go.transform.localScale = scale;
            Object.Destroy(go.GetComponent<Collider>());
            go.GetComponent<Renderer>().sharedMaterial = mat;
        }

        static Material MakeActorLit(Color color, float metallic, float smooth)
        {
            Shader shader = UrpShaders.Lit;
            var mat = new Material(shader != null ? shader : Shader.Find("Sprites/Default"));
            if (mat.HasProperty("_BaseColor"))
                mat.SetColor("_BaseColor", color);
            else
                mat.color = color;
            if (mat.HasProperty("_Metallic"))
                mat.SetFloat("_Metallic", metallic);
            if (mat.HasProperty("_Smoothness"))
                mat.SetFloat("_Smoothness", smooth);
            return mat;
        }

        public void Play(SuperhotMannequin.Clip clip)
        {
            if (m_Adapter != null && m_Adapter.IsReady)
            {
                m_Adapter.PlayGuard();
                return;
            }

            if (m_Mocap != null && m_Catalog != null)
            {
                // PunchBox is handled by RingActionDirector as timed one-shots; hold guard here.
                AnimationClip guard = m_Catalog.PickGuard(m_Seed);
                if (guard != null)
                {
                    m_Mocap.PlayLoop(guard);
                    return;
                }
            }

            if (m_Puppet != null)
                m_Puppet.Play(clip);
            else
                m_Fallback?.Play(clip);
        }

        public void PlayCue(PunchCue cue)
        {
            int variety = m_Strike++;
            if (m_Adapter != null && m_Adapter.IsReady)
            {
                m_Adapter.PlayCue(cue, variety);
                m_LastShotLen = m_Adapter.LastOneShotLength;
                return;
            }

            if (m_Mocap != null && m_Catalog != null)
            {
                int seed = unchecked(m_Seed + variety * 7919 + cue.GetHashCode() * 397);
                AnimationClip shot = cue.Punch == PunchType.Jab
                    ? (m_Catalog.PickBagPunch(seed) ?? m_Catalog.PickForCue(cue, seed))
                    : (m_Catalog.PickForCue(cue, seed) ?? m_Catalog.PickBagPunch(seed ^ 0x51));
                if (shot != null)
                {
                    m_Mocap.PlayOneShot(shot);
                    m_LastShotLen = m_Mocap.LastOneShotLength;
                    return;
                }
            }

            // Kit / Superhot puppet — fighting catalog selects cue type; mannequin plays it.
            m_LastShotLen = cue.Punch switch
            {
                PunchType.Hook => 0.9f,
                PunchType.Uppercut => 1.0f,
                _ => 0.75f,
            };
            if (m_Puppet != null)
                m_Puppet.PlayCue(cue);
            else
                m_Fallback?.PlayCue(cue);
        }

        public float LastMocapOneShotLength => m_LastShotLen;

        public void SetPlaybackSpeed(float speed)
        {
            m_Adapter?.SetPlaybackSpeed(speed);
            m_Mocap?.SetPlaybackSpeed(speed);
            m_Puppet?.SetPlaybackSpeed(speed);
            m_Fallback?.SetPlaybackSpeed(speed);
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
            Shader shader = UrpShaders.Lit;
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
            if (s_Prefab == null)
                s_Prefab = Resources.Load<GameObject>("Solo/Mannequin");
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

    /// <summary>
    /// Ring background action. Solo = looping bag work; Multi = traded straights from guard.
    /// </summary>
    public class RingActionDirector : MonoBehaviour
    {
        public enum Mode
        {
            SoloBag,
            Match,
        }

        Mode m_Mode;
        MannequinActor m_A;
        MannequinActor m_B;
        PunchSequenceGenerator m_Seq;
        float m_NextCueAt;
        int m_MatchTurn;
        bool m_Running;

        public static RingActionDirector AttachSolo(MannequinActor actor, int seed = 0)
        {
            RingActionDirector dir = actor.gameObject.AddComponent<RingActionDirector>();
            dir.m_Mode = Mode.SoloBag;
            dir.m_A = actor;
            dir.m_Seq = new PunchSequenceGenerator(seed, useBoxerMoves: false);
            dir.m_Running = true;
            actor.SetPlaybackSpeed(1f);
            actor.Play(SuperhotMannequin.Clip.Idle);
            dir.m_NextCueAt = Time.unscaledTime + 0.45f;
            return dir;
        }

        public static RingActionDirector AttachMatch(MannequinActor a, MannequinActor b, int seed)
        {
            RingActionDirector dir = a.gameObject.AddComponent<RingActionDirector>();
            dir.m_Mode = Mode.Match;
            dir.m_A = a;
            dir.m_B = b;
            dir.m_Seq = new PunchSequenceGenerator(
                unchecked((int)((uint)seed ^ 0x5EEDF00Du)), useBoxerMoves: false);
            dir.m_Running = true;
            // Hard lock: every Update yaws each fighter at the other, before clips retarget.
            a.LockFaceTo(b.transform);
            b.LockFaceTo(a.transform);
            a.SetPlaybackSpeed(1f);
            b.SetPlaybackSpeed(1f);
            a.Play(SuperhotMannequin.Clip.Idle);
            b.Play(SuperhotMannequin.Clip.Idle);
            dir.m_NextCueAt = Time.unscaledTime + 0.55f;
            return dir;
        }

        public void SetRunning(bool running)
        {
            m_Running = running;
            if (!running)
                return;
            if (m_A != null)
                m_A.Play(SuperhotMannequin.Clip.Idle);
            if (m_B != null)
                m_B.Play(SuperhotMannequin.Clip.Idle);
            m_NextCueAt = Time.unscaledTime + 0.25f;
        }

        void Update()
        {
            if (!m_Running || Time.unscaledTime < m_NextCueAt)
                return;
            FireNext();
        }

        void FireNext()
        {
            if (m_A == null)
                return;

            if (m_Mode == Mode.SoloBag)
            {
                // Guard is looping; throw a straight into the bag, then recover.
                var cue = new PunchCue(HandSide.Right, PunchType.Jab);
                m_A.SetPlaybackSpeed(1f);
                m_A.PlayCue(cue);
                m_NextCueAt = Time.unscaledTime + m_A.LastMocapOneShotLength + 0.35f;
                return;
            }

            if (m_Seq == null)
                return;

            PunchCue next = m_Seq.Next();
            if (next.Punch == PunchType.Uppercut)
                next = new PunchCue(next.Hand, PunchType.Jab);

            MannequinActor attacker = m_MatchTurn % 2 == 0 ? m_A : m_B;
            MannequinActor defender = m_MatchTurn % 2 == 0 ? m_B : m_A;
            m_MatchTurn++;
            if (attacker == null)
                return;

            attacker.SetPlaybackSpeed(1.05f);
            attacker.PlayCue(next);
            defender?.Play(SuperhotMannequin.Clip.Idle);

            float settle = attacker.LastMocapOneShotLength + 0.2f;
            m_NextCueAt = Time.unscaledTime + Mathf.Clamp(settle, 0.7f, 1.4f);
        }
    }
}
