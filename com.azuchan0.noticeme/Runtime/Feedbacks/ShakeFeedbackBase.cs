using System;
using UnityEngine;

namespace Azuchan0.NoticeMe
{
    /// <summary>
    /// Base class for shakes driven by Perlin noise. The shake is applied as an offset, so the target
    /// can keep moving (animation, physics, other feedbacks) while it shakes.
    /// </summary>
    [Serializable]
    public abstract class ShakeFeedbackBase : Feedback
    {
        /// <summary>Maximum offset on each axis.</summary>
        [Tooltip("Maximum offset on each axis.")]
        public Vector3 amplitude = new Vector3(8f, 8f, 0f);

        /// <summary>Number of oscillations per second.</summary>
        [Tooltip("Number of oscillations per second.")]
        [Min(0f)] public float frequency = 25f;

        /// <summary>Amplitude multiplier over time.</summary>
        [Tooltip("Amplitude multiplier over time.")]
        public AnimationCurve falloff = FalloffCurve();

        Vector3 seed;

        /// <summary>Current offset, already multiplied by amplitude, falloff and intensity.</summary>
        protected Vector3 Sample(float normalizedTime)
        {
            float x = normalizedTime * Duration * frequency;
            float strength = falloff.Evaluate(normalizedTime) * Intensity;
            return new Vector3(
                (Mathf.PerlinNoise(seed.x, x) * 2f - 1f) * amplitude.x,
                (Mathf.PerlinNoise(seed.y, x) * 2f - 1f) * amplitude.y,
                (Mathf.PerlinNoise(seed.z, x) * 2f - 1f) * amplitude.z) * strength;
        }

        /// <summary>Picks a new random noise seed. Call it from <see cref="Feedback.OnPlay"/>.</summary>
        protected void Reseed()
        {
            seed = new Vector3(UnityEngine.Random.value, UnityEngine.Random.value, UnityEngine.Random.value) * 1000f;
        }
    }
}
