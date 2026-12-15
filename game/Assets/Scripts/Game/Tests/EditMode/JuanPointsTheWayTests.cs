using NUnit.Framework;
using Starflare.Game;
using Starflare.State;

namespace Starflare.Tests
{
    /// <summary>
    /// Juan points the way (Mike, 2026-12-15): on the coupons night he sends you back to Kasia,
    /// hinting at her back room without naming it; the Starflare waits until he comes over after
    /// the wedding, when you can go, and Bridgehead opens with his word.
    /// </summary>
    public class JuanPointsTheWayTests
    {
        static string _json;

        [OneTimeSetUp]
        public void CompileTheStory() => _json = StoryContractTests.CompileTheGamesStory();

        static (PlayerState state, StoryBridge story) At(Checkpoint checkpoint)
        {
            var state = new PlayerState();
            var story = new StoryBridge(_json, null, state);
            checkpoint.Apply(state, story);
            return (state, story);
        }

        /// <summary>Plays a knot, taking the first choice each time, and returns everything said.</summary>
        static string Play(StoryBridge story, string knot, int choices = 2)
        {
            story.Ink.ChoosePathString(knot);
            var text = new System.Text.StringBuilder();
            for (int i = 0; ; i++)
            {
                while (story.Ink.canContinue) text.Append(story.Ink.Continue());
                if (story.Ink.currentChoices.Count == 0 || i >= choices) break;
                story.Ink.ChooseChoiceIndex(0);
            }
            return text.ToString();
        }

        [Test]
        public void TheCouponsNight_SendsYouBackToKasia_AndSaysNothingOfTheStarflare()
        {
            var (_, story) = At(Checkpoints.CarryingCoupons);
            string said = Play(story, StoryContract.Knots.Coupons);
            Assert.That(said, Does.Contain("Tell her the box made it"));
            Assert.That(said, Does.Not.Contain("Starflare"));
            Assert.That(story.Flag(StoryContract.JuanToldFlare), Is.False);
        }

        [Test]
        public void BeforeTheWedding_JuanComingOver_SaysNothingOfTheStarflare()
        {
            var (_, story) = At(Checkpoints.JuanHasTheBox);
            Assert.That(Play(story, StoryContract.Knots.Juan, choices: 0), Does.Not.Contain("Starflare"));
            Assert.That(story.Flag(StoryContract.JuanToldFlare), Is.False);
        }

        [Test]
        public void AfterTheWedding_JuanTellsYouOfTheStarflare_AndBridgeheadOpens()
        {
            var (_, story) = At(Checkpoints.WorkedTheWedding);
            Assert.That(Bridgehead.OnMapFor(story), Is.False, "the wedding alone doesn't open it");

            Assert.That(Play(story, StoryContract.Knots.Juan, choices: 0), Does.Contain("Starflare"));
            Assert.That(Bridgehead.OnMapFor(story), Is.True);
            Assert.That(Play(story, StoryContract.Knots.Juan, choices: 0), Does.Not.Contain("Starflare"), "he tells you once");
        }
    }
}
