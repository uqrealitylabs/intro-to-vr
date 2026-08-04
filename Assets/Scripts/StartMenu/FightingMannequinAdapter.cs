using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace IntroToVR.Boxing
{
    /// <summary>
    /// Plays fighting-pack Humanoid clips on a hidden donor and retargets them onto the
    /// AssetHunts mannequin (Rigify bones) via bind-pose rotation deltas.
    /// </summary>
    public sealed class FightingMannequinAdapter : MonoBehaviour
    {
        struct Link
        {
            public Transform Src;
            public Transform Dst;
            public Quaternion SrcBind;
            public Quaternion DstBind;
        }

        // Skip Hips/root — staging owns yaw so fighters stay face-to-face.
        static readonly (HumanBodyBones human, string mannequin)[] k_Map =
        {
            (HumanBodyBones.Spine, "spine_01.x"),
            (HumanBodyBones.Chest, "spine_02.x"),
            (HumanBodyBones.UpperChest, "spine_03.x"),
            (HumanBodyBones.Neck, "neck.x"),
            (HumanBodyBones.Head, "head.x"),
            (HumanBodyBones.LeftShoulder, "shoulder.l"),
            (HumanBodyBones.RightShoulder, "shoulder.r"),
            (HumanBodyBones.LeftUpperArm, "arm_stretch.l"),
            (HumanBodyBones.RightUpperArm, "arm_stretch.r"),
            (HumanBodyBones.LeftLowerArm, "forearm_stretch.l"),
            (HumanBodyBones.RightLowerArm, "forearm_stretch.r"),
            (HumanBodyBones.LeftHand, "hand.l"),
            (HumanBodyBones.RightHand, "hand.r"),
            (HumanBodyBones.LeftUpperLeg, "thigh_stretch.l"),
            (HumanBodyBones.RightUpperLeg, "thigh_stretch.r"),
            (HumanBodyBones.LeftLowerLeg, "leg_stretch.l"),
            (HumanBodyBones.RightLowerLeg, "leg_stretch.r"),
            (HumanBodyBones.LeftFoot, "foot.l"),
            (HumanBodyBones.RightFoot, "foot.r"),
            (HumanBodyBones.LeftToes, "toes_01.l"),
            (HumanBodyBones.RightToes, "toes_01.r"),
        };

        FightingMotionCatalog m_Catalog;
        int m_Seed;
        Animator m_DonorAnimator;
        Transform m_MannequinRoot;
        Transform m_FaceTarget;
        Link[] m_Links = System.Array.Empty<Link>();
        PlayableGraph m_Graph;
        AnimationClipPlayable m_Playable;
        AnimationClip m_Loop;
        AnimationClip m_OneShot;
        float m_OneShotEndsAt = -1f;
        float m_Speed = 1f;
        bool m_Ready;

        public float LastOneShotLength { get; private set; } = 0.9f;
        public bool IsReady => m_Ready;

        /// <summary>Multi face-off: yaw actor at target every LateUpdate before bone retarget.</summary>
        public void SetFaceTarget(Transform target) => m_FaceTarget = target;

        public static FightingMannequinAdapter TryAttach(
            Transform actorRoot, GameObject mannequinInstance, FightingMotionCatalog catalog, int seed)
        {
            if (actorRoot == null || mannequinInstance == null || catalog == null || !catalog.HasMotions)
                return null;

            GameObject donorPrefab = catalog.PickHumanoidPrefab(seed);
            if (donorPrefab == null)
                return null;

            // Kill procedural puppet so it doesn't fight retargeted poses.
            foreach (KitMannequinPuppet kit in mannequinInstance.GetComponentsInChildren<KitMannequinPuppet>(true))
                kit.enabled = false;
            foreach (Animator anim in mannequinInstance.GetComponentsInChildren<Animator>(true))
                anim.enabled = false;

            GameObject donor = Instantiate(donorPrefab, actorRoot, false);
            donor.name = "FightingDonor";
            donor.transform.localPosition = Vector3.zero;
            donor.transform.localRotation = Quaternion.identity;
            donor.transform.localScale = Vector3.one;

            foreach (Renderer renderer in donor.GetComponentsInChildren<Renderer>(true))
                renderer.enabled = false;
            foreach (Collider col in donor.GetComponentsInChildren<Collider>(true))
                col.enabled = false;

            // Explosive Male/etc. ship FighterAnimationDemoFREE (OnGUI "Reset Scene") — strip it.
            foreach (MonoBehaviour behaviour in donor.GetComponentsInChildren<MonoBehaviour>(true))
            {
                if (behaviour == null)
                    continue;
                behaviour.enabled = false;
                Destroy(behaviour);
            }

            Animator donorAnimator = donor.GetComponentInChildren<Animator>(true);
            if (donorAnimator == null)
                donorAnimator = donor.AddComponent<Animator>();
            if (donorAnimator.avatar == null || !donorAnimator.avatar.isHuman)
            {
                Destroy(donor);
                return null;
            }

            donorAnimator.runtimeAnimatorController = null;
            donorAnimator.applyRootMotion = false;
            donorAnimator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            donorAnimator.enabled = true;
            donorAnimator.Rebind();
            donorAnimator.Update(0f);

            FightingMannequinAdapter adapter = actorRoot.GetComponent<FightingMannequinAdapter>()
                ?? actorRoot.gameObject.AddComponent<FightingMannequinAdapter>();
            if (!adapter.Bind(mannequinInstance.transform, donorAnimator, catalog, seed))
            {
                Destroy(donor);
                Destroy(adapter);
                return null;
            }

            return adapter;
        }

        bool Bind(
            Transform mannequinRoot, Animator donorAnimator, FightingMotionCatalog catalog, int seed)
        {
            m_MannequinRoot = mannequinRoot;
            m_DonorAnimator = donorAnimator;
            m_Catalog = catalog;
            m_Seed = seed;

            var links = new List<Link>(k_Map.Length);
            foreach ((HumanBodyBones human, string boneName) in k_Map)
            {
                Transform src = donorAnimator.GetBoneTransform(human);
                Transform dst = FindBone(mannequinRoot, boneName);
                // root.x missing → try root
                if (dst == null && boneName == "root.x")
                    dst = FindBone(mannequinRoot, "root");
                if (src == null || dst == null)
                    continue;

                links.Add(new Link
                {
                    Src = src,
                    Dst = dst,
                    SrcBind = src.rotation,
                    DstBind = dst.rotation,
                });
            }

            if (links.Count < 8)
                return false;

            m_Links = links.ToArray();
            EnsureGraph();
            m_Ready = true;

            AnimationClip guard = catalog.PickGuard(seed);
            if (guard != null)
                PlayLoop(guard);
            return true;
        }

        /// <summary>Call after rotating the actor root so world bind deltas stay valid.</summary>
        public void RecaptureBindPoses()
        {
            if (m_Links == null || m_DonorAnimator == null)
                return;
            m_DonorAnimator.Update(0f);
            for (int i = 0; i < m_Links.Length; i++)
            {
                Link link = m_Links[i];
                if (link.Src == null || link.Dst == null)
                    continue;
                link.SrcBind = link.Src.rotation;
                link.DstBind = link.Dst.rotation;
                m_Links[i] = link;
            }
        }

        public void SetPlaybackSpeed(float speed)
        {
            m_Speed = Mathf.Max(0.05f, speed);
            if (m_Playable.IsValid())
                m_Playable.SetSpeed(m_Speed);
        }

        public void PlayGuard()
        {
            AnimationClip guard = m_Catalog != null ? m_Catalog.PickGuard(m_Seed) : null;
            if (guard != null)
                PlayLoop(guard);
        }

        public void PlayLoop(AnimationClip clip)
        {
            if (!m_Ready || clip == null)
                return;
            m_Loop = clip;
            m_OneShot = null;
            m_OneShotEndsAt = -1f;
            PlayClip(clip, loop: true);
        }

        public void PlayOneShot(AnimationClip clip)
        {
            if (!m_Ready || clip == null)
                return;
            m_OneShot = clip;
            LastOneShotLength = clip.length > 0.05f ? clip.length : 0.9f;
            m_OneShotEndsAt = Time.unscaledTime + LastOneShotLength / m_Speed;
            PlayClip(clip, loop: false);
        }

        public void PlayCue(PunchCue cue, int variety = 0)
        {
            if (!m_Ready || m_Catalog == null)
                return;

            int seed = unchecked(m_Seed + variety * 7919 + cue.GetHashCode() * 397);
            // Jab cues on the bag cycle the bag-work pool; sparring uses type buckets.
            AnimationClip shot = cue.Punch == PunchType.Jab
                ? (m_Catalog.PickBagPunch(seed) ?? m_Catalog.PickForCue(cue, seed))
                : (m_Catalog.PickForCue(cue, seed) ?? m_Catalog.PickBagPunch(seed ^ 0x51));
            if (shot != null)
                PlayOneShot(shot);
        }

        void Update()
        {
            if (!m_Ready)
                return;

            if (m_OneShot != null && m_OneShotEndsAt > 0f && Time.unscaledTime >= m_OneShotEndsAt)
            {
                m_OneShot = null;
                m_OneShotEndsAt = -1f;
                if (m_Loop != null)
                    PlayClip(m_Loop, loop: true);
            }

            if (m_Playable.IsValid())
                m_Playable.SetSpeed(m_Speed);
        }

        void LateUpdate()
        {
            if (!m_Ready || m_Links == null)
                return;

            // Pin yaw at opponent so clips never leave them back-to-back.
            // Visual forward is opposite Unity forward on this stack.
            if (m_FaceTarget != null)
            {
                Vector3 flat = transform.position - m_FaceTarget.position;
                flat.y = 0f;
                if (flat.sqrMagnitude > 1e-6f)
                    transform.rotation = Quaternion.LookRotation(flat.normalized, Vector3.up);
            }

            // Retarget after Animator/Playables have posed the donor.
            for (int i = 0; i < m_Links.Length; i++)
            {
                Link link = m_Links[i];
                if (link.Src == null || link.Dst == null)
                    continue;
                link.Dst.rotation = link.Src.rotation * Quaternion.Inverse(link.SrcBind) * link.DstBind;
            }
        }

        void OnDisable() => TearDownGraph();
        void OnDestroy() => TearDownGraph();

        void EnsureGraph()
        {
            if (m_Graph.IsValid() || m_DonorAnimator == null)
                return;
            m_Graph = PlayableGraph.Create("FightingMannequinRetarget");
            m_Graph.SetTimeUpdateMode(DirectorUpdateMode.UnscaledGameTime);
            AnimationPlayableOutput.Create(m_Graph, "Donor", m_DonorAnimator);
            m_Graph.Play();
        }

        void PlayClip(AnimationClip clip, bool loop)
        {
            EnsureGraph();
            if (!m_Graph.IsValid() || clip == null)
                return;

            if (m_Playable.IsValid())
                m_Playable.Destroy();

            m_Playable = AnimationClipPlayable.Create(m_Graph, clip);
            m_Playable.SetApplyFootIK(false);
            m_Playable.SetSpeed(m_Speed);
            if (loop)
                m_Playable.SetDuration(double.MaxValue);
            else if (clip.length > 0f)
                m_Playable.SetDuration(clip.length);

            var output = (AnimationPlayableOutput)m_Graph.GetOutput(0);
            output.SetSourcePlayable(m_Playable);
            m_Playable.SetTime(0);
            m_Graph.Play();
        }

        void TearDownGraph()
        {
            if (m_Graph.IsValid())
                m_Graph.Destroy();
        }

        static Transform FindBone(Transform root, string exactName)
        {
            foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
            {
                if (string.Equals(t.name, exactName, System.StringComparison.OrdinalIgnoreCase))
                    return t;
            }

            return null;
        }
    }
}
