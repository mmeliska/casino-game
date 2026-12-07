using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Starflare.Bowling;
using Starflare.State;
using Starflare.Ui;
using UnityEngine;
using UnityEngine.UI;

namespace Starflare.Tests
{
    /// <summary>
    /// Closing the gap with the mock-up (the look pass, phase 7a): on a landscape phone the ball
    /// return is a prop in the bottom-right corner, the lamps hang where they show, the pins sit
    /// about 42% down, the foul line on the bar's top edge, and the trace between the header and
    /// the ball return. The lane is drawn into a phone-sized picture with an iPhone's safe area,
    /// so the test doesn't hang on the editor's Game view.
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

        /// <summary>A lane with the room's art (the ball return as wide for its height as the real one), on an iPhone 15 Pro turned landscape.</summary>
        BowlingLane OnALandscapePhone()
        {
            var go = new GameObject("Bowling");
            _made.Add(go);
            var lane = go.AddComponent<BowlingLane>();
            lane.Init(new BowlingRules(), null, new LaneArt { Lamp = MakeSprite(8, 8), BallReturn = MakeSprite(100, 86) });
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
        public void TheBallReturn_IsAPropInTheBottomRightCorner_ItsFootBehindTheBar()
        {
            var lane = OnALandscapePhone();
            var view = lane.GetComponentsInChildren<LaneView>(true).Single();
            var screen = view.rectTransform.rect;
            var box = view.BallReturnBox;
            Assert.That(screen.width, Is.GreaterThan(screen.height), "Landscape.");
            Assert.That(box.width / screen.width, Is.EqualTo(LaneView.BallReturnWide).Within(0.005f), "About a quarter of the screen wide.");
            Assert.That(box.xMin, Is.GreaterThan(screen.center.x), "In the right half,");
            Assert.That(box.xMax, Is.GreaterThanOrEqualTo(screen.xMax), "out to the corner,");
            Assert.That(Down(screen, box.yMax), Is.GreaterThanOrEqualTo(0.55f - 0.005f), "its top no higher than 55% down,");
            Assert.That(box.yMin, Is.LessThanOrEqualTo(InView(view, Part(lane, "Bar")).yMax), "its foot behind the bar.");
        }

        [Test]
        public void ThePins_SitAbout42PercentDown_AndTheFoulLineOnTheBarsTopEdge()
        {
            var lane = OnALandscapePhone();
            var view = lane.GetComponentsInChildren<LaneView>(true).Single();
            var screen = view.rectTransform.rect;
            var projection = view.Projection;
            Assert.That(Down(screen, projection.Project(0, LaneGeometry.HeadPinFt).y), Is.InRange(0.40f, 0.45f), "The far end.");
            float barTop = InView(view, Part(lane, "Bar")).yMax;
            Assert.That(projection.Project(0, 0).y, Is.EqualTo(barTop).Within(1f), "The foul line on the bar's edge, the boards running on under the glass.");
            var ball = InView(view, (RectTransform)lane.Control(BowlingControls.Stand));
            Assert.That(ball.yMax, Is.GreaterThan(barTop + ball.height / 3), "The ball still in sight over the bar, to drag.");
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
        public void TheTrace_StaysOnTheRight_BetweenTheHeaderAndTheBallReturn()
        {
            var lane = OnALandscapePhone();
            var view = lane.GetComponentsInChildren<LaneView>(true).Single();
            var screen = view.rectTransform.rect;
            var trace = InView(view, lane.GetComponentsInChildren<PathTrace>(true).Single().rectTransform);
            var header = InView(view, Part(lane, "Header Corner"));
            var ballReturn = view.BallReturnBox;
            Assert.That(trace.xMin, Is.GreaterThan(screen.center.x), "On the right.");
            Assert.That(trace.yMax, Is.LessThanOrEqualTo(header.yMin), "Under the header's corner.");
            Assert.That(trace.yMin, Is.GreaterThanOrEqualTo(ballReturn.yMax), "Over the ball return.");
            Assert.That(trace.height, Is.GreaterThan(screen.height * 0.25f), "Still tall enough to read.");
        }
    }
}
