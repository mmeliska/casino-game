using System.Linq;
using NUnit.Framework;
using Starflare.Game;
using Starflare.State;

namespace Starflare.Tests
{
    /// <summary>
    /// What you can ask Dot at her desk (Mike, 2026-12-14): the questions you haven't asked yet, the
    /// rocket across the river among them if you didn't ask at check-in, and the places and
    /// happenings you've come across since. A question leaves the list once asked and comes back
    /// when she has something new to say; each brings you back to the desk.
    /// </summary>
    public class DotDeskTests
    {
        static string _json;

        [OneTimeSetUp]
        public void CompileTheStory() => _json = StoryContractTests.CompileTheGamesStory();

        /// <summary>Checked in, past night one, standing at the desk.</summary>
        static StoryBridge AtTheDesk(System.Action<StoryBridge> setUp = null)
        {
            var state = new PlayerState();
            var story = new StoryBridge(_json, null, state);
            story.Sync(state);
            story.Set(StoryContract.CheckedIn, true);
            story.SetMet(StoryContract.People.Dot);
            setUp?.Invoke(story);
            story.Ink.ChoosePathString(StoryContract.Knots.Office);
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
        public void TheRocket_IfYouTippedAtCheckIn_IsThereToAsk_ThenGone()
        {
            var story = AtTheDesk(s => s.Set("told_dot", "twenty"));
            Assert.That(Ask(story, "Ask about the neon rocket"), Does.Contain("over the water"));
            Assert.That(Choices(story), Has.None.StartsWith("Ask about the neon rocket"), "asked, so it's gone");
            Assert.That(Choices(story), Has.Some.StartsWith("Lean on the desk"));
        }

        [Test]
        public void TheRocket_AskedAtCheckIn_IsntOnTheList()
        {
            var story = AtTheDesk(s => s.Set("told_dot", "rocket"));
            Assert.That(Choices(story), Has.None.StartsWith("Ask about the neon rocket"));
        }

        /// <summary>Once you've been over, the rocket's back: she won't talk about it, she hasn't crossed in years.</summary>
        [Test]
        public void TheRocket_ComesBackAfterTheFlare_AndSheChangesTheSubject()
        {
            var story = AtTheDesk(s => s.Set("told_dot", "rocket"));
            story.Set(StoryContract.FlareVisits, 1);
            story.Ink.ChoosePathString(StoryContract.Knots.Office);
            Continue(story);
            string said = Ask(story, "Ask about the neon rocket");
            Assert.That(said, Does.Contain("haven't crossed"));
            Assert.That(said, Does.Not.Contain("Gus"));
            Assert.That(Choices(story), Has.None.StartsWith("Ask about the neon rocket"));
        }

        [Test]
        public void Places_ShowOnceYouKnowThem()
        {
            var story = AtTheDesk();
            Assert.That(Choices(story), Has.None.StartsWith("Ask about Kasia's"));
            Assert.That(Choices(story), Has.None.StartsWith("Ask about Millstone"));
            Assert.That(Choices(story), Has.None.StartsWith("Ask about the Long Bridge"));

            story = AtTheDesk(s =>
            {
                s.SetMet(StoryContract.People.Kasia);
                s.SetMet(StoryContract.People.Juan);
                s.SetMet(StoryContract.People.Mitch);
            });
            Assert.That(Ask(story, "Ask about Kasia's Tap"), Does.Contain("good people"));
            Assert.That(Ask(story, "Ask about Millstone Lanes"), Does.Contain("bowled Tuesdays"));
            Assert.That(Ask(story, "Ask about the Long Bridge"), Does.Contain("before dawn"));
            Assert.That(Ask(story, "Ask about the neon rocket"), Does.Contain("over the water"));
            Assert.That(Choices(story), Is.EqualTo(new[]
                    { "Ask what's worth doing around here.", "Lean on the desk and ask what's new.", "Head back out to the lot." }),
                "everything asked");
        }

        /// <summary>
        /// Dot is the hint person (Mike, 2026-12-15): asking what's worth doing points at the next
        /// step of the story, and the question's always there once you've met Kasia.
        /// </summary>
        [TestCase("day two", "always short a pair of hands")]
        [TestCase("said no to the errand", "had an errand for you")]
        [TestCase("carrying the coupons", "walk itself to the Lanes")]
        [TestCase("Juan has the box", "asking after you")]
        [TestCase("shift booked", "shift at Kasia's")]
        [TestCase("wedding booked", "working the wedding")]
        [TestCase("wedding over", "by the Lanes")]
        [TestCase("Juan told you of the Flare", "stop at Bridgehead")]
        [TestCase("met Mitch", "hon")]
        public void WhatsWorthDoing_PointsAtTheNextStep(string where, string hint)
        {
            var story = AtTheDesk(s =>
            {
                s.SetMet(StoryContract.People.Kasia);
                int step = System.Array.IndexOf(new[] { "day two", "said no to the errand", "carrying the coupons", "Juan has the box",
                    "shift booked", "wedding booked", "wedding over", "Juan told you of the Flare", "met Mitch" }, where);
                s.Set(StoryContract.Day, 2);
                if (step == 1) s.Set(StoryContract.OfferedCoupons, true);
                if (step == 2) s.SetHas(StoryContract.Items.CouponBox);
                if (step >= 3) s.SetMet(StoryContract.People.Juan);
                if (step == 4) s.Set(StoryContract.BarBackDay, 3);
                if (step >= 5) { s.Set(StoryContract.DidBarBack, true); s.Set(StoryContract.BackRoomOpen, true); s.Set(StoryContract.WeddingDay, 6); }
                if (step >= 6) s.Set(StoryContract.WeddingOver, true);
                if (step >= 7) s.Set(StoryContract.JuanToldFlare, true);
                if (step >= 8) s.SetMet(StoryContract.People.Mitch);
            });
            Assert.That(Ask(story, "Ask what's worth doing"), Does.Contain(hint));
            Assert.That(Choices(story), Has.Some.StartsWith("Ask what's worth doing"), "it stays");
        }

        /// <summary>
        /// Night one, Kasia has nothing for you yet (she asks from day two), so Dot sends you to
        /// bed rather than to a job (Mike, 2026-12-22, #26).
        /// </summary>
        [Test]
        public void WhatsWorthDoing_NightOne_SendsYouToBed()
        {
            var story = AtTheDesk(s =>
            {
                s.SetMet(StoryContract.People.Kasia);
                s.Set(StoryContract.Day, 1);
            });
            string hint = Ask(story, "Ask what's worth doing");
            Assert.That(hint, Does.Contain("Get some sleep"));
            Assert.That(hint, Does.Not.Contain("short a pair of hands"));
        }

        [Test]
        public void WhatsWorthDoing_NotBeforeYouveMetKasia()
        {
            Assert.That(Choices(AtTheDesk()), Has.None.StartsWith("Ask what's worth doing"));
        }

        /// <summary>Owing Kasia is news: asked before, the question's back, and she says don't make her ask twice.</summary>
        [Test]
        public void Kasia_WhenYouOweHer_TheQuestionsBack()
        {
            var story = AtTheDesk(s => s.SetMet(StoryContract.People.Kasia));
            Ask(story, "Ask about Kasia's Tap");
            Assert.That(Choices(story), Has.None.StartsWith("Ask about Kasia's Tap"));

            story.Set(StoryContract.Book, 20);
            story.Ink.ChoosePathString(StoryContract.Knots.Office);
            Continue(story);
            Assert.That(Ask(story, "Ask about Kasia's Tap"), Does.Contain("ask twice"));
        }

        [Test]
        public void TheWedding_CanBeAskedUntilItsOver()
        {
            var story = AtTheDesk(s =>
            {
                s.SetMet(StoryContract.People.Kasia);
                s.Set(StoryContract.WeddingDay, 6);
            });
            Assert.That(Ask(story, "Ask about the wedding at Kasia's"), Does.Contain("mill foreman's daughter"));

            story = AtTheDesk(s =>
            {
                s.SetMet(StoryContract.People.Kasia);
                s.Set(StoryContract.WeddingDay, 6);
                s.Set(StoryContract.WeddingOver, true);
            });
            Assert.That(Choices(story), Has.None.StartsWith("Ask about the wedding at Kasia's"));
        }

        /// <summary>Kept Raffy's money: she stops warning you about the bridge (dot.md), and the question's back to hear it.</summary>
        [Test]
        public void TheBridge_NoWarning_OnceYouKeptRaffysMoney()
        {
            var story = AtTheDesk(s => s.SetMet(StoryContract.People.Mitch));
            Assert.That(Ask(story, "Ask about the Long Bridge"), Does.Contain("before dawn"));
            Assert.That(Choices(story), Has.None.StartsWith("Ask about the Long Bridge"));

            story.Set(StoryContract.EnvelopeSettled, "kept");
            story.Ink.ChoosePathString(StoryContract.Knots.Office);
            Continue(story);
            string said = Ask(story, "Ask about the Long Bridge");
            Assert.That(said, Does.Not.Contain("before dawn"));
            Assert.That(said, Does.Contain("over the water"));
        }

        /// <summary>The flood (Mike, 2026-12-16): tip her at check-in and it's "a story for another night", yours to ask for from the next day.</summary>
        [Test]
        public void TheFlood_IfYouTipped_IsThereToAskTheNextDay_ThenGone()
        {
            var nightOne = AtTheDesk(s => s.Set("told_dot", "twenty"));
            Assert.That(Choices(nightOne), Has.None.StartsWith("Ask about the flood"), "another night, she said");

            var story = AtTheDesk(s => { s.Set("told_dot", "twenty"); s.Set("day", 2); });
            string said = Ask(story, "Ask about the flood");
            Assert.That(said, Does.Contain("Not till you"));
            Assert.That(Choices(story), Has.None.StartsWith("Ask about the flood"));
        }

        /// <summary>Otherwise the flood comes up through Rosa: the union is why Dot has a soft spot for her.</summary>
        [Test]
        public void TheFlood_IfYouDidntTip_ComesUpOnceYouveMetRosa()
        {
            var before = AtTheDesk(s => { s.Set("told_dot", "shrug"); s.Set("day", 5); });
            Assert.That(Choices(before), Has.None.StartsWith("Ask about the flood"));
            Assert.That(Choices(before), Has.None.StartsWith("Ask if she knows Rosa"));

            var story = AtTheDesk(s => { s.Set("told_dot", "shrug"); s.SetMet(StoryContract.People.Rosa); });
            string said = Ask(story, "Ask if she knows Rosa");
            Assert.That(said, Does.Contain("dockworkers"));
            Assert.That(said, Does.Not.Contain("Not till you"));
            Assert.That(Choices(story), Has.None.StartsWith("Ask if she knows Rosa"));
        }

        /// <summary>The coffee can (Mike, 2026-12-16): walk in without a twenty to your name and she hands yours back. Once.</summary>
        [Test]
        public void TheCoffeeCan_GivesYourTwentyBack_TheFirstTimeYoureShort_Once()
        {
            var state = new PlayerState();
            state.Spend(state.BankrollNow - 5);
            var story = new StoryBridge(_json, null, state);
            story.Sync(state);
            story.Set(StoryContract.CheckedIn, true);
            story.Set("told_dot", "twenty");
            story.Ink.ChoosePathString(StoryContract.Knots.Office);
            Assert.That(Continue(story), Does.Contain("coffee can"));
            Assert.That(state.BankrollNow, Is.EqualTo(25));

            state.Spend(state.BankrollNow - 5);
            story.Sync(state);
            story.Ink.ChoosePathString(StoryContract.Knots.Office);
            Assert.That(Continue(story), Does.Not.Contain("coffee can"));
            Assert.That(state.BankrollNow, Is.EqualTo(5));
        }

        [Test]
        public void TheCoffeeCan_IsOnlyForTippers()
        {
            var state = new PlayerState();
            state.Spend(state.BankrollNow);
            var story = new StoryBridge(_json, null, state);
            story.Sync(state);
            story.Set(StoryContract.CheckedIn, true);
            story.Set("told_dot", "private");
            story.Ink.ChoosePathString(StoryContract.Knots.Office);
            Assert.That(Continue(story), Does.Not.Contain("coffee can"));
            Assert.That(state.BankrollNow, Is.EqualTo(0));
        }
    }
}
