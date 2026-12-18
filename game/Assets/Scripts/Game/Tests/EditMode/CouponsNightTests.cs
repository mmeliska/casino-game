using System.Text;
using NUnit.Framework;
using Starflare.Game;
using Starflare.State;

namespace Starflare.Tests
{
    /// <summary>
    /// The coupons night at the desk, against the real story (Mike, 2026-12-03): carrying
    /// Kasia's box, the clerk sends you out to Juan and says to come back to the counter after,
    /// instead of asking what they can do for you.
    /// </summary>
    public sealed class CouponsNightTests
    {
        static string _json;

        [OneTimeSetUp]
        public void CompileTheStory() => _json = StoryContractTests.CompileTheGamesStory();

        [TestCase(StoryContract.Knots.DeskJeff)]
        [TestCase(StoryContract.Knots.DeskKristi)]
        public void CarryingTheBox_TheClerkSendsYouToJuan(string knot)
        {
            string lines = Play(knot, coupons: true);
            Assert.That(lines, Does.Contain("Juan"));
            Assert.That(lines, Does.Contain("come back to the counter").Or.Contain("come on back to the counter"));
            Assert.That(lines, Does.Not.Contain("What can I do for you?"));
        }

        [TestCase(StoryContract.Knots.DeskJeff)]
        [TestCase(StoryContract.Knots.DeskKristi)]
        public void WithoutTheBox_TheClerkAsks(string knot) =>
            Assert.That(Play(knot, coupons: false), Does.Contain("What can I do for you?"));

        static string Play(string knot, bool coupons)
        {
            var state = new PlayerState();
            var story = new StoryBridge(_json, null, state);
            story.SetHas(StoryContract.Items.CouponBox, coupons);
            story.Sync(state);
            story.Ink.ChoosePathString(knot);
            var text = new StringBuilder();
            while (story.Ink.canContinue) text.Append(story.Ink.Continue());
            Assert.That(story.Ink.currentChoices.Count, Is.EqualTo(0));
            return text.ToString();
        }
    }
}
