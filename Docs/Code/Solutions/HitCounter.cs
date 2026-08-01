using TMPro;
using UnityEngine;

namespace IntroToVR.Boxing
{
    /// <summary>
    /// Tracks how many blocks the player has punched and optionally updates a TMP label.
    /// </summary>
    public class HitCounter : MonoBehaviour
    {
        public static HitCounter Instance { get; private set; }

        [SerializeField]
        [Tooltip("Optional TextMeshPro label that shows the current hit count.")]
        TMP_Text m_ScoreText;

        [SerializeField]
        [Tooltip("Prefix shown before the number, e.g. \"Hits: \".")]
        string m_ScorePrefix = "Hits: ";

        int m_HitCount;

        /// <summary>
        /// Number of successful punches so far.
        /// </summary>
        public int hitCount => m_HitCount;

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
        /// Called by <see cref="BlockHitDetector"/> when a block is punched.
        /// </summary>
        public void RegisterHit()
        {
            m_HitCount++;
            RefreshUI();
        }

        /// <summary>
        /// Resets the score to zero (useful for restarting a round).
        /// </summary>
        public void ResetScore()
        {
            m_HitCount = 0;
            RefreshUI();
        }

        void RefreshUI()
        {
            if (m_ScoreText != null)
                m_ScoreText.text = m_ScorePrefix + m_HitCount;
        }
    }
}
