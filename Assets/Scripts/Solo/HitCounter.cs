using TMPro;
using UnityEngine;

namespace IntroToVR.Boxing
{
    /// <summary>
    /// Owns the live scoreboard: points, pattern progress, multiplier, and lives.
    /// Think of this as the score dict you would keep in a Python game loop,
    /// except Unity calls into it whenever a block resolves.
    /// </summary>
    public class HitCounter : MonoBehaviour
    {
        public static HitCounter Instance { get; private set; }

        [SerializeField]
        [Tooltip("Optional TextMeshPro label that shows score and hit totals.")]
        TMP_Text m_ScoreText;

        [SerializeField]
        [Tooltip("Optional TextMeshPro label that shows combo and multiplier.")]
        TMP_Text m_ComboText;

        readonly ScoreState m_State = new();
        string m_ComboTitle = string.Empty;

        public int score => m_State.Score;

        public int hitCount => m_State.Hits;

        public int missCount => m_State.Misses;

        public int combo => m_State.Combo;

        public int multiplier => m_State.Multiplier;

        public int lives => m_State.Lives;

        public bool isDead => m_State.IsDead;

        public GradeReport BuildGrade() => GradeReport.From(hitCount, missCount, score);

        public void Configure(TMP_Text scoreText, TMP_Text comboText)
        {
            m_ScoreText = scoreText;
            m_ComboText = comboText;
            RefreshUI();
        }

        public void SetComboTitle(string title)
        {
            m_ComboTitle = title ?? string.Empty;
            RefreshUI();
        }

        /// <summary>
        /// Call when a new boxing pattern starts so each cue is worth 1/length of the pot.
        /// </summary>
        public void BeginPattern(int length, string title = null)
        {
            m_State.BeginPattern(length);
            if (!string.IsNullOrEmpty(title))
                m_ComboTitle = title;
            RefreshUI();
        }

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Debug.LogWarning("Multiple HitCounter instances found. Keeping the first one.", this);
                Destroy(this);
                return;
            }

            Instance = this;
            RefreshUI();
        }

        void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }

        /// <summary>
        /// Called by BlockHitDetector when the punch matches the cue.
        /// </summary>
        public int RegisterHit(int basePoints = 100)
        {
            int points = m_State.RegisterHit(basePoints);
            RefreshUI();
            return points;
        }

        /// <summary>
        /// Wrong punch or broken pattern. Multiplier goes to 0. Lives stay put.
        /// </summary>
        public void RegisterMiss()
        {
            m_State.RegisterMiss();
            RefreshUI();
        }

        /// <summary>
        /// Block clipped past you without a clean hit. Costs a life and zeroes the multiplier.
        /// </summary>
        public bool RegisterPassThrough()
        {
            bool dead = m_State.LoseLife();
            InjuryFeedback.Instance?.OnLifeLost(m_State.Lives);
            RefreshUI();
            return dead;
        }

        public void ResetScore()
        {
            m_State.Reset();
            m_ComboTitle = string.Empty;
            InjuryFeedback.Instance?.ResetVisual();
            RefreshUI();
        }

        void RefreshUI()
        {
            if (m_ScoreText != null)
            {
                // TODO: Template scoreboard label (Easy Part B)
                m_ScoreText.text =
                    $"SCORE  {score}\nHITS {hitCount}   MISS {missCount}\nLIVES {lives}";
            }

            if (m_ComboText != null)
            {
                string title = string.IsNullOrEmpty(m_ComboTitle) ? "COMBO" : m_ComboTitle;
                int step = m_State.PatternStep;
                int len = m_State.PatternLength;
                // TODO: Template miss banner (Hard Part C) can swap this tag
                string missTag = MissBannerTag(multiplier, missCount);
                m_ComboText.text = $"{title}\n{combo}  ×{multiplier}\nPATTERN {step}/{len}{missTag}";
            }
        }

        /// <summary>
        /// Pure HUD helper for Hard Part C. Workshop template returns empty until
        /// Hard/.Solutions is applied (then it matches the done branch).
        /// </summary>
        public static string MissBannerTag(int multiplierValue, int misses)
        {
            // TODO: Template miss banner (Hard Part C)
            // Solution: return multiplierValue <= 0 && misses > 0 ? "\nSTREAK BROKEN" : string.Empty;
            return string.Empty;
        }
    }
}

