using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Starflare.Bowling;
using Starflare.State;
using UnityEngine;

namespace Starflare.Tests
{
    /// <summary>
    /// The room round the lanes (the look pass, phase 3): the brick wall above the mural. The
    /// pendant lamps and the ball return were dropped (Mike, 2026-12-07).
    /// </summary>
    public class LaneRoomTests
    {
        readonly List<Object> _made = new List<Object>();

        [TearDown]
        public void CleanUp()
        {
            foreach (var o in _made) Object.Destroy(o);
            _made.Clear();
        }

        BowlingLane MakeLane(LaneArt art)
        {
            var go = new GameObject("Bowling");
            _made.Add(go);
            var lane = go.AddComponent<BowlingLane>();
            lane.Init(new BowlingRules(), null, art);
            lane.SitDown(new PlayerState(), new ClockPace(), new LaneSetup { Seed = 3 });
            Canvas.ForceUpdateCanvases();
            return lane;
        }

        [Test]
        public void WithTheRoomsArt_TheWallIsDrawn_AndThereAreNoLampsOrBallReturn()
        {
            var wall = new Texture2D(8, 4);
            _made.Add(wall);
            var lane = MakeLane(new LaneArt { Wall = wall });
            var view = lane.GetComponentsInChildren<LaneView>(true).Single();
            Assert.That(view.transform.Find("Ball Return"), Is.Null, "Dropped (Mike, 2026-12-07).");
            Assert.That(view.transform.Find("Lamps"), Is.Null, "Dropped (Mike, 2026-12-07).");
            var surface = lane.GetComponentsInChildren<LaneSurface>(true).Single(s => s.name == "Wall");
            Assert.That(surface.mainTexture, Is.SameAs(wall));
            Assert.That(surface.transform.GetSiblingIndex(), Is.LessThan(view.transform.GetSiblingIndex()), "Under the lane's ink.");

            int Order(string name) => view.transform.Find(name).GetSiblingIndex();
            Assert.That(Order("Pins"), Is.LessThan(Order("Rolling Ball")));
        }

        [Test]
        public void WithoutIt_TheCeilingStaysDark()
        {
            var lane = MakeLane(null);
            var surface = lane.GetComponentsInChildren<LaneSurface>(true).Single(s => s.name == "Wall");
            Assert.That(surface.mainTexture, Is.Not.Null, "A plain dark stand-in.");
        }

        [Test]
        public void LaneArtComplete_StandsInForTheWall()
        {
            var art = LaneArt.Complete(null, out var made);
            _made.AddRange(made);
            Assert.That(art.Wall, Is.Not.Null);
            Assert.That(made, Does.Contain(art.Wall));
        }

    }
}
