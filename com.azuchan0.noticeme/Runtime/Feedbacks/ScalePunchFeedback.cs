using System;
using UnityEngine;

namespace Azuchan0.NoticeMe
{
    /// <summary>Briefly squashes or stretches a transform, then springs back to its scale.</summary>
    [Serializable, FeedbackMenu("Transform/Scale Punch")]
    public class ScalePunchFeedback : Feedback
    {
        /// <summary>Transform to animate. Uses the player's transform when empty.</summary>
        [Tooltip("Transform to animate. Uses the player's transform when empty.")]
        public Transform target;

        /// <summary>Scale added at the peak of the curve, relative to the original scale.</summary>
        [Tooltip("Scale added at the peak of the curve, relative to the original scale (0.2 = +20%).")]
        public Vector3 punch = new Vector3(0.2f, 0.2f, 0f);

        /// <summary>Shape of the punch over time. Should start and end at 0.</summary>
        [Tooltip("Shape of the punch over time. Should start and end at 0.")]
        public AnimationCurve curve = PunchCurve();

        Transform resolved;
        Vector3 baseScale;
        Vector3 applied;

        /// <inheritdoc/>
        protected override void OnPlay()
        {
            resolved = ResolveTransform(target);
            if (resolved == null) return;
            baseScale = resolved.localScale;
            applied = Vector3.zero;
        }

        /// <inheritdoc/>
        protected override void OnUpdate(float t)
        {
            if (resolved == null) return;
            var delta = Vector3.Scale(baseScale, punch) * (curve.Evaluate(t) * Intensity);
            resolved.localScale += delta - applied;
            applied = delta;
        }

        /// <inheritdoc/>
        protected override void OnComplete()
        {
            if (resolved == null) return;
            resolved.localScale -= applied;
            applied = Vector3.zero;
        }
    }
}
