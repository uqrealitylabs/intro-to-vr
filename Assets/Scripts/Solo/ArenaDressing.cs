using System.Collections.Generic;
using UnityEngine;

namespace IntroToVR.Boxing
{
    /// <summary>
    /// Nudges Creed materials toward the photo: gold apron, matte canvas, polished floor, glass.
    /// </summary>
    public static class CreedMaterialPolish
    {
        public static void Apply(GameObject root)
        {
            if (root == null)
                return;

            Shader lit = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            if (lit == null)
                return;

            foreach (Renderer renderer in root.GetComponentsInChildren<Renderer>(true))
            {
                // sharedMaterials — never renderer.materials (that leaks + pinks prefab bakes).
                Material[] mats = renderer.sharedMaterials;
                bool changed = false;
                for (int i = 0; i < mats.Length; i++)
                {
                    Material src = mats[i];
                    if (src == null)
                        continue;

                    string key = ((src.name ?? string.Empty) + " " + renderer.name).ToLowerInvariant();
                    Material polished = Polish(src, lit, key);
                    if (polished != src)
                    {
                        mats[i] = polished;
                        changed = true;
                    }
                }

                if (changed)
                    renderer.sharedMaterials = mats;
            }
        }

        static Material Polish(Material src, Shader lit, string key)
        {
            // Overhead square LED frames (Ceiling_LightFixture_* / Ring_Light_Fixture_*).
            if (IsLedFixture(key))
            {
                return Make(
                    src, lit, new Color(1f, 0.97f, 0.9f), metallic: 0.05f, smooth: 0.85f,
                    emit: 4.5f, emitColor: new Color(1f, 0.96f, 0.88f));
            }

            if (IsGold(key))
                return Make(src, lit, new Color(0.72f, 0.48f, 0.18f), metallic: 0.92f, smooth: 0.78f, emit: 0f);
            if (IsFloor(key))
                return Make(src, lit, new Color(0.08f, 0.07f, 0.08f), metallic: 0.35f, smooth: 0.92f, emit: 0f);
            if (IsCanvas(key))
                return Make(src, lit, new Color(0.12f, 0.12f, 0.13f), metallic: 0.02f, smooth: 0.22f, emit: 0f);
            if (IsRopePad(key))
                return Make(src, lit, new Color(0.12f, 0.12f, 0.13f), metallic: 0.35f, smooth: 0.55f, emit: 0f);
            if (IsRope(key))
                return Make(src, lit, new Color(0.82f, 0.82f, 0.84f), metallic: 0.2f, smooth: 0.55f, emit: 0f);
            if (IsRingPost(key))
                return Make(src, lit, new Color(0.75f, 0.08f, 0.1f), metallic: 0.15f, smooth: 0.45f, emit: 0f);
            if (IsNeon(key))
                return Make(src, lit, Color.white, metallic: 0.1f, smooth: 0.6f, emit: 2.2f, emitColor: GuessNeon(key));
            if (IsGlass(key))
                return MakeGlass(src, lit);
            if (IsFrame(key))
                return Make(src, lit, new Color(0.28f, 0.2f, 0.12f), metallic: 0.55f, smooth: 0.5f, emit: 0f);

            // Keep authored albedo; lift polish slightly so neon/candles read on surfaces.
            return LiftSmoothness(src, 0.08f);
        }

        static Material Make(
            Material src, Shader lit, Color baseColor, float metallic, float smooth, float emit,
            Color? emitColor = null)
        {
            var mat = new Material(lit);
            CopyMaps(src, mat);
            SetColor(mat, baseColor);
            SetFloat(mat, "_Metallic", metallic);
            SetFloat(mat, "_Smoothness", smooth);
            if (src.HasProperty("_Glossiness"))
                mat.SetFloat("_Glossiness", smooth);
            if (emit > 0f)
            {
                Color e = emitColor ?? baseColor;
                if (mat.HasProperty("_EmissionColor"))
                {
                    mat.EnableKeyword("_EMISSION");
                    mat.SetColor("_EmissionColor", e * emit);
                    mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
                }
            }

            mat.name = src.name + " (CreedLook)";
            return mat;
        }

        static Material MakeGlass(Material src, Shader lit)
        {
            var mat = new Material(lit);
            CopyMaps(src, mat);
            SetColor(mat, new Color(0.55f, 0.65f, 0.75f, 0.18f));
            SetFloat(mat, "_Metallic", 0.05f);
            SetFloat(mat, "_Smoothness", 0.95f);
            if (mat.HasProperty("_Surface"))
                mat.SetFloat("_Surface", 1f); // Transparent
            if (mat.HasProperty("_Blend"))
                mat.SetFloat("_Blend", 0f);
            mat.SetOverrideTag("RenderType", "Transparent");
            mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            mat.SetInt("_ZWrite", 0);
            mat.renderQueue = 3000;
            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            mat.name = src.name + " (CreedGlass)";
            return mat;
        }

