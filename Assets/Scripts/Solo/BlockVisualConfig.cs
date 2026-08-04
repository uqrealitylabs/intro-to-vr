using UnityEngine;

namespace IntroToVR.Boxing
{
    /// <summary>
    /// Instructor-tunable block colours / emission per punch type (and hand tint).
    /// </summary>
    [CreateAssetMenu(menuName = "IntroToVR/Block Visual Config", fileName = "BlockVisualConfig")]
    public sealed class BlockVisualConfig : ScriptableObject
    {
        public const string ResourcesPath = "Solo/BlockVisualConfig";

        [SerializeField] Color m_Jab = new(0.2f, 0.85f, 1f);
        [SerializeField] Color m_Hook = new(1f, 0.55f, 0.15f);
        [SerializeField] Color m_Uppercut = new(0.85f, 0.35f, 1f);
        [SerializeField] Color m_LeftTint = new(0.75f, 0.9f, 1f);
        [SerializeField] Color m_RightTint = new(1f, 0.75f, 0.8f);
        [SerializeField] float m_Emission = 0.4f;

        public static BlockVisualConfig Load() =>
            Resources.Load<BlockVisualConfig>(ResourcesPath);

        public Color ColorFor(PunchCue cue)
        {
            Color baseColor = cue.Punch switch
            {
                PunchType.Hook => m_Hook,
                PunchType.Uppercut => m_Uppercut,
                _ => m_Jab,
            };
            Color hand = cue.Hand == HandSide.Left ? m_LeftTint : m_RightTint;
            return Color.Lerp(baseColor, hand, 0.35f);
        }

        public float Emission => m_Emission;
    }
}
