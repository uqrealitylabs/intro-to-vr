using System.Collections.Generic;
using UnityEngine;

namespace IntroToVR.Boxing
{
    /// <summary>
    /// Turns Ceiling / Ring LightFixture frames into warm LED panels (emission already in polish)
    /// and drops soft lights under the brighter clusters.
    /// </summary>
    public static class LedFixtureDressing
    {
        public static void Apply(GameObject environment)
        {
            if (environment == null)
                return;

            Transform existing = environment.transform.Find("LED Fixture Lights");
            if (existing != null)
            {
                if (Application.isPlaying)
                    Object.Destroy(existing.gameObject);
                else
                    Object.DestroyImmediate(existing.gameObject);
            }

            var root = new GameObject("LED Fixture Lights");
            root.transform.SetParent(environment.transform, false);

            var ringParts = new List<Renderer>();
            var ceilingParts = new List<Renderer>();
            foreach (Renderer renderer in environment.GetComponentsInChildren<Renderer>(true))
            {
                string key = renderer.name.ToLowerInvariant();
                if (key.Contains("cable"))
                    continue;
                if (key.Contains("ring_light_fixture") || key.Contains("ring_lightfixture"))
                    ringParts.Add(renderer);
                else if (key.Contains("ceiling_lightfixture")
                         && (key.Contains("straight") || key.Contains("corner")))
                    ceilingParts.Add(renderer);
            }

            if (ringParts.Count > 0)
                AddSpotOver(root.transform, "Ring LED Spot", BoundsOf(ringParts), 14f, 90f, 18f);

            // Cluster ceiling frames so we don't spawn 60 lights.
            foreach (List<Renderer> cluster in Cluster(ceilingParts, 2.2f))
            {
                if (cluster.Count < 3)
                    continue;
                Bounds b = BoundsOf(cluster);
                // Prefer square-ish frames over random scraps.
                if (b.size.x < 0.8f || b.size.z < 0.8f)
                    continue;
                AddSpotOver(
                    root.transform,
                    "Ceiling LED Spot",
                    b,
                    intensity: 7f,
                    angle: 70f,
                    range: Mathf.Clamp(b.size.magnitude * 1.4f, 8f, 22f));
            }
        }

        static void AddSpotOver(
            Transform parent, string name, Bounds bounds, float intensity, float angle, float range)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            Vector3 pos = bounds.center;
            pos.y = bounds.min.y - 0.15f; // just under the frame, aiming down
            go.transform.position = pos;
            go.transform.rotation = Quaternion.Euler(90f, 0f, 0f);

            Light light = go.AddComponent<Light>();
            light.type = LightType.Spot;
            light.color = new Color(1f, 0.96f, 0.9f);
            light.intensity = intensity;
            light.spotAngle = angle;
            light.innerSpotAngle = angle * 0.75f;
            light.range = range;
            light.shadows = LightShadows.Soft;
            light.shadowStrength = 0.4f;
        }

        static Bounds BoundsOf(List<Renderer> parts)
        {
            Bounds b = parts[0].bounds;
            for (int i = 1; i < parts.Count; i++)
                b.Encapsulate(parts[i].bounds);
            return b;
        }

        static List<List<Renderer>> Cluster(List<Renderer> parts, float cell)
        {
            var map = new Dictionary<Vector3Int, List<Renderer>>();
            foreach (Renderer r in parts)
            {
                Vector3 c = r.bounds.center;
                var key = new Vector3Int(
                    Mathf.RoundToInt(c.x / cell),
                    Mathf.RoundToInt(c.y / cell),
                    Mathf.RoundToInt(c.z / cell));
                if (!map.TryGetValue(key, out List<Renderer> list))
                {
                    list = new List<Renderer>();
                    map[key] = list;
                }

                list.Add(r);
            }

            return new List<List<Renderer>>(map.Values);
        }
    }
}
