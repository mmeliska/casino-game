using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Starflare.Game;
using Starflare.Phone;
using Starflare.State;

namespace Starflare.Tests
{
    /// <summary>
    /// The phone's Objectives (Mike, 2026-12-21): the story's goals with no date or time, to do or done.
    /// Anything booked is the Calendar's and work is Jobs'.
    /// </summary>
    public class ObjectiveBookTests
    {
        static string _json;

        static readonly string[] PlaceIds =
        {
            SlackWaterMotel.PlaceId, KasiasTap.PlaceId, MillstoneLanes.PlaceId, Bridgehead.PlaceId, TheFlare.PlaceId,
        };

        [OneTimeSetUp]
        public void CompileTheStory() => _json = StoryContractTests.CompileTheGamesStory();

        static (PlayerState state, StoryBridge story) At(Checkpoint checkpoint)
        {
            var state = new PlayerState();
            var story = new StoryBridge(_json, null, state);
            checkpoint?.Apply(state, story);
            story.Sync(state);
            return (state, story);
        }

        static List<PhoneObjectives.Entry> List(PlayerState state, StoryBridge story) => ObjectiveBook.Build(story, id => id);

        static PhoneObjectives.Entry Entry(PlayerState state, StoryBridge story, string id) => List(state, story).Single(e => e.Id == id);

        [Test]
        public void BookedWorkAndInvitations_StayInTheirOwnApps()
        {
            foreach (var checkpoint in new[] { Checkpoints.CarryingCoupons, Checkpoints.BarBackBooked, Checkpoints.BackRoomOpen })
            {
                var (state, story) = At(checkpoint);
                Assert.That(List(state, story).Select(e => e.Id), Is.SubsetOf(StoryContract.Objectives.All), checkpoint.Name);
            }
        }

        [Test]
        public void ANewGame_HasNothingToDo()
        {
            var (state, story) = At(null);
            Assert.That(List(state, story), Is.Empty);
        }

        [Test]
        public void TheBarYouPassed_IsDotsDesk_ThenTheTap_ThenDone()
        {
            var (state, story) = At(Checkpoints.CheckedIn);
            Assert.That(List(state, story), Is.Empty, "not till you can't sleep");
            story.Set(StoryContract.CantSleep, true);
            var bar = Entry(state, story, StoryContract.Objectives.TheBar);
            Assert.That((bar.Name, bar.Group, bar.PlaceId), Is.EqualTo(("Find the bar you passed", PhoneObjectives.Group.Open, SlackWaterMotel.PlaceId)));
            Assert.That(bar.About, Does.Contain("Dot"));

            story.Set(StoryContract.AskedDotAboutTheBar, true);
            Assert.That(Entry(state, story, StoryContract.Objectives.TheBar).PlaceId, Is.EqualTo(KasiasTap.PlaceId));

            story.SetMet(StoryContract.People.Kasia);
            bar = Entry(state, story, StoryContract.Objectives.TheBar);
            Assert.That((bar.Group, bar.PlaceId), Is.EqualTo((PhoneObjectives.Group.Done, "")));
        }

        /// <summary>Kasia's night one ends on when to come back (Mike, 2026-12-22, #25); on another day she has no such line.</summary>
        static void MeetKasia(StoryBridge story, int day)
        {
            story.Set(StoryContract.Day, day);
            story.Ink.ChoosePathString(StoryContract.Knots.NightOne);
            while (story.Ink.canContinue || story.Ink.currentChoices.Count > 0)
            {
                while (story.Ink.canContinue) story.Ink.Continue();
                if (story.Ink.currentChoices.Count > 0) story.Ink.ChooseChoiceIndex(0);
            }
        }

        [Test]
        public void SeeKasiaTomorrow_IsTheMotel_ThenTheTap_ThenDoneWhenSheAsks()
        {
            var (state, story) = At(Checkpoints.CheckedIn);
            MeetKasia(story, 1);
            var see = Entry(state, story, StoryContract.Objectives.SeeKasia);
            Assert.That((see.Name, see.Group, see.PlaceId), Is.EqualTo(("See Kasia tomorrow", PhoneObjectives.Group.Open, SlackWaterMotel.PlaceId)));
            Assert.That(see.About, Does.Contain("sleep"));

            story.Set(StoryContract.Day, 2);
            Assert.That(Entry(state, story, StoryContract.Objectives.SeeKasia).PlaceId, Is.EqualTo(KasiasTap.PlaceId));

            story.Set(StoryContract.OfferedCoupons, true);
            see = Entry(state, story, StoryContract.Objectives.SeeKasia);
            Assert.That((see.Group, see.PlaceId), Is.EqualTo((PhoneObjectives.Group.Done, "")));
        }

