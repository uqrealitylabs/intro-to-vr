using UnityEngine;

namespace IntroToVR.Boxing
{
    /// <summary>
    /// STUDENT TEMPLATE — copy this into Assets/Scripts/Boxing/ (replace BlockMover.cs)
    /// or fill in the TODOs below, then compare with the solution.
    /// </summary>
    public class BlockMover : MonoBehaviour
    {
        [SerializeField]
        [Tooltip("World-space point the block moves toward. If null, moves along world -Z.")]
        Transform m_Target;

        [SerializeField]
        [Tooltip("How fast the block travels toward the player, in meters per second.")]
        float m_Speed = 3f;

        [SerializeField]
        [Tooltip("Destroy this block after it travels this many meters past the target (miss).")]
        float m_DestroyPastTargetDistance = 2f;

        Vector3 m_MoveDirection = Vector3.back;
        bool m_HasPassedTarget;

        public Transform target
        {
            get => m_Target;
            set
            {
                m_Target = value;
                CacheMoveDirection();
            }
        }

        public float speed
        {
            get => m_Speed;
            set => m_Speed = value;
        }

        void OnEnable()
        {
            CacheMoveDirection();
            m_HasPassedTarget = false;
        }

        void Update()
        {
            // TODO: 1) Move this transform along m_MoveDirection using m_Speed and Time.deltaTime.
            // TODO: 2) Measure how far the block is past the target along m_MoveDirection
            //         (hint: Vector3.Dot(transform.position - m_Target.position, m_MoveDirection)).
            // TODO: 3) When that value is > 0, the block has passed the player — set m_HasPassedTarget.
            // TODO: 4) If it has passed and the distance exceeds m_DestroyPastTargetDistance, Destroy(gameObject).

            // YOUR CODE HERE:
        }

        void CacheMoveDirection()
        {
            // TODO: If m_Target is null, set m_MoveDirection = Vector3.back and return.
            // TODO: Otherwise set m_MoveDirection to the normalized vector from this block to m_Target.

            // YOUR CODE HERE:
            m_MoveDirection = Vector3.back; // replace / complete this
        }
    }
}
