using NUnit.Framework;
using Starflare.Bowling;
using UnityEngine;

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

        /// <summary>A phone's screen both ways up, and the frame the layout leaves the lane in each.</summary>
        static readonly (string way, Rect bounds, Rect frame)[] Screens =
        {
            ("portrait", new Rect(0, 0, 1080, 1920), new Rect(0, 520, 1080, 980)),
            ("landscape", new Rect(0, 0, 1920, 1080), new Rect(0, 0, 1100, 1080)),
        };

        [Test]
        public void EachDeckLight_HangsUnderTheMural_OverItsOwnLane()
        {
            foreach (var (way, bounds, frame) in Screens)
            {
                var view = new LaneProjection(bounds, frame);
                for (int lane = -LaneProjection.Neighbours; lane <= LaneProjection.Neighbours; lane++)
                {
                    var light = LaneLights.Deck(lane);
                    Assert.That(light.Lane, Is.EqualTo(lane));
                    var at = light.On(view);
                    float left = view.Project(light.X - LaneGeometry.KickbackX, light.Ft).x;
                    float right = view.Project(light.X + LaneGeometry.KickbackX, light.Ft).x;
                    Assert.That(at.x, Is.InRange(left, right), $"{way}: lane {lane}'s light is over its own lane");
                    Assert.That(at.y, Is.GreaterThan(view.FarY).And.LessThan(view.MaskingY), $"{way}: under the mural, above the pit's top");
                    Assert.That(light.Strength, Is.EqualTo(LaneProjection.Dim(lane)), "Dimmer the further out.");
                }
                var yours = LaneLights.Deck(0).On(view);
                Assert.That(view.Rect.Contains(yours), Is.True, $"{way}: your lane's light is on the screen");
                Assert.That(yours.x, Is.EqualTo(frame.center.x).Within(0.5f), $"{way}: centred on the frame");
            }
        }

        [Test]
        public void ALamp_HangsStraightUp_AboveItsFoot()
        {
            var view = new LaneProjection(Screens[0].bounds, Screens[0].frame);
            for (int lane = -1; lane <= 1; lane++)
            {
                var lamp = LaneLights.Lamp(lane);
                Assert.That(lamp.Kind, Is.EqualTo(LaneLightKind.Lamp));
                Assert.That(lamp.Lane, Is.EqualTo(lane));
                Assert.That(lamp.On(view).y - lamp.Foot(view).y, Is.EqualTo(view.Px(LaneLights.LampUp, lamp.Ft)).Within(0.01f));
                Assert.That(lamp.On(view).x, Is.EqualTo(lamp.Foot(view).x).Within(0.01f), "Straight up.");
            }
        }

        [Test]
        public void TheGlow_StaysInItsBudget_BothWaysUp()
        {
            foreach (var (way, bounds, frame) in Screens)
            {
                using var vh = new UnityEngine.UI.VertexHelper();
                LaneGlow.Build(vh, new LaneProjection(bounds, frame), lamps: true);
                int quads = vh.currentVertCount / 4;
                Assert.That(quads, Is.GreaterThan(0), way);
                Assert.That(quads, Is.LessThanOrEqualTo(LaneGlow.QuadBudget), $"{way}: additive overdraw is what costs on a phone");
                Assert.That(vh.currentIndexCount, Is.EqualTo(quads * 6), "Quads only.");
            }
        }
    }
}
