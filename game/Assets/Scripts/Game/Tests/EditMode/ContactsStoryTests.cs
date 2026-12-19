using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using Starflare.Game;
using Starflare.State;

namespace Starflare.Tests
{
    /// <summary>
    /// contacts.ink (Mike, 2026-12-18): everyone a scene can introduce you to has an about_&lt;id&gt;
    /// function, it says where they're found by a real place id, and opening the phone never moves
    /// the story on.
    /// </summary>
    public class ContactsStoryTests
    {
        const string StoryDir = "Assets/Resources/Story";

        /// <summary>The places built so far, by id; a new place joins this list.</summary>
        static readonly string[] PlaceIds =
        {
            SlackWaterMotel.PlaceId, KasiasTap.PlaceId, MillstoneLanes.PlaceId, Bridgehead.PlaceId, TheFlare.PlaceId,
        };

        static string _json;

        [OneTimeSetUp]
        public void CompileTheStory() => _json = StoryContractTests.CompileTheGamesStory();

        /// <summary>Everyone some scene marks as met (<c>~ met += juan</c>), read from the ink itself.</summary>
        static IEnumerable<string> PeopleTheStoryIntroduces()
        {
            var meeting = new Regex(@"~\s*met\s*\+=\s*\(?\s*([a-z_]+)");
            var found = new SortedSet<string>();
            foreach (string file in Directory.GetFiles(StoryDir, "*.ink"))
                foreach (Match match in meeting.Matches(File.ReadAllText(file)))
                    found.Add(match.Groups[1].Value);
            return found;
        }

        [Test]
        public void EveryoneYouCanMeet_HasAContactsEntry()
        {
            var story = new StoryBridge(_json, null, new PlayerState());
            var people = PeopleTheStoryIntroduces().ToList();
            Assert.That(people, Is.Not.Empty);
            foreach (string id in people)
            {
                Assert.That(story.Ink.HasFunction(StoryContract.AboutFunction(id)), Is.True,
                    $"contacts.ink has no {StoryContract.AboutFunction(id)} for someone a scene introduces.");
                Assert.That(Cast.Has(id), Is.True, $"{id} has no name in Cast.");
            }
        }

        /// <summary>
        /// The stand-ins at the bar and the desk go in Contacts too (Mike, 2026-12-19), from
        /// whichever of their scenes you see first: a shift can change while you're there.
        /// </summary>
        [TestCase("sam_walk_in", StoryContract.People.Sam)]
        [TestCase("sam_stool", StoryContract.People.Sam)]
        [TestCase("sam_stool.asked", StoryContract.People.Sam)]
        [TestCase("sam_goodbye", StoryContract.People.Sam)]
        [TestCase("sam_closes", StoryContract.People.Sam)]
        [TestCase("chris_walk_in", StoryContract.People.Chris)]
        [TestCase("chris_stool", StoryContract.People.Chris)]
        [TestCase("chris_stool.asked", StoryContract.People.Chris)]
        [TestCase("chris_goodbye", StoryContract.People.Chris)]
        [TestCase("chris_closes", StoryContract.People.Chris)]
        [TestCase("office.night_desk", StoryContract.People.Doreen)]
        [TestCase("office.curtis_desk", StoryContract.People.Curtis)]
        public void AStandInsFirstScene_PutsThemInContacts(string scene, string who)
        {
            var story = new StoryBridge(_json, null, new PlayerState());
            Assert.That(story.Met(who), Is.False);
            story.Ink.ChoosePathString(scene);
            string said = story.Ink.ContinueMaximally();
            Assert.That(said, Does.Contain(who.ToUpperInvariant() + ":"));
            Assert.That(story.PeopleMet(), Is.EqualTo(new[] { who }));
            Assert.That(Cast.SpeakerId(who.ToUpperInvariant()), Is.EqualTo(who), "so the talk is filed under them");
        }

        [Test]
        public void EachEntry_SaysSomething_AndNamesARealPlace_AtEveryCheckpoint()
        {
            foreach (var checkpoint in new Checkpoint[] { null }.Concat(Checkpoints.All))
            {
                var state = new PlayerState();
                var story = new StoryBridge(_json, null, state);
                checkpoint?.Apply(state, story);
                foreach (string id in PeopleTheStoryIntroduces())
                {
                    var (place, about) = story.About(id);
                    string where = $"{id} at {checkpoint?.Name ?? "a new game"}";
                    Assert.That(about, Is.Not.Empty, where);
                    Assert.That(about, Does.Not.Contain("\n"), where);
                    Assert.That(place == "" || PlaceIds.Contains(place), Is.True, $"{where}: '{place}' isn't a place.");
                }
            }
        }

        [Test]
        public void ReadingTheEntries_LeavesTheStoryAsItWas()
        {
            foreach (var checkpoint in Checkpoints.All)
            {
                var state = new PlayerState();
                var story = new StoryBridge(_json, null, state);
                checkpoint.Apply(state, story);
                string before = story.SaveJson();
                foreach (string id in PeopleTheStoryIntroduces())
                {
                    story.About(id);
                    story.About(id);
                }
                Assert.That(story.SaveJson(), Is.EqualTo(before), $"An about_ function changed the story at {checkpoint.Name}.");
            }
        }

        [Test]
        public void SomeoneWithNoEntryYet_GetsNothing_RatherThanAnError()
        {
            var story = new StoryBridge(_json, null, new PlayerState());
            Assert.That(story.About(StoryContract.People.Graham), Is.EqualTo(("", "")));
        }
    }
}
