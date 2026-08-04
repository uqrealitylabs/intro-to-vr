using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.XR;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace IntroToVR.Boxing
{
    /// <summary>
    /// Cinematic FPV path: ellipse + figure-8, coordinated banks, and hashed
    /// dive / crane / whip / push-in beats that stay physically believable.
    /// </summary>
    public class JudgeDofRig : MonoBehaviour
    {
        const float k_OrbitSpeedSolo = 13.5f;   // deg/sec
        const float k_OrbitSpeedMulti = 16.5f;
        const float k_FlySeconds = 2.1f;
        const float k_MotionBlurIdle = 0.14f;
        const float k_MotionBlurFly = 0.24f;
        const float k_StuntSeconds = 1.7f;
        const float k_StuntBucketSeconds = 4.4f;
        const uint k_PathSeed = 0xD20FEA57u;

        Camera m_Cam;
        Camera m_XrCam;
        Transform m_XrOrigin;
        bool m_XrMode;
        bool m_Solo = true;

        Vector3 m_Center = Vector3.zero;
        float m_Floor;
        float m_BasePull = 7.8f; // +50% zoom-out from the close drone pass
        float m_Yaw;
        float m_PathTime;
        float m_Roll;
        float m_PitchKick;
        float m_RadiusKick;
        float m_HeightKick;
        float m_TurnBank;
        float m_StuntT = 1f;
        int m_StuntKind; // 0 none, 1 power dive, 2 crane rise, 3 whip bank, 4 push-in
        int m_LastStuntBucket = -1;

        float m_Radius = 6.9f;
        float m_Height = 3.9f;
        Vector3 m_LookOffset = new(0f, 1.15f, 0f);

        float m_FromRadius;
        float m_FromHeight;
        Vector3 m_FromLook;
        float m_TargetRadius = 6.9f;
        float m_TargetHeight = 3.9f;
        Vector3 m_TargetLook = new(0f, 1.15f, 0f);
        float m_FlyT = 1f;

        MotionBlur m_MotionBlur;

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
                ActiveCamera = m_XrCam;
                EnablePostOn(m_XrCam);
                InstallAtmosphere();
                ApplyModeTargets(solo: true, instant: true);
                return;
            }

            if (playerHead != null)
            {
                playerHead.enabled = false;
                AudioListener headListener = playerHead.GetComponent<AudioListener>();
                if (headListener != null)
                    headListener.enabled = false;
            }

            m_Cam = CreateJudgeCamera("Drone Cam");
            m_Cam.gameObject.SetActive(true);
            ActiveCamera = m_Cam;
            UntagOthers(m_Cam);
            m_Cam.tag = "MainCamera";

            InstallAtmosphere();
            ApplyModeTargets(solo: true, instant: true);
            ApplyDronePose(0f);
        }

        public void BindToGym(GameObject environment)
        {
            if (environment == null)
                return;

            Bounds b = CalculateBounds(environment);
            m_Center = new Vector3(b.center.x, 0f, b.center.z);
            m_Floor = b.min.y;
            m_BasePull = Mathf.Max(6.3f, b.extents.magnitude * 0.39f);

            // Seed orbit so first frame isn't behind the tree.
            m_Yaw = -35f;
            m_PathTime = 0f;
            m_LastStuntBucket = -1;
            m_StuntT = 1f;
            m_StuntKind = 0;
            m_Roll = 0f;
            m_PitchKick = 0f;
            m_RadiusKick = 0f;
            m_HeightKick = 0f;
            m_TurnBank = 0f;
            m_Radius = m_BasePull * 0.62f;
            m_Height = Mathf.Clamp(m_BasePull * 0.24f, 3.0f, 5.7f);
            ApplyModeTargets(m_Solo, instant: true);
            ApplyDronePose(0f);
        }

        public void SetSolo(bool solo) => SetSolo(solo, instant: false);

        public void SetSolo(bool solo, bool instant)
        {
            m_Solo = solo;
            ApplyModeTargets(solo, instant);
            if (m_XrMode)
            {
                ActiveCamera = m_XrCam;
                ApplyXrJudgePose(EvaluatePose(1f));
            }
            else if (m_Cam != null)
            {
                ActiveCamera = m_Cam;
                UntagOthers(m_Cam);
                m_Cam.tag = "MainCamera";
                foreach (AudioListener listener in FindObjectsByType<AudioListener>(FindObjectsInactive.Include))
                    listener.enabled = listener.gameObject == m_Cam.gameObject;
            }
        }

        void Update()
        {
            float dt = Time.unscaledDeltaTime;
            m_PathTime += dt;

            // Punchy but grounded surge: accelerate into corners, ease on the straights.
            float surge = 1f
                + 0.34f * Mathf.Sin(m_PathTime * 0.48f + 0.4f)
                + 0.18f * Mathf.Sin(m_PathTime * 1.05f + 2.1f)
                + 0.1f * Mathf.Sin(m_PathTime * 0.21f);
            // Crane rise briefly slows the orbit so the pop reads.
            if (m_StuntKind == 2 && m_StuntT < 1f)
                surge *= 0.55f + 0.45f * Smooth(m_StuntT);

            float speed = (m_Solo ? k_OrbitSpeedSolo : k_OrbitSpeedMulti) * surge;
            m_Yaw += speed * dt;

            // Always bank into the turn — what sells “real drone” more than flips.
            float bankTarget = Mathf.Clamp((surge - 1f) * -26f, -22f, 22f)
                + Mathf.Sin(m_PathTime * 0.62f) * 3.5f;
            m_TurnBank = Mathf.Lerp(m_TurnBank, bankTarget, 1f - Mathf.Exp(-dt * 4.5f));

            MaybeStartStunt();
            AdvanceStunt(dt);

            if (m_FlyT < 1f)
            {
                m_FlyT = Mathf.Clamp01(m_FlyT + dt / k_FlySeconds);
                SetMotionBlur(Mathf.Lerp(k_MotionBlurFly, k_MotionBlurIdle, Smooth(m_FlyT)));
            }
            else
            {
                float stuntBlur = m_StuntT < 1f
                    ? Mathf.Lerp(k_MotionBlurIdle, k_MotionBlurFly, Mathf.Sin(Smooth(m_StuntT) * Mathf.PI))
                    : k_MotionBlurIdle;
                SetMotionBlur(stuntBlur);
            }

            ApplyDronePose(dt);

            if (m_XrMode)
                ApplyXrJudgePose(EvaluatePose(Smooth(m_FlyT)));
        }

        void MaybeStartStunt()
        {
            if (m_StuntT < 1f || m_XrMode)
                return;

            int bucket = Mathf.FloorToInt(m_PathTime / k_StuntBucketSeconds);
            if (bucket == m_LastStuntBucket || bucket < 1)
                return;

            uint h = Hash(k_PathSeed ^ (uint)bucket * 0x9E3779B9u ^ (m_Solo ? 1u : 2u));
            m_LastStuntBucket = bucket;
            // Most buckets fire a beat (~75%) so the path stays lively.
            if ((h & 7u) == 0u)
                return;

            m_StuntKind = 1 + (int)(h % 4u); // dive, crane, whip, push-in
            m_StuntT = 0f;
        }

        void AdvanceStunt(float dt)
        {
            if (m_StuntT >= 1f)
            {
                float ease = 1f - Mathf.Exp(-dt * 5f);
                m_Roll = Mathf.Lerp(m_Roll, 0f, ease);
                m_PitchKick = Mathf.Lerp(m_PitchKick, 0f, ease);
                m_RadiusKick = Mathf.Lerp(m_RadiusKick, 0f, ease);
                m_HeightKick = Mathf.Lerp(m_HeightKick, 0f, ease);
                return;
            }

            m_StuntT = Mathf.Clamp01(m_StuntT + dt / k_StuntSeconds);
            float s = Smooth(m_StuntT);
            float arc = Mathf.Sin(s * Mathf.PI); // ease in/out — no hard pops
            switch (m_StuntKind)
            {
                case 1: // Power dive + pull-up (FPV classic, not a loop).
                    m_HeightKick = -arc * 1.55f;
                    m_PitchKick = -arc * 16f;
                    m_Roll = Mathf.Sin(s * Mathf.PI) * 14f;
                    m_RadiusKick = -arc * 0.35f;
                    break;
                case 2: // Crane rise over the ring, settle.
                    m_HeightKick = arc * 1.85f;
                    m_PitchKick = arc * 7f;
                    m_Roll = -arc * 9f;
                    m_RadiusKick = arc * 0.25f;
                    break;
                case 3: // Whip bank through the corner (coordinated turn).
                    m_Roll = arc * 26f;
                    m_PitchKick = -arc * 7f;
                    m_RadiusKick = -arc * m_TargetRadius * 0.14f;
                    m_HeightKick = -arc * 0.35f;
                    break;
                default: // Push-in on the action, then ease out.
                    m_RadiusKick = -arc * m_TargetRadius * 0.24f;
                    m_PitchKick = -arc * 5f;
                    m_HeightKick = -arc * 0.45f;
                    m_Roll = Mathf.Sin(s * Mathf.PI * 2f) * 6f;
                    break;
            }

            if (m_StuntT >= 1f)
            {
                m_Roll = 0f;
                m_PitchKick = 0f;
                m_RadiusKick = 0f;
                m_HeightKick = 0f;
                m_StuntKind = 0;
            }
        }

        static uint Hash(uint x)
        {
            x ^= x << 13;
            x ^= x >> 17;
            x ^= x << 5;
            return x == 0 ? 0xA5F152ADu : x;
        }

        void ApplyModeTargets(bool solo, bool instant)
        {
            float pull = m_BasePull;
            if (solo)
            {
                m_TargetRadius = pull * 0.4f;
                m_TargetHeight = Mathf.Clamp(pull * 0.2f, 2.85f, 4.8f);
                // Bias look toward bag / practice side.
                m_TargetLook = new Vector3(-1.1f, 1.05f, 0.35f);
            }
            else
            {
                m_TargetRadius = pull * 0.52f;
                m_TargetHeight = Mathf.Clamp(pull * 0.26f, 3.3f, 5.7f);
                // Higher wide shot of the whole ring.
                m_TargetLook = new Vector3(0.2f, 1.25f, 0f);
            }

            if (instant)
            {
                m_FromRadius = m_TargetRadius;
                m_FromHeight = m_TargetHeight;
                m_FromLook = m_TargetLook;
                m_Radius = m_TargetRadius;
                m_Height = m_TargetHeight;
                m_LookOffset = m_TargetLook;
                m_FlyT = 1f;
                SetMotionBlur(k_MotionBlurIdle);
            }
            else
            {
                m_FromRadius = m_Radius;
                m_FromHeight = m_Height;
                m_FromLook = m_LookOffset;
                m_FlyT = 0f;
                SetMotionBlur(k_MotionBlurFly);
            }
        }

        void ApplyDronePose(float dt)
        {
            if (m_Cam == null)
                return;

            float t = Smooth(m_FlyT);
            m_Radius = Mathf.Lerp(m_FromRadius, m_TargetRadius, t);
            m_Height = Mathf.Lerp(m_FromHeight, m_TargetHeight, t);
            m_LookOffset = Vector3.Lerp(m_FromLook, m_TargetLook, t);

            Pose pose = EvaluatePose(t);
            m_Cam.transform.SetPositionAndRotation(pose.position, pose.rotation);

            float baseFov = m_Solo ? 44f : 48f;
            float beat = m_StuntT < 1f ? Mathf.Sin(Smooth(m_StuntT) * Mathf.PI) : 0f;
            float fov = baseFov + beat * (m_StuntKind == 4 ? 5f : 3f);
            if (m_FlyT < 1f)
                fov = Mathf.Lerp(44f, 49f, 1f - Mathf.Abs(t - 0.5f) * 2f);
            m_Cam.fieldOfView = Mathf.Lerp(m_Cam.fieldOfView, fov, 1f - Mathf.Exp(-dt * 3f));
        }

        Pose EvaluatePose(float flyT)
        {
            float radius = Mathf.Lerp(m_FromRadius, m_TargetRadius, flyT) + m_RadiusKick;
            radius = Mathf.Max(2.8f, radius);
            float height = Mathf.Lerp(m_FromHeight, m_TargetHeight, flyT) + m_HeightKick;
            Vector3 lookOff = Vector3.Lerp(m_FromLook, m_TargetLook, flyT);

            // Flattened ellipse + soft figure-8 — reads as a flown path, not a turntable.
            float yawRad = m_Yaw * Mathf.Deg2Rad;
            float a = radius;
            float b = radius * (m_Solo ? 0.72f : 0.8f);
            float eight = Mathf.Sin(m_PathTime * 0.29f + 0.6f) * radius * (m_Solo ? 0.12f : 0.18f);
            float x = Mathf.Sin(yawRad) * a + Mathf.Sin(yawRad * 2f) * eight;
            float z = -Mathf.Cos(yawRad) * b + Mathf.Cos(yawRad * 2f) * eight * 0.4f;

            // Gentle altitude work between beats (crane language, not bobblehead).
            float heightWave = Mathf.Sin(m_PathTime * 0.36f) * 0.7f
                + Mathf.Sin(m_PathTime * 0.15f + 1.7f) * 0.4f;

            Vector3 eye = m_Center + new Vector3(x, 0f, z);
            eye.y = m_Floor + height + heightWave;

            // Mix subject framing with a bit of path lead so motion feels intentional.
            Vector3 tangent = new(Mathf.Cos(yawRad) * a, 0f, Mathf.Sin(yawRad) * b);
            if (tangent.sqrMagnitude > 0.0001f)
                tangent.Normalize();
            Vector3 subject = m_Center + lookOff;
            subject.y = m_Floor + lookOff.y;
            Vector3 look = Vector3.Lerp(subject, eye + tangent * 2.4f + Vector3.up * 0.2f, 0.22f);

            Vector3 delta = look - eye;
            if (delta.sqrMagnitude < 0.0001f)
                delta = Vector3.forward;

            float roll = m_TurnBank + m_Roll;
            Quaternion facing = Quaternion.LookRotation(delta.normalized, Vector3.up);
            facing *= Quaternion.Euler(m_PitchKick, 0f, roll);
            return new Pose(eye, facing);
        }

        void SetMotionBlur(float intensity)
        {
            if (m_MotionBlur == null)
                return;
            m_MotionBlur.intensity.Override(intensity);
        }

        static float Smooth(float t) => t * t * (3f - 2f * t);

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

            // Soft DOF so the glass panel's scene capture reads as blurred depth, not mush.
            DepthOfField dof = profile.Add<DepthOfField>(true);
            dof.active = true;
            dof.mode.Override(DepthOfFieldMode.Gaussian);
            dof.gaussianStart.Override(6.5f);
            dof.gaussianEnd.Override(28f);
            dof.gaussianMaxRadius.Override(0.9f);
            dof.highQualitySampling.Override(true);

            m_MotionBlur = profile.Add<MotionBlur>(true);
            m_MotionBlur.active = true;
            m_MotionBlur.mode.Override(MotionBlurMode.CameraOnly);
            m_MotionBlur.quality.Override(MotionBlurQuality.Medium);
            m_MotionBlur.intensity.Override(k_MotionBlurIdle);
            m_MotionBlur.clamp.Override(0.08f);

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

    /// <summary>Loads the Creed Rooftop Bar environment for StartMenu.</summary>
    public static class StartEnvironmentFactory
    {
        const string k_ResourcesPrefab = "StartMenu/CreedRooftop";
        const string k_PrefabAsset = "Assets/Prefabs/StartMenu/CreedRooftop.prefab";
        const string k_FbxAsset = "Assets/Art/StartMenu/CreedRooftop/CreedRooftop.fbx";

        public static GameObject Create(Transform parent)
        {
            GameObject sceneEnv = FindSceneEnvironment();
            if (sceneEnv != null)
                return AlignFloor(sceneEnv);

            var root = new GameObject("Start Environment");
            root.transform.SetParent(parent, false);
            root.AddComponent<StartEnvironmentRoot>();

            GameObject model = TryInstantiate(k_ResourcesPrefab, k_PrefabAsset, root.transform, "CreedRooftop");
            if (model == null)
                model = TryInstantiate(null, k_FbxAsset, root.transform, "CreedRooftop");
            if (model == null)
                model = BuildPlaceholder(root.transform);

            return AlignFloor(root);
        }

        static GameObject FindSceneEnvironment()
        {
            Scene scene = SceneManager.GetActiveScene();
            if (!scene.IsValid())
                return null;

            foreach (GameObject root in scene.GetRootGameObjects())
            {
                StartEnvironmentRoot marker = root.GetComponentInChildren<StartEnvironmentRoot>(true);
                if (marker != null)
                    return marker.gameObject;

                if (root.name == "CreedRooftop" || root.name == "Start Environment")
                {
                    if (root.GetComponent<StartEnvironmentRoot>() == null)
                        root.AddComponent<StartEnvironmentRoot>();
                    return root;
                }
            }

            return null;
        }

        static GameObject TryInstantiate(
            string resourcesPath, string assetPath, Transform parent, string name)
        {
            GameObject prefab = string.IsNullOrEmpty(resourcesPath)
                ? null
                : Resources.Load<GameObject>(resourcesPath);
#if UNITY_EDITOR
            if (prefab == null && !string.IsNullOrEmpty(assetPath))
                prefab = AssetDatabase.LoadAssetAtPath<GameObject>(assetPath);
#endif
            if (prefab == null)
                return null;

            GameObject instance = Object.Instantiate(prefab, parent, false);
            instance.name = name;
            instance.transform.localPosition = Vector3.zero;
            instance.transform.localRotation = Quaternion.identity;
            return instance;
        }

        static GameObject AlignFloor(GameObject root)
        {
            root.transform.position = Vector3.zero;
            Bounds bounds = CalculateBounds(root);
            Vector3 c = bounds.center;
            root.transform.position = new Vector3(-c.x, -bounds.min.y, -c.z);
            return root;
        }

        static GameObject BuildPlaceholder(Transform parent)
        {
            var root = new GameObject("Placeholder Rooftop");
            root.transform.SetParent(parent, false);
            GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            floor.name = "Floor";
            floor.transform.SetParent(root.transform, false);
            floor.transform.localScale = new Vector3(20f, 0.1f, 20f);
            Object.Destroy(floor.GetComponent<Collider>());
            return root;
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
    }
}
