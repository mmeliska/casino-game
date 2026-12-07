using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Starflare.Bowling;
using Starflare.State;
using UnityEngine;

namespace Starflare.Tests
{
    /// <summary>
    /// The camera (the look pass, phase 5): how far behind the foul line the eye is becomes a
    /// setting, picked on a phone. Whatever it is, the lane still fits its frame and board 20 is
    /// still the middle; a shorter eye lowers the far end to leave the room above it.
    /// </summary>
    public class LaneCameraTests
    {
        static readonly Rect Bounds = new Rect(0, 0, 1920, 1080), Frame = new Rect(0, 0, 1100, 1080);
        static readonly double[] Eyes = { LaneProjection.MinEye, 20, 30, 45, LaneProjection.DefaultEye };

        readonly List<GameObject> _made = new List<GameObject>();

        [TearDown]
        public void CleanUp()
        {
            foreach (var go in _made) Object.Destroy(go);
            _made.Clear();
        }

        [Test]
        public void AtAnyEye_TheLaneFitsItsFrame_AndBoard20IsTheMiddle()
        {
            foreach (double eye in Eyes)
            {
                var view = new LaneProjection(Bounds, Frame, eye);
                Assert.That(view.Project(0, LaneProjection.NearFt).y, Is.EqualTo(Frame.yMin).Within(0.01f), $"{eye} ft: the near end at the frame's foot");
                Assert.That(view.Project(0, LaneProjection.FarFt).y, Is.EqualTo(view.FarY).Within(0.01f));
                Assert.That(view.FarY, Is.LessThan(Frame.yMax).And.GreaterThan(Frame.yMin + 0.45f * Frame.height), $"{eye} ft: the far end in the frame's upper part");
                float foul = view.Project(0, 0).y, head = view.Project(0, LaneGeometry.HeadPinFt).y;
                Assert.That(head, Is.GreaterThan(foul).And.LessThan(view.FarY), $"{eye} ft: the head pin above the foul line, below the pit");
                foreach (double ft in new[] { 0.0, 16, 40, LaneGeometry.HeadPinFt })
                    Assert.That(view.Project(LaneGeometry.X(20), ft).x, Is.EqualTo(Frame.center.x).Within(0.01f), $"{eye} ft: board 20 down the middle at {ft} ft");
            }
        }

        [Test]
        public void TheDefault_IsMikesTwentyFeet_AndAShorterEyeLeavesMoreRoomAbove()
        {
            Assert.That(new LaneProjection(Bounds, Frame).Eye, Is.EqualTo(20), "Picked on a phone (Mike, 2026-12-06).");
            Assert.That(LaneProjection.HeadroomFor(60), Is.EqualTo(0.12f).Within(1e-6), "The old long lens.");
            Assert.That(LaneProjection.HeadroomFor(30), Is.EqualTo(0.4f).Within(1e-6), "About 40% down a landscape screen at 30 ft.");
            Assert.That(LaneProjection.HeadroomFor(20), Is.EqualTo(0.54f).Within(1e-6),
                "As much as it gets: the pins about 42% down a landscape phone (phase 7; it was 0.45).");

            var old = new LaneProjection(Bounds, Frame, 60);
            var closer = new LaneProjection(Bounds, Frame, 30);
            Assert.That(closer.FarY, Is.LessThan(old.FarY), "The far end comes down,");
            Assert.That(Bounds.yMax - closer.MaskingTopY, Is.GreaterThan(Bounds.yMax - old.MaskingTopY), "leaving the wall more room.");
            Assert.That(closer.PxPerMetre(LaneGeometry.HeadPinFt) / closer.PxPerMetre(0),
                Is.LessThan(old.PxPerMetre(LaneGeometry.HeadPinFt) / old.PxPerMetre(0)), "And the lane narrows more toward the pins.");
            Assert.That(new LaneProjection(Bounds, Frame, 1).Eye, Is.EqualTo(LaneProjection.MinEye), "Never closer than the far end can be drawn.");
        }

        /// <summary>In landscape, close in like the mock-up: the foul line about a third of the screen's width.</summary>
        [Test]
        public void InLandscape_TheFoulLineSpansAboutAThirdOfTheScreen()
        {
            var screen = new Rect(0, 0, 1920, 1080);
            var view = new LaneProjection(screen, new Rect(0, 160, 1920, 920));
            float wide = view.Px(2 * LaneGeometry.HalfWidth, 0);
            Assert.That(wide / screen.width, Is.InRange(0.3f, 0.4f));
        }

        [Test]
        public void TheLane_TakesItsEyeFromTheSetup_AndTheDebugPanelCanChangeIt()
        {
            var go = new GameObject("Bowling");
            _made.Add(go);
            var lane = go.AddComponent<BowlingLane>();
            lane.Init(new BowlingRules(), null);
            lane.SitDown(new PlayerState(), new ClockPace(), new LaneSetup { Seed = 3, EyeFt = 35 });
            var view = lane.GetComponentsInChildren<LaneView>(true).Single();
            Assert.That(view.EyeFt, Is.EqualTo(35));
            lane.EyeFt = 25;
            Assert.That(view.EyeFt, Is.EqualTo(25), "Live, while you're at the lane.");
            lane.SitDown(new PlayerState(), new ClockPace(), new LaneSetup { Seed = 3 });
            Assert.That(view.EyeFt, Is.EqualTo(LaneProjection.DefaultEye), "A setup without one has the default.");
        }
    }
}
