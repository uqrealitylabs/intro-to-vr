using UnityEngine;

namespace IntroToVR.Boxing
{
    /// <summary>
    /// Spawns boxing cues on 5 hidden lanes. Seeded interval mode or song chart schedule.
    /// </summary>
    public class BlockSpawner : MonoBehaviour
    {
        [SerializeField]
        [Tooltip("Prefab for each block that flies toward the player.")]
        GameObject m_BlockPrefab;

        [SerializeField]
        [Tooltip("Seconds between cues.")]
        float m_SpawnInterval = 1f;

        [SerializeField]
        [Tooltip("Where blocks appear. Defaults to this transform if left empty.")]
        Transform m_SpawnPoint;

        [SerializeField]
        [Tooltip("Transform blocks move toward (usually XR Origin or the Main Camera).")]
        Transform m_PlayerTarget;

        [SerializeField]
        [Tooltip("Half-angle of the 5-lane arc around the player, in degrees.")]
        float m_LaneArcDegrees = 55f;

        [SerializeField]
        [Tooltip("How much lower uppercut cues appear.")]
        float m_UppercutHeightOffset = 0.3f;

        [SerializeField]
        [Tooltip("Number of cues in one round.")]
        int m_CuesPerRound = 32;

        [SerializeField]
        [Tooltip("Same seed produces the same combo sequence.")]
        int m_Seed = 2026;

        [SerializeField]
        [Tooltip("Start spawning when this component becomes active.")]
        bool m_AutoStart = true;

        [SerializeField]
        [Tooltip("Seconds a block should take to reach you. Chart mode uses lead time instead.")]
        // TODO: Template throw seconds (Medium Part B)
        // Template: deliberately floaty. Apply Medium/.Solutions (~1.15f) to match done feel.
        float m_ThrowSeconds = 2.4f;

        float m_Timer;
        int m_SpawnedCueCount;
        bool m_RoundRunning;
        PunchSequenceGenerator m_Sequence;
        string m_ActiveComboName = string.Empty;
        string m_LastPatternTitle = string.Empty;

        SongChart m_Chart;
        SongChartPlayer m_ChartPlayer;
        float m_LeadTime = 2f;
        int m_NoteIndex;
        bool m_UseChart;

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

        public float throwSeconds
        {
            get => m_ThrowSeconds;
            set => m_ThrowSeconds = Mathf.Max(0.45f, value);
        }

        public bool spawningComplete { get; private set; }

        public bool usesChart => m_UseChart && m_Chart != null;

        public string currentComboName =>
            !string.IsNullOrEmpty(m_ActiveComboName)
                ? m_ActiveComboName
                : usesChart
                    ? (m_Chart.displayName ?? "Chart")
                    : (m_Sequence?.CurrentComboName ?? string.Empty);

        public void Configure(
            GameObject blockPrefab, Transform spawnPoint, Transform playerTarget, int seed,
            bool autoStart = true)
        {
            m_BlockPrefab = blockPrefab;
            m_SpawnPoint = spawnPoint;
            m_PlayerTarget = playerTarget;
            m_Seed = seed;
            m_AutoStart = autoStart;
        }

        public void ConfigureChart(SongChart chart, SongChartPlayer player, float leadTime = -1f)
        {
            m_Chart = chart;
            m_ChartPlayer = player;
            m_LeadTime = leadTime > 0f ? leadTime : DifficultySettings.LeadTime;
            m_UseChart = chart != null && chart.NoteCount > 0;
        }

        void Awake()
        {
            if (m_SpawnPoint == null)
                m_SpawnPoint = transform;

            if (m_PlayerTarget == null && Camera.main != null)
                m_PlayerTarget = Camera.main.transform;
        }

        void OnEnable()
        {
            if (m_AutoStart)
                ResetSequence(m_Seed);
        }

        void Update()
        {
            if (!m_RoundRunning)
                return;

            if (m_UseChart)
            {
                UpdateChartSpawns();
                return;
            }

            m_Timer += Time.deltaTime;
            float interval = Mathf.Max(0.05f, m_SpawnInterval);
            if (m_Timer < interval)
                return;

            m_Timer -= interval;
            SpawnBlock();
        }

        void UpdateChartSpawns()
        {
            if (m_Chart == null || m_Chart.notes == null)
            {
                m_RoundRunning = false;
                spawningComplete = true;
                return;
            }

            float t = (m_ChartPlayer != null ? m_ChartPlayer.TimelineTime : m_Timer) + m_LeadTime;
            if (m_ChartPlayer == null)
                m_Timer += Time.deltaTime;

            while (m_NoteIndex < m_Chart.notes.Length &&
                   m_Chart.notes[m_NoteIndex].time <= t)
            {
                SongChartNote note = m_Chart.notes[m_NoteIndex];
                SpawnCue(note.ToCue(), note.lane, note.comboName);
                m_NoteIndex++;
                m_SpawnedCueCount++;
            }

            if (m_NoteIndex >= m_Chart.notes.Length)
            {
                m_RoundRunning = false;
                spawningComplete = true;
            }
        }

        public void ResetSequence(int seed)
        {
            m_Seed = seed;
            m_Timer = 0f;
            m_SpawnedCueCount = 0;
            m_NoteIndex = 0;
            spawningComplete = false;
            m_RoundRunning = true;
            m_ActiveComboName = string.Empty;
            m_LastPatternTitle = string.Empty;

            if (m_UseChart && m_Chart != null)
            {
                m_ChartPlayer?.Restart();
                return;
            }

            m_Sequence = new PunchSequenceGenerator(seed, DifficultySettings.UseBoxerMoves);
        }

