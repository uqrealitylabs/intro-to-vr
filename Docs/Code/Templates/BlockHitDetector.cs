using UnityEngine;

namespace IntroToVR.Boxing
{
    /// <summary>
    /// STUDENT TEMPLATE — copy this into Assets/Scripts/Boxing/ (replace BlockHitDetector.cs)
    /// or fill in the TODOs below, then compare with the solution.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class BlockHitDetector : MonoBehaviour
    {
        [SerializeField]
        [Tooltip("Tag on XR controller / hand colliders that count as a valid punch.")]
        string m_GloveTag = "Glove";

        [SerializeField]
        [Tooltip("If true, destroy the block immediately after a successful hit.")]
        bool m_DestroyOnHit = true;

        bool m_HasBeenHit;

        void Reset()
        {
            Collider col = GetComponent<Collider>();
            if (col != null)
                col.isTrigger = true;
        }

        void OnTriggerEnter(Collider other)
        {
            // TODO: 1) Ignore if this block was already hit (m_HasBeenHit).
            // TODO: 2) Ignore if other does not have the m_GloveTag (use CompareTag).
            // TODO: 3) Set m_HasBeenHit = true and call RegisterHit().
            // TODO: 4) If m_DestroyOnHit, Destroy(gameObject).

            // YOUR CODE HERE:
        }

        void RegisterHit()
        {
            // TODO: If HitCounter.Instance is not null, call RegisterHit() on it.

            // YOUR CODE HERE:
        }
    }
}
