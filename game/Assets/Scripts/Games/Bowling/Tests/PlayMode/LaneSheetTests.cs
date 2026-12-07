using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Starflare.Bowling;
using Starflare.State;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Starflare.Tests
{
    /// <summary>
    /// The score sheet and the message after the look pass's phase 7c (Mike, 2026-12-07): frame
    /// numbers over the boxes, a box of the pins left beside your total both ways up, and the
    /// message a slim line sized to its words, there only when there's something to say.
    /// </summary>
    public class LaneSheetTests
    {
        readonly List<GameObject> _made = new List<GameObject>();

        [TearDown]
        public void CleanUp()
        {
            foreach (var go in _made) Object.Destroy(go);
            _made.Clear();
        }

        BowlingLane MakeLane()
        {
            var go = new GameObject("Bowling");
            _made.Add(go);
            var lane = go.AddComponent<BowlingLane>();
            lane.Init(new BowlingRules(), null);
            lane.SitDown(new PlayerState(), new ClockPace(), new LaneSetup { Seed = 3 });
            Canvas.ForceUpdateCanvases();
            return lane;
        }

        static T Named<T>(Component on, string name) where T : Component =>
            on.GetComponentsInChildren<T>(true).First(c => c.name == name);

        static float MidX(RectTransform rect)
        {
            var corners = new Vector3[4];
            rect.GetWorldCorners(corners);
            return (corners[0].x + corners[2].x) / 2;
        }

        static void Click(Component on, string name) =>
            on.GetComponentsInChildren<Button>(true).First(b => b.name == name).onClick.Invoke();

        static void BowlOne(BowlingLane lane)
        {
            Click(lane, "Aim Button");
            Click(lane, "Aim Button");
            Click(lane, "Hook Button");
            Click(lane, "Speed Button");
            for (int i = 0; i < 2 && (lane.Now == BowlingLane.Step.Rolling || lane.Now == BowlingLane.Step.Pins); i++)
            {
                Click(lane, "Lane");
                Click(lane, "Lane");
            }
        }

        [Test]
        public void TheSheet_ShowsItsFrameNumbers_EachOverItsFrame_BothWaysUp()
        {
            var lane = MakeLane();
            var sheet = Named<ScoreSheetView>(lane, "You Sheet");
            foreach (bool landscape in new[] { false, true })
            {
                lane.Layout(landscape);
                Canvas.ForceUpdateCanvases();
                var numbers = Named<RectTransform>(lane, "Frame Numbers");
                Assert.That(numbers.gameObject.activeInHierarchy, Is.True, "The numbers show with your sheet.");
                for (int f = 1; f <= 10; f++)
                {
                    var number = Named<TMP_Text>(numbers, $"Number {f}");
                    Assert.That(number.text, Is.EqualTo(f.ToString()));
                    var box = (RectTransform)sheet.transform.Find($"Frame {f}");
                    Assert.That(MidX(number.rectTransform), Is.EqualTo(MidX(box)).Within(2f), $"Frame {f}'s number over it ({(landscape ? "landscape" : "portrait")}).");
                }
            }
        }

        [Test]
        public void ThePinsLeftBox_LightsTheStandingPins_BesideYourTotal_BothWaysUp()
        {
            var lane = MakeLane();
            var sheet = Named<ScoreSheetView>(lane, "You Sheet");
            var pins = sheet.GetComponentInChildren<PinsLeft>(true);
            Assert.That(pins, Is.Not.Null, "Your line has the box.");
            Assert.That(Named<ScoreSheetView>(lane, "Their Sheet").GetComponentInChildren<PinsLeft>(true), Is.Null, "Theirs keeps its space, no box.");
            Assert.That(pins.transform.parent.GetSiblingIndex(), Is.EqualTo(sheet.transform.Find("Score Box").GetSiblingIndex() + 1), "Beside the total.");
            foreach (bool landscape in new[] { false, true })
            {
                lane.Layout(landscape);
                Assert.That(pins.isActiveAndEnabled, Is.True, landscape ? "landscape" : "portrait");
            }
            Assert.That(Enumerable.Range(0, 10).All(pins.IsLit), Is.True, "A full rack before the first ball.");

            pins.Show(PinDeck.Leave(4, 7));
            Assert.That(Enumerable.Range(0, 10).Count(pins.IsLit), Is.EqualTo(2), "The 4-7 leave: two lit.");
            Assert.That(pins.IsLit(3) && pins.IsLit(6), Is.True);

            // After a first ball that leaves pins, the box lights what stands.
            for (int i = 0; i < 20; i++)
            {
                BowlOne(lane);
                var frame = lane.Game.You.FrameList[lane.Game.You.CurrentFrame - 1];
                if (frame.Balls.Count == 1)
                {
                    Assert.That(Enumerable.Range(0, 10).Count(pins.IsLit), Is.EqualTo(10 - frame.Balls[0]), "What the first ball left.");
                    return;
                }
            }
        }

        [Test]
        public void TheMessage_IsASlimLineSizedToItsWords_OnlyWhenThereIsOne()
        {
            var lane = MakeLane();
            foreach (bool landscape in new[] { false, true })
            {
                lane.Layout(landscape);
                BowlOne(lane);
                Canvas.ForceUpdateCanvases();
                var pill = Named<RectTransform>(lane, "Message Bar");
                var slot = Named<RectTransform>(lane, "Message Slot");
                var text = Named<TMP_Text>(lane, "Message");
                Assert.That(text.text, Is.Not.Empty, "A ball leaves something to say.");
                Assert.That(pill.gameObject.activeInHierarchy, Is.True);
                Assert.That(pill.rect.width, Is.LessThan(slot.rect.width * 0.8f), "Sized to its words, not the width of the screen.");
                Assert.That(pill.rect.width, Is.GreaterThanOrEqualTo(text.preferredWidth), "But all of them.");
                Assert.That(pill.rect.height, Is.LessThanOrEqualTo(50), "Slim.");
            }
        }
    }
}
