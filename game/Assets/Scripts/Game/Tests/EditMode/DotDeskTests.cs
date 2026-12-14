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
            Assert.That(Choices(story), Is.EqualTo(new[] { "Lean on the desk and ask what's new.", "Head back out to the lot." }),
                "everything asked");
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
            Assert.That(Ask(story, "Ask about Kasia's wedding"), Does.Contain("getting married"));

            story = AtTheDesk(s =>
            {
                s.SetMet(StoryContract.People.Kasia);
                s.Set(StoryContract.WeddingDay, 6);
                s.Set(StoryContract.WeddingOver, true);
            });
            Assert.That(Choices(story), Has.None.StartsWith("Ask about Kasia's wedding"));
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
    }
}
