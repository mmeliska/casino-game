using NUnit.Framework;
using Starflare.Ui;
using UnityEngine;

namespace Starflare.Tests
{
    /// <summary>The ease every scene transition uses: ease-out, no overshoot, no restart on a repeat.</summary>
    public class TweenTests
    {
        [Test]
        public void EasesOut_ToItsTarget_WithoutOvershooting()
        {
            var tween = new Tween(0);
            tween.To(1, 0.25f);
            float last = 0;
            bool fasterFirst = false;
            for (int i = 0; i < 10; i++)
            {
                tween.Step(0.025f);
                Assert.That(tween.Value, Is.GreaterThanOrEqualTo(last).And.LessThanOrEqualTo(1f));
                if (i == 0) fasterFirst = tween.Value > 0.1f; // a tenth of the time, well past a tenth of the way
                last = tween.Value;
            }
            Assert.That(fasterFirst, Is.True);
            Assert.That(tween.Value, Is.EqualTo(1f));
            Assert.That(tween.Moving, Is.False);
            Assert.That(tween.Step(0.1f), Is.False, "nothing left to move");
        }

        [Test]
        public void AskingForTheSameTarget_DoesNotStartOver()
        {
            var tween = new Tween(0);
            tween.To(1, 1f);
            tween.Step(0.5f);
            float halfway = tween.Value;
            tween.To(1, 1f);
            tween.Step(0f);
            Assert.That(tween.Value, Is.EqualTo(halfway));
            tween.Step(0.5f);
            Assert.That(tween.Value, Is.EqualTo(1f), "it finishes on its first schedule");
        }

        [Test]
        public void NoTime_JumpsStraightThere()
        {
            var tween = new Tween(0.3f);
            tween.To(0.8f, 0);
            Assert.That(tween.Value, Is.EqualTo(0.8f));
            Assert.That(tween.Moving, Is.False);
        }
    }
}
