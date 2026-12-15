using System.Linq;
using NUnit.Framework;
using Starflare.Game;
using Starflare.State;

namespace Starflare.Tests
{
    /// <summary>
    /// A stool at Kasia's bar (Mike, 2026-12-14): she comes over and talks. Like Dot's desk, the
    /// questions you haven't asked yet, each gone once asked and back when she has something new;
    /// what the regulars are saying, and getting up, are always there.
    /// </summary>
    public class KasiaStoolTests
    {
        static string _json;

        [OneTimeSetUp]
        public void CompileTheStory() => _json = StoryContractTests.CompileTheGamesStory();

        static StoryBridge OnTheStool(System.Action<StoryBridge> setUp = null)
        {
            var state = new PlayerState();
            var story = new StoryBridge(_json, null, state);
            story.Sync(state);
            story.SetMet(StoryContract.People.Kasia);
            setUp?.Invoke(story);
            story.Ink.ChoosePathString(StoryContract.Knots.Stool);
            Continue(story);
            return story;
        }

        static string[] Choices(StoryBridge story) => story.Ink.currentChoices.Select(c => c.text).ToArray();

        static string Ask(StoryBridge story, string startsWith)
        {
            int i = story.Ink.currentChoices.FindIndex(c => c.text.StartsWith(startsWith));
            Assert.That(i, Is.GreaterThanOrEqualTo(0), $"No choice starting '{startsWith}' in: {string.Join(" / ", Choices(story))}");
            story.Ink.ChooseChoiceIndex(i);
            return Continue(story);
        }

        static string Continue(StoryBridge story)
        {
            var text = new System.Text.StringBuilder();
            while (story.Ink.canContinue) text.Append(story.Ink.Continue());
            return text.ToString();
        }

        [Test]
        public void AtFirst_YouCanAskHowTheTapStarted_AndWhatTheRegularsSay()
        {
            var story = OnTheStool();
            Assert.That(Choices(story), Is.EqualTo(new[]
                { "Ask how the Tap got started.", "Ask about the pull tabs.", "Ask what the regulars are saying.", "Get up from the stool." }));
        }

        [Test]
        public void AQuestion_IsGoneOnceAsked()
        {
            var story = OnTheStool();
            Assert.That(Ask(story, "Ask how the Tap got started"), Does.Contain("called it the Tap"));
            Assert.That(Choices(story), Has.None.StartsWith("Ask how the Tap"));
            Assert.That(Ask(story, "Ask what the regulars"), Does.StartWith("KASIA:").Or.Contain("KASIA"));
            Assert.That(Choices(story), Has.Some.StartsWith("Ask what the regulars"), "the regulars always have something");
        }

        /// <summary>
        /// The coupons (A1.3; Mike, 2026-12-15): she asks once as you walk in. Say no and the
        /// errand is on her stool until you take the box; once you've met Juan it's gone.
        /// </summary>
        [Test]
        public void TheErrand_SayNo_AndItWaitsOnTheStool()
        {
            var state = new PlayerState();
            var story = new StoryBridge(_json, null, state);
            Checkpoints.NightOneDone.Apply(state, story);
            Assert.That(KasiasTap.OffersTheCoupons(story, state.Clock), Is.True, "the day after night one");
            story.Ink.ChoosePathString(StoryContract.Knots.CouponJob);
            Assert.That(Continue(story), Does.Contain("get to know the town"));
            Ask(story, "Tell her you came to play");
            Assert.That(story.Flag(StoryContract.CarryingCoupons), Is.False);
            Assert.That(KasiasTap.OffersTheCoupons(story, state.Clock), Is.False, "she asks only once");

            story.Ink.ChoosePathString(StoryContract.Knots.Stool);
            Continue(story);
            Assert.That(Ask(story, "Ask about the errand"), Does.Contain("still yours"));
            Assert.That(Ask(story, "Ask what the errand is"), Does.Contain("Millstone Lanes"));
            Ask(story, "Tuck the box under your arm");
            Assert.That(story.Flag(StoryContract.CarryingCoupons), Is.True);

            story.Ink.ChoosePathString(StoryContract.Knots.Stool);
            Continue(story);
            Assert.That(Choices(story), Has.None.StartsWith("Ask about the errand"), "you've got the box");
        }

        [Test]
        public void TheErrand_NotOnTheStool_BeforeSheAsks_OrOnceYouveMetJuan()
        {
            Assert.That(Choices(OnTheStool()), Has.None.StartsWith("Ask about the errand"));
            var story = OnTheStool(s =>
            {
                s.Set(StoryContract.OfferedCoupons, true);
                s.SetMet(StoryContract.People.Juan);
            });
            Assert.That(Choices(story), Has.None.StartsWith("Ask about the errand"));
        }

        /// <summary>She never discusses the back room before she's let you through (kasia.md).</summary>
        [Test]
        public void TheBackRoom_SignAndRosa_OnlyOnceItsOpen()
        {
            var story = OnTheStool();
            Assert.That(Choices(story), Has.None.StartsWith("Ask about the old sign"));
            Assert.That(Choices(story), Has.None.StartsWith("Ask about Rosa"));

            story = OnTheStool(s => s.Set(StoryContract.BackRoomOpen, true));
            Assert.That(Ask(story, "Ask about the old sign"), Does.Contain("voted no on table games"));
            Assert.That(Ask(story, "Ask about Rosa"), Does.Contain("union"));
        }

        [Test]
        public void Juan_OnceYouveMetHim_GetsHerSettledLine()
        {
            var story = OnTheStool(s => s.SetMet(StoryContract.People.Juan));
            Assert.That(Ask(story, "Ask about Juan"), Does.Contain("owes me for the coupons"));
        }

        [Test]
        public void YourPage_WhileYouOweHer()
        {
            Assert.That(Choices(OnTheStool()), Has.None.StartsWith("Ask about your page"));
            var story = OnTheStool(s => s.Set(StoryContract.Book, 30));
            string said = Ask(story, "Ask about your page");
            Assert.That(said, Does.Contain("The book never forgets"));
            Assert.That(said, Does.Not.Contain("vig"));
        }

        /// <summary>
        /// Her pull tabs: how a box works the first time; then the question's back each time a
        /// hundred's been cashed, and she's crossed it off the card.
        /// </summary>
        [Test]
        public void ThePullTabs_AndEachHundredCrossedOff()
        {
            var story = OnTheStool();
            string said = Ask(story, "Ask about the pull tabs");
            Assert.That(said, Does.Contain("prize card"));
            Assert.That(Choices(story), Has.None.StartsWith("Ask about the pull tabs"));

            story = OnTheStool(s =>
            {
                s.Set(StoryContract.TabsTopCashed, 1);
                s.Ink.variablesState["kasia_heard_tabs"] = 1;
            });
            Assert.That(Ask(story, "Ask about the pull tabs"), Does.Contain("crossed it off"));
            Assert.That(Choices(story), Has.None.StartsWith("Ask about the pull tabs"));
        }

        [Test]
        public void GettingUp_EndsTheScene()
        {
            var story = OnTheStool();
            Ask(story, "Get up from the stool");
            Assert.That(story.Ink.currentChoices, Is.Empty);
            Assert.That(story.Ink.canContinue, Is.False);
        }
    }
}
