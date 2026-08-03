using UnityEngine;
using UnityEngine.Rendering;

namespace IntroToVR.Boxing
{
    /// <summary>
    /// Night rooftop atmosphere for Creed Rooftop Bar: dark ambient, warm practicals, cool fill.
    /// </summary>
    public class GymAtmosphere : MonoBehaviour
    {
        public static GymAtmosphere Create(Transform parent)
        {
            var go = new GameObject("Gym Atmosphere");
            go.transform.SetParent(parent, false);
            GymAtmosphere atmosphere = go.AddComponent<GymAtmosphere>();
            atmosphere.BuildLights();
            return atmosphere;
        }

        void Awake() => BuildLights();

        public void ApplyEnvironment()
        {
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.08f, 0.09f, 0.14f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = new Color(0.02f, 0.03f, 0.06f);
            RenderSettings.fogDensity = 0.02f;
            RenderSettings.subtractiveShadowColor = new Color(0.05f, 0.06f, 0.1f);
        }

        public void BuildLights()
        {
            for (int i = transform.childCount - 1; i >= 0; i--)
                DestroyImmediateSafe(transform.GetChild(i).gameObject);

            ApplyEnvironment();

            AddDirectional(
                "Moon Key",
                Quaternion.Euler(42f, -55f, 0f),
                new Color(0.65f, 0.75f, 1f),
                0.55f,
                LightShadows.Soft);

            AddDirectional(
                "Warm Bounce",
                Quaternion.Euler(20f, 120f, 0f),
                new Color(1f, 0.7f, 0.45f),
                0.35f,
                LightShadows.None);

            AddSpot(
                "Ring Spot",
                new Vector3(0f, 7f, 0f),
                Quaternion.Euler(90f, 0f, 0f),
                new Color(1f, 0.92f, 0.82f),
                10f,
                55f,
                20f,
                LightShadows.Soft);

            AddPoint("Bar Glow", new Vector3(-4.5f, 2.4f, 2f), new Color(1f, 0.55f, 0.3f), 3.5f, 8f);
            AddPoint("City Cool", new Vector3(5f, 3f, -4f), new Color(0.4f, 0.65f, 1f), 2.2f, 10f);
            AddPoint("Neon Accent", new Vector3(2f, 2.5f, 3.5f), new Color(1f, 0.2f, 0.55f), 1.8f, 6f);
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
            light.shadowStrength = 0.85f;
        }

        void AddSpot(
            string name, Vector3 pos, Quaternion rot, Color color, float intensity,
            float angle, float range, LightShadows shadows)
        {
            var go = new GameObject(name);
            go.transform.SetParent(transform, false);
            go.transform.SetLocalPositionAndRotation(pos, rot);
            Light light = go.AddComponent<Light>();
            light.type = LightType.Spot;
            light.color = color;
            light.intensity = intensity;
            light.spotAngle = angle;
            light.innerSpotAngle = angle * 0.5f;
            light.range = range;
            light.shadows = shadows;
            light.shadowStrength = 0.9f;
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
