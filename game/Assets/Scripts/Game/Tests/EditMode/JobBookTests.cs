using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Starflare.Game;
using Starflare.Phone;
using Starflare.State;

namespace Starflare.Tests
{
    /// <summary>The phone's Jobs follows the story (Mike, 2026-12-18): each job is open, then yours, then done, with when and what it pays.</summary>
    public class JobBookTests
    {
        static string _json;

        [OneTimeSetUp]
        public void CompileTheStory() => _json = StoryContractTests.CompileTheGamesStory();

        static (PlayerState state, StoryBridge story) At(Checkpoint checkpoint)
        {
            var state = new PlayerState();
            var story = new StoryBridge(_json, null, state);
            checkpoint?.Apply(state, story);
            return (state, story);
        }

        static List<PhoneJobs.Job> Jobs(PlayerState state, StoryBridge story) =>
            JobBook.Build(story, state.Clock, id => id, _ => null);

        static PhoneJobs.Job Job(PlayerState state, StoryBridge story, string id) => Jobs(state, story).Single(j => j.Id == id);

        [Test]
        public void ANewGame_HasNoWork()
        {
            var (state, story) = At(null);
            Assert.That(Jobs(state, story), Is.Empty);
        }

        [Test]
        public void TheErrand_IsOpen_ThenYoursAtTheLanes_ThenDone()
        {
            var (state, story) = At(Checkpoints.NightOneDone);
            Assert.That(Jobs(state, story), Is.Empty, "she hasn't asked yet");
            story.Set(StoryContract.OfferedCoupons, true);
            var job = Job(state, story, StoryContract.Jobs.Errand);
            Assert.That((job.Group, job.PlaceId, job.When), Is.EqualTo((PhoneJobs.Group.Open, KasiasTap.PlaceId, "Ask Kasia")));

            (state, story) = At(Checkpoints.CarryingCoupons);
            job = Job(state, story, StoryContract.Jobs.Errand);
            Assert.That((job.Group, job.PlaceId), Is.EqualTo((PhoneJobs.Group.Yours, MillstoneLanes.PlaceId)));

            (state, story) = At(Checkpoints.JuanHasTheBox);
            Assert.That(Job(state, story, StoryContract.Jobs.Errand).Group, Is.EqualTo(PhoneJobs.Group.Done));
        }

        [Test]
        public void TheBarBackShift_OpenBookedMissedDone()
        {
            var (state, story) = At(Checkpoints.BarBackBooked);
            var job = Job(state, story, StoryContract.Jobs.BarBack);
            Assert.That((job.Group, job.When, job.Pay), Is.EqualTo((PhoneJobs.Group.Yours, "Tonight, 8:00 PM till close", "$60")));
            state.PassTime(120);
            Assert.That(Job(state, story, StoryContract.Jobs.BarBack).When, Does.StartWith("You missed it"));

            story.Set(StoryContract.BarBackDay, 0);
            Assert.That(Job(state, story, StoryContract.Jobs.BarBack).Group, Is.EqualTo(PhoneJobs.Group.Open));
            story.Set(StoryContract.DidBarBack, true);
            Assert.That(Job(state, story, StoryContract.Jobs.BarBack).Group, Is.EqualTo(PhoneJobs.Group.Done));
        }

        [Test]
        public void TheWedding_BookedRefusedAndDone()
        {
            var (state, story) = At(Checkpoints.BackRoomOpen);
            var job = Job(state, story, StoryContract.Jobs.Wedding);
            Assert.That((job.Group, job.When, job.Pay), Is.EqualTo((PhoneJobs.Group.Yours, "Saturday night, 6:00 PM", "$80 plus tips")));

            story.Set(StoryContract.WeddingDay, 0);
            story.Set(StoryContract.WeddingMisses, 1);
            Assert.That(Job(state, story, StoryContract.Jobs.Wedding).Group, Is.EqualTo(PhoneJobs.Group.Open));
            story.Set(StoryContract.WeddingOver, true);
            Assert.That(Jobs(state, story).Select(j => j.Id), Has.No.Member(StoryContract.Jobs.Wedding), "over without you");

            (state, story) = At(Checkpoints.WorkedTheWedding);
            job = Job(state, story, StoryContract.Jobs.Wedding);
            Assert.That((job.Group, job.Pay), Is.EqualTo((PhoneJobs.Group.Done, "$120")), "a server's tips");
        }

