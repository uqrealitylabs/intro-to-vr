using UnityEngine;

namespace IntroToVR.Boxing
{
    /// <summary>
    /// Player builds strip unused shaders. Prefer a Resources material reference over Shader.Find.
    /// </summary>
    public static class UrpShaders
    {
        static Shader s_Lit;
        static Shader s_Unlit;

        public static Shader Lit
        {
            get
            {
                if (s_Lit != null)
                    return s_Lit;

                Material body = Resources.Load<Material>("StartMenu/Mannequin_Man");
                if (body != null && body.shader != null)
                    s_Lit = body.shader;
                if (s_Lit == null)
                    s_Lit = Shader.Find("Universal Render Pipeline/Lit");
                return s_Lit;
            }
        }

        public static Shader Unlit
        {
            get
            {
                if (s_Unlit != null)
                    return s_Unlit;
                s_Unlit = Shader.Find("Universal Render Pipeline/Unlit") ?? Lit;
                return s_Unlit;
            }
        }
    }
}
