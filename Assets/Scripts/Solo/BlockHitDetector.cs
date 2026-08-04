using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace IntroToVR.Boxing
{
    /// <summary>
    /// Resolves the first VR or desktop punch against a block cue.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class BlockHitDetector : MonoBehaviour
    {
        [SerializeField] HandSide m_RequiredHand;
        [SerializeField] PunchType m_RequiredPunch;
        [SerializeField] TMP_Text m_CueText;

        static readonly List<BlockHitDetector> s_ActiveBlocks = new();
        static readonly int s_BaseColor = Shader.PropertyToID("_BaseColor");
        static readonly int s_Color = Shader.PropertyToID("_Color");
        static readonly int s_EmissionColor = Shader.PropertyToID("_EmissionColor");
        static BlockVisualConfig s_Visuals;

        Collider m_BlockCollider;
        Renderer m_BlockRenderer;
        MaterialPropertyBlock m_Properties;
        BlockCueBubble m_Thought;
        bool m_Resolved;
        Vector3 m_LastPunchDir = Vector3.forward;

        public static void SetVisualConfig(BlockVisualConfig config) => s_Visuals = config;

        public static int activeCount => s_ActiveBlocks.Count;

        public PunchCue cue => new(m_RequiredHand, m_RequiredPunch);

        void Reset()
        {
            GetComponent<Collider>().isTrigger = true;
        }

        void Awake()
        {
            m_BlockCollider = GetComponent<Collider>();
            m_BlockRenderer = GetComponent<Renderer>();
            RefreshCue();
            RefreshColour();
        }

        void OnEnable()
        {
            m_Resolved = false;
            if (!s_ActiveBlocks.Contains(this))
                s_ActiveBlocks.Add(this);
        }

        void OnDisable() => s_ActiveBlocks.Remove(this);

        void OnTriggerEnter(Collider other)
        {
            PunchGlove glove = other.GetComponentInParent<PunchGlove>();
            if (m_Resolved || glove == null)
                return;

            Vector3 current = other.bounds.center;
            Vector3 travel = current - glove.PreviousWorldPoint(current);
            PunchType punch = InferPunch(travel);
            bool upward = travel.y > 0.12f;
            Vector3 dir = PunchWorldDirection(punch, glove.hand, transform.position - current);
            bool valid = cue.AcceptsHit(glove.hand, punch, upward);
            Resolve(valid, dir);
        }

        public ContactFace ClassifyContact(Collider other, PunchGlove glove)
        {
            m_BlockCollider ??= GetComponent<Collider>();
            Vector3 currentCenter = other.bounds.center;
            Vector3 worldContact = m_BlockCollider.ClosestPoint(currentCenter);

            if ((worldContact - currentCenter).sqrMagnitude < 0.000001f)
            {
                Vector3 previousCenter = glove.PreviousWorldPoint(currentCenter);
                Vector3 travel = currentCenter - previousCenter;
                Vector3 previousContact = m_BlockCollider.ClosestPoint(previousCenter);
                bool startedOutside = (previousContact - previousCenter).sqrMagnitude >= 0.000001f;

                if (startedOutside && travel.sqrMagnitude > 0.000001f &&
                    m_BlockCollider.Raycast(new Ray(previousCenter, travel.normalized), out RaycastHit hit,
                        travel.magnitude + 0.01f))
                {
                    worldContact = hit.point;
                }
                else if (Physics.ComputePenetration(
                    other, other.transform.position, other.transform.rotation,
                    m_BlockCollider, m_BlockCollider.transform.position, m_BlockCollider.transform.rotation,
                    out Vector3 separation, out _))
                {
                    Vector3 localSeparation = transform.InverseTransformDirection(separation);
                    return ContactFaceClassifier.Classify(localSeparation.x, localSeparation.y, localSeparation.z);
                }
            }

            Vector3 localContact = transform.InverseTransformPoint(worldContact);
            return ContactFaceClassifier.Classify(localContact.x, localContact.y, localContact.z);
        }

        public void Configure(PunchCue newCue)
        {
            m_RequiredHand = newCue.Hand;
            m_RequiredPunch = newCue.Punch;
            m_Thought = GetComponentInChildren<BlockCueBubble>(true);
            RefreshCue();
            RefreshColour();
        }

        public void ConfigureCueText(TMP_Text cueText)
        {
            m_CueText = cueText;
            RefreshCue();
        }

        public void ConfigureThoughtBubble(BlockCueBubble bubble)
        {
            m_Thought = bubble;
            RefreshCue();
        }

        public void RegisterMiss()
        {
            if (m_Resolved)
                return;

            m_Resolved = true;
            HitCounter.Instance?.RegisterMiss();
        }

        /// <summary>
        /// Block sailed past the player. Costs a life. Wrong punches use RegisterMiss instead.
        /// </summary>
        public void RegisterPassThrough()
        {
            if (m_Resolved)
                return;

            m_Resolved = true;
            HitCounter.Instance?.RegisterPassThrough();
        }

        public static bool TryDesktopPunch(HandSide hand, PunchType punch, Vector3 origin, float maxReach)
        {
            BlockHitDetector closest = null;
            float closestDistance = Mathf.Max(0f, maxReach);
            closestDistance *= closestDistance;

            foreach (BlockHitDetector block in s_ActiveBlocks)
            {
                if (block == null || block.m_Resolved)
                    continue;

                float distance = (block.transform.position - origin).sqrMagnitude;
                if (distance < closestDistance)
                {
                    closest = block;
                    closestDistance = distance;
                }
            }

            if (closest == null)
                return false;

            Vector3 toBlock = closest.transform.position - origin;
            Vector3 dir = PunchWorldDirection(punch, hand, toBlock);
            bool upward = punch == PunchType.Uppercut || dir.y > 0.25f;
            bool valid = closest.cue.AcceptsHit(hand, punch, upward);
            closest.Resolve(valid, dir);
            return true;
        }

        public static void ClearActiveBlocks()
        {
            for (int index = s_ActiveBlocks.Count - 1; index >= 0; index--)
            {
                BlockHitDetector block = s_ActiveBlocks[index];
                s_ActiveBlocks.RemoveAt(index);
                if (block == null)
                    continue;

                block.m_Resolved = true;
                if (block.m_BlockCollider != null)
                    block.m_BlockCollider.enabled = false;
                Destroy(block.gameObject);
            }
        }

        void Resolve(bool isValid, Vector3 punchDirection)
        {
            if (m_Resolved)
                return;

            m_Resolved = true;
            m_LastPunchDir = punchDirection.sqrMagnitude > 1e-6f
                ? punchDirection.normalized
                : Vector3.forward;
            m_BlockCollider ??= GetComponent<Collider>();
            m_BlockRenderer ??= GetComponent<Renderer>();
            m_BlockCollider.enabled = false;

            if (isValid)
                HitCounter.Instance?.RegisterHit();
            else
                HitCounter.Instance?.RegisterMiss();

            if (Application.isPlaying)
                SpawnShards(m_LastPunchDir);
            if (m_BlockRenderer != null)
                m_BlockRenderer.enabled = false;
            if (m_CueText != null)
                m_CueText.enabled = false;
            if (m_Thought != null)
                m_Thought.gameObject.SetActive(false);

            Destroy(gameObject);
        }

        void RefreshCue()
        {
            string symbol = cue.Symbol;
            if (m_CueText != null)
            {
                m_CueText.text = symbol;
                m_CueText.fontStyle = FontStyles.Bold;
                // Thick enamel look: big glyph, soft cream fill, dark rim.
                m_CueText.fontSize = Mathf.Max(m_CueText.fontSize, 11f);
                m_CueText.color = new Color(1f, 0.97f, 0.92f, 1f);
                if (m_CueText.font != null)
                {
                    m_CueText.outlineWidth = 0.55f;
                    m_CueText.outlineColor = new Color(0.08f, 0.05f, 0.12f, 0.92f);
                }
            }

            m_Thought?.SetSymbol(symbol);
        }

        void RefreshColour()
        {
            m_BlockRenderer ??= GetComponent<Renderer>();
            if (m_BlockRenderer == null)
                return;

            s_Visuals ??= BlockVisualConfig.Load();
            Color colour = s_Visuals != null
                ? s_Visuals.ColorFor(cue)
                : m_RequiredHand == HandSide.Left
                    ? new Color(0.1f, 0.65f, 1f)
                    : new Color(1f, 0.2f, 0.4f);
            float emission = s_Visuals != null ? s_Visuals.Emission : 0.35f;
            colour.a = 0.9f;
            m_Properties ??= new MaterialPropertyBlock();
            m_BlockRenderer.GetPropertyBlock(m_Properties);
            GlassBlockMesh.ApplyToPropertyBlock(m_Properties);
            m_Properties.SetColor(s_BaseColor, colour);
            m_Properties.SetColor(s_Color, colour);
            m_Properties.SetColor(s_EmissionColor, colour * emission);
            m_BlockRenderer.SetPropertyBlock(m_Properties);
        }

        void SpawnShards(Vector3 punchDir)
        {
            Vector3 fall = punchDir.sqrMagnitude > 1e-6f ? punchDir.normalized : Vector3.forward;
            // Punch carries shards; gravity pulls them down afterward.
            Vector3 impulse = fall * 3.6f + Physics.gravity.normalized * 0.85f;

            for (int index = 0; index < 12; index++)
            {
                float x = (index % 3) - 1f;
                float y = ((index / 3) % 2) * 2f - 1f;
                float z = (index < 6) ? -1f : 1f;
                Vector3 localOffset = new Vector3(x, y, z).normalized * 0.18f;

                GameObject shard = GameObject.CreatePrimitive(PrimitiveType.Cube);
                shard.name = "Block Shard";
                shard.layer = gameObject.layer;
                shard.transform.SetPositionAndRotation(
                    transform.TransformPoint(localOffset),
                    transform.rotation * Quaternion.Euler(y * 25f, x * 40f, z * 15f));
                Vector3 lossy = transform.lossyScale;
                shard.transform.localScale = new Vector3(
                    lossy.x * 0.28f, lossy.y * 0.08f, lossy.z * 0.22f);
                shard.GetComponent<Collider>().enabled = false;

                Renderer shardRenderer = shard.GetComponent<Renderer>();
                if (m_BlockRenderer != null)
                {
                    shardRenderer.sharedMaterial = m_BlockRenderer.sharedMaterial;
                    m_Properties ??= new MaterialPropertyBlock();
                    m_BlockRenderer.GetPropertyBlock(m_Properties);
                    shardRenderer.SetPropertyBlock(m_Properties);
                }

                Rigidbody body = shard.AddComponent<Rigidbody>();
                body.mass = 0.03f;
                body.useGravity = true;
                body.interpolation = RigidbodyInterpolation.Interpolate;
                body.linearVelocity = impulse + (localOffset * 1.1f) + (Random.insideUnitSphere * 0.35f);
                body.angularVelocity = new Vector3(y, z, x) * 12f;
                Destroy(shard, 1.4f);
            }
        }

        public static Vector3 PunchWorldDirection(PunchType punch, HandSide hand, Vector3 toBlock)
        {
            Vector3 horiz = toBlock;
            horiz.y = 0f;
            if (horiz.sqrMagnitude < 1e-4f)
                horiz = Vector3.forward;
            else
                horiz.Normalize();

            Vector3 right = Vector3.Cross(Vector3.up, horiz).normalized;
            return punch switch
            {
                PunchType.Uppercut => (Vector3.up * 0.92f + horiz * 0.25f).normalized,
                PunchType.Hook when hand == HandSide.Left => (-right * 0.85f + horiz * 0.35f).normalized,
                PunchType.Hook => (right * 0.85f + horiz * 0.35f).normalized,
                _ => horiz,
            };
        }

        static PunchType InferPunch(Vector3 travel)
        {
            float mag = travel.magnitude;
            if (mag < 1e-4f)
                return PunchType.Jab;
            if (travel.y / mag > 0.45f && travel.y > 0.08f)
                return PunchType.Uppercut;
            Vector3 flat = travel;
            flat.y = 0f;
            if (flat.magnitude / mag > 0.4f)
                return PunchType.Hook;
            return PunchType.Jab;
        }
    }
}
