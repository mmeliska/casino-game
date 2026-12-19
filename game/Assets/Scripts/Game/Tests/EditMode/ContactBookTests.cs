using System.Linq;
using NUnit.Framework;
using Starflare.Game;
using Starflare.Phone;
using Starflare.State;

namespace Starflare.Tests
{
    /// <summary>What the phone's Contacts is handed (Mike, 2026-12-18).</summary>
    public class ContactBookTests
    {
        static string _json;

        [OneTimeSetUp]
        public void CompileTheStory() => _json = StoryContractTests.CompileTheGamesStory();

        static string PlaceName(string id) => id switch
        {
            KasiasTap.PlaceId => "Kasia's Tap",
            MillstoneLanes.PlaceId => "Millstone Lanes",
            SlackWaterMotel.PlaceId => "Slack Water Motel",
            _ => "",
        };

        static Conversation Talk(int stamp, string place, string who, string said)
        {
            var talk = new Conversation { Stamp = stamp, Place = place, Knot = "x" };
            talk.People.Add(who);
            talk.Lines.Add(SaidLine.Said(who.ToUpperInvariant(), said));
            return talk;
        }

        [Test]
        public void OnlyThePeopleYouveMet_InAlphabeticalOrder()
        {
            var story = new StoryBridge(_json, null, new PlayerState());
            story.SetMet(StoryContract.People.Kasia);
            story.SetMet(StoryContract.People.Dot);
            story.SetMet(StoryContract.People.Juan);

            var contacts = ContactBook.Build(story, new ConversationLog(), new Inbox(), PlaceName, _ => null);

            Assert.That(contacts.Select(c => c.Name), Is.EqualTo(new[] { "Dot", "Juan", "Kasia" }));
            var kasia = contacts[2];
            Assert.That(kasia.Id, Is.EqualTo("kasia"));
            Assert.That(kasia.Where, Is.EqualTo("Kasia's Tap"), "contacts.ink's place, by its name");
            Assert.That(kasia.About, Is.Not.Empty);
            Assert.That(kasia.Talks, Is.Empty);
        }

        [Test]
        public void EachPersonsTalks_ComeNewestFirst_WithWhenAndWhere()
        {
            var story = new StoryBridge(_json, null, new PlayerState());
            story.SetMet(StoryContract.People.Kasia);
            story.SetMet(StoryContract.People.Juan);
            var log = new ConversationLog();
            int evening = 2 * GameClock.MinutesPerDay + 21 * 60 + 40;
            log.Add(Talk(evening - 60, KasiasTap.PlaceId, "kasia", "First."));
            log.Add(Talk(evening - 30, MillstoneLanes.PlaceId, "juan", "Is that box from Kasia's?"));
            log.Add(Talk(evening, KasiasTap.PlaceId, "kasia", "Second."));

            var kasia = ContactBook.Build(story, log, new Inbox(), PlaceName, _ => null).Single(c => c.Id == "kasia");

            Assert.That(kasia.Talks.Select(t => t.Lines[0].Text), Is.EqualTo(new[] { "Second.", "First." }));
            Assert.That(kasia.Talks[0].When, Is.EqualTo($"{new GameClock { Day = 2 }.DateLabel} · 9:40 PM"));
            Assert.That(kasia.Talks[0].Where, Is.EqualTo("Kasia's Tap"));
            Assert.That(kasia.Talks[0].Lines[0].Speaker, Is.EqualTo("KASIA"));
            Assert.That(kasia.Talks[0].Lines[0].Kind, Is.EqualTo(LineKind.Said));
        }

        [Test]
        public void APlaceThatIsntBuilt_ShowsNoPlace()
        {
            var story = new StoryBridge(_json, null, new PlayerState());
            story.SetMet(StoryContract.People.Gus);
            var gus = ContactBook.Build(story, new ConversationLog(), new Inbox(), PlaceName, _ => null).Single();
            Assert.That(gus.Where, Is.Empty, "this test's places have no Flare");
        }

        [Test]
        public void TheFace_IsCutFromTheirNeutralPose()
        {
            var story = new StoryBridge(_json, null, new PlayerState());
            story.SetMet(StoryContract.People.Dot);
            string asked = null;
            ContactBook.Build(story, new ConversationLog(), new Inbox(), PlaceName, tag => { asked = tag; return null; });
            Assert.That(asked, Is.EqualTo("dot_neutral"));
        }
    }
}
