using NUnit.Framework;
using Starflare.Bowling;

namespace Starflare.Tests
{
    /// <summary>
    /// The light over the lanes after the look pass (phase 1): the lanes either side stay lit,
    /// a room of lanes rather than yours alone in the dark, and the middle of your lane is kept
    /// bright enough that the darker boards don't go muddy.
    /// </summary>
    public class LaneLightTests
    {
        [Test]
        public void TheLanesEitherSide_DimAStepAtATime_ButStayLit()
        {
            Assert.That(LaneProjection.Dim(0), Is.EqualTo(1f), "Your lane is fully lit.");
            float[] expected = { 0.85f, 0.7f, 0.55f, 0.45f };
            for (int out_ = 1; out_ <= expected.Length; out_++)
            {
                Assert.That(LaneProjection.Dim(out_), Is.EqualTo(expected[out_ - 1]).Within(1e-6), $"{out_} out to the right");
                Assert.That(LaneProjection.Dim(-out_), Is.EqualTo(LaneProjection.Dim(out_)), "The same either side.");
                Assert.That(LaneProjection.Dim(out_), Is.LessThan(LaneProjection.Dim(out_ - 1)), "Dimmer the further out.");
            }
            Assert.That(LaneProjection.Dim(LaneProjection.Neighbours + 2), Is.EqualTo(0.45f).Within(1e-6), "Past the last drawn lane it holds.");
        }

        [Test]
        public void TheMiddleOfTheLane_IsNoDarkerThanThreeQuarters_AndTheDeckIsFullyLit()
        {
            Assert.That(LaneProjection.Light(40), Is.EqualTo(0.75f).Within(1e-6), "The mid-lane floor.");
            for (double ft = 0; ft <= LaneGeometry.HeadPinFt; ft += 0.5)
                Assert.That(LaneProjection.Light(ft), Is.GreaterThanOrEqualTo(0.75f - 1e-6), $"{ft} ft down");
            Assert.That(LaneProjection.Light(LaneGeometry.HeadPinFt), Is.EqualTo(1f).Within(1e-6), "Bright under the hood.");
        }
    }
}
