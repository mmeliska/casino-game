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
