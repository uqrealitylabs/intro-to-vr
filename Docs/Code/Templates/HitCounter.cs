using TMPro;
using UnityEngine;

namespace IntroToVR.Boxing
{
    /// <summary>
    /// STUDENT TEMPLATE — copy this into Assets/Scripts/Boxing/ (replace HitCounter.cs)
    /// or fill in the TODOs below, then compare with the solution.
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

        public int hitCount => m_HitCount;

        void Awake()
        {
            // TODO: Implement a simple singleton:
            // - If Instance is already set to something else, Destroy(this) and return.
            // - Otherwise set Instance = this and call RefreshUI().

            // YOUR CODE HERE:
        }

        void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }

        public void RegisterHit()
        {
            // TODO: Increment m_HitCount and refresh the UI.

            // YOUR CODE HERE:
        }

        public void ResetScore()
        {
            // TODO: Set m_HitCount back to 0 and refresh the UI.

            // YOUR CODE HERE:
        }

        void RefreshUI()
        {
            // TODO: If m_ScoreText is assigned, set its text to m_ScorePrefix + m_HitCount.

            // YOUR CODE HERE:
        }
    }
}
