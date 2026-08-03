using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.UI;

namespace IntroToVR.Boxing
{
    /// <summary>
    /// Low-res scene capture stretched behind the menu (~15% soft blur).
    /// </summary>
    public class MenuSceneBlur : MonoBehaviour
    {
        const float k_Downsample = 8f;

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
            view.color = new Color(1f, 1f, 1f, 0.9f);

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
}
