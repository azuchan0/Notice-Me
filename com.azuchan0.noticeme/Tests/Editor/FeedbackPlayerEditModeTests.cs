using NUnit.Framework;
using UnityEngine;

namespace Azuchan0.NoticeMe.Editor.Tests
{
    class FeedbackPlayerEditModeTests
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
        public void TearDown() => Object.DestroyImmediate(go);

        [Test]
        public void TotalDuration_Parallel_IsLongestFeedbackIncludingDelay()
        {
            player.PlayMode = FeedbackPlayMode.Parallel;
            var a = player.Add<ScalePunchFeedback>(); a.duration = 0.5f;
            var b = player.Add<PositionShakeFeedback>(); b.duration = 0.2f; b.delay = 0.4f;
            Assert.That(player.TotalDuration, Is.EqualTo(0.6f).Within(1e-4f));
        }

        [Test]
        public void TotalDuration_Sequential_IsSumOfDelaysAndDurations()
        {
            player.PlayMode = FeedbackPlayMode.Sequential;
            var a = player.Add<ScalePunchFeedback>(); a.duration = 0.5f;
            var b = player.Add<PositionShakeFeedback>(); b.duration = 0.2f; b.delay = 0.1f;
            Assert.That(player.TotalDuration, Is.EqualTo(0.8f).Within(1e-4f));
        }

        [Test]
        public void TotalDuration_IgnoresInactiveFeedbacks()
        {
            var a = player.Add<ScalePunchFeedback>(); a.duration = 0.3f;
            var b = player.Add<ScalePunchFeedback>(); b.duration = 2f; b.active = false;
            Assert.That(player.TotalDuration, Is.EqualTo(0.3f).Within(1e-4f));
        }

        [Test]
        public void Get_ReturnsFirstFeedbackOfType()
        {
            var shake = player.Add<PositionShakeFeedback>();
            Assert.That(player.Get<PositionShakeFeedback>(), Is.SameAs(shake));
            Assert.That(player.Get<AudioFeedback>(), Is.Null);
        }

        [Test]
        public void MenuPath_UsesAttributeOrFallsBackToCustom()
        {
            Assert.That(FeedbackMenuAttribute.GetPath(typeof(ScalePunchFeedback)), Is.EqualTo("Transform/Scale Punch"));
            Assert.That(FeedbackMenuAttribute.GetPath(typeof(MyCustomFeedback)), Is.EqualTo("Custom/My Custom"));
            Assert.That(new MyCustomFeedback().DisplayName, Is.EqualTo("My Custom"));
        }

        [Test]
        public void DisplayName_UsesLabelWhenSet()
        {
            var feedback = new ScalePunchFeedback { label = "Big bounce" };
            Assert.That(feedback.DisplayName, Is.EqualTo("Big bounce"));
        }

        [System.Serializable]
        class MyCustomFeedback : Feedback { }
    }
}
