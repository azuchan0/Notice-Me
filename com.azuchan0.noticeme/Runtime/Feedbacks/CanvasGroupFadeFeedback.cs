using System;
using UnityEngine;

namespace Azuchan0.NoticeMe
{
    /// <summary>Animates the alpha of a CanvasGroup between its current value and a target alpha.</summary>
    [Serializable, FeedbackMenu("Visual/Canvas Group Fade")]
    public class CanvasGroupFadeFeedback : Feedback
    {
        /// <summary>CanvasGroup to fade. Searched on the player's GameObject when empty.</summary>
        [Tooltip("CanvasGroup to fade. Searched on the player's GameObject when empty.")]
        public CanvasGroup target;

        /// <summary>Alpha reached when the curve equals 1.</summary>
        [Tooltip("Alpha reached when the curve equals 1.")]
        [Range(0f, 1f)] public float alpha = 0.4f;

        /// <summary>Blend between the original alpha (0) and <see cref="alpha"/> (1). Use a 0→1 curve for a permanent fade.</summary>
        [Tooltip("Blend between the original alpha (0) and the target alpha (1). Use a 0→1 curve for a permanent fade.")]
        public AnimationCurve curve = BumpCurve();

        CanvasGroup resolved;
        float original;

        /// <inheritdoc/>
        protected override void OnPlay()
        {
            resolved = target != null ? target : Owner.GetComponent<CanvasGroup>();
            if (resolved != null) original = resolved.alpha;
        }

        /// <inheritdoc/>
        protected override void OnUpdate(float t)
        {
            if (resolved != null)
                resolved.alpha = Mathf.LerpUnclamped(original, alpha, curve.Evaluate(t));
        }

        /// <inheritdoc/>
        protected override void OnStop()
        {
            if (resolved != null)
                resolved.alpha = original;
        }
    }
}
