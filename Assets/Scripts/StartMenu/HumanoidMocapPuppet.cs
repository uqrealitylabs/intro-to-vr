using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace IntroToVR.Boxing
{
    /// <summary>
    /// Staging fighter. Prefers the pack Animator Controller (Idle + PunchTrigger);
    /// falls back to Playables when only raw clips are available.
    /// </summary>
    public sealed class HumanoidMocapPuppet : MonoBehaviour
    {
        Animator m_Animator;
        PlayableGraph m_Graph;
        AnimationClipPlayable m_Current;
        AnimationClip m_LoopClip;
        AnimationClip m_OneShot;
        float m_OneShotEndsAt = -1f;
        float m_Speed = 1f;
        bool m_GraphReady;
        bool m_ControllerMode;

        public float LastOneShotLength { get; private set; } = 0.9f;
        public bool UsesController => m_ControllerMode;

        public static HumanoidMocapPuppet Attach(GameObject humanoidRoot)
        {
            if (humanoidRoot == null)
                return null;

            Animator animator = humanoidRoot.GetComponentInChildren<Animator>(true);
            bool added = false;
            if (animator == null)
            {
                animator = humanoidRoot.AddComponent<Animator>();
                added = true;
            }

            if (animator.avatar == null || !animator.avatar.isValid || !animator.avatar.isHuman)
            {
                if (added)
                    Object.Destroy(animator);
                return null;
            }

            animator.applyRootMotion = false;
            animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            animator.enabled = true;

            HumanoidMocapPuppet puppet = humanoidRoot.GetComponent<HumanoidMocapPuppet>()
                ?? humanoidRoot.AddComponent<HumanoidMocapPuppet>();
            puppet.m_Animator = animator;

            // Explosive packs ship Idle + PunchTrigger — use that path.
            bool hasPunchTrigger = animator.runtimeAnimatorController != null
                && HasParam(animator, "PunchTrigger");
            if (hasPunchTrigger)
            {
                puppet.m_ControllerMode = true;
                animator.speed = 1f;
                animator.Play("Idle", 0, 0f);
                animator.Update(0f);
                return puppet;
            }

            // Magicpot / clip-only: Playables own the pose.
            animator.runtimeAnimatorController = null;
            animator.Rebind();
            animator.Update(0f);
            puppet.m_ControllerMode = false;
            puppet.EnsureGraph();
            return puppet;
        }

        public void SetPlaybackSpeed(float speed)
        {
            m_Speed = Mathf.Max(0.05f, speed);
            if (m_Animator != null)
                m_Animator.speed = m_Speed;
        }

        public void PlayGuard()
        {
            if (m_Animator == null)
                return;

            if (m_ControllerMode)
            {
                m_Animator.ResetTrigger("PunchTrigger");
                if (HasParam(m_Animator, "HighPunchTrigger"))
                    m_Animator.ResetTrigger("HighPunchTrigger");
                if (HasParam(m_Animator, "LowPunchTrigger"))
                    m_Animator.ResetTrigger("LowPunchTrigger");
                if (HasParam(m_Animator, "Idle"))
                    m_Animator.SetBool("Idle", true);
                m_Animator.CrossFadeInFixedTime("Idle", 0.08f, 0);
                return;
            }

            if (m_LoopClip != null)
                PlayLoop(m_LoopClip);
        }

        public void PlayLoop(AnimationClip clip)
        {
            if (m_ControllerMode)
            {
                PlayGuard();
                return;
            }

            if (clip == null)
                return;
            m_LoopClip = clip;
            m_OneShot = null;
            m_OneShotEndsAt = -1f;
            PlayClip(clip, loop: true);
        }

        public void PlayPunch(PunchType punch)
        {
            if (m_Animator == null)
                return;

            if (m_ControllerMode)
            {
                string trigger = punch switch
                {
                    PunchType.Hook when HasParam(m_Animator, "HighPunchTrigger") => "HighPunchTrigger",
                    PunchType.Uppercut when HasParam(m_Animator, "LowPunchTrigger") => "LowPunchTrigger",
                    _ => "PunchTrigger",
                };
                if (!HasParam(m_Animator, trigger))
                    trigger = "PunchTrigger";

                m_Animator.ResetTrigger(trigger);
                m_Animator.SetTrigger(trigger);
                LastOneShotLength = punch == PunchType.Hook ? 1.05f : 0.9f;
                m_OneShotEndsAt = Time.unscaledTime + LastOneShotLength / m_Speed;
                return;
            }
        }

        public void PlayOneShot(AnimationClip clip)
        {
            if (m_ControllerMode)
            {
                PlayPunch(PunchType.Jab);
                return;
            }

            if (clip == null)
                return;
            m_OneShot = clip;
            LastOneShotLength = clip.length > 0.05f ? clip.length : 0.9f;
            m_OneShotEndsAt = Time.unscaledTime + LastOneShotLength / m_Speed;
            PlayClip(clip, loop: false);
        }

        void Update()
        {
            if (m_ControllerMode)
            {
                // After a punch, snap back to Idle if the controller left us hanging.
                if (m_OneShotEndsAt > 0f && Time.unscaledTime >= m_OneShotEndsAt)
                {
                    m_OneShotEndsAt = -1f;
                    PlayGuard();
                }

                return;
            }

            if (m_OneShot != null && m_OneShotEndsAt > 0f && Time.unscaledTime >= m_OneShotEndsAt)
            {
                m_OneShot = null;
                m_OneShotEndsAt = -1f;
                if (m_LoopClip != null)
                    PlayClip(m_LoopClip, loop: true);
            }

            if (m_Current.IsValid())
                m_Current.SetSpeed(m_Speed);
        }

        void OnDisable() => TearDownGraph();
        void OnDestroy() => TearDownGraph();

        void EnsureGraph()
        {
            if (m_GraphReady && m_Graph.IsValid())
                return;
            if (m_Animator == null)
                return;

            m_Graph = PlayableGraph.Create("StartMenuMocap");
            m_Graph.SetTimeUpdateMode(DirectorUpdateMode.UnscaledGameTime);
            AnimationPlayableOutput.Create(m_Graph, "Anim", m_Animator);
            m_Graph.Play();
            m_GraphReady = true;
        }

        void PlayClip(AnimationClip clip, bool loop)
        {
            EnsureGraph();
            if (!m_GraphReady || !m_Graph.IsValid() || clip == null)
                return;

            if (m_Current.IsValid())
                m_Current.Destroy();

            m_Current = AnimationClipPlayable.Create(m_Graph, clip);
            m_Current.SetApplyFootIK(false);
            m_Current.SetSpeed(m_Speed);
            if (loop)
                m_Current.SetDuration(double.MaxValue);
            else if (clip.length > 0f)
                m_Current.SetDuration(clip.length);

            var output = (AnimationPlayableOutput)m_Graph.GetOutput(0);
            output.SetSourcePlayable(m_Current);
            m_Current.SetTime(0);
            m_Graph.Play();
        }

        void TearDownGraph()
        {
            if (m_GraphReady && m_Graph.IsValid())
                m_Graph.Destroy();
            m_GraphReady = false;
        }

        static bool HasParam(Animator animator, string name)
        {
            if (animator.runtimeAnimatorController == null)
                return false;
            foreach (AnimatorControllerParameter p in animator.parameters)
            {
                if (p.name == name)
                    return true;
            }

            return false;
        }
    }
}
