using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.XR;

namespace IntroToVR.Boxing
{
    /// <summary>
    /// Showcase camera over Creed Rooftop + mild (~10%) Gaussian DOF.
    /// Menu stays sharp via Screen Space Overlay.
    /// </summary>
    public class JudgeDofRig : MonoBehaviour
    {
        Camera m_SoloCam;
        Camera m_MultiCam;
        Camera m_XrCam;
        Transform m_XrOrigin;
        bool m_XrMode;
        bool m_Solo = true;
        Pose m_SoloPose;
        Pose m_MultiPose;

        public Camera ActiveCamera { get; private set; }

        public static JudgeDofRig Create(Transform parent, Camera playerHead)
        {
            var go = new GameObject("Judge DOF Rig");
            go.transform.SetParent(parent, false);
            JudgeDofRig rig = go.AddComponent<JudgeDofRig>();
            rig.Build(playerHead);
            return rig;
        }

        void Build(Camera playerHead)
        {
            m_XrMode = IsXrRunning();
            if (m_XrMode)
            {
                m_XrCam = playerHead != null ? playerHead : Camera.main;
                m_XrOrigin = FindXrOrigin(m_XrCam != null ? m_XrCam.transform : null);
            }

            m_MultiPose = PoseFrom(new Vector3(8f, 6.5f, -10f), new Vector3(0f, 1.2f, 0f));
            m_SoloPose = PoseFrom(new Vector3(7f, 5.8f, -9f), new Vector3(-1.5f, 1.1f, 0.5f));

            InstallAtmosphere();

            if (m_XrMode)
            {
                ActiveCamera = m_XrCam;
                EnablePostOn(m_XrCam);
                return;
            }

            m_SoloCam = CreateJudgeCamera("Solo Judge Cam");
            m_MultiCam = CreateJudgeCamera("Multi Judge Cam");

            if (playerHead != null)
            {
                playerHead.enabled = false;
                AudioListener headListener = playerHead.GetComponent<AudioListener>();
                if (headListener != null)
                    headListener.enabled = false;
            }

            ApplyPoses();
            SetSolo(true);
        }

        public void BindToGym(GameObject environment)
        {
            if (environment == null)
                return;

            Bounds b = CalculateBounds(environment);
            Vector3 c = b.center;
            float floor = b.min.y;
            float lookY = floor + 1.15f;
            float pull = Mathf.Max(8f, b.extents.magnitude * 0.55f);

            m_MultiPose = PoseFrom(
                new Vector3(c.x + pull * 0.55f, floor + pull * 0.42f, c.z - pull * 0.7f),
                new Vector3(c.x, lookY, c.z));
            m_SoloPose = PoseFrom(
                new Vector3(c.x + pull * 0.45f, floor + pull * 0.38f, c.z - pull * 0.65f),
                new Vector3(c.x - 1.2f, lookY, c.z + 0.4f));

            ApplyPoses();
            SetSolo(m_Solo);
        }

        public void SetSolo(bool solo)
        {
            m_Solo = solo;
            if (m_XrMode)
            {
                ActiveCamera = m_XrCam;
                ApplyXrJudgePose(solo ? m_SoloPose : m_MultiPose);
                return;
            }

            if (m_SoloCam != null)
                m_SoloCam.gameObject.SetActive(solo);
            if (m_MultiCam != null)
                m_MultiCam.gameObject.SetActive(!solo);

            ActiveCamera = solo ? m_SoloCam : m_MultiCam;
            if (ActiveCamera == null)
                return;

            UntagOthers(ActiveCamera);
            ActiveCamera.tag = "MainCamera";
            foreach (AudioListener listener in FindObjectsByType<AudioListener>(FindObjectsInactive.Include))
                listener.enabled = listener.gameObject == ActiveCamera.gameObject;
        }

        static Pose PoseFrom(Vector3 eye, Vector3 lookAt)
        {
            Vector3 delta = lookAt - eye;
            if (delta.sqrMagnitude < 0.0001f)
                delta = Vector3.forward;
            return new Pose(eye, Quaternion.LookRotation(delta.normalized, Vector3.up));
        }

        void ApplyPoses()
        {
            if (m_SoloCam != null)
                m_SoloCam.transform.SetPositionAndRotation(m_SoloPose.position, m_SoloPose.rotation);
            if (m_MultiCam != null)
                m_MultiCam.transform.SetPositionAndRotation(m_MultiPose.position, m_MultiPose.rotation);
        }

        void ApplyXrJudgePose(Pose pose)
        {
            if (m_XrOrigin == null && m_XrCam != null)
                m_XrOrigin = FindXrOrigin(m_XrCam.transform);
            if (m_XrOrigin == null)
                return;

            Vector3 headOffset = m_XrCam != null
                ? m_XrCam.transform.position - m_XrOrigin.position
                : new Vector3(0f, 1.42f, 0f);
            m_XrOrigin.position = pose.position - Vector3.up * headOffset.y;
            m_XrOrigin.rotation = Quaternion.Euler(0f, pose.rotation.eulerAngles.y, 0f);
        }

