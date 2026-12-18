using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using Starflare.Game;
using Starflare.State;

namespace Starflare.Tests
{
    /// <summary>
    /// The phone's Items (Mike, 2026-12-18): the story's one list of what you carry, its words in
    /// items.ink and its catalogue agree; reading it never moves the story on; an old save keeps
    /// what it had; and each item's button shows only when it should.
    /// </summary>
    public class ItemsTests
    {
        static string _json;

        [OneTimeSetUp]
        public void CompileTheStory() => _json = StoryContractTests.CompileTheGamesStory();

        static StoryBridge NewStory() => new StoryBridge(_json, null, new PlayerState());

        [Test]
        public void TheStorysList_IsTheContracts_AndEachItemHasANameAndWords()
        {
            var story = NewStory();
            Assert.That(story.Ink.listDefinitions.TryListGetDefinition(StoryContract.Carrying, out var list), Is.True);
            Assert.That(list.items.Select(i => i.Key.itemName), Is.EquivalentTo(StoryContract.Items.All));
            foreach (string id in StoryContract.Items.All)
            {
                Assert.That(ItemCatalog.Has(id), Is.True, $"{id} has no entry in ItemCatalog.");
                Assert.That(ItemCatalog.Of(id).Name, Is.Not.Empty);
                Assert.That(story.Ink.HasFunction(StoryContract.AboutFunction(id)), Is.True, $"items.ink has no words for {id}.");
            }
        }

        [Test]
        public void EachItem_SaysWhereItCameFrom_AndReadingItLeavesTheStoryAlone_AtEveryCheckpoint()
        {
            foreach (var checkpoint in Checkpoints.All)
            {
                var state = new PlayerState();
                var story = new StoryBridge(_json, null, state);
                checkpoint.Apply(state, story);
                string before = story.SaveJson();
                foreach (string id in StoryContract.Items.All)
                {
                    var (from, about) = story.AboutItem(id);
                    Assert.That(from, Does.StartWith("From ").Or.StartWith("Bought "), $"{id} at {checkpoint.Name}");
                    Assert.That(about, Is.Not.Empty, $"{id} at {checkpoint.Name}");
                }
                Assert.That(story.SaveJson(), Is.EqualTo(before), $"An item's words changed the story at {checkpoint.Name}.");
            }
        }

        [Test]
        public void GivingAndTaking_AndASaveKeepsThem()
        {
            var story = NewStory();
            Assert.That(story.Carried(), Is.Empty);
            story.SetHas(StoryContract.Items.BowlingShoes);
            story.SetHas(StoryContract.Items.CouponBox);
            Assert.That(story.Carried(), Is.EqualTo(new[] { StoryContract.Items.CouponBox, StoryContract.Items.BowlingShoes }));

            var loaded = new StoryBridge(_json, story.SaveJson(), new PlayerState());
            Assert.That(loaded.Carried(), Is.EqualTo(story.Carried()));
            loaded.SetHas(StoryContract.Items.CouponBox, false);
            Assert.That(loaded.Has(StoryContract.Items.CouponBox), Is.False);
            Assert.Throws<System.ArgumentException>(() => loaded.Has("coupon"));
        }

        [TestCase("\"carrying_coupons\":true,", StoryContract.Items.CouponBox)]
        [TestCase("\"has_envelope\":true,", StoryContract.Items.RaffyEnvelope)]
        [TestCase("\"has_drive\":true,\"has_envelope\":false,", StoryContract.Items.RaffyDrive)]
        [TestCase("\"owns_ball\":\"^urethane\",", StoryContract.Items.UrethaneBall)]
        [TestCase("\"owns_ball\":\"^reactive\",\"owns_shoes\":false,", StoryContract.Items.ReactiveBall)]
        [TestCase("\"owns_shoes\":true,\"owns_ball\":\"^\",", StoryContract.Items.BowlingShoes)]
        public void ASaveFromBeforeItems_KeepsWhatYouHad(string flags, string item)
        {
            string old = Regex.Replace(NewStory().SaveJson(), "\"variablesState\"\\s*:\\s*\\{", m => m.Value + flags + "\"checked_in\":true");
            old = Regex.Replace(old, "(\"checked_in\":true)(\")", "$1,$2");
            var loaded = new StoryBridge(_json, old, new PlayerState());
            Assert.That(loaded.Flag(StoryContract.CheckedIn), Is.True, "The old save should load.");
            Assert.That(loaded.Carried(), Is.EqualTo(new[] { item }));
        }

        [Test]
        public void TheEnvelope_OpensAnywhere_Once()
        {
            var story = NewStory();
            story.SetHas(StoryContract.Items.RaffyEnvelope);
            Assert.That(ItemBook.Build(story, "lanes_counter").Single().Action, Is.EqualTo("Open it"));
            story.Set(StoryContract.OpenedEnvelope, true);
            var opened = ItemBook.Build(story, SlackWaterMotel.Room).Single();
            Assert.That(opened.Action, Is.Null);
            Assert.That(opened.About, Does.Contain("Two thousand in cash"));
            Assert.That(opened.From, Is.EqualTo("From Raffy, at Millstone Lanes"));
        }

        /// <summary>The close-up stays up through every line about what's inside (Mike, 2026-12-18); an insert lasts one line.</summary>
        [Test]
        public void OpeningTheEnvelope_KeepsThePictureUp_WhileItSaysWhatsInside()
        {
            var story = NewStory();
            story.SetHas(StoryContract.Items.RaffyEnvelope);
            story.Ink.ChoosePathString(StoryContract.Knots.OpenEnvelope);
            var shown = new System.Collections.Generic.List<string>();
            while (story.Ink.canContinue)
            {
                string line = story.Ink.Continue().Trim();
                if (story.Ink.currentTags.Contains("insert: raffy_envelope_open")) shown.Add(line);
            }
            Assert.That(shown, Is.EqualTo(new[]
            {
                "A couple hundreds, fifties and some twenties, under a rubber band.",
                "You count twice. Two thousand even.",
                "Under the cash, a small black thumb drive. No label.",
            }));
        }

        [Test]
        public void TheDrive_PlugsInInYourRoom_AndSaysSoElsewhere()
        {
            var story = NewStory();
            story.SetHas(StoryContract.Items.RaffyDrive);
            Assert.That(ItemBook.Build(story, SlackWaterMotel.Room).Single().Action, Is.EqualTo("Plug it in"));
            var away = ItemBook.Build(story, "motel_lot").Single();
            Assert.That(away.Action, Is.Null);
            Assert.That(away.About, Does.Contain("There's one in your room."));

            story.Set(StoryContract.DrivePluggedIn, true);
            foreach (string view in new[] { SlackWaterMotel.Room, "motel_lot" })
            {
                var after = ItemBook.Build(story, view).Single();
                Assert.That(after.Action, Is.Null);
                Assert.That(after.About, Does.Contain("REVARIS").And.Not.Contain("computer"));
            }
        }
    }
}
