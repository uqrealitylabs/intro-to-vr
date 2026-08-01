using UnityEngine;

namespace IntroToVR.Boxing
{
    /// <summary>
    /// Moves a block toward a target (typically the player / XR Origin) in Beat Saber style.
    /// Direction is locked on enable so blocks do not turn around after passing the player.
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

        /// <summary>
        /// Optional target override used when the spawner assigns the player transform at runtime.
        /// </summary>
        public Transform target
        {
            get => m_Target;
            set
            {
                m_Target = value;
                CacheMoveDirection();
            }
        }

        /// <summary>
        /// Movement speed in meters per second.
        /// </summary>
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
            transform.position += m_MoveDirection * (m_Speed * Time.deltaTime);

            if (m_Target == null)
                return;

            // Project how far the block is along the travel axis relative to the target.
            float distanceAlongPath = Vector3.Dot(transform.position - m_Target.position, m_MoveDirection);
            if (distanceAlongPath > 0f)
                m_HasPassedTarget = true;

            if (m_HasPassedTarget && distanceAlongPath > m_DestroyPastTargetDistance)
                Destroy(gameObject);
        }

        void CacheMoveDirection()
        {
            if (m_Target == null)
            {
                m_MoveDirection = Vector3.back;
                return;
            }

            Vector3 toTarget = m_Target.position - transform.position;
            m_MoveDirection = toTarget.sqrMagnitude > 0.0001f ? toTarget.normalized : Vector3.back;
        }
    }
}
