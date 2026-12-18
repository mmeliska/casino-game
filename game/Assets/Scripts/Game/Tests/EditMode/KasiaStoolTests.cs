using System.Linq;
using NUnit.Framework;
using Starflare.Game;
using Starflare.State;

namespace Starflare.Tests
{
    /// <summary>
    /// A stool at Kasia's bar (Mike, 2026-12-14): she comes over and talks. Like Dot's desk, the
    /// questions you haven't asked yet, each gone once asked and back when she has something new;
    /// the poker machines, the pull tabs, the book, what the regulars are saying, and getting up
    /// are always there (Mike, 2026-12-16).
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
                { "Ask how the Tap got started.", "Ask about the poker machines.", "Ask about the pull tabs.", "Ask about the book.", "Ask what the regulars are saying.", "Nurse a beer.", "Get up from the stool." }));
        }

        /// <summary>"Nurse a beer" is on her stool (Mike, 2026-12-17): it ends the scene with the flag the Tap reads.</summary>
        [Test]
        public void NursingABeer_EndsTheScene_ForTheTapToPassTheTime()
        {
            var story = OnTheStool();
            Assert.That(story.Flag(StoryContract.NursingBeer), Is.False);
            Ask(story, "Nurse a beer");
            Assert.That(story.Flag(StoryContract.NursingBeer), Is.True);
            Assert.That(story.Ink.currentChoices, Is.Empty, "the scene's over");
        }

        /// <summary>Getting up is the stool's way out: tagged for the back button (Mike, 2026-12-15).</summary>
        [Test]
        public void GettingUp_IsTaggedAsTheWayOut()
        {
            var story = OnTheStool();
            var getUp = story.Ink.currentChoices.Find(c => c.text == "Get up from the stool.");
            Assert.That(getUp, Is.Not.Null);
            Assert.That(getUp.tags, Does.Contain(StoryPlayer.BackTag));
            Assert.That(story.Ink.currentChoices.FindAll(c => c.tags != null && c.tags.Contains(StoryPlayer.BackTag)).Count, Is.EqualTo(1));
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

        /// <summary>
        /// Her book is one question (Mike, 2026-12-15): off it, "Ask about the book" says how it
        /// works, as often as you ask (or, broke, offers to put you on it); on it, "Ask about your
        /// page", which settles up when you've the cash.
        /// </summary>
        [Test]
        public void TheBook_OffIt_SheSaysHowItWorks_EveryTimeYouAsk()
        {
            var story = OnTheStool();
            Assert.That(Choices(story), Has.None.StartsWith("Ask about your page"));
            Assert.That(Ask(story, "Ask about the book"), Does.Contain("cleans you out"));
            Assert.That(Ask(story, "Ask about the book"), Does.Contain("cleans you out"), "still there");
        }

        /// <summary>The poker machines are always there to ask about (Mike, 2026-12-16).</summary>
        [Test]
        public void ThePokerMachines_SheExplainsThem_EveryTimeYouAsk()
        {
            var story = OnTheStool();
            Assert.That(Ask(story, "Ask about the poker machines"), Does.Contain("jacks or better"));
            Assert.That(Ask(story, "Ask about the poker machines"), Does.Contain("jacks or better"), "still there");
        }

        /// <summary>
        /// The pull tabs are always there (Mike, 2026-12-16): how a box works, or, once a hundred's
        /// been cashed since you last asked, that news, then how a box works again.
        /// </summary>
        [Test]
        public void ThePullTabs_AlwaysThere_WithTheHundredsNewsWhenThereIsSome()
        {
            var story = OnTheStool();
            Assert.That(Ask(story, "Ask about the pull tabs"), Does.Contain("comes sealed").And.Contain("Keep the Lights On"));
            Assert.That(Ask(story, "Ask about the pull tabs"), Does.Contain("comes sealed"), "still there");

            story.Set("tabs_top_cashed", 1);
            Assert.That(Ask(story, "Ask about the pull tabs"), Does.Contain("The hundred came out"));
            Assert.That(Ask(story, "Ask about the pull tabs"), Does.Contain("comes sealed"), "heard the news");
        }

        [Test]
        public void TheBook_Broke_SheOffersToPutYouOnIt()
        {
            var story = OnTheStool(s => { s.Set(StoryContract.Broke, true); s.Set("kasia_heard_book", 1); });
            Assert.That(Ask(story, "Ask about the book"), Does.Contain("put you on the book"));
        }

        /// <summary>
        /// Just borrowed or just paid back (Mike, 2026-12-15): the stool's choices follow the money
        /// at once. Just borrowed, your page is there to pay straight back; just paid, the book's
        /// there to borrow from again.
        /// </summary>
        [Test]
        public void JustBorrowed_ThenJustPaidBack_TheChoicesFollowTheMoney()
        {
            var state = new PlayerState();
            var story = new StoryBridge(_json, null, state);
            state.Spend(state.BankrollNow);
            story.Sync(state);
            story.SetMet(StoryContract.People.Kasia);
            story.Set(StoryContract.Broke, true);
            story.Ink.ChoosePathString(StoryContract.Knots.Stool);
            Continue(story);

            Assert.That(Ask(story, "Ask about the book"), Does.Contain("put you on the book"));
            Ask(story, "Put it on the book");
            Assert.That((story.Int(StoryContract.Bankroll), story.Int(StoryContract.Book)), Is.EqualTo((50, 50)), "the story's copy follows");
            Assert.That(Choices(story), Has.None.StartsWith("Ask about the book"));
            // Changed your mind: the page is there, and you can pay it straight back.
            Assert.That(Ask(story, "Ask about your page"), Does.Contain("Changed your mind"));
            Assert.That(Choices(story), Has.Some.StartsWith("Settle your debt"));
            Ask(story, "Tell her you'll pay it tomorrow");

            // Next time you sit down, with the cash still on you: your page, and paying it off.
            story.Set(StoryContract.Broke, false);
            story.Ink.ChoosePathString(StoryContract.Knots.Stool);
            Continue(story);
            Assert.That(Ask(story, "Ask about your page"), Does.Contain("You've got cash again"));
            Assert.That(Ask(story, "Settle your debt"), Does.Contain("even"));
            Assert.That(state.KasiasBook, Is.EqualTo(0));
            Assert.That((story.Int(StoryContract.Bankroll), story.Int(StoryContract.Book)), Is.EqualTo((0, 0)));
            Assert.That(Choices(story), Has.None.StartsWith("Ask about your page"), "paid off");

            // Changed your mind again: the book's there to borrow from straight away.
            Assert.That(Ask(story, "Ask about the book"), Does.Contain("Need it again already"));
            Ask(story, "Put it on the book");
            Assert.That((story.Int(StoryContract.Bankroll), story.Int(StoryContract.Book)), Is.EqualTo((50, 50)));

            // Another day, flush with nothing owed: the book's still there to ask about (Mike, 2026-12-16).
            state.Repay(50);
            state.Earn(100);
            story.Sync(state);
            story.Ink.ChoosePathString(StoryContract.Knots.Stool);
            Continue(story);
            Assert.That(Ask(story, "Ask about the book"), Does.Contain("cleans you out"));
        }

        [Test]
        public void YourPage_WhileYouOweHer_AndSettlingItThereWhenYouCan()
        {
            var story = OnTheStool(s => s.Set(StoryContract.Book, 5000));
            Assert.That(Choices(story), Has.None.StartsWith("Ask about the book"));
            string said = Ask(story, "Ask about your page");
            Assert.That(said, Does.Contain("The book never forgets"));
            Assert.That(said, Does.Not.Contain("vig"));
            Assert.That(Choices(story), Has.Some.StartsWith("Ask about your page"), "it stays while you owe her");

            story = OnTheStool(s => s.Set(StoryContract.Book, 30));
            Assert.That(Ask(story, "Ask about your page"), Does.Contain("You've got cash again"));
            Assert.That(Choices(story), Has.Some.StartsWith("Settle your debt"));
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
