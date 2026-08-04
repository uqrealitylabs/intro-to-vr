using TMPro;
using UnityEngine;

namespace IntroToVR.Boxing
{
    public enum GameMode
    {
        SinglePlayer,
        LocalChallenge,
    }

    /// <summary>
    /// Runs one solo round or two same seed local multiplayer turns.
    /// When the round ends (or you run out of lives) we print a letter grade
    /// plus a simple hit versus miss share, Beat Saber vibes without the spreadsheet.
    /// </summary>
    public class GameSession : MonoBehaviour
    {
        [SerializeField]
        GameMode m_Mode;

        [SerializeField]
        int m_Seed = 2026;

        [SerializeField]
        BlockSpawner m_Spawner;

        [SerializeField]
        HitCounter m_Score;

        [SerializeField]
        TMP_Text m_SessionText;

        [SerializeField]
        bool m_AutoStart = true;

        SongChartPlayer m_ChartPlayer;

        readonly int[] m_PlayerScores = new int[2];
        readonly string[] m_PlayerGrades = new string[2];
        int m_ActivePlayer;
        bool m_RoundActive;

        public SessionDescriptor descriptor => new(m_Seed, m_Mode == GameMode.SinglePlayer ? 1 : 2);

        public int playerOneScore => m_PlayerScores[0];

        public int playerTwoScore => m_PlayerScores[1];

        public void SetMode(int modeIndex)
        {
            m_Mode = (GameMode)Mathf.Clamp(modeIndex, 0, 1);
        }

        public void SetSeed(string value)
        {
            if (int.TryParse(value, out int seed))
                m_Seed = seed;
        }

        public void Configure(
            BlockSpawner spawner, HitCounter score, TMP_Text sessionText, GameMode mode, bool autoStart = true,
            SongChartPlayer chartPlayer = null)
        {
            m_Spawner = spawner;
            m_Score = score;
            m_SessionText = sessionText;
            m_Mode = mode;
            m_AutoStart = autoStart;
            m_ChartPlayer = chartPlayer;
        }

        void Start()
        {
            if (m_Spawner == null)
                m_Spawner = FindAnyObjectByType<BlockSpawner>();
            if (m_Score == null)
                m_Score = FindAnyObjectByType<HitCounter>();

            if (m_AutoStart)
                StartSession();
        }

        void Update()
        {
            if (!m_RoundActive)
                return;

            if (m_Score != null && m_Score.isDead)
            {
                FinishTurn(died: true);
                return;
            }

            if (m_Spawner != null && m_Spawner.spawningComplete && BlockHitDetector.activeCount == 0)
                FinishTurn(died: false);
        }

        public void StartSession()
        {
            if (m_Spawner == null || m_Score == null)
            {
                Debug.LogError("GameSession needs a BlockSpawner and HitCounter.", this);
                return;
            }

            BlockHitDetector.ClearActiveBlocks();
            m_PlayerScores[0] = 0;
            m_PlayerScores[1] = 0;
            m_PlayerGrades[0] = string.Empty;
            m_PlayerGrades[1] = string.Empty;
            m_ActivePlayer = 0;
            StartTurn();
        }

        void StartTurn()
        {
            m_Score.ResetScore();
            m_Spawner.ResetSequence(m_Seed);
            m_RoundActive = true;
            string label = m_Spawner.usesChart
                ? m_Spawner.currentComboName
                : $"Seed {m_Seed}";
            RefreshUI($"Player {m_ActivePlayer + 1}: ready\n{label}\nLives {m_Score.lives}");
        }

        void FinishTurn(bool died)
        {
            if (!m_RoundActive)
                return;

            m_RoundActive = false;
            m_PlayerScores[m_ActivePlayer] = m_Score.score;
            GradeReport grade = m_Score.BuildGrade();
            m_PlayerGrades[m_ActivePlayer] = grade.Letter;

            if (m_Mode == GameMode.LocalChallenge && m_ActivePlayer == 0)
            {
                m_ActivePlayer = 1;
                m_ChartPlayer?.Restart();
                StartTurn();
                return;
            }

            if (m_Mode == GameMode.SinglePlayer)
            {
                string fate = died ? "KO" : "CLEAR";
                RefreshUI($"{fate}\n{grade.FormatSummary()}");
                return;
            }

            string result = m_PlayerScores[0] == m_PlayerScores[1]
                ? "Draw"
                : $"Player {(m_PlayerScores[0] > m_PlayerScores[1] ? 1 : 2)} wins";
            RefreshUI(
                $"{result}\n" +
                $"P1 {m_PlayerScores[0]} ({m_PlayerGrades[0]})   " +
                $"P2 {m_PlayerScores[1]} ({m_PlayerGrades[1]})\n" +
                grade.FormatSummary());
        }

        void RefreshUI(string message)
        {
            if (m_SessionText != null)
                m_SessionText.text = message;
        }
    }
}
