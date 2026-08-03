using UnityEngine;

namespace IntroToVR.Boxing
{
    /// <summary>Procedural sliced sprites for rounded liquid-glass panels.</summary>
    public static class LiquidGlassSprites
    {
        static Sprite s_Rounded;
        static Sprite s_Pill;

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
    }
}
