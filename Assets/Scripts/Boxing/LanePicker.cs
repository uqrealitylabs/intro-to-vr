using UnityEngine;

namespace IntroToVR.Boxing
{
    /// <summary>
    /// Optional helper: picks a left / center / right lane offset when spawning.
    /// Attach beside <see cref="BlockSpawner"/> or call from custom spawn logic.
    /// Covered in Tutorial 08.
    /// </summary>
    public class LanePicker : MonoBehaviour
    {
        [SerializeField]
        [Tooltip("Horizontal distance between left / center / right lanes.")]
        float m_LaneSpacing = 0.5f;

        /// <summary>
        /// Returns a local X offset for a random lane: -spacing, 0, or +spacing.
        /// </summary>
        public float GetRandomLaneOffsetX()
        {
            int lane = Random.Range(-1, 2); // -1, 0, or 1
            return lane * m_LaneSpacing;
        }

        /// <summary>
        /// Applies a random lane offset to a world position (modifies X only).
        /// </summary>
        public Vector3 ApplyRandomLane(Vector3 worldPosition)
        {
            worldPosition.x += GetRandomLaneOffsetX();
            return worldPosition;
        }
    }
}
