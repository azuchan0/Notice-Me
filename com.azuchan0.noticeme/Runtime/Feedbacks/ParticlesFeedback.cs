using System;
using UnityEngine;

namespace Azuchan0.NoticeMe
{
    /// <summary>Plays a ParticleSystem, or spawns a copy of a particle prefab.</summary>
    [Serializable, FeedbackMenu("Visual/Particles")]
    public class ParticlesFeedback : Feedback
    {
        /// <summary>ParticleSystem in the scene, or a prefab when <see cref="spawnCopy"/> is checked.</summary>
        [Tooltip("ParticleSystem in the scene, or a prefab when 'Spawn Copy' is checked.")]
        public ParticleSystem particles;

        /// <summary>When true, instantiates a copy at <see cref="spawnPoint"/> and destroys it when done.</summary>
        [Tooltip("Instantiate a copy at Spawn Point (or the player's position) and destroy it when done.")]
        public bool spawnCopy;

        /// <summary>Where copies are spawned. Uses the player's transform when empty.</summary>
        [Tooltip("Where copies are spawned. Uses the player's transform when empty.")]
        public Transform spawnPoint;

        /// <summary>Emits this many extra particles on play (0 = none).</summary>
        [Tooltip("Emits this many extra particles on play, on top of the system's own emission.")]
        [Min(0)] public int burst;

        /// <summary>Creates the feedback. Particles live on their own, so the feedback is instantaneous.</summary>
        public ParticlesFeedback() => duration = 0f;

        /// <inheritdoc/>
        protected override void OnPlay()
        {
            if (particles == null) return;

            var system = particles;
            if (spawnCopy)
            {
                var point = ResolveTransform(spawnPoint);
                system = UnityEngine.Object.Instantiate(particles, point.position, point.rotation);
                var main = system.main;
                main.stopAction = ParticleSystemStopAction.Destroy;
                main.loop = false;
            }

            system.Play(true);
            if (burst > 0)
                system.Emit(Mathf.RoundToInt(burst * Intensity));
        }
    }
}
