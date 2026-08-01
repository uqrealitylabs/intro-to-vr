using UnityEngine;

namespace IntroToVR.Boxing
{
    /// <summary>
    /// STUDENT TEMPLATE — copy this into Assets/Scripts/Boxing/ (replace BlockSpawner.cs)
    /// or fill in the TODOs below, then compare with the solution.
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

        public GameObject blockPrefab
        {
            get => m_BlockPrefab;
            set => m_BlockPrefab = value;
        }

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
            // TODO: Add Time.deltaTime to m_Timer.
            // TODO: When m_Timer reaches m_SpawnInterval, reset the timer and call SpawnBlock().

            // YOUR CODE HERE:
        }

        public void SpawnBlock()
        {
            if (m_BlockPrefab == null)
            {
                Debug.LogWarning("BlockSpawner is missing a block prefab.", this);
                return;
            }

            // TODO: 1) Start from m_SpawnPoint.position.
            // TODO: 2) Add a random offset on X and Y using m_RandomSpawnOffset and Random.Range.
            // TODO: 3) Instantiate m_BlockPrefab at that position with m_SpawnPoint.rotation.
            // TODO: 4) If the new block has a BlockMover, set mover.target = m_PlayerTarget.

            // YOUR CODE HERE:
        }
    }
}
