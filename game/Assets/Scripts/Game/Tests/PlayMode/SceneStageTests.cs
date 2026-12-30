using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Ink;
using NUnit.Framework;
using Starflare.Game;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace Starflare.Tests
{
    /// <summary>
    /// A conversation on its own (not over a game): the plate steps back while anyone's on stage
    /// and comes back when they've gone; a new expression changes in place; in a two-shot the
    /// figures keep their spots and whoever isn't speaking dims.
    /// </summary>
    public class SceneStageTests
    {
        const string Scene = @"=== talk ===
# plate: kasia_bar_night
The neon buzzes.
# pose: kasia_neutral
KASIA: Evening.
# pose: kasia_joke
KASIA: Still evening.
# with: dot_neutral
KASIA: Dot's here.
# pose: dot_story
DOT: Hello, hon.
# pose: none
The bar hums.
-> END
";

        GameObject _go;
        FigureStyle _style;

        [SetUp]
        public void PaintedPoses()
        {
            // This device's debug pick is put back afterwards.
            _style = LiveFigures.Style;
            LiveFigures.Style = FigureStyle.Painted;
        }

        [TearDown]
        public void CleanUp()
        {
            LiveFigures.Style = _style;
            if (_go != null) Object.Destroy(_go);
        }

        [UnityTest]
        public IEnumerator APlaceInLayers_IsAlwaysShownThatWay([Values("motel_office_night_rain", "motel_room_day_winter", "bridgehead_store_day_winter", "bridgehead_forecourt_night_rain", "kasia_bar_night_weekend", "kasia_bar_night_closed")] string plate)
        {
            _go = new GameObject("Story");
            var player = _go.AddComponent<StoryPlayer>();
            player.Init(Compile(Scene.Replace("kasia_bar_night", plate)));
            player.Play("talk", () => { });
            yield return null;
            yield return null;
            Assert.That(player.Stage.RoomShown, Is.EqualTo(plate));
            var room = Plate().GetComponentInChildren<RawImage>();
            Assert.That(room.texture, Is.Not.Null);
            Assert.That(room.material, Is.SameAs(Plate().material), "it steps back with the plate");
        }

        [UnityTest]
        public IEnumerator APlaceInLayers_FadesOut_AsItWas_UnderNoOneElsesPicture()
        {
            _go = new GameObject("Story");
            var player = _go.AddComponent<StoryPlayer>();
            player.Init(Compile("=== talk ===\n# plate: motel_office_day_rain\nRain on the glass.\n# plate: motel_lot_night\nThe neon buzzes.\n-> END\n"));
            player.Play("talk", () => { });
            yield return null;
            yield return null;
            yield return Next();
            var last = _go.GetComponentsInChildren<Image>(true).First(i => i.name == "Last Plate");
            var room = last.GetComponentInChildren<RawImage>(true);
            yield return null;
            Assert.That(player.Stage.RoomShown, Is.Null, "the motel's lot is painted");
            Assert.That(room.enabled, Is.True, "the office fades out in its layers");
            yield return Wait(0.12f);
            // Read between the fade's step and the layers', so up to a frame apart.
            Assert.That(room.color.a, Is.LessThan(1).And.EqualTo(last.color.a).Within(0.2f));
            yield return Wait(1.5f);
            Assert.That(room.enabled, Is.False);
        }

        [UnityTest]
        public IEnumerator APlateBehindAGame_ShowsItsLayers_WithNoStage()
        {
            _go = new GameObject("Canvas", typeof(Canvas));
            var plate = new GameObject("Plate", typeof(Image)).GetComponent<Image>();
            plate.transform.SetParent(_go.transform, false);
            plate.sprite = Art.Plate("bridgehead_store_night_rain");
            var room = RoomView.Over(plate, alone: true);
            yield return null;
            yield return null;
            Assert.That(room.Room, Is.EqualTo("bridgehead_store_night_rain"));
            plate.sprite = Art.Plate("bridgehead_store_day");
            yield return null;
            yield return null;
            Assert.That(room.Room, Is.EqualTo("bridgehead_store_day"));
        }

        [UnityTest]
        public IEnumerator ANewVisit_RedrawsTheBar_WithNoNewPlate()
        {
            _go = new GameObject("Canvas", typeof(Canvas));
            var plate = new GameObject("Plate", typeof(Image)).GetComponent<Image>();
            plate.transform.SetParent(_go.transform, false);
            plate.sprite = Art.Plate("kasia_bar_night_weekend");
            var visit = new RoomVisit(1);
            var room = RoomView.Over(plate, visit, alone: true);
            yield return null;
            yield return null;
            var first = room.WhosIn;
            Assert.That(first, Is.Not.Empty);
            yield return null;
            Assert.That(room.WhosIn, Is.EqualTo(first), "they stay put");
            for (int i = 0; i < 5; i++)
            {
                visit.Begin();
                yield return null;
                yield return null;
                if (!room.WhosIn.SequenceEqual(first)) yield break;
            }
            Assert.Fail("the same people five visits running");
        }

        [UnityTest]
        public IEnumerator AConversation_StepsThePlateBack_LightsTheSpeaker_AndRestoresThePlate()
        {
            _go = new GameObject("Story");
            var player = _go.AddComponent<StoryPlayer>();
            player.Init(Compile(Scene));
            var changes = new List<bool>();
            player.ConversationChanged += changes.Add;
            player.Play("talk", () => { });
            var stage = player.Stage;

            // Narration over the plate alone: the plate as drawn.
            yield return null;
            Assert.That(stage.Conversation, Is.False);
            Assert.That(Plate().material.GetFloat("_Brightness"), Is.EqualTo(1f));

            yield return Next();
            Assert.That(changes, Is.EqualTo(new[] { true }));
            Assert.That(stage.PoseIn(0), Is.EqualTo("kasia_neutral"));
            yield return Wait(0.4f);
            Assert.That(Plate().material.GetFloat("_Brightness"), Is.EqualTo(0.75f).Within(0.001f), "the plate steps back");
            Assert.That(Plate().material.GetVector("_Vignette").w, Is.EqualTo(0.25f).Within(0.001f));
            Assert.That(Pose("Figure").material.GetFloat("_Brightness"), Is.EqualTo(1f), "the speaker isn't dimmed");
            Assert.That(Pose("Figure").material.GetColor("_Light").a, Is.GreaterThan(0), "Kasia's at night is lamplit");

            yield return Next();
            Assert.That(stage.PoseIn(0), Is.EqualTo("kasia_joke"));
            Assert.That(Holder("Figure").GetComponent<CanvasGroup>().alpha, Is.EqualTo(1f), "a new expression doesn't walk on again");

            yield return Next();
            Assert.That(stage.PoseIn(1), Is.EqualTo("dot_neutral"));
            Assert.That(stage.IsLit(0), Is.True);
            Assert.That(stage.IsLit(1), Is.False);

            yield return Next();
            Vector2 kasiaAt = Holder("Figure").anchoredPosition;
            yield return Wait(0.4f);
            Assert.That(stage.IsLit(1), Is.True, "Dot speaks");
            Assert.That(stage.PoseIn(0), Is.EqualTo("kasia_joke"), "Kasia stays on");
            Assert.That(Holder("Figure").anchoredPosition, Is.EqualTo(kasiaAt), "and where she stood");
            Assert.That(Pose("Figure").material.GetFloat("_Brightness"), Is.EqualTo(SceneLooks.Default.ListenerBrightness).Within(0.001f));
            Assert.That(Pose("Figure Beside").material.GetFloat("_Brightness"), Is.EqualTo(1f).Within(0.001f));

            yield return Next();
            Assert.That(changes, Is.EqualTo(new[] { true, false }));
            yield return Wait(0.5f);
            Assert.That(Plate().material.GetFloat("_Brightness"), Is.EqualTo(1f), "back as drawn");
            Assert.That(Plate().material.GetVector("_Blur").x, Is.EqualTo(0f));
            Assert.That(Holder("Figure").gameObject.activeSelf, Is.False);
        }

        /// <summary>
        /// The drawn Kasia (Mike, 2026-12-22) plays the same scene untouched: she stands where her
        /// painting would, moves to a new pose, talks only on her own lines, and Dot's still painted.
        /// </summary>
        [UnityTest]
        public IEnumerator SwitchedOn_KasiaIsDrawn_AndTalksOnlyOnHerOwnLines()
        {
            LiveFigures.Style = FigureStyle.Drawn;
            _go = new GameObject("Story");
            var player = _go.AddComponent<StoryPlayer>();
            player.Init(Compile(Scene));
            player.Play("talk", () => { });
            var stage = player.Stage;
            yield return null;
            yield return Next();

            var kasia = stage.LiveIn(0);
            Assert.That(kasia, Is.Not.Null);
            Assert.That(kasia.Talking, Is.True);
            Assert.That(Pose("Figure").enabled, Is.False, "the painting's away");
            Assert.That(Holder("Figure").Find("Live").GetComponent<RawImage>().enabled, Is.True);

            yield return Next();
            yield return Wait(0.8f);
            Assert.That(stage.PoseIn(0), Is.EqualTo("kasia_joke"));
            Assert.That(kasia.Shown[Part.Teeth], Is.EqualTo(1).Within(0.01f), "she's laughing");

            yield return Next();
            yield return Next();
            Assert.That(stage.IsLit(1), Is.True, "Dot speaks");
            Assert.That(kasia.Talking, Is.False);
            Assert.That(stage.LiveIn(1), Is.Null);
            Assert.That(Pose("Figure Beside").enabled, Is.True);

            // Switched back mid-scene, her painting's there at once, in the pose she was in.
            LiveFigures.Style = FigureStyle.Painted;
            stage.ShowFiguresAgain();
            Assert.That(stage.LiveIn(0), Is.Null);
            Assert.That(Pose("Figure").enabled, Is.True);
            Assert.That(Pose("Figure").sprite.name, Is.EqualTo("kasia_joke"));
            LiveFigures.Style = FigureStyle.Drawn;
            stage.ShowFiguresAgain();
            Assert.That(stage.LiveIn(0).Style, Is.EqualTo(FigureStyle.Drawn));
            Assert.That(Pose("Figure").enabled, Is.False);

            // And straight from the drawing to the 3D one, which goes on moving.
            LiveFigures.Style = FigureStyle.Model;
            stage.ShowFiguresAgain();
            kasia = stage.LiveIn(0);
            Assert.That(kasia.Style, Is.EqualTo(FigureStyle.Model));
            Assert.That(Holder("Figure").Find("Live").GetComponent<RawImage>().texture, Is.SameAs(kasia.Texture));
            float was = kasia.Shown[Part.Yaw];
            yield return Wait(0.4f);
            Assert.That(kasia.Shown[Part.Yaw], Is.Not.EqualTo(was).Within(0.1f));
        }

        /// <summary>
        /// Choices tagged "#tick:" are a checklist (Mike, 2026-12-19): ticking one leaves her line up
        /// and the list in place, and only the button under it is written down as your answer.
        /// </summary>
        [UnityTest]
        public IEnumerator Ticking_KeepsTheListUp_AndOnlyTheAnswerIsWrittenDown()
        {
            _go = new GameObject("Story");
            var player = _go.AddComponent<StoryPlayer>();
            player.Init(Compile(@"VAR on = false
=== days ===
KASIA: Which mornings?
-> pick
= pick
+ [Mondays #tick: {on:on|off}]
    ~ on = not on
    -> pick
+ [Tuesdays #tick: full]
    -> pick
+ [Shake on it.]
    -> END
"));
            var said = new List<string>();
            player.ChoiceTaken += said.Add;
            bool done = false;
            player.Play("days", () => done = true);
            yield return Next();
            yield return null;

            Assert.That(Ticked("Mondays"), Is.False);
            Assert.That(Pressable("Tuesdays Check").interactable, Is.False);
            Pressable("Mondays Check").onClick.Invoke();
            yield return null;
            Assert.That(Ticked("Mondays"), Is.True);
            Assert.That(_go.GetComponentsInChildren<TMPro.TMP_Text>().Any(t => t.text == "Which mornings?"), Is.True);
            Assert.That(said, Is.Empty);

            Pressable("Shake on it. Button").onClick.Invoke();
            Assert.That(said, Is.EqualTo(new[] { "Shake on it." }));
            Assert.That(done, Is.True);
        }

        Button Pressable(string name) => _go.GetComponentsInChildren<Button>().First(b => b.name == name);

        bool Ticked(string label) => Pressable(label + " Check").transform.Find("Box/Tick") != null;

        /// <summary>
        /// A phone turning rearranges before the canvas has its new size; once the stage's area
        /// has it, the figure stands on the new floor, head clear of the top bar.
        /// </summary>
        [UnityTest]
        public IEnumerator WhenTheStageResizes_TheFigureStandsAgainOnTheNewFloor()
        {
            _go = new GameObject("Stage Test", typeof(RectTransform));
            var area = (RectTransform)_go.transform;
            area.sizeDelta = new Vector2(1920, 1080);
            var plate = new GameObject("Plate", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
            plate.transform.SetParent(area, false);
            var stage = _go.AddComponent<SceneStage>();
            stage.Init(area, null, plate);
            stage.Begin(reducedMotion: true);
            stage.Speak("kasia_neutral");
            yield return null;

            var framing = Starflare.Ui.OrientationLayout.IsLandscape ? SceneLooks.Default.Landscape : SceneLooks.Default.Portrait;
            var figure = (RectTransform)_go.transform.Find("Figure");
            Assert.That(figure.anchoredPosition.y, Is.EqualTo(1080 - framing.HeadRoom - framing.FigureHeight).Within(0.5f));

            area.sizeDelta = new Vector2(1080, 1920);
            yield return null;
            Assert.That(figure.anchoredPosition.y, Is.EqualTo(1920 - framing.HeadRoom - framing.FigureHeight).Within(0.5f));
        }

        /// <summary>
        /// A drag on a portrait place screen pans the plate behind whoever's standing there; the
        /// vignette's clear middle stays on their face, so it moves across the plate the other way.
        /// </summary>
        [UnityTest]
        public IEnumerator WhenThePlatePansBehindTheFigure_TheVignetteStaysOnTheirFace()
        {
            _go = new GameObject("Stage Test", typeof(RectTransform));
            var area = (RectTransform)_go.transform;
            area.sizeDelta = new Vector2(1080, 1920);
            var plate = new GameObject("Plate", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
            plate.transform.SetParent(area, false);
            plate.rectTransform.sizeDelta = new Vector2(3400, 1920);
            var stage = _go.AddComponent<SceneStage>();
            stage.Init(area, null, plate);
            stage.Begin(reducedMotion: true);
            stage.Speak("kasia_neutral");
            yield return Wait(0.4f);
            float before = plate.material.GetVector("_Vignette").x;

            plate.rectTransform.anchoredPosition += new Vector2(500, 0);
            yield return null;

            float after = plate.material.GetVector("_Vignette").x;
            Assert.That(after, Is.EqualTo(before - 500f / 3400f).Within(0.002f), "the face is 500 units further left on the plate");
        }

        /// <summary>Lets the line type out (and anything fading settle), then taps on to the next.</summary>
        IEnumerator Next()
        {
            yield return Wait(0.5f);
            _go.GetComponentsInChildren<Button>(true).First(b => b.name == "Backdrop").onClick.Invoke();
        }

        static IEnumerator Wait(float seconds)
        {
            for (float t = 0; t < seconds; t += Mathf.Min(Time.unscaledDeltaTime, 1f / 30f)) yield return null;
        }

        Image Plate() => _go.GetComponentsInChildren<Image>(true).First(i => i.name == "Plate");

        RectTransform Holder(string name) =>
            (RectTransform)_go.GetComponentsInChildren<Transform>(true).First(t => t.name == name);

        Image Pose(string figure) => Holder(figure).GetComponentsInChildren<Image>(true).First(i => i.name == "Pose");

        static Ink.Runtime.Story Compile(string source)
        {
            var story = new Compiler(source, new Compiler.Options { sourceFilename = "inline.ink" }).Compile();
            return new Ink.Runtime.Story(story.ToJson());
        }
    }
}