        [Test]
        public void TheMornings_SayTheNextOne()
        {
            var (state, story) = At(Checkpoints.FirstMorning);
            string When() => Job(state, story, StoryContract.Jobs.Mornings).When;
            Assert.That(When(), Is.EqualTo("Today, 8:00 AM till noon"));
            story.Set(StoryContract.MorningsChecked, state.Clock.Day);
            Assert.That(When(), Is.EqualTo("Wednesday, 8:00 AM till noon"), "today's is worked");

            foreach (var day in new[] { System.DayOfWeek.Wednesday, System.DayOfWeek.Friday }) story.SetMorning(day, false);
            Assert.That(When(), Is.EqualTo("Next Monday, 8:00 AM till noon"));
            story.SetMorning(System.DayOfWeek.Monday, false);
            Assert.That(Job(state, story, StoryContract.Jobs.Mornings).Group, Is.EqualTo(PhoneJobs.Group.Open), "given up");
        }

        [Test]
        public void TheLaneShift_SaysWhenJuanNextNeedsYou()
        {
            var (state, story) = At(Checkpoints.LaneShift);
            string When() => Job(state, story, StoryContract.Jobs.LaneShift).When;
            Assert.That(When(), Is.EqualTo("Today, start by 2:00 PM"));
            story.Set(StoryContract.LaneShiftDay, state.Clock.Day);
            Assert.That(When(), Is.EqualTo("Tomorrow, start by 2:00 PM"), "worked today");
            state.PassTime(2 * GameClock.MinutesPerDay);
            Assert.That(When(), Is.EqualTo("Tuesday, start by 2:00 PM"));

            story.Set(StoryContract.CouponsDay, state.Clock.Day);
            Assert.That(Jobs(state, story).Select(j => j.Id), Has.No.Member(StoryContract.Jobs.LaneShift), "not the day you meet him");
        }

        /// <summary>
        /// The lane shift is only yours once you've asked Juan if he needs a hand (Mike, 2026-12-22,
        /// #28): before that it's on no list, and there's none to work.
        /// </summary>
        [Test]
        public void TheLaneShift_NotTillYouveAskedJuan()
        {
            var (state, story) = At(Checkpoints.LaneShift);
            story.Set(StoryContract.AskedLaneShift, false);
            Assert.That(Jobs(state, story).Select(j => j.Id), Has.No.Member(StoryContract.Jobs.LaneShift));
            Assert.That(CalendarBook.Build(state, story).SelectMany(d => d.Entries).Select(e => e.What),
                Has.None.Contains("lane shift"));
            Assert.That(MillstoneLanes.LaneShiftOn(story, state.Clock), Is.False);

            story.Set(StoryContract.AskedLaneShift, true);
            Assert.That(Jobs(state, story).Select(j => j.Id), Has.Member(StoryContract.Jobs.LaneShift));
            Assert.That(MillstoneLanes.LaneShiftOn(story, state.Clock), Is.True);
        }

        /// <summary>A save from before you had to ask, that's worked a shift, has been told.</summary>
        [Test]
        public void ASaveThatsWorkedALaneShift_KnowsAboutIt()
        {
            var (state, story) = At(Checkpoints.LaneShift);
            story.Set(StoryContract.AskedLaneShift, false);
            story.Set(StoryContract.LaneShiftsWorked, 2);
            var loaded = new StoryBridge(_json, story.SaveJson(), state);
            Assert.That(loaded.Flag(StoryContract.AskedLaneShift), Is.True);
        }

        /// <summary>Every job has its words at every beat, and opening the app never moves the story on.</summary>
        [Test]
        public void EveryJob_SaysWhatItIs_AndReadingItChangesNothing()
        {
            foreach (var checkpoint in Checkpoints.All)
            {
                var (state, story) = At(checkpoint);
                string before = story.SaveJson();
                foreach (var job in Jobs(state, story)) Assert.That(job.About, Is.Not.Empty, $"{job.Id} at {checkpoint.Name}");
                foreach (string id in StoryContract.Jobs.All)
                {
                    Assert.That(story.Ink.HasFunction(StoryContract.JobFunction(id)), Is.True, id);
                    Assert.That(story.AboutJob(id), Is.Not.Empty, $"{id} at {checkpoint.Name}");
                }
                Assert.That(story.SaveJson(), Is.EqualTo(before), checkpoint.Name);
            }
        }
    }
}
