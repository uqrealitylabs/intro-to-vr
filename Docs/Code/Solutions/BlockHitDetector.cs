using UnityEngine;

namespace IntroToVR.Boxing
{
    /// <summary>
    /// Detects when a glove / hand collider punches this block and notifies the hit counter.
    /// Requires a Collider with Is Trigger enabled on this GameObject (or a child).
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
            if (m_HasBeenHit)
                return;

            if (!other.CompareTag(m_GloveTag))
                return;

            m_HasBeenHit = true;
            RegisterHit();

            if (m_DestroyOnHit)
                Destroy(gameObject);
        }

        void RegisterHit()
        {
            if (HitCounter.Instance != null)
                HitCounter.Instance.RegisterHit();
        }
    }
}
