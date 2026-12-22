using System.Linq;
using NUnit.Framework;
using Starflare.Game;
using Starflare.State;
using Starflare.Ui;

namespace Starflare.Tests
{
    /// <summary>
    /// Asking Juan, against the real story (Mike, 2026-12-02): four questions first, the controls
    /// a menu of their own behind the arrow, and every answer back to the menu it came from.
    /// </summary>
    public sealed class JuanQuestionsTests
    {
        static readonly string Controls = UiKit.OpensMenu("I need help understanding the controls");

        static string _json;

        [OneTimeSetUp]
        public void CompileTheStory() => _json = StoryContractTests.CompileTheGamesStory();

        [Test]
        public void MidGame_FourQuestions_TheControlsBehindTheArrow()
        {
            var story = Story();
            Play(story, StoryContract.Knots.JuanAdvice);
            Assert.That(Choices(story), Is.EqualTo(new[] { Controls, "How does scoring work?", "How are the lanes playing?", "Thanks, Juan." }));

            Choose(story, Controls);
            Assert.That(Choices(story), Is.EqualTo(new[]
            {
                "Where should I stand?", "How do I aim?", "What does the hook do?", "How fast should I throw it?", "Got it.",
            }));
            Choose(story, "How do I aim?");
            Assert.That(Choices(story), Has.Member("Got it."), "An answer, then the controls again.");
            Choose(story, "Got it.");
            Assert.That(Choices(story), Has.Member(Controls), "Back to the four.");
            Choose(story, "How does scoring work?");
            Assert.That(Choices(story), Has.Member("Thanks, Juan."));
            Choose(story, "Thanks, Juan.");
            Assert.That(story.Ink.currentChoices.Count, Is.EqualTo(0), "That's the end of it.");
        }

        [Test]
        public void OnTheLanes_TheSameQuestions_AndTheSteelDoor()
        {
            var story = Story();
            Play(story, StoryContract.Knots.Juan);
            Assert.That(Choices(story), Is.EqualTo(new[]
            {
                Controls, "How does scoring work?", "How are the lanes playing?", "Ask if he needs a hand.", "Nod at the steel door out back.", "Thanks, Juan.",
            }));
        }

        /// <summary>Asking if he needs a hand is how you hear of the lane shift (Mike, 2026-12-22, #28).</summary>
        [Test]
        public void AskingIfHeNeedsAHand_TellsYouOfTheLaneShift()
        {
            var story = Story();
            Assert.That(story.Flag(StoryContract.AskedLaneShift), Is.False);
            Play(story, StoryContract.Knots.Juan);
            Choose(story, "Ask if he needs a hand.");
            Assert.That(story.Flag(StoryContract.AskedLaneShift), Is.True);
        }

        /// <summary>
        /// On league night, till ten, Juan stands in front of the league's full lanes, not empty ones
        /// (Mike, 2026-12-22, #27).
        /// </summary>
        [TestCase(20, "lanes_league_night")]
        [TestCase(22, "lanes_lanes_night")]
        public void OnLeagueNight_JuanStandsInFrontOfTheLeague(int hour, string plate)
        {
            var state = new PlayerState();
            var story = new StoryBridge(_json, null, state);
            story.SetMet(StoryContract.People.Juan);
            story.Set(StoryContract.JuanIntroduced, true);
            var clock = state.Clock;
            int minutes = ((int)System.DayOfWeek.Tuesday - (int)clock.Weekday + 7) % 7 * GameClock.MinutesPerDay + hour * 60 - clock.MinuteOfDay;
            if (minutes <= 0) minutes += 7 * GameClock.MinutesPerDay;
            state.PassTime(minutes);
            story.Sync(state);
            story.Ink.ChoosePathString(StoryContract.Knots.Juan);
            story.Ink.Continue();
            string tag = story.Ink.currentTags.Single(t => t.StartsWith("plate:")).Substring("plate:".Length).Trim();
            Assert.That(Art.ScenePlate(tag, state.Clock), Is.EqualTo(plate));
        }

        static StoryBridge Story()
        {
            var state = new PlayerState();
            var story = new StoryBridge(_json, null, state);
            story.SetMet(StoryContract.People.Juan);
            story.Set(StoryContract.JuanIntroduced, true);
            story.Sync(state);
            return story;
        }

        static string[] Choices(StoryBridge story) => story.Ink.currentChoices.Select(c => c.text.Trim()).ToArray();

        static void Choose(StoryBridge story, string text)
        {
            story.Ink.ChooseChoiceIndex(story.Ink.currentChoices.First(c => c.text.Trim() == text).index);
            Continue(story);
        }

        static void Play(StoryBridge story, string knot)
        {
            story.Ink.ChoosePathString(knot);
            Continue(story);
        }

        static void Continue(StoryBridge story)
        {
            while (story.Ink.canContinue) story.Ink.Continue();
        }
    }
}
