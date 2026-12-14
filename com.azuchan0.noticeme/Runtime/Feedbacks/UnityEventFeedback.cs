using System;
using UnityEngine;
using UnityEngine.Events;

namespace Azuchan0.NoticeMe
{
    /// <summary>Invokes a UnityEvent. Useful to call any method without writing a new feedback.</summary>
    [Serializable, FeedbackMenu("Events/Unity Event")]
    public class UnityEventFeedback : Feedback
    {
        /// <summary>Invoked when the feedback starts.</summary>
        [Tooltip("Invoked when the feedback starts (after its delay).")]
        public UnityEvent onPlay = new UnityEvent();

        /// <summary>Invoked when the feedback ends.</summary>
        [Tooltip("Invoked when the feedback reaches the end of its duration.")]
        public UnityEvent onComplete = new UnityEvent();

        /// <summary>Creates the feedback as instantaneous.</summary>
        public UnityEventFeedback() => duration = 0f;

        /// <inheritdoc/>
        protected override void OnPlay() => onPlay.Invoke();

        /// <inheritdoc/>
        protected override void OnComplete() => onComplete.Invoke();

        /// <inheritdoc/>
        protected override void OnStop() { }
    }
}
