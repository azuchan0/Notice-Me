using System;
using UnityEngine;

namespace Azuchan0.NoticeMe
{
    /// <summary>
    /// Base class of every feedback that a <see cref="FeedbackPlayer"/> can play.
    /// </summary>
    /// <remarks>
    /// To create your own feedback, derive from this class, mark it <see cref="SerializableAttribute"/>
    /// and optionally add a <see cref="FeedbackMenuAttribute"/> to choose where it appears in the
    /// "Add Feedback" menu. Override <see cref="OnPlay"/>, <see cref="OnUpdate"/>,
    /// <see cref="OnComplete"/> and <see cref="OnStop"/> to implement its behaviour.
    /// </remarks>
    [Serializable]
    public abstract class Feedback
    {
        /// <summary>When false, the player skips this feedback.</summary>
        [Tooltip("When unchecked, the player skips this feedback.")]
        public bool active = true;

        /// <summary>Optional name shown in the inspector instead of the type name.</summary>
        [Tooltip("Optional name shown in the inspector instead of the type name.")]
        public string label;

        /// <summary>Time in seconds to wait before this feedback starts.</summary>
        [Tooltip("Time in seconds to wait before this feedback starts.")]
        [Min(0f)] public float delay;

        /// <summary>Duration in seconds of the feedback. Zero means instantaneous.</summary>
        [Tooltip("Duration in seconds of the feedback. Zero means instantaneous.")]
        [Min(0f)] public float duration = 0.25f;

        /// <summary>The player that owns this feedback. Set before the first play.</summary>
        public FeedbackPlayer Owner { get; private set; }

        /// <summary>Intensity passed to <see cref="FeedbackPlayer.Play(float)"/> for the current play.</summary>
        public float Intensity { get; private set; } = 1f;

        /// <summary>True between the moment the feedback starts and the moment it completes or stops.</summary>
        public bool IsRunning { get; private set; }

        /// <summary>Total time this feedback takes once started (delay excluded).</summary>
        public virtual float Duration => duration;

        /// <summary>Name displayed in the inspector.</summary>
        public virtual string DisplayName => string.IsNullOrEmpty(label) ? FeedbackMenuAttribute.GetName(GetType()) : label;

        internal void Bind(FeedbackPlayer owner)
        {
            if (Owner == owner)
                return;
            Owner = owner;
            OnInitialize();
        }

        internal void Begin(float intensity)
        {
            Intensity = intensity;
            IsRunning = true;
            OnPlay();
        }

        internal void Tick(float normalizedTime)
        {
            if (IsRunning)
                OnUpdate(normalizedTime);
        }

        internal void End()
        {
            if (!IsRunning)
                return;
            OnUpdate(1f);
            IsRunning = false;
            OnComplete();
        }

        internal void Interrupt()
        {
            if (!IsRunning)
                return;
            IsRunning = false;
            OnStop();
        }

        /// <summary>Called once when the feedback is bound to its player. Use it to resolve default targets.</summary>
        protected virtual void OnInitialize() { }

        /// <summary>Called when the feedback starts (after its delay).</summary>
        protected virtual void OnPlay() { }

        /// <summary>Called every frame while the feedback runs.</summary>
        /// <param name="normalizedTime">Progress between 0 and 1.</param>
        protected virtual void OnUpdate(float normalizedTime) { }

        /// <summary>Called when the feedback reaches the end of its duration.</summary>
        protected virtual void OnComplete() { }

        /// <summary>
        /// Called when the feedback is interrupted before its end (player stopped, restarted or disabled).
        /// Restore any state the feedback changed. By default calls <see cref="OnComplete"/>.
        /// </summary>
        protected virtual void OnStop() => OnComplete();

        /// <summary>Returns the transform of the owner when <paramref name="target"/> is null.</summary>
        protected Transform ResolveTransform(Transform target) => target != null ? target : Owner != null ? Owner.transform : null;

        /// <summary>Default curve that goes from 0 to 1 and back to 0.</summary>
        public static AnimationCurve BumpCurve() => new AnimationCurve(
            new Keyframe(0f, 0f, 0f, 4f),
            new Keyframe(0.25f, 1f),
            new Keyframe(1f, 0f, -1.5f, 0f));

        /// <summary>Default curve for a springy punch: overshoots then settles back to 0.</summary>
        public static AnimationCurve PunchCurve() => new AnimationCurve(
            new Keyframe(0f, 0f),
            new Keyframe(0.2f, 1f),
            new Keyframe(0.5f, -0.35f),
            new Keyframe(0.75f, 0.12f),
            new Keyframe(1f, 0f));

        /// <summary>Default falloff curve that goes from 1 to 0.</summary>
        public static AnimationCurve FalloffCurve() => new AnimationCurve(
            new Keyframe(0f, 1f, 0f, -1f),
            new Keyframe(1f, 0f, -1f, 0f));
    }
}
