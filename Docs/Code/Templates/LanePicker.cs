using UnityEngine;

namespace IntroToVR.Boxing
{
    /// <summary>
    /// STUDENT TEMPLATE (stretch) — optional helper for left / center / right lanes.
    /// Copy into Assets/Scripts/Boxing/LanePicker.cs when working on Tutorial 08.
    /// </summary>
    public class LanePicker : MonoBehaviour
    {
        [SerializeField]
        [Tooltip("Horizontal distance between left / center / right lanes.")]
        float m_LaneSpacing = 0.5f;

        public float GetRandomLaneOffsetX()
        {
            // TODO: Pick a random lane index of -1, 0, or 1 (hint: Random.Range(-1, 2)).
            // TODO: Return lane * m_LaneSpacing.

            return 0f; // replace this
        }

        public Vector3 ApplyRandomLane(Vector3 worldPosition)
        {
            // TODO: Add GetRandomLaneOffsetX() to worldPosition.x and return it.

            return worldPosition; // replace / complete this
        }
    }
}
