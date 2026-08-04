using UnityEngine;

namespace IntroToVR.Boxing
{
    /// <summary>
    /// Identifies which hand owns a VR controller or hand collider.
    /// </summary>
    public class PunchGlove : MonoBehaviour
    {
        [SerializeField]
        HandSide m_Hand;

        Matrix4x4 m_PreviousPose;
        Matrix4x4 m_CurrentPose;

        public HandSide hand => m_Hand;

        void Awake()
        {
            ResetPose();
        }

        void ResetPose()
        {
            m_CurrentPose = transform.localToWorldMatrix;
            m_PreviousPose = m_CurrentPose;
        }

        void FixedUpdate()
        {
            m_PreviousPose = m_CurrentPose;
            m_CurrentPose = transform.localToWorldMatrix;
        }

        public void Configure(HandSide handSide)
        {
            m_Hand = handSide;
            ResetPose();
        }

        public Vector3 PreviousWorldPoint(Vector3 currentWorldPoint)
        {
            Vector3 localPoint = transform.worldToLocalMatrix.MultiplyPoint3x4(currentWorldPoint);
            return m_PreviousPose.MultiplyPoint3x4(localPoint);
        }
    }
}