        Camera CreateJudgeCamera(string name)
        {
            var go = new GameObject(name, typeof(Camera), typeof(AudioListener));
            go.transform.SetParent(transform, false);
            Camera cam = go.GetComponent<Camera>();
            cam.nearClipPlane = 0.1f;
            cam.farClipPlane = 120f;
            cam.fieldOfView = 40f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.03f, 0.025f, 0.03f);
            EnablePostOn(cam);
            go.SetActive(false);
            return cam;
        }

        static void EnablePostOn(Camera cam)
        {
            if (cam == null)
                return;
            UniversalAdditionalCameraData data =
                cam.GetComponent<UniversalAdditionalCameraData>()
                ?? cam.gameObject.AddComponent<UniversalAdditionalCameraData>();
            data.renderType = CameraRenderType.Base;
            data.renderPostProcessing = true;
        }

        void InstallAtmosphere()
        {
            if (!SceneHasGymAtmosphere())
                GymAtmosphere.Create(transform);

            var volumeObject = new GameObject("Judge Atmosphere Volume");
            volumeObject.transform.SetParent(transform, false);
            Volume volume = volumeObject.AddComponent<Volume>();
            volume.isGlobal = true;
            volume.priority = 100f;
            var profile = ScriptableObject.CreateInstance<VolumeProfile>();
            volume.profile = profile;

            // ~15% soft scene blur behind the glass menu.
            DepthOfField dof = profile.Add<DepthOfField>(true);
            dof.active = true;
            dof.mode.Override(DepthOfFieldMode.Gaussian);
            dof.gaussianStart.Override(4.5f);
            dof.gaussianEnd.Override(20f);
            dof.gaussianMaxRadius.Override(1.2f);
            dof.highQualitySampling.Override(true);

            MotionBlur motion = profile.Add<MotionBlur>(true);
            motion.active = true;
            motion.mode.Override(MotionBlurMode.CameraOnly);
            motion.quality.Override(MotionBlurQuality.Medium);
            motion.intensity.Override(0.15f);
            motion.clamp.Override(0.05f);

            Tonemapping tone = profile.Add<Tonemapping>(true);
            tone.active = true;
            tone.mode.Override(TonemappingMode.ACES);

            ColorAdjustments color = profile.Add<ColorAdjustments>(true);
            color.active = true;
            color.contrast.Override(18f);
            color.saturation.Override(16f);
            color.postExposure.Override(0.55f);
            color.colorFilter.Override(new Color(1f, 0.95f, 0.92f));

            WhiteBalance whiteBalance = profile.Add<WhiteBalance>(true);
            whiteBalance.active = true;
            whiteBalance.temperature.Override(12f);
            whiteBalance.tint.Override(4f);

            Bloom bloom = profile.Add<Bloom>(true);
            bloom.active = true;
            bloom.threshold.Override(0.72f);
            bloom.intensity.Override(0.85f);
            bloom.scatter.Override(0.72f);
            bloom.tint.Override(new Color(1f, 0.9f, 0.95f));

            Vignette vignette = profile.Add<Vignette>(true);
            vignette.active = true;
            vignette.intensity.Override(0.28f);
            vignette.smoothness.Override(0.45f);
            vignette.color.Override(new Color(0.05f, 0.02f, 0.03f));

            FilmGrain grain = profile.Add<FilmGrain>(true);
            grain.active = true;
            grain.intensity.Override(0.12f);
            grain.response.Override(0.7f);
        }

        void UntagOthers(Camera keep)
        {
            foreach (Camera cam in FindObjectsByType<Camera>(FindObjectsInactive.Include))
            {
                if (cam != keep && cam.tag == "MainCamera")
                    cam.tag = "Untagged";
            }
        }

        static Transform FindXrOrigin(Transform from)
        {
            if (from == null)
                return null;
            Transform t = from;
            while (t != null)
            {
                if (t.name.Contains("XR Origin") || t.name.Contains("XR Rig"))
                    return t;
                t = t.parent;
            }

            return from.root;
        }

        static Bounds CalculateBounds(GameObject root)
        {
            Renderer[] renderers = root.GetComponentsInChildren<Renderer>();
            if (renderers.Length == 0)
                return new Bounds(root.transform.position, Vector3.one * 8f);
            Bounds bounds = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++)
                bounds.Encapsulate(renderers[i].bounds);
            return bounds;
        }

        static bool IsXrRunning()
        {
            var displays = new List<XRDisplaySubsystem>();
            SubsystemManager.GetSubsystems(displays);
            foreach (XRDisplaySubsystem display in displays)
            {
                if (display.running)
                    return true;
            }

            return false;
        }

        static bool SceneHasGymAtmosphere()
        {
            Scene scene = SceneManager.GetActiveScene();
            if (!scene.IsValid())
                return false;
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                if (root.GetComponentInChildren<GymAtmosphere>(true) != null)
                    return true;
            }

            return false;
        }
    }
}
