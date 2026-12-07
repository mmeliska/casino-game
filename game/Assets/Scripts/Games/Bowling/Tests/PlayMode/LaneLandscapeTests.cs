using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Starflare.Bowling;
using Starflare.State;
using Starflare.Ui;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Starflare.Tests
{
    /// <summary>
    /// Closing the gap with the mock-up (the look pass, phase 7a): on a landscape phone the lamps
    /// hang where they show, the pins sit about 42% down, the ball waits in sight over the bar, and
    /// the trace runs from under the header to about halfway down (the ball return it once
    /// stopped over was dropped, Mike, 2026-12-07). The lane is drawn into a phone-sized picture with an iPhone's safe area,
    /// so the test doesn't hang on the editor's Game view. And the bar (phase 7b): each part a
    /// title line over its control, no label wrapping, the stand on one line, no aim part (the
    /// chevrons are the aim: Mike, 2026-12-07), and the speed drawn at rest.
    /// </summary>
    public class LaneLandscapeTests
    {
        readonly List<Object> _made = new List<Object>();

        [TearDown]
        public void CleanUp()
        {
            foreach (var o in _made) Object.Destroy(o);
            _made.Clear();
        }

        Sprite MakeSprite(int width, int height)
        {
            var texture = new Texture2D(width, height);
            _made.Add(texture);
            var sprite = Sprite.Create(texture, new Rect(0, 0, width, height), new Vector2(0.5f, 0.5f));
            _made.Add(sprite);
            return sprite;
        }

        /// <summary>A lane with the room's art, on an iPhone 15 Pro turned landscape.</summary>
        BowlingLane OnALandscapePhone()
        {
            var go = new GameObject("Bowling");
            _made.Add(go);
            var lane = go.AddComponent<BowlingLane>();
            lane.Init(new BowlingRules(), null, new LaneArt { Lamp = MakeSprite(8, 8) });
            lane.SitDown(new PlayerState(), new ClockPace(), new LaneSetup { Seed = 3 });

            var canvas = go.GetComponentsInChildren<Canvas>(true).First(c => c.isRootCanvas);
            Object.DestroyImmediate(canvas.GetComponent<OrientationLayout>());
            var fitter = go.GetComponentInChildren<SafeAreaFitter>(true);
            var safe = (RectTransform)fitter.transform;
            Object.DestroyImmediate(fitter);
            // 852 x 393 points: the notch's 59 either side, the home indicator's 21 at the foot.
            safe.anchorMin = new Vector2(59f / 852, 21f / 393);
            safe.anchorMax = new Vector2(1 - 59f / 852, 1);
            safe.offsetMin = safe.offsetMax = Vector2.zero;

            var target = new RenderTexture(2556, 1179, 24);
            _made.Add(target);
            var camera = new GameObject("Phone").AddComponent<Camera>();
            _made.Add(camera.gameObject);
            camera.targetTexture = target;
            camera.enabled = false;
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = camera;
            var scaler = canvas.GetComponent<CanvasScaler>();
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 1;
            typeof(CanvasScaler).GetMethod("Handle", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).Invoke(scaler, null);
            Canvas.ForceUpdateCanvases();
            lane.Layout(true);
            Canvas.ForceUpdateCanvases();
            return lane;
        }

        static RectTransform Part(BowlingLane lane, string name) =>
            (RectTransform)lane.GetComponentsInChildren<Transform>(true).First(t => t.name == name);

        /// <summary>A part's rect in the lane view's space (the whole screen).</summary>
        static Rect InView(LaneView view, RectTransform part)
        {
            var corners = new Vector3[4];
            part.GetWorldCorners(corners);
            Vector2 min = view.rectTransform.InverseTransformPoint(corners[0]), max = view.rectTransform.InverseTransformPoint(corners[2]);
            return Rect.MinMaxRect(min.x, min.y, max.x, max.y);
        }

        static float Down(Rect screen, float y) => (screen.yMax - y) / screen.height;

        [Test]
        public void ThePins_SitAbout42PercentDown_AndTheFoulLineOnTheBarsTopEdge()
        {
            var lane = OnALandscapePhone();
            var view = lane.GetComponentsInChildren<LaneView>(true).Single();
            var screen = view.rectTransform.rect;
            var projection = view.Projection;
            Assert.That(Down(screen, projection.Project(0, LaneGeometry.HeadPinFt).y), Is.InRange(0.40f, 0.45f), "The far end.");
            float barTop = InView(view, Part(lane, "Bar")).yMax;
            Assert.That(projection.Project(0, 0).y, Is.GreaterThan(barTop + 40), "The foul line a little over the bar (Mike, 2026-12-07; it was on its edge).");
            var ball = InView(view, (RectTransform)lane.Control(BowlingControls.Stand));
            Assert.That(ball.yMin, Is.GreaterThanOrEqualTo(barTop), "The whole ball in sight over the bar, to drag.");
            float mural = projection.MaskingTopY - projection.MaskingY;
            Assert.That(mural / screen.height, Is.InRange(0.14f, 0.17f), "The mural about 15% of the screen tall.");
        }

        [Test]
        public void TheLamps_HangOnScreen_InFrontOfTheMural_BelowTheHud()
        {
            var lane = OnALandscapePhone();
            var view = lane.GetComponentsInChildren<LaneView>(true).Single();
            var screen = view.rectTransform.rect;
            var projection = view.Projection;
            var hud = new[] { "Header Corner", "Sheets", "Message Bar" }.Select(n => InView(view, Part(lane, n))).ToArray();
            for (int at = -1; at <= 1; at++)
            {
                var bulb = LaneLights.Lamp(at).On(projection);
                Assert.That(screen.Contains(bulb), Is.True, $"Lane {at}'s lamp on the screen.");
                Assert.That(bulb.y, Is.LessThan(projection.MaskingTopY).And.GreaterThan(projection.MaskingY), $"Lane {at}'s lamp in front of the mural.");
                foreach (var panel in hud.Where(p => p.width > 0 && p.height > 0))
                    Assert.That(panel.Contains(bulb), Is.False, $"Lane {at}'s lamp not under a HUD panel.");
            }
        }

        [Test]
        public void TheBar_NoLabelWraps_AndEachPartHasATitleOverIt()
        {
            var lane = OnALandscapePhone();
            var row = Part(lane, "Throw Row");
            var texts = row.GetComponentsInChildren<TMP_Text>().Where(t => t.isActiveAndEnabled && t.text.Length > 0).ToList();
            Assert.That(texts.Count, Is.GreaterThanOrEqualTo(3));
            foreach (var text in texts)
            {
                text.ForceMeshUpdate();
                Assert.That(text.textInfo.lineCount, Is.EqualTo(1), $"\"{text.text}\" on one line.");
                Assert.That(text.preferredWidth, Is.LessThanOrEqualTo(text.rectTransform.rect.width + 1), $"\"{text.text}\" fits its space.");
            }
            var titles = row.GetComponentsInChildren<TMP_Text>().Where(t => t.isActiveAndEnabled && t.name == "Title").Select(t => t.text).ToList();
            Assert.That(titles, Is.EquivalentTo(new[] { "Stand", "Hook", "Speed" }), "A title line over each part, and no aim part: the chevrons are the aim.");
            foreach (string id in new[] { BowlingControls.Hook, BowlingControls.Speed })
                Assert.That(lane.Control(id).rect.height, Is.GreaterThanOrEqualTo(GlassBar.ButtonHeight - 1), $"{id}: a thumb tall.");
            foreach (string id in new[] { BowlingControls.StandLeft, BowlingControls.StandRight })
                Assert.That(lane.Control(id).rect.height, Is.InRange(40f, 60f), $"{id}: half a thumb tall (Mike, 2026-12-07).");
            Assert.That(lane.Control(BowlingControls.Aim), Is.SameAs(lane.Control(BowlingControls.Stand)), "A scene pointing at the aim points at your ball.");
        }

        [Test]
        public void TheStand_ReadsOnOneLine_ItsArrowsBesideTheBoard()
        {
            var lane = OnALandscapePhone();
            var view = lane.GetComponentsInChildren<LaneView>(true).Single();
            var left = InView(view, lane.Control(BowlingControls.StandLeft));
            var right = InView(view, lane.Control(BowlingControls.StandRight));
            var board = InView(view, Part(lane, "Stand Board"));
            Assert.That(left.center.y, Is.EqualTo(board.center.y).Within(2f), "The left arrow level with the board,");
            Assert.That(right.center.y, Is.EqualTo(board.center.y).Within(2f), "and the right.");
            Assert.That(board.xMin - left.xMax, Is.InRange(0f, 24f), "The arrows hug the board: \u2039 Board 11 \u203a.");
            Assert.That(right.xMin - board.xMax, Is.InRange(0f, 24f));
            Assert.That(left.width, Is.GreaterThanOrEqualTo(2.5f * left.height), "Wide and low (Mike, 2026-12-07).");
        }

        /// <summary>The hook's bar as wide as the lane at the foul line and right under it, its straight band under the middle (Mike, 2026-12-07).</summary>
        [Test]
        public void TheHook_LinesUpUnderTheLane()
        {
            var lane = OnALandscapePhone();
            var view = lane.GetComponentsInChildren<LaneView>(true).Single();
            var track = InView(view, lane.GetComponentsInChildren<HookGauge>(true).Single().rectTransform);
            var projection = view.Projection;
            float left = projection.Project(LaneGeometry.HalfWidth, 0).x, right = projection.Project(-LaneGeometry.HalfWidth, 0).x;
            Assert.That(track.center.x, Is.EqualTo((left + right) / 2).Within(2f), "Under the lane's middle.");
            Assert.That(track.width, Is.EqualTo(Mathf.Abs(right - left)).Within(4f), "As wide as the lane at the foul line.");
        }

        /// <summary>The hit's close-up at the left, between the scores and the bar, behind neither (Mike, 2026-12-07).</summary>
        [Test]
        public void TheDeckCloseUp_SitsAtTheLeft_BetweenTheScoresAndTheBar()
        {
            var lane = OnALandscapePhone();
            var view = lane.GetComponentsInChildren<LaneView>(true).Single();
            var screen = view.rectTransform.rect;
            var deck = InView(view, lane.GetComponentsInChildren<DeckView>(true).Single().rectTransform);
            var sheets = InView(view, Part(lane, "Sheets"));
            var bar = InView(view, Part(lane, "Bar"));
            Assert.That(deck.xMax, Is.LessThan(screen.center.x), "At the left.");
            Assert.That(deck.yMax, Is.LessThanOrEqualTo(sheets.yMin), "Under the score sheet, not behind it.");
            Assert.That(deck.yMin, Is.GreaterThanOrEqualTo(bar.yMax), "Over the bar.");
        }

        [Test]
        public void TheSpeed_IsDrawnAtRest_ThenLitToWhereItStands()
        {
            var lane = OnALandscapePhone();
            var bar = lane.GetComponentsInChildren<PowerBar>(true).Single();
            Assert.That(bar.isActiveAndEnabled, Is.True);
            Assert.That(bar.rectTransform.rect.width, Is.GreaterThan(bar.rectTransform.rect.height * 4), "Wide and low.");
            Assert.That(bar.Value, Is.Null, "At rest before the throw, but drawn.");
            using (var vh = new VertexHelper())
            {
                typeof(PowerBar).GetMethod("OnPopulateMesh", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic,
                    null, new[] { typeof(VertexHelper) }, null).Invoke(bar, new object[] { vh });
                Assert.That(vh.currentVertCount, Is.GreaterThan(0), "Not empty boxes: the bar's there at rest.");
            }
        }

        [Test]
        public void TheTrace_StaysOnTheRight_FromUnderTheHeader_ToAboutHalfwayDown()
        {
            var lane = OnALandscapePhone();
            var view = lane.GetComponentsInChildren<LaneView>(true).Single();
            var screen = view.rectTransform.rect;
            var trace = InView(view, lane.GetComponentsInChildren<PathTrace>(true).Single().rectTransform);
            var header = InView(view, Part(lane, "Header Corner"));
            Assert.That(trace.xMin, Is.GreaterThan(screen.center.x), "On the right.");
            Assert.That(trace.yMax, Is.LessThanOrEqualTo(header.yMin), "Under the header's corner.");
            Assert.That(Down(screen, trace.yMin), Is.InRange(0.5f, 0.62f), "Ending about halfway down, short of the bar.");
            Assert.That(trace.height, Is.GreaterThan(screen.height * 0.25f), "Still tall enough to read.");
        }
    }
}
