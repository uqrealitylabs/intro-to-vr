using UnityEngine;

namespace IntroToVR.Boxing
{
    /// <summary>Rounded box + tinted acrylic / plastic-glass material for punch blocks.</summary>
    public static class GlassBlockMesh
    {
        static Mesh s_Rounded;
        static Texture2D s_PlasticTex;
        static Texture2D s_NormalTex;
        static readonly int s_BaseMap = Shader.PropertyToID("_BaseMap");
        static readonly int s_BumpMap = Shader.PropertyToID("_BumpMap");

        public static Mesh RoundedCube(float round = 0.22f)
        {
            if (s_Rounded != null)
                return s_Rounded;

            GameObject temp = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Mesh src = Object.Instantiate(temp.GetComponent<MeshFilter>().sharedMesh);
            if (Application.isPlaying)
                Object.Destroy(temp);
            else
                Object.DestroyImmediate(temp);

            // Softer corners so the slab reads as thick molded plastic, not a sharp dice.
            float h = 0.5f;
            float inner = Mathf.Max(0.04f, h - Mathf.Clamp(round, 0.08f, 0.28f));
            Vector3[] verts = src.vertices;
            for (int i = 0; i < verts.Length; i++)
            {
                Vector3 p = verts[i];
                var clamped = new Vector3(
                    Mathf.Clamp(p.x, -inner, inner),
                    Mathf.Clamp(p.y, -inner, inner),
                    Mathf.Clamp(p.z, -inner, inner));
                Vector3 delta = p - clamped;
                if (delta.sqrMagnitude > 1e-8f)
                    p = clamped + delta.normalized * (h - inner);
                verts[i] = p;
            }

            src.vertices = verts;
            src.RecalculateNormals();
            src.RecalculateTangents();
            src.RecalculateBounds();
            s_Rounded = src;
            s_Rounded.name = "GlassRoundedCube";
            return s_Rounded;
        }

        public static Texture2D PlasticTexture()
        {
            if (s_PlasticTex != null)
                return s_PlasticTex;

            const int size = 128;
            s_PlasticTex = new Texture2D(size, size, TextureFormat.RGBA32, true)
            {
                name = "BoxingPlasticGlassTex",
                wrapMode = TextureWrapMode.Repeat,
                filterMode = FilterMode.Trilinear,
                anisoLevel = 4,
            };

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float u = x / (float)(size - 1);
                    float v = y / (float)(size - 1);
                    float edge = Mathf.Max(Mathf.Abs(u - 0.5f), Mathf.Abs(v - 0.5f)) * 2f;
                    float grain = Mathf.PerlinNoise(u * 5.5f, v * 5.5f);
                    float micro = Mathf.PerlinNoise(u * 22f + 3f, v * 18f);
                    float swirl = Mathf.PerlinNoise(u * 2.2f + v * 1.4f, v * 2.2f);
                    float milk = Mathf.Lerp(0.62f, 1f, grain * 0.5f + micro * 0.3f + swirl * 0.2f);
                    // Soft molded edge darkening like injection plastic.
                    milk *= Mathf.Lerp(1f, 0.78f, Mathf.SmoothStep(0.72f, 1f, edge));
                    float gloss = Mathf.Pow(1f - edge, 3f) * 0.12f;
                    s_PlasticTex.SetPixel(x, y, new Color(milk + gloss, milk + gloss * 0.9f, milk, 1f));
                }
            }

            s_PlasticTex.Apply(true, true);
            return s_PlasticTex;
        }

        public static Texture2D PlasticNormal()
        {
            if (s_NormalTex != null)
                return s_NormalTex;

            const int size = 128;
            s_NormalTex = new Texture2D(size, size, TextureFormat.RGBA32, true)
            {
                name = "BoxingPlasticNormal",
                wrapMode = TextureWrapMode.Repeat,
                filterMode = FilterMode.Trilinear,
            };

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float u = x / (float)(size - 1);
                    float v = y / (float)(size - 1);
                    float hL = Mathf.PerlinNoise((u - 0.01f) * 10f, v * 10f);
                    float hR = Mathf.PerlinNoise((u + 0.01f) * 10f, v * 10f);
                    float hD = Mathf.PerlinNoise(u * 10f, (v - 0.01f) * 10f);
                    float hU = Mathf.PerlinNoise(u * 10f, (v + 0.01f) * 10f);
                    Vector3 n = Vector3.Normalize(new Vector3(hL - hR, hD - hU, 0.35f));
                    s_NormalTex.SetPixel(x, y, new Color(n.x * 0.5f + 0.5f, n.y * 0.5f + 0.5f, n.z * 0.5f + 0.5f));
                }
            }

            s_NormalTex.Apply(true, true);
            return s_NormalTex;
        }

        public static void ApplyToPropertyBlock(MaterialPropertyBlock block)
        {
            if (block == null)
                return;
            block.SetTexture(s_BaseMap, PlasticTexture());
            block.SetTexture(s_BumpMap, PlasticNormal());
        }

        public static Material CreateGlass(Color color)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null)
                return null;

            // Thicker acrylic: denser alpha, high smoothness, gentle milk tint.
            var tint = new Color(
                Mathf.Lerp(color.r, 1f, 0.18f),
                Mathf.Lerp(color.g, 1f, 0.18f),
                Mathf.Lerp(color.b, 1f, 0.14f),
                0.94f);

            var material = new Material(shader);
            material.SetColor("_BaseColor", tint);
            material.SetTexture("_BaseMap", PlasticTexture());
            material.SetTexture("_BumpMap", PlasticNormal());
            material.EnableKeyword("_NORMALMAP");
            material.SetFloat("_BumpScale", 0.32f);
            material.SetFloat("_Metallic", 0.02f);
            material.SetFloat("_Smoothness", 0.88f);
            material.SetFloat("_Surface", 1f);
            material.SetOverrideTag("RenderType", "Transparent");
            material.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            material.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            material.SetInt("_ZWrite", 0);
            material.renderQueue = 3000;
            material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            material.EnableKeyword("_EMISSION");
            material.SetColor("_EmissionColor", color * 0.12f);
            return material;
        }
    }
}
