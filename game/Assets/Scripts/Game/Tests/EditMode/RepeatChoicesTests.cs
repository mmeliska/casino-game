using NUnit.Framework;
using Starflare.Game;
using Starflare.State;

namespace Starflare.Tests
{
    /// <summary>
    /// A scene that can play again offers the same answers again. Ink's "*" choice is once a
    /// playthrough, so a repeating scene's answers are "+": taking a lane once had left Jeff's
    /// price with only "Actually, never mind." the next time (Mike, 2026-12-02).
    /// </summary>
    public sealed class RepeatChoicesTests
    {
        static string _json;

        [OneTimeSetUp]
        public void CompileTheStory() => _json = StoryContractTests.CompileTheGamesStory();

        [TestCase(StoryContract.Knots.LaneCostJeff)]
        [TestCase(StoryContract.Knots.LaneCostKristi)]
        [TestCase(StoryContract.Knots.LeagueSubAsk)]
        [TestCase("kasias_book.credit_choice")]
        [TestCase("kasias_book.settle_up")]
        public void ARepeatingScene_OffersBothAnswersEveryTime(string knot)
        {
            var state = new PlayerState();
            state.Earn(1000);
            state.Borrow(50); // something on Kasia's book to settle
            var story = new StoryBridge(_json, null, state);
            story.Set(StoryContract.LaneCost, 4);
            for (int pick = 0; pick < 2; pick++)
            {
                story.Sync(state);
                Play(story, knot);
                Assert.That(story.Ink.currentChoices.Count, Is.EqualTo(2), $"Time {pick + 1}: both answers.");
                story.Ink.ChooseChoiceIndex(pick);
                Continue(story);
            }
            story.Sync(state);
            Play(story, knot);
            Assert.That(story.Ink.currentChoices.Count, Is.EqualTo(2), "And again after you've given each one.");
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