        public void SpawnBlock()
        {
            if (!m_RoundRunning)
                return;

            if (m_Sequence == null)
                m_Sequence = new PunchSequenceGenerator(m_Seed, DifficultySettings.UseBoxerMoves);

            PunchCue cue = m_Sequence.Next();
            int lane = SongChartNote.LaneForCue(cue, m_Seed + m_SpawnedCueCount);
            SpawnCue(cue, lane, m_Sequence.CurrentComboName);
            m_SpawnedCueCount++;
            if (m_SpawnedCueCount >= Mathf.Max(1, m_CuesPerRound))
            {
                m_RoundRunning = false;
                spawningComplete = true;
            }
        }

        void SpawnCue(PunchCue cue, int lane, string comboName)
        {
            if (m_BlockPrefab == null)
            {
                Debug.LogWarning("BlockSpawner is missing a block prefab.", this);
                m_RoundRunning = false;
                spawningComplete = true;
                return;
            }

            if (m_SpawnPoint == null)
                m_SpawnPoint = transform;

            if (!string.IsNullOrEmpty(comboName))
                m_ActiveComboName = comboName;

            int laneIndex = lane >= 0 ? Mathf.Clamp(lane, 0, SongChartNote.LaneCount - 1)
                : SongChartNote.DefaultLane(cue.Hand);
            float height = cue.Punch == PunchType.Uppercut ? -m_UppercutHeightOffset : 0f;
            Vector3 position = LaneWorldPosition(laneIndex, height);

            // Face the player first so O/>/</^ sit on the front face, then mild throw tilt.
            Quaternion face = m_SpawnPoint.rotation;
            if (m_PlayerTarget != null)
            {
                Vector3 toPlayer = m_PlayerTarget.position - position;
                if (toPlayer.sqrMagnitude > 1e-4f)
                    face = Quaternion.LookRotation(toPlayer.normalized, Vector3.up);
            }

            GameObject block = Instantiate(m_BlockPrefab, position, face);

            if (block.TryGetComponent(out BlockMover mover))
            {
                if (m_PlayerTarget != null)
                    mover.target = m_PlayerTarget;

                // Aim speed so the block lands near the beat / cue time, not on a flat conveyor.
                float throwSeconds = m_UseChart ? Mathf.Max(0.45f, m_LeadTime) : Mathf.Max(0.45f, m_ThrowSeconds);
                float distance = m_PlayerTarget != null
                    ? Vector3.Distance(
                        new Vector3(position.x, 0f, position.z),
                        new Vector3(m_PlayerTarget.position.x, 0f, m_PlayerTarget.position.z))
                    : 5.5f;
                mover.speed = distance / throwSeconds;
                mover.arcHeight = 0.18f + 0.04f * (cue.Punch == PunchType.Uppercut ? 1f : 0f);
            }

            if (block.TryGetComponent(out BlockHitDetector hitDetector))
                hitDetector.Configure(cue);
            else
                Debug.LogWarning("Spawned block is missing BlockHitDetector.", block);

            ApplyThrowTilt(block.transform, m_Seed + m_SpawnedCueCount);
            NotifyPatternIfNeeded(comboName, currentComboName);
            block.SetActive(true);
        }

        void NotifyPatternIfNeeded(string comboName, string title)
        {
            if (HitCounter.Instance == null)
                return;

            string key = !string.IsNullOrEmpty(comboName) ? comboName : title;
            if (key == m_LastPatternTitle && !string.IsNullOrEmpty(key))
            {
                HitCounter.Instance.SetComboTitle(title);
                return;
            }

            m_LastPatternTitle = key;
            int patternLen = m_Sequence != null
                ? m_Sequence.CurrentPatternLength
                : ScoreState.DefaultPatternLength;
            HitCounter.Instance.BeginPattern(patternLen, title);
        }

        /// <summary>
        /// 5 lanes on an arc around the player so blocks approach from spread angles.
        /// </summary>
        Vector3 LaneWorldPosition(int laneIndex, float heightOffset)
        {
            Transform player = m_PlayerTarget != null ? m_PlayerTarget : m_SpawnPoint;
            Vector3 playerPos = player.position;
            Vector3 spawnPos = m_SpawnPoint.position;

            Vector3 flat = spawnPos - playerPos;
            flat.y = 0f;
            float distance = flat.magnitude;
            if (distance < 0.5f)
                distance = 5.5f;
            Vector3 forward = flat.sqrMagnitude > 1e-4f ? flat.normalized : Vector3.forward;

            float t = SongChartNote.LaneCount <= 1
                ? 0.5f
                : laneIndex / (float)(SongChartNote.LaneCount - 1);
            float yaw = Mathf.Lerp(-m_LaneArcDegrees, m_LaneArcDegrees, t);
            Vector3 dir = Quaternion.AngleAxis(yaw, Vector3.up) * forward;

            float y = spawnPos.y + heightOffset;
            return new Vector3(
                playerPos.x + dir.x * distance,
                y,
                playerPos.z + dir.z * distance);
        }

        /// <summary>
        /// Small pitch/yaw/roll only. Keeps the front face symbol readable.
        /// </summary>
        static void ApplyThrowTilt(Transform block, int salt)
        {
            unchecked
            {
                uint h = (uint)salt * 1664525u + 1013904223u;
                float pitch = ((h % 13) - 6) * 1.6f;
                float yaw = (((h >> 5) % 9) - 4) * 1.4f;
                float roll = (((h >> 11) % 13) - 6) * 2.0f;
                block.rotation *= Quaternion.Euler(pitch, yaw, roll);
            }
        }
    }
}
