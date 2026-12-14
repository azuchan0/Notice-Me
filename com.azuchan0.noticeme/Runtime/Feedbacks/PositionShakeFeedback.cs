using System;
using UnityEngine;

namespace Azuchan0.NoticeMe
{
    /// <summary>Shakes the local position of a transform. Amplitude is in local units (pixels for UI).</summary>
    [Serializable, FeedbackMenu("Transform/Position Shake")]
    public class PositionShakeFeedback : ShakeFeedbackBase
    {
        /// <summary>Transform to shake. Uses the player's transform when empty.</summary>
        [Tooltip("Transform to shake. Uses the player's transform when empty.")]
        public Transform target;

        Transform resolved;
        Vector3 applied;

        /// <summary>Returns the transform to shake.</summary>
        protected virtual Transform GetTarget() => ResolveTransform(target);

        /// <inheritdoc/>
        protected override void OnPlay()
        {
            resolved = GetTarget();
            applied = Vector3.zero;
            Reseed();
        }

        /// <inheritdoc/>
        protected override void OnUpdate(float t)
        {
            if (resolved == null) return;
            var offset = Sample(t);
            resolved.localPosition += offset - applied;
            applied = offset;
        }

        /// <inheritdoc/>
        protected override void OnComplete()
        {
            if (resolved == null) return;
            resolved.localPosition -= applied;
            applied = Vector3.zero;
        }
    }
}