        [Test]
        public void SeeKasiaTomorrow_NotIfYouFirstMeetHerOnALaterDay()
        {
            var (state, story) = At(Checkpoints.CheckedIn);
            MeetKasia(story, 2);
            Assert.That(List(state, story).Select(e => e.Id), Has.None.EqualTo(StoryContract.Objectives.SeeKasia));
        }

        [Test]
        public void RaffysEnvelope_IsYoursToHold_ThenRaysToSettle()
        {
            var (state, story) = At(Checkpoints.RaffysEnvelopeDay);
            story.SetHas(StoryContract.Items.RaffyEnvelope);
            var hold = Entry(state, story, StoryContract.Objectives.HoldEnvelope);
            Assert.That((hold.Group, hold.PlaceId), Is.EqualTo((PhoneObjectives.Group.Open, "")));

            (state, story) = At(Checkpoints.RayAsking);
            var ids = List(state, story).Select(e => e.Id).ToList();
            Assert.That(ids, Has.No.Member(StoryContract.Objectives.HoldEnvelope));
            Assert.That(Entry(state, story, StoryContract.Objectives.RayEnvelope).PlaceId, Is.EqualTo(MillstoneLanes.PlaceId), "where Kasia says Raffy is");
            story.Set(StoryContract.FoundRaffy, true);
            Assert.That(Entry(state, story, StoryContract.Objectives.RayEnvelope).PlaceId, Is.EqualTo(TheFlare.PlaceId), "where Ray says he is");

            (state, story) = At(Checkpoints.ToldRaffySettled);
            var settled = Entry(state, story, StoryContract.Objectives.RayEnvelope);
            Assert.That((settled.Group, settled.About), Is.EqualTo((PhoneObjectives.Group.Done, "You kept the cash.")));
        }

        [Test]
        public void TheStarflare_IsBridgeheadFirst_ThenTheFlare_ThenDone()
        {
            var (state, story) = At(Checkpoints.OverTheBridge);
            Assert.That(Entry(state, story, StoryContract.Objectives.Starflare).PlaceId, Is.EqualTo(Bridgehead.PlaceId));
            (state, story) = At(Checkpoints.AtTheFlare);
            Assert.That(Entry(state, story, StoryContract.Objectives.Starflare).PlaceId, Is.EqualTo(TheFlare.PlaceId));
            (state, story) = At(Checkpoints.MetGus);
            Assert.That(Entry(state, story, StoryContract.Objectives.Starflare).Group, Is.EqualTo(PhoneObjectives.Group.Done));
        }

        [Test]
        public void Done_IsTheLatestFirst_AndEveryGroupInOrder()
        {
            var (state, story) = At(Checkpoints.ToldRaffySettled);
            story.Set(StoryContract.FlareVisits, 1);
            var list = List(state, story);
            Assert.That(list.Select(e => (int)e.Group), Is.Ordered);
            var done = list.Where(e => e.Group == PhoneObjectives.Group.Done).Select(e => e.Id);
            Assert.That(done, Is.EqualTo(new[] { StoryContract.Objectives.Starflare, StoryContract.Objectives.RayEnvelope, StoryContract.Objectives.TheBar }));
        }

        /// <summary>At every beat each entry has a name and words, goes somewhere real, and reading it never moves the story on.</summary>
        [Test]
        public void EveryEntry_HasItsWords_AndAPlaceThatExists_AndReadingChangesNothing()
        {
            foreach (var checkpoint in Checkpoints.All)
            {
                var (state, story) = At(checkpoint);
                story.Set(StoryContract.CantSleep, true);
                string before = story.SaveJson();
                foreach (var entry in List(state, story))
                {
                    Assert.That(entry.Name, Is.Not.Empty, $"{entry.Id} at {checkpoint.Name}");
                    Assert.That(entry.About, Is.Not.Empty, $"{entry.Id} at {checkpoint.Name}");
                    if (entry.PlaceId.Length > 0) Assert.That(PlaceIds, Does.Contain(entry.PlaceId), $"{entry.Id} at {checkpoint.Name}");
                }
                foreach (string id in StoryContract.Objectives.All)
                    Assert.That(story.Ink.HasFunction(StoryContract.ObjectiveFunction(id)), Is.True, id);
                Assert.That(story.SaveJson(), Is.EqualTo(before), checkpoint.Name);
            }
        }
    }
}
