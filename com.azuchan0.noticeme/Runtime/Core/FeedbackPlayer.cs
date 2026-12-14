using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace Azuchan0.NoticeMe
{
    /// <summary>How the feedbacks of a <see cref="FeedbackPlayer"/> are scheduled.</summary>
    public enum FeedbackPlayMode
    {
        /// <summary>Every feedback starts at the same time (after its own delay).</summary>
        Parallel,
        /// <summary>Each feedback starts when the previous one ends.</summary>
        Sequential,
    }

    /// <summary>Which clock drives a <see cref="FeedbackPlayer"/>.</summary>
    public enum FeedbackTimeMode
    {
        /// <summary>Unaffected by <see cref="Time.timeScale"/>: feedbacks keep playing when the game is paused. Best for UI.</summary>
        Unscaled,
        /// <summary>Affected by <see cref="Time.timeScale"/>.</summary>
        Scaled,
    }

    /// <summary>
    /// Plays a list of <see cref="Feedback"/> on demand. Call <see cref="Play()"/> from code,
    /// from a UnityEvent (such as <c>Button.onClick</c>) or with a <see cref="FeedbackTrigger"/>.
    /// </summary>
    [AddComponentMenu("Notice Me!/Feedback Player")]
    [DisallowMultipleComponent]
    public class FeedbackPlayer : MonoBehaviour
    {
        [Tooltip("Parallel: every feedback starts together. Sequential: each feedback waits for the previous one.")]
        [SerializeField] FeedbackPlayMode playMode = FeedbackPlayMode.Parallel;

        [Tooltip("Unscaled keeps playing when Time.timeScale is 0 (recommended for UI).")]
        [SerializeField] FeedbackTimeMode timeMode = FeedbackTimeMode.Unscaled;

        [Tooltip("Global multiplier applied to the intensity of every feedback.")]
        [SerializeField, Min(0f)] float intensity = 1f;

        [Tooltip("Plays automatically when the component is enabled.")]
        [SerializeField] bool playOnEnable;

        [Tooltip("Minimum time in seconds between two plays. Calls to Play() during this time are ignored.")]
        [SerializeField, Min(0f)] float cooldown;

        [SerializeReference] List<Feedback> feedbacks = new List<Feedback>();

        [SerializeField] UnityEvent onPlay = new UnityEvent();
        [SerializeField] UnityEvent onComplete = new UnityEvent();

        enum State { Pending, Running, Done }

        float[] startTimes = Array.Empty<float>();
        State[] states = Array.Empty<State>();
        float elapsed;
        float currentIntensity = 1f;
        float lastPlayTime = float.NegativeInfinity;

        /// <summary>The feedbacks played by this player. Modify it from code to build a player at runtime.</summary>
        public List<Feedback> Feedbacks => feedbacks;

        /// <summary>How the feedbacks are scheduled.</summary>
        public FeedbackPlayMode PlayMode { get => playMode; set => playMode = value; }

        /// <summary>Which clock drives the player.</summary>
        public FeedbackTimeMode TimeMode { get => timeMode; set => timeMode = value; }

        /// <summary>Global multiplier applied to every feedback.</summary>
        public float Intensity { get => intensity; set => intensity = Mathf.Max(0f, value); }

        /// <summary>Minimum time in seconds between two plays.</summary>
        public float Cooldown { get => cooldown; set => cooldown = Mathf.Max(0f, value); }

        /// <summary>Invoked when the player starts.</summary>
        public UnityEvent OnPlayed => onPlay;

        /// <summary>Invoked when every feedback has finished.</summary>
        public UnityEvent OnCompleted => onComplete;

        /// <summary>True while feedbacks are playing.</summary>
        public bool IsPlaying { get; private set; }

        /// <summary>Total duration in seconds of one play, delays included.</summary>
        public float TotalDuration => ComputeSchedule(null);

        float Now => timeMode == FeedbackTimeMode.Unscaled ? Time.unscaledTime : Time.time;
        float DeltaTime => timeMode == FeedbackTimeMode.Unscaled ? Time.unscaledDeltaTime : Time.deltaTime;

        /// <summary>Adds a feedback of type <typeparamref name="T"/> and returns it so it can be configured.</summary>
        public T Add<T>() where T : Feedback, new()
        {
            var feedback = new T();
            feedbacks.Add(feedback);
            feedback.Bind(this);
            return feedback;
        }

        /// <summary>Returns the first feedback of type <typeparamref name="T"/>, or null.</summary>
        public T Get<T>() where T : Feedback
        {
            foreach (var feedback in feedbacks)
                if (feedback is T typed)
                    return typed;
            return null;
        }

        /// <summary>Plays every active feedback with the default intensity. Restarts if already playing.</summary>
        public void Play() => Play(1f);

        /// <summary>Plays every active feedback. Restarts if already playing.</summary>
        /// <param name="intensityMultiplier">Multiplier applied on top of <see cref="Intensity"/> for this play only.</param>
        public void Play(float intensityMultiplier)
        {
            if (!isActiveAndEnabled)
                return;
            if (cooldown > 0f && Now - lastPlayTime < cooldown)
                return;

            StopFeedbacks();
            lastPlayTime = Now;
            currentIntensity = intensity * Mathf.Max(0f, intensityMultiplier);

            if (startTimes.Length != feedbacks.Count)
            {
                startTimes = new float[feedbacks.Count];
                states = new State[feedbacks.Count];
            }
            ComputeSchedule(startTimes);
            for (int i = 0; i < states.Length; i++)
                states[i] = float.IsPositiveInfinity(startTimes[i]) ? State.Done : State.Pending;

            foreach (var feedback in feedbacks)
                feedback?.Bind(this);

            elapsed = 0f;
            IsPlaying = true;
            onPlay.Invoke();
            Evaluate();
        }

        /// <summary>Stops every running feedback and restores what they changed.</summary>
        public void Stop()
        {
            if (!IsPlaying)
                return;
            StopFeedbacks();
        }

        void StopFeedbacks()
        {
            foreach (var feedback in feedbacks)
                feedback?.Interrupt();
            IsPlaying = false;
        }

        float ComputeSchedule(float[] starts)
        {
            float cursor = 0f;
            float end = 0f;
            for (int i = 0; i < feedbacks.Count; i++)
            {
                var feedback = feedbacks[i];
                if (feedback == null || !feedback.active)
                {
                    if (starts != null) starts[i] = float.PositiveInfinity;
                    continue;
                }

                float start = (playMode == FeedbackPlayMode.Sequential ? cursor : 0f) + feedback.delay;
                float finish = start + Mathf.Max(0f, feedback.Duration);
                if (starts != null) starts[i] = start;
                if (playMode == FeedbackPlayMode.Sequential) cursor = finish;
                end = Mathf.Max(end, finish);
            }
            return end;
        }

        void Update()
        {
            if (!IsPlaying)
                return;
            elapsed += DeltaTime;
            Evaluate();
        }

        void Evaluate()
        {
            bool pending = false;
            for (int i = 0; i < feedbacks.Count && i < states.Length; i++)
            {
                var feedback = feedbacks[i];
                if (feedback == null || states[i] == State.Done)
                    continue;

                float start = startTimes[i];
                if (elapsed < start)
                {
                    pending = true;
                    continue;
                }

                if (states[i] == State.Pending)
                {
                    feedback.Begin(currentIntensity);
                    states[i] = State.Running;
                }

                float length = Mathf.Max(0f, feedback.Duration);
                if (length <= 0f || elapsed >= start + length)
                {
                    feedback.End();
                    states[i] = State.Done;
                }
                else
                {
                    feedback.Tick((elapsed - start) / length);
                    pending = true;
                }
            }

            if (!pending)
            {
                IsPlaying = false;
                onComplete.Invoke();
            }
        }

        void Awake()
        {
            foreach (var feedback in feedbacks)
                feedback?.Bind(this);
        }

        void OnEnable()
        {
            if (playOnEnable)
                Play();
        }

        void OnDisable() => Stop();
    }
}
