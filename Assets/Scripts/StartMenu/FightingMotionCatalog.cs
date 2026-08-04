using System;
using System.Collections.Generic;
using UnityEngine;

namespace IntroToVR.Boxing
{
    /// <summary>
    /// Baked clip picks from Fighting Motions Vol.1, Those Who Fighter, and Fighter Pack Bundle FREE.
    /// Baked during <c>IntroToVR/Build Scene/Start Menu</c>.
    /// </summary>
    [CreateAssetMenu(menuName = "IntroToVR/Fighting Motion Catalog", fileName = "FightingMotionCatalog")]
    public sealed class FightingMotionCatalog : ScriptableObject
    {
        public const string ResourcesPath = "StartMenu/FightingMotionCatalog";

        [SerializeField] AnimationClip[] m_GuardIdles = Array.Empty<AnimationClip>();
        [SerializeField] AnimationClip[] m_Jabs = Array.Empty<AnimationClip>();
        [SerializeField] AnimationClip[] m_Hooks = Array.Empty<AnimationClip>();
        [SerializeField] AnimationClip[] m_Uppercuts = Array.Empty<AnimationClip>();
        [SerializeField] AnimationClip[] m_Straights = Array.Empty<AnimationClip>();
        [SerializeField] AnimationClip[] m_BagWork = Array.Empty<AnimationClip>();
        [SerializeField] AnimationClip[] m_AllPunch = Array.Empty<AnimationClip>();
        [SerializeField] GameObject[] m_HumanoidPrefabs = Array.Empty<GameObject>();
        [SerializeField] int m_ClipCount;
        [SerializeField] string[] m_SourceRoots = Array.Empty<string>();

        public int ClipCount => m_ClipCount;
        public bool HasMotions => m_ClipCount > 0;
        public IReadOnlyList<GameObject> HumanoidPrefabs => m_HumanoidPrefabs;

        public static FightingMotionCatalog Load() =>
            Resources.Load<FightingMotionCatalog>(ResourcesPath);

        public AnimationClip PickGuard(int seed) =>
            PickNamed(m_GuardIdles, seed, "idle") ?? Pick(m_GuardIdles, seed);

        /// <summary>Straight / punch for bag work — not hooks/kicks.</summary>
        public AnimationClip PickBagPunch(int seed) =>
            PickNamed(m_BagWork, seed, "punch", "straight", "hp_", "jab")
            ?? PickNamed(m_Straights, seed, "punch", "straight", "hp_")
            ?? PickNamed(m_AllPunch, seed, "punch", "straight", "hp_")
            ?? Pick(m_BagWork, seed)
            ?? Pick(m_Straights, seed)
            ?? Pick(m_AllPunch, seed);

        public AnimationClip PickForCue(PunchCue cue, int seed)
        {
            AnimationClip[] pool = cue.Punch switch
            {
                PunchType.Hook => Prefer(m_Hooks, Prefer(m_Straights, m_AllPunch)),
                PunchType.Uppercut => Prefer(m_Uppercuts, Prefer(m_Straights, m_AllPunch)),
                _ => Prefer(m_Straights, Prefer(m_Jabs, m_AllPunch)),
            };
            return Pick(pool, seed);
        }

        public GameObject PickHumanoidPrefab(int seed)
        {
            if (m_HumanoidPrefabs == null || m_HumanoidPrefabs.Length == 0)
                return null;

            // Explosive packs ship Idle + PunchTrigger — prefer those for staging.
            GameObject explosive = PickNamedPrefab(seed, "Male", "Female", "Heavy", "Berserker");
            if (explosive != null)
                return explosive;

            GameObject magic = PickNamedPrefab(seed, "BlueGuy", "RedGuy");
            if (magic != null)
                return magic;

            int n = m_HumanoidPrefabs.Length;
            for (int i = 0; i < n; i++)
            {
                GameObject go = m_HumanoidPrefabs[Math.Abs(seed + i) % n];
                if (go != null && go.GetComponentInChildren<Animator>(true) != null)
                    return go;
            }

            return m_HumanoidPrefabs[Math.Abs(seed) % n];
        }

        GameObject PickNamedPrefab(int seed, params string[] exactNames)
        {
            var hits = new List<GameObject>();
            foreach (GameObject go in m_HumanoidPrefabs)
            {
                if (go == null)
                    continue;
                for (int i = 0; i < exactNames.Length; i++)
                {
                    if (string.Equals(go.name, exactNames[i], StringComparison.OrdinalIgnoreCase))
                    {
                        hits.Add(go);
                        break;
                    }
                }
            }

            if (hits.Count == 0)
                return null;
            return hits[Math.Abs(seed) % hits.Count];
        }

        static AnimationClip[] Prefer(AnimationClip[] primary, AnimationClip[] fallback) =>
            primary != null && primary.Length > 0 ? primary : fallback;

        static AnimationClip Pick(AnimationClip[] clips, int seed)
        {
            if (clips == null || clips.Length == 0)
                return null;
            return clips[Math.Abs(seed) % clips.Length];
        }

        static AnimationClip PickNamed(AnimationClip[] clips, int seed, params string[] needles)
        {
            if (clips == null || clips.Length == 0 || needles == null || needles.Length == 0)
                return null;

            int matches = 0;
            for (int i = 0; i < clips.Length; i++)
            {
                if (clips[i] != null && NameHits(clips[i].name, needles))
                    matches++;
            }

            if (matches == 0)
                return null;

            int pick = Math.Abs(seed) % matches;
            for (int i = 0; i < clips.Length; i++)
            {
                if (clips[i] == null || !NameHits(clips[i].name, needles))
                    continue;
                if (pick-- == 0)
                    return clips[i];
            }

            return null;
        }

        static bool NameHits(string name, string[] needles)
        {
            string n = name.ToLowerInvariant();
            for (int i = 0; i < needles.Length; i++)
            {
                if (n.Contains(needles[i]))
                    return true;
            }

            return false;
        }

#if UNITY_EDITOR
        public void EditorSet(
            AnimationClip[] guard,
            AnimationClip[] jabs,
            AnimationClip[] hooks,
            AnimationClip[] uppercuts,
            AnimationClip[] straights,
            AnimationClip[] bagWork,
            AnimationClip[] allPunch,
            GameObject[] humanoids,
            string[] roots)
        {
            m_GuardIdles = guard ?? Array.Empty<AnimationClip>();
            m_Jabs = jabs ?? Array.Empty<AnimationClip>();
            m_Hooks = hooks ?? Array.Empty<AnimationClip>();
            m_Uppercuts = uppercuts ?? Array.Empty<AnimationClip>();
            m_Straights = straights ?? Array.Empty<AnimationClip>();
            m_BagWork = bagWork ?? Array.Empty<AnimationClip>();
            m_AllPunch = allPunch ?? Array.Empty<AnimationClip>();
            m_HumanoidPrefabs = humanoids ?? Array.Empty<GameObject>();
            m_SourceRoots = roots ?? Array.Empty<string>();
            m_ClipCount = CountUnique(
                m_GuardIdles, m_Jabs, m_Hooks, m_Uppercuts, m_Straights, m_BagWork, m_AllPunch);
        }

        static int CountUnique(params AnimationClip[][] buckets)
        {
            var set = new HashSet<AnimationClip>();
            foreach (AnimationClip[] bucket in buckets)
            {
                if (bucket == null)
                    continue;
                foreach (AnimationClip clip in bucket)
                {
                    if (clip != null)
                        set.Add(clip);
                }
            }

            return set.Count;
        }
#endif
    }
}
