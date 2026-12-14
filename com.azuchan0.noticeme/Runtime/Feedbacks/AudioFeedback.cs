using System;
using UnityEngine;

namespace Azuchan0.NoticeMe
{
    /// <summary>Plays a random clip from a list, with random volume and pitch variations.</summary>
    [Serializable, FeedbackMenu("Audio/Play Sound")]
    public class AudioFeedback : Feedback
    {
        /// <summary>Clips to pick from. One is chosen at random on each play.</summary>
        [Tooltip("Clips to pick from. One is chosen at random on each play.")]
        public AudioClip[] clips = Array.Empty<AudioClip>();

        /// <summary>AudioSource used to play the clip. A 2D source is added to the player when empty.</summary>
        [Tooltip("AudioSource used to play the clip. A 2D AudioSource is added to the player when empty.")]
        public AudioSource source;

        /// <summary>Random volume range.</summary>
        [Tooltip("Random volume range (min, max).")]
        public Vector2 volume = new Vector2(0.9f, 1f);

        /// <summary>Random pitch range. Slight variations avoid repetitive sounds.</summary>
        [Tooltip("Random pitch range (min, max). Slight variations avoid repetitive sounds.")]
        public Vector2 pitch = new Vector2(0.95f, 1.05f);

        /// <summary>Creates the feedback. A sound has no animated duration.</summary>
        public AudioFeedback() => duration = 0f;

        /// <inheritdoc/>
        protected override void OnPlay()
        {
            if (clips == null || clips.Length == 0) return;
            var clip = clips[UnityEngine.Random.Range(0, clips.Length)];
            if (clip == null) return;

            if (source == null)
            {
                source = Owner.gameObject.AddComponent<AudioSource>();
                source.playOnAwake = false;
                source.spatialBlend = 0f;
            }

            source.pitch = UnityEngine.Random.Range(pitch.x, pitch.y);
            source.PlayOneShot(clip, UnityEngine.Random.Range(volume.x, volume.y) * Mathf.Min(Intensity, 1f));
        }
    }
}
