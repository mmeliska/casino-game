using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Starflare.Bowling;
using Starflare.State;
using UnityEngine;

namespace Starflare.Tests
{
    /// <summary>
    /// The room round the lanes (the look pass, phase 3): the brick wall above the mural, a lamp
    /// over every lane and the ball return by yours, each drawn only once its picture is in,
    /// and the lamps' glow with them.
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

        Sprite MakeSprite()
        {
            var texture = new Texture2D(8, 8);
            _made.Add(texture);
            var sprite = Sprite.Create(texture, new Rect(0, 0, 8, 8), new Vector2(0.5f, 0.5f));
            _made.Add(sprite);
            return sprite;
        }

        [Test]
        public void WithTheRoomsArt_TheLampsAndBallReturnAreDrawn_AndTheLampsGlow()
        {
            var wall = new Texture2D(8, 4);
            _made.Add(wall);
            var lane = MakeLane(new LaneArt { Wall = wall, Lamp = MakeSprite(), BallReturn = MakeSprite() });
            var view = lane.GetComponentsInChildren<LaneView>(true).Single();
            Assert.That(view.LampsShown, Is.True);
            Assert.That(view.BallReturnShown, Is.True);
            Assert.That(lane.GetComponentsInChildren<LaneGlow>(true).Single(g => g.name == "Glow").Lamps, Is.True, "The lamps glow once they hang there.");
            var surface = lane.GetComponentsInChildren<LaneSurface>(true).Single(s => s.name == "Wall");
            Assert.That(surface.mainTexture, Is.SameAs(wall));
            Assert.That(surface.transform.GetSiblingIndex(), Is.LessThan(view.transform.GetSiblingIndex()), "Under the lane's ink.");

            int Order(string name) => view.transform.Find(name).GetSiblingIndex();
            Assert.That(Order("Pins"), Is.LessThan(Order("Lamps")), "The lamps hang in front of the pins.");
            Assert.That(Order("Lamps"), Is.LessThan(Order("Rolling Ball")));
            Assert.That(Order("Ball Return"), Is.GreaterThan(Order("Aim Arrow")), "The ball return is in the foreground.");
        }

        [Test]
        public void WithoutIt_NothingHangsInMidAir_AndTheCeilingStaysDark()
        {
            var lane = MakeLane(null);
            var view = lane.GetComponentsInChildren<LaneView>(true).Single();
            Assert.That(view.LampsShown, Is.False);
            Assert.That(view.BallReturnShown, Is.False);
            Assert.That(lane.GetComponentsInChildren<LaneGlow>(true).Single(g => g.name == "Glow").Lamps, Is.False, "No lamp glow without lamps.");
            var surface = lane.GetComponentsInChildren<LaneSurface>(true).Single(s => s.name == "Wall");
            Assert.That(surface.mainTexture, Is.Not.Null, "A plain dark stand-in.");
        }

        [Test]
        public void LaneArtComplete_StandsInForTheWall_ButNotTheLampOrBallReturn()
        {
            var art = LaneArt.Complete(null, out var made);
            _made.AddRange(made);
            Assert.That(art.Wall, Is.Not.Null);
            Assert.That(made, Does.Contain(art.Wall));
            Assert.That(art.Lamp, Is.Null);
            Assert.That(art.BallReturn, Is.Null);
        }

        [Test]
        public void TheGlow_WithoutLamps_HasNoLampLight()
        {
            var view = new LaneProjection(new Rect(0, 0, 1080, 1920), new Rect(0, 520, 1080, 980));
            using var without = new UnityEngine.UI.VertexHelper();
            using var with = new UnityEngine.UI.VertexHelper();
            LaneGlow.Build(without, view, lamps: false);
            LaneGlow.Build(with, view, lamps: true);
            Assert.That(with.currentVertCount, Is.GreaterThan(without.currentVertCount));
        }
    }
}
