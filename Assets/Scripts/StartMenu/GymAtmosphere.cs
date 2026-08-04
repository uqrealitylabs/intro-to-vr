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
    /// Photo look for Creed rooftop: soft overhead ring key, warm candles, magenta/cyan neon, soft shadows.
    /// </summary>
    public class GymAtmosphere : MonoBehaviour
    {
        static readonly Color WarmCandle = new(1f, 0.62f, 0.28f);
        static readonly Color OverheadWhite = new(1f, 0.96f, 0.9f);
        static readonly Color NeonMagenta = new(1f, 0.15f, 0.55f);
        static readonly Color NeonCyan = new(0.25f, 0.85f, 1f);
        static readonly Color WarmBounce = new(1f, 0.72f, 0.48f);

        Bounds m_RingBounds = new(Vector3.zero, new Vector3(8f, 3f, 8f));

        public static GymAtmosphere Create(Transform parent)
        {
            var go = new GameObject("Gym Atmosphere");
            go.transform.SetParent(parent, false);
            GymAtmosphere atmosphere = go.AddComponent<GymAtmosphere>();
            atmosphere.BuildLights();
            return atmosphere;
        }

        void Awake() => BuildLights();

        public void BindToEnvironment(GameObject environment)
        {
            if (environment == null)
                return;
            m_RingBounds = CalculateBounds(environment);
            BuildLights();
        }

        public void ApplyEnvironment()
        {
            // Low-key lounge: warm dark ambient, not cold blue.
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.22f, 0.18f, 0.16f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = new Color(0.05f, 0.045f, 0.05f);
            RenderSettings.fogDensity = 0.01f;
            RenderSettings.subtractiveShadowColor = new Color(0.1f, 0.07f, 0.08f);
            RenderSettings.reflectionIntensity = 1f;
            RenderSettings.defaultReflectionMode = DefaultReflectionMode.Skybox;
        }

        public void BuildLights()
        {
            for (int i = transform.childCount - 1; i >= 0; i--)
                DestroyImmediateSafe(transform.GetChild(i).gameObject);

            ApplyEnvironment();

            Vector3 c = m_RingBounds.center;
            float floor = m_RingBounds.min.y;
            float top = m_RingBounds.max.y;
            float ringY = floor + Mathf.Clamp(m_RingBounds.size.y * 0.18f, 0.4f, 1.2f);
            float halfX = Mathf.Max(2.2f, m_RingBounds.extents.x * 0.55f);
            float halfZ = Mathf.Max(2.2f, m_RingBounds.extents.z * 0.55f);

            // Soft fill only — photo is driven by practicals, not hard moonlight.
            AddDirectional(
                "Warm Fill",
                Quaternion.Euler(35f, -40f, 0f),
                WarmBounce,
                0.55f,
                LightShadows.None);

            // Large soft overhead “LED frame” above the ring.
            AddSpot(
                "Overhead Ring Frame",
                new Vector3(c.x, Mathf.Max(top + 1.2f, floor + 6.5f), c.z),
                Quaternion.Euler(90f, 0f, 0f),
                OverheadWhite,
                18f,
                105f,
                32f,
                LightShadows.Soft,
                0.45f);

            // Magenta / cyan neon along opposite ring bases (floor reflections).
            AddPoint("Neon Magenta A", new Vector3(c.x - halfX, floor + 0.12f, c.z), NeonMagenta, 6f, 8f);
            AddPoint("Neon Magenta B", new Vector3(c.x - halfX * 0.4f, floor + 0.12f, c.z + halfZ), NeonMagenta, 4.5f, 7f);
            AddPoint("Neon Cyan A", new Vector3(c.x + halfX, floor + 0.12f, c.z), NeonCyan, 5.8f, 8f);
            AddPoint("Neon Cyan B", new Vector3(c.x + halfX * 0.35f, floor + 0.12f, c.z - halfZ), NeonCyan, 4.2f, 7f);

            // Warm candle / lounge practicals around the apron.
            AddPoint("Candle FL", new Vector3(c.x - halfX * 0.9f, ringY, c.z - halfZ * 0.85f), WarmCandle, 3.4f, 6f);
            AddPoint("Candle FR", new Vector3(c.x + halfX * 0.85f, ringY, c.z - halfZ * 0.9f), WarmCandle, 3.2f, 6f);
            AddPoint("Candle BL", new Vector3(c.x - halfX * 0.7f, ringY, c.z + halfZ * 0.8f), WarmCandle, 2.6f, 5.5f);
            AddPoint("Candle BR", new Vector3(c.x + halfX * 0.75f, ringY * 0.9f, c.z + halfZ * 0.75f), WarmCandle, 2.6f, 5.5f);
            AddPoint("Bar Warm", new Vector3(c.x - halfX * 1.4f, floor + 1.6f, c.z + halfZ * 0.2f), WarmCandle, 3.8f, 10f);

            // Realtime probe for polished floor / glass bounce.
            AddReflectionProbe(
                "Ring Reflection Probe",
                new Vector3(c.x, floor + 1.4f, c.z),
                m_RingBounds.size + Vector3.one * 6f);
        }

        void AddDirectional(string name, Quaternion rot, Color color, float intensity, LightShadows shadows)
        {
            var go = new GameObject(name);
            go.transform.SetParent(transform, false);
            go.transform.SetLocalPositionAndRotation(Vector3.zero, rot);
            Light light = go.AddComponent<Light>();
            light.type = LightType.Directional;
            light.color = color;
            light.intensity = intensity;
            light.shadows = shadows;
            light.shadowStrength = 0.65f;
        }

        void AddSpot(
            string name, Vector3 pos, Quaternion rot, Color color, float intensity,
            float angle, float range, LightShadows shadows, float shadowStrength = 0.75f)
        {
            var go = new GameObject(name);
            go.transform.SetParent(transform, false);
            go.transform.SetLocalPositionAndRotation(pos, rot);
            Light light = go.AddComponent<Light>();
            light.type = LightType.Spot;
            light.color = color;
            light.intensity = intensity;
            light.spotAngle = angle;
            light.innerSpotAngle = angle * 0.72f;
            light.range = range;
            light.shadows = shadows;
            light.shadowStrength = shadowStrength;
            light.shadowBias = 0.02f;
            light.shadowNormalBias = 0.3f;
        }

        void AddPoint(string name, Vector3 pos, Color color, float intensity, float range)
        {
            var go = new GameObject(name);
            go.transform.SetParent(transform, false);
            go.transform.localPosition = pos;
            Light light = go.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = color;
            light.intensity = intensity;
            light.range = range;
            light.shadows = LightShadows.None;
        }

        void AddReflectionProbe(string name, Vector3 pos, Vector3 size)
        {
            var go = new GameObject(name);
            go.transform.SetParent(transform, false);
            go.transform.localPosition = pos;
            ReflectionProbe probe = go.AddComponent<ReflectionProbe>();
            probe.mode = ReflectionProbeMode.Realtime;
            probe.refreshMode = ReflectionProbeRefreshMode.ViaScripting;
            probe.timeSlicingMode = ReflectionProbeTimeSlicingMode.IndividualFaces;
            probe.intensity = 1.15f;
            probe.importance = 100;
            probe.size = size;
            probe.center = Vector3.zero;
            probe.clearFlags = ReflectionProbeClearFlags.Skybox;
            probe.nearClipPlane = 0.1f;
            probe.farClipPlane = 80f;
            probe.RenderProbe();
        }

        static Bounds CalculateBounds(GameObject root)
        {
            Renderer[] renderers = root.GetComponentsInChildren<Renderer>();
            if (renderers.Length == 0)
                return new Bounds(root.transform.position, Vector3.one * 10f);
            Bounds bounds = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++)
                bounds.Encapsulate(renderers[i].bounds);
            return bounds;
        }

        static void DestroyImmediateSafe(Object obj)
        {
            if (obj == null)
                return;
            if (Application.isPlaying)
                Object.Destroy(obj);
            else
                Object.DestroyImmediate(obj);
        }
    }
}
