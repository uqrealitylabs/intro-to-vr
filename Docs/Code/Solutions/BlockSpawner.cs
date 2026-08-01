using UnityEngine;

namespace IntroToVR.Boxing
{
    /// <summary>
    /// Spawns boxing blocks on a fixed interval so they travel toward the player.
    /// </summary>
    public class BlockSpawner : MonoBehaviour
    {
        [SerializeField]
        [Tooltip("Prefab for each block that flies toward the player.")]
        GameObject m_BlockPrefab;

        [SerializeField]
        [Tooltip("Seconds between each spawn. ~1 second for the intro tutorial.")]
        float m_SpawnInterval = 1f;

        [SerializeField]
        [Tooltip("Where blocks appear. Defaults to this transform if left empty.")]
        Transform m_SpawnPoint;

        [SerializeField]
        [Tooltip("Transform blocks move toward (usually XR Origin or the Main Camera).")]
        Transform m_PlayerTarget;

        [SerializeField]
        [Tooltip("Optional random offset applied on X/Y when spawning (meters).")]
        Vector2 m_RandomSpawnOffset = new Vector2(0.4f, 0.3f);

        float m_Timer;

        /// <summary>
        /// Prefab instantiated each interval.
        /// </summary>
        public GameObject blockPrefab
        {
            get => m_BlockPrefab;
            set => m_BlockPrefab = value;
        }

        /// <summary>
        /// Seconds between spawns.
        /// </summary>
        public float spawnInterval
        {
            get => m_SpawnInterval;
            set => m_SpawnInterval = value;
        }

        void Awake()
        {
            if (m_SpawnPoint == null)
                m_SpawnPoint = transform;

            if (m_PlayerTarget == null && Camera.main != null)
                m_PlayerTarget = Camera.main.transform;
        }

        void Update()
        {
            m_Timer += Time.deltaTime;
            if (m_Timer < m_SpawnInterval)
                return;

            m_Timer = 0f;
            SpawnBlock();
        }

        /// <summary>
        /// Instantiates one block and wires its <see cref="BlockMover"/> toward the player.
        /// </summary>
        public void SpawnBlock()
        {
            if (m_BlockPrefab == null)
            {
                Debug.LogWarning("BlockSpawner is missing a block prefab.", this);
                return;
            }

            Vector3 position = m_SpawnPoint.position;
            position.x += Random.Range(-m_RandomSpawnOffset.x, m_RandomSpawnOffset.x);
            position.y += Random.Range(-m_RandomSpawnOffset.y, m_RandomSpawnOffset.y);

            GameObject block = Instantiate(m_BlockPrefab, position, m_SpawnPoint.rotation);

            if (block.TryGetComponent(out BlockMover mover) && m_PlayerTarget != null)
                mover.target = m_PlayerTarget;
        }
    }
}
