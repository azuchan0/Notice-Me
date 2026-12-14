using System;
using UnityEngine;

namespace Azuchan0.NoticeMe
{
    /// <summary>Shakes a camera. Uses <see cref="Camera.main"/> when no camera is set.</summary>
    [Serializable, FeedbackMenu("Camera/Camera Shake")]
    public class CameraShakeFeedback : PositionShakeFeedback
    {
        /// <summary>Camera to shake. Uses Camera.main when empty.</summary>
        [Tooltip("Camera to shake. Takes priority over Target. When both are empty, uses Camera.main.")]
        public Camera camera;

        /// <summary>Creates the feedback with world-unit defaults.</summary>
        public CameraShakeFeedback()
        {
            amplitude = new Vector3(0.15f, 0.15f, 0f);
            duration = 0.3f;
        }

        /// <inheritdoc/>
        protected override Transform GetTarget()
        {
            if (camera != null) return camera.transform;
            if (target != null) return target;
            var main = Camera.main;
            return main != null ? main.transform : null;
        }
    }
}
