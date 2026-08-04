using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.UI;

namespace IntroToVR.Boxing
{
    /// <summary>Downsample (gaussian-ish) scene blur + horizontal motion streak for pause.</summary>
    public sealed class SoloPauseBlur : MonoBehaviour
    {
        const float k_Downsample = 5.5f;

        RawImage m_Image;
        Camera m_Source;
        Camera m_BlurCam;
        RenderTexture m_Rt;
        int m_W;
        int m_H;
        float m_Motion;

        public static SoloPauseBlur Create(RectTransform host, Sprite maskSprite, Camera source)
        {
            var go = new GameObject("Pause Blur", typeof(RectTransform), typeof(Image), typeof(Mask));
            go.transform.SetParent(host, false);
            go.transform.SetAsFirstSibling();
            SoloGlassUi.Stretch(go.GetComponent<RectTransform>());

            Image maskGraphic = go.GetComponent<Image>();
            maskGraphic.sprite = maskSprite;
            maskGraphic.type = Image.Type.Sliced;
            maskGraphic.color = Color.white;
            maskGraphic.raycastTarget = false;
            go.GetComponent<Mask>().showMaskGraphic = false;

            var viewGo = new GameObject("Blur View", typeof(RectTransform), typeof(RawImage));
            viewGo.transform.SetParent(go.transform, false);
            SoloGlassUi.Stretch(viewGo.GetComponent<RectTransform>());
            RawImage view = viewGo.GetComponent<RawImage>();
            view.raycastTarget = false;
            view.color = new Color(0.85f, 0.85f, 0.88f, 0.9f);

            SoloPauseBlur blur = go.AddComponent<SoloPauseBlur>();
            blur.m_Image = view;
            blur.m_Source = source != null ? source : Camera.main;
            return blur;
        }

        void LateUpdate()
        {
            if (m_Source == null)
                m_Source = Camera.main;
            if (m_Source == null)
                return;

            EnsurePipeline();
            if (m_BlurCam == null)
                return;

            Transform src = m_Source.transform;
            // Horizontal motion blur: nudge blur camera sideways each frame.
            m_Motion = Mathf.Sin(Time.unscaledTime * 2.4f) * 0.045f;
            Vector3 pos = src.position + src.right * m_Motion;
            m_BlurCam.transform.SetPositionAndRotation(pos, src.rotation);
            m_BlurCam.fieldOfView = m_Source.fieldOfView;
            m_BlurCam.nearClipPlane = m_Source.nearClipPlane;
            m_BlurCam.farClipPlane = m_Source.farClipPlane;
            m_BlurCam.cullingMask = m_Source.cullingMask;
            m_BlurCam.backgroundColor = m_Source.backgroundColor;
            m_BlurCam.clearFlags = m_Source.clearFlags;

            if (m_Image != null)
                m_Image.uvRect = new Rect(m_Motion * 0.35f, 0f, 1f, 1f);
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
                name = "SoloPauseBlurRT",
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp,
            };
            m_Rt.Create();

            if (m_BlurCam == null)
            {
                var camGo = new GameObject("Pause Blur Camera");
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

        void OnEnable()
        {
            if (m_BlurCam != null)
                m_BlurCam.enabled = true;
        }

        void OnDisable()
        {
            if (m_BlurCam != null)
                m_BlurCam.enabled = false;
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
}