        static Material LiftSmoothness(Material src, float amount)
        {
            var mat = new Material(src);
            if (mat.HasProperty("_Smoothness"))
                mat.SetFloat("_Smoothness", Mathf.Clamp01(mat.GetFloat("_Smoothness") + amount));
            else if (mat.HasProperty("_Glossiness"))
                mat.SetFloat("_Glossiness", Mathf.Clamp01(mat.GetFloat("_Glossiness") + amount));
            return mat;
        }

        static void CopyMaps(Material src, Material dst)
        {
            if (src.HasProperty("_BaseMap") && dst.HasProperty("_BaseMap") && src.GetTexture("_BaseMap") != null)
                dst.SetTexture("_BaseMap", src.GetTexture("_BaseMap"));
            if (src.HasProperty("_MainTex") && dst.HasProperty("_MainTex") && src.GetTexture("_MainTex") != null)
                dst.SetTexture("_MainTex", src.GetTexture("_MainTex"));
            if (src.HasProperty("_BumpMap") && dst.HasProperty("_BumpMap") && src.GetTexture("_BumpMap") != null)
            {
                dst.SetTexture("_BumpMap", src.GetTexture("_BumpMap"));
                dst.EnableKeyword("_NORMALMAP");
            }

            if (src.HasProperty("_MetallicGlossMap") && dst.HasProperty("_MetallicGlossMap")
                && src.GetTexture("_MetallicGlossMap") != null)
                dst.SetTexture("_MetallicGlossMap", src.GetTexture("_MetallicGlossMap"));
        }

        static void SetColor(Material mat, Color c)
        {
            if (mat.HasProperty("_BaseColor"))
                mat.SetColor("_BaseColor", c);
            else if (mat.HasProperty("_Color"))
                mat.SetColor("_Color", c);
        }

        static void SetFloat(Material mat, string prop, float v)
        {
            if (mat.HasProperty(prop))
                mat.SetFloat(prop, v);
        }

        static Color GuessNeon(string key)
        {
            if (key.Contains("cyan") || key.Contains("blue") || key.Contains("teal"))
                return new Color(0.25f, 0.9f, 1f);
            return new Color(1f, 0.2f, 0.55f);
        }

        static bool IsLedFixture(string k) =>
            (k.Contains("lightfixture") || k.Contains("light_fixture"))
            && !k.Contains("cable")
            && (k.Contains("straight") || k.Contains("corner") || k.Contains("ring_light"));

        static bool IsGold(string k) =>
            ContainsAny(k, "gold", "brass", "apron", "skirt", "chrome", "metal_ring", "ring_side", "turnbuckle_metal");

        static bool IsFloor(string k) =>
            ContainsAny(k, "marble", "granite", "rooftop_floor")
            || (k.Contains("floor") && !k.Contains("ring") && !k.Contains("light"));

        static bool IsCanvas(string k) =>
            ContainsAny(k, "canvas", "ring_floor", "ringcanvas", "ring_mat")
            || (k.Contains("arenaring") && k.Contains("mat"));

        static bool IsRopePad(string k) => k.Contains("ropepad") || k.Contains("ropespad") || k.Contains("framepad");

        static bool IsRope(string k) =>
            (k.Contains("rope") || k.Contains("cable"))
            && !k.Contains("ropepad")
            && !k.Contains("ropespad")
            && !k.Contains("lightfixture");

        static bool IsRingPost(string k)
        {
            // Don't paint Ceiling_LightFixture_Corner red — only ring posts / turnbuckles.
            if (k.Contains("lightfixture") || k.Contains("light_fixture") || k.Contains("lamppost"))
                return false;
            if (ContainsAny(k, "turnbuckle", "ring_post", "corner_post"))
                return true;
            return k.Contains("post") && (k.Contains("ring") || k.Contains("arena"));
        }

        static bool IsNeon(string k) => ContainsAny(k, "neon", "emissive", "strip")
            && !k.Contains("lightfixture");

        static bool IsGlass(string k) => ContainsAny(k, "glass", "window", "pane");

        static bool IsFrame(string k) =>
            ContainsAny(k, "mullion", "beam", "trim")
            || (k.Contains("frame") && !k.Contains("framepad") && !k.Contains("light"));

        static bool ContainsAny(string hay, params string[] needles)
        {
            for (int i = 0; i < needles.Length; i++)
            {
                if (hay.Contains(needles[i]))
                    return true;
            }

            return false;
        }
    }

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
            // No shadows — GymAtmosphere overhead owns the one punctual shadow map.
            // Extra Soft spots blow the 1024 additional-light shadow atlas.
            light.shadows = LightShadows.None;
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
