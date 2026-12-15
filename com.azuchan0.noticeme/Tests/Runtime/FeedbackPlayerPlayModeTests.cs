using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Azuchan0.NoticeMe.Tests
{
    class FeedbackPlayerPlayModeTests
    {
        GameObject go;
        FeedbackPlayer player;

        [SetUp]
        public void SetUp()
        {
            go = new GameObject("Player");
            player = go.AddComponent<FeedbackPlayer>();
        }

        [TearDown]
        public void TearDown() => Object.Destroy(go);

        [UnityTest]
        public IEnumerator ScalePunch_ChangesScaleThenRestoresIt()
        {
            var punch = player.Add<ScalePunchFeedback>();
            punch.duration = 0.2f;
            punch.punch = new Vector3(0.5f, 0.5f, 0.5f);

            player.Play();
            Assert.IsTrue(player.IsPlaying);

            bool changed = false;
            while (player.IsPlaying)
            {
                if (go.transform.localScale != Vector3.one) changed = true;
                yield return null;
            }

            Assert.IsTrue(changed, "The scale never changed during the punch.");
            Assert.That(Vector3.Distance(go.transform.localScale, Vector3.one), Is.LessThan(1e-4f));
        }

        [UnityTest]
        public IEnumerator Stop_RestoresPositionImmediately()
        {
            var shake = player.Add<PositionShakeFeedback>();
            shake.duration = 1f;
            shake.amplitude = Vector3.one * 5f;

            player.Play();
            yield return null;
            yield return null;
            player.Stop();

            Assert.IsFalse(player.IsPlaying);
            Assert.That(go.transform.localPosition.magnitude, Is.LessThan(1e-4f));
        }

        [UnityTest]
        public IEnumerator Restart_DoesNotAccumulateScale()
        {
            var punch = player.Add<ScalePunchFeedback>();
            punch.duration = 0.3f;

            for (int i = 0; i < 5; i++)
            {
                player.Play();
                yield return null;
                yield return null;
            }
            player.Stop();

            Assert.That(Vector3.Distance(go.transform.localScale, Vector3.one), Is.LessThan(1e-4f));
        }

        [UnityTest]
        public IEnumerator Sequential_SecondFeedbackStartsAfterFirst()
        {
            player.PlayMode = FeedbackPlayMode.Sequential;
            var first = player.Add<ScalePunchFeedback>(); first.duration = 0.15f;
            var second = player.Add<UnityEventFeedback>();
            bool secondPlayed = false;
            second.onPlay.AddListener(() => secondPlayed = true);

            player.Play();
            Assert.IsFalse(secondPlayed);
            float start = Time.unscaledTime;
            while (player.IsPlaying) yield return null;

            Assert.IsTrue(secondPlayed);
            Assert.That(Time.unscaledTime - start, Is.GreaterThanOrEqualTo(0.14f));
        }

        [UnityTest]
        public IEnumerator Cooldown_IgnoresPlaysTooClose()
        {
            int plays = 0;
            player.OnPlayed.AddListener(() => plays++);
            player.Cooldown = 10f;
            player.Add<UnityEventFeedback>();

            player.Play();
            yield return null;
            player.Play();

            Assert.That(plays, Is.EqualTo(1));
        }

        [UnityTest]
        public IEnumerator UnscaledTime_PlaysWhilePaused()
        {
            var punch = player.Add<ScalePunchFeedback>();
            punch.duration = 0.1f;
            float previous = Time.timeScale;
            Time.timeScale = 0f;
            try
            {
                player.Play();
                float timeout = Time.realtimeSinceStartup + 2f;
                while (player.IsPlaying && Time.realtimeSinceStartup < timeout) yield return null;
                Assert.IsFalse(player.IsPlaying);
            }
            finally
            {
                Time.timeScale = previous;
            }
        }
    }
}
