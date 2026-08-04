using TMPro;
using UnityEngine;

namespace IntroToVR.Boxing
{
    /// <summary>Billboard thought-bubble on a punch block showing O / &gt; / &lt; / ^.</summary>
    public sealed class BlockCueBubble : MonoBehaviour
    {
        TMP_Text m_Label;
        Transform m_Bubble;

        public static BlockCueBubble Build(Transform block)
        {
            var root = new GameObject("Thought Bubble");
            root.transform.SetParent(block, false);
            root.transform.localPosition = new Vector3(0f, 0.72f, 0f);
            root.transform.localScale = Vector3.one * 0.012f;

            var quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
            quad.name = "Bubble";
            quad.transform.SetParent(root.transform, false);
            quad.transform.localPosition = Vector3.zero;
            quad.transform.localScale = new Vector3(55f, 40f, 1f);
            Object.Destroy(quad.GetComponent<Collider>());
            var renderer = quad.GetComponent<Renderer>();
            Shader shader = Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Unlit/Color");
            var mat = new Material(shader);
            Color bubble = new(0.95f, 0.95f, 0.98f, 1f);
            if (mat.HasProperty("_BaseColor"))
                mat.SetColor("_BaseColor", bubble);
            else
                mat.color = bubble;
            renderer.sharedMaterial = mat;

            var textGo = new GameObject("Symbol");
            textGo.transform.SetParent(root.transform, false);
            textGo.transform.localPosition = new Vector3(0f, 0.05f, -0.02f);
            TextMeshPro tmp = textGo.AddComponent<TextMeshPro>();
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.fontSize = 36f;
            tmp.color = Color.black;
            tmp.fontStyle = FontStyles.Bold;
            tmp.rectTransform.sizeDelta = new Vector2(50f, 40f);
            tmp.text = "O";

            BlockCueBubble bubbleComp = root.AddComponent<BlockCueBubble>();
            bubbleComp.m_Label = tmp;
            bubbleComp.m_Bubble = root.transform;
            return bubbleComp;
        }

        public void SetSymbol(string symbol)
        {
            if (m_Label != null)
                m_Label.text = string.IsNullOrEmpty(symbol) ? "?" : symbol;
        }

        void LateUpdate()
        {
            if (m_Bubble == null || Camera.main == null)
                return;
            Vector3 toCam = Camera.main.transform.position - m_Bubble.position;
            if (toCam.sqrMagnitude > 1e-6f)
                m_Bubble.rotation = Quaternion.LookRotation(-toCam.normalized, Vector3.up);
        }
    }
}
