using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Starflare.Bowling;
using Starflare.State;
using UnityEngine;

namespace Starflare.Tests
{
    /// <summary>
    /// The aim (the look pass, phase 4): a row of teal chevrons from your ball to where the aim
    /// crosses the lane's arrows, each a little smaller and fainter down the lane, with a teal
    /// glow under them (Mike, 2026-12-06).
    /// </summary>
    public class LaneAimTests
    {
        readonly List<GameObject> _made = new List<GameObject>();

        [TearDown]
        public void CleanUp()
        {
            foreach (var go in _made) Object.Destroy(go);
            _made.Clear();
        }

        LaneView MakeView()
        {
            var go = new GameObject("Bowling");
            _made.Add(go);
            var lane = go.AddComponent<BowlingLane>();
            lane.Init(new BowlingRules(), null);
            lane.SitDown(new PlayerState(), new ClockPace(), new LaneSetup { Seed = 3 });
            Canvas.ForceUpdateCanvases();
            return lane.GetComponentsInChildren<LaneView>(true).Single();
        }

        [TestCase(Hand.Right)]
        [TestCase(Hand.Left)]
        public void TheChevrons_RunFromYourBall_ToWhereTheAimCrossesTheArrows(Hand hand)
        {
            var view = MakeView();
            view.Hand = hand;
            view.StandBoard = 25;
            const double aim = 12;
            var places = view.ChevronPlaces(aim);
            Assert.That(places.Length, Is.EqualTo(LaneView.Chevrons));

            double Board(Vec2 at) => hand == Hand.Right ? LaneGeometry.Board(at.X) : LaneGeometry.Mirror(LaneGeometry.Board(at.X));
            var last = places[places.Length - 1].at;
            Assert.That(Board(last), Is.EqualTo(aim).Within(1e-6), "The last on the crossing.");
            Assert.That(LaneGeometry.Feet(last.Y), Is.EqualTo(LaneGeometry.ArrowFt(aim)).Within(1e-6));

            for (int i = 0; i < places.Length; i++)
            {
                double ft = LaneGeometry.Feet(places[i].at.Y);
                Assert.That(ft, Is.GreaterThan(0), "Ahead of the foul line, past your ball.");
                Assert.That(Board(places[i].at), Is.InRange(aim - 1e-9, 25.0), "On the way from your board to the aim.");
                if (i == 0) continue;
                Assert.That(ft, Is.GreaterThan(LaneGeometry.Feet(places[i - 1].at.Y)), "Each further down the lane.");
                Assert.That(places[i].size, Is.LessThan(places[i - 1].size), "A little smaller,");
                Assert.That(places[i].fade, Is.LessThan(places[i - 1].fade), "and a little fainter.");
                Assert.That(places[i].fade, Is.GreaterThan(0.3f), "Never gone.");
                Assert.That(places[i].along.X, Is.EqualTo(places[0].along.X).Within(1e-9), "All pointing the same way.");
            }
        }

        [Test]
        public void TheAimsGlow_IsAddedOn_UnderTheChevrons()
        {
            var view = MakeView();
            var glow = view.GetComponentsInChildren<LaneGlow>(true).Single(g => g.name == "Aim Glow");
            Assert.That(glow.Additive, Is.True);
            Assert.That(glow.transform.GetSiblingIndex(), Is.EqualTo(view.transform.Find("Aim Arrow").GetSiblingIndex() - 1), "Right under the chevrons.");
        }
    }
}
