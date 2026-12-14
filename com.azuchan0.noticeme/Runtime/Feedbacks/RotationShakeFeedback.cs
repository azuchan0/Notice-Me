using System;
using UnityEngine;

namespace Azuchan0.NoticeMe
{
    /// <summary>Shakes the local rotation of a transform. Amplitude is in degrees per axis.</summary>
    [Serializable, FeedbackMenu("Transform/Rotation Shake")]
    public class RotationShakeFeedback : ShakeFeedbackBase
    {
        /// <summary>Transform to shake. Uses the player's transform when empty.</summary>
        [Tooltip("Transform to shake. Uses the player's transform when empty.")]
        public Transform target;

        Transform resolved;
        Quaternion applied = Quaternion.identity;

        /// <summary>Creates the feedback with a default wobble around Z.</summary>
        public RotationShakeFeedback() => amplitude = new Vector3(0f, 0f, 12f);

        /// <inheritdoc/>
        protected override void OnPlay()
        {
            resolved = ResolveTransform(target);
            applied = Quaternion.identity;
            Reseed();
        }

        /// <inheritdoc/>
        protected override void OnUpdate(float t)
        {
            if (resolved == null) return;
            var offset = Quaternion.Euler(Sample(t));
            resolved.localRotation = resolved.localRotation * Quaternion.Inverse(applied) * offset;
            applied = offset;
        }

        /// <inheritdoc/>
        protected override void OnComplete()
        {
            if (resolved == null) return;
            resolved.localRotation = resolved.localRotation * Quaternion.Inverse(applied);
            applied = Quaternion.identity;
        }
    }
}
