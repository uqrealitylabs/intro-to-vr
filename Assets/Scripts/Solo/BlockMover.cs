using UnityEngine;

namespace IntroToVR.Boxing
{
    /// <summary>
    /// Flies a block at the player like someone tossed it on the beat.
    /// Direction locks on enable so the cube does not U turn after it passes you.
    /// </summary>
    public class BlockMover : MonoBehaviour
    {
        [SerializeField]
        [Tooltip("World point the block aims at. Usually the XR Origin or camera.")]
        Transform m_Target;

        [SerializeField]
        [Tooltip("Base travel speed in metres per second.")]
        float m_Speed = 4.2f;

        [SerializeField]
        [Tooltip("Destroy this block after it travels this far past the target.")]
        float m_DestroyPastTargetDistance = 2f;

        [SerializeField]
        [Tooltip("How high the throw arcs, in metres.")]
        float m_ArcHeight = 0.22f;

        Vector3 m_MoveDirection = Vector3.back;
        Vector3 m_StartPosition;
        float m_PathLength = 1f;
        float m_Travelled;
        bool m_HasPassedTarget;
        bool m_LifeTaken;
        BlockHitDetector m_HitDetector;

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
            set => m_Speed = Mathf.Max(0.5f, value);
        }

        public float arcHeight
        {
            get => m_ArcHeight;
            set => m_ArcHeight = Mathf.Max(0f, value);
        }

        void Awake()
        {
            TryGetComponent(out m_HitDetector);
        }

        void OnEnable()
        {
            CacheMoveDirection();
            m_HasPassedTarget = false;
            m_LifeTaken = false;
            m_Travelled = 0f;
            m_StartPosition = transform.position;
        }

        void Update()
        {
            // Ease in a little so the throw feels like a release, not a constant conveyor.
            float ease = Mathf.Lerp(0.72f, 1.18f, Mathf.Clamp01(m_Travelled / Mathf.Max(0.01f, m_PathLength)));
            float step = m_Speed * ease * Time.deltaTime;
            m_Travelled += step;

            Vector3 flat = m_StartPosition + m_MoveDirection * m_Travelled;
            float t = Mathf.Clamp01(m_Travelled / Mathf.Max(0.01f, m_PathLength));
            float arc = Mathf.Sin(t * Mathf.PI) * m_ArcHeight;
            transform.position = flat + Vector3.up * arc;

            if (m_Target == null)
                return;

            float distanceAlongPath = Vector3.Dot(transform.position - m_Target.position, m_MoveDirection);
            if (!m_HasPassedTarget && distanceAlongPath > 0f)
            {
                m_HasPassedTarget = true;
                if (!m_LifeTaken)
                {
                    m_LifeTaken = true;
                    m_HitDetector?.RegisterPassThrough();
                }
            }

            if (m_HasPassedTarget && distanceAlongPath > m_DestroyPastTargetDistance)
                Destroy(gameObject);
        }

        void CacheMoveDirection()
        {
            m_StartPosition = transform.position;

            if (m_Target == null)
            {
                m_MoveDirection = Vector3.back;
                m_PathLength = 6f;
                return;
            }

            Vector3 toTarget = m_Target.position - transform.position;
            toTarget.y = 0f;
            m_MoveDirection = toTarget.sqrMagnitude > 0.0001f ? toTarget.normalized : Vector3.back;
            m_PathLength = Mathf.Max(0.75f, toTarget.magnitude);
        }
    }
}
