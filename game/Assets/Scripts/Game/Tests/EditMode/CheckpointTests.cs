using System.Collections.Generic;
using NUnit.Framework;
using Starflare.Game;
using Starflare.State;

namespace Starflare.Tests
{
    /// <summary>
    /// Plays every debug checkpoint onto a new game against the real story, so a renamed flag
    /// or a rule that now refuses a beat's step fails here instead of in the panel.
    /// </summary>
    public class CheckpointTests
    {
        static string _json;

        static readonly string[] BuiltPlaces = { SlackWaterMotel.PlaceId, KasiasTap.PlaceId, MillstoneLanes.PlaceId, Bridgehead.PlaceId, TheFlare.PlaceId };

        [OneTimeSetUp]
        public void CompileTheStory() => _json = StoryContractTests.CompileTheGamesStory();

        static IEnumerable<Checkpoint> All => Checkpoints.All;

        [TestCaseSource(nameof(All))]
        public void EveryCheckpoint_AppliesToANewGame(Checkpoint checkpoint)
        {
            var (state, _) = Apply(checkpoint);
            Assert.That(state.HasSigned, Is.True);
            Assert.That(BuiltPlaces, Does.Contain(state.Place));
        }

        /// <summary>
        /// Places keep hours (time redesign): a checkpoint leaves you where the doors are open, or,
        /// for the late game, at the Lanes shut with the dice on round the back, and for the first
        /// morning, at the shut Tap with the knock on.
        /// </summary>
        [TestCaseSource(nameof(All))]
        public void EveryCheckpoint_LandsWhereSomethingsOpen(Checkpoint checkpoint)
        {
            var (state, story) = Apply(checkpoint);
            var hours = state.Place switch
            {
                // Shut, with your morning's knock on (KasiasMornings.KnockNow).
                KasiasTap.PlaceId when checkpoint == Checkpoints.FirstMorning && KasiasMornings.KnockNow(story, state.Clock) => Schedule.Always,
                KasiasTap.PlaceId => Hours.Kasias,
                MillstoneLanes.PlaceId when checkpoint == Checkpoints.LateGame => Hours.Dice,
                MillstoneLanes.PlaceId => Hours.Lanes,
                Bridgehead.PlaceId => Hours.Bridgehead,
                TheFlare.PlaceId => Hours.Flare,
                _ => Hours.Motel,
            };
            Assert.That(hours.IsOn(state.Clock), Is.True, $"{state.Place} at {state.Clock.DateLabel} {state.Clock.TimeLabel}");
        }

        /// <summary>Checkpoints skip days by passing time; you still load just woken, not tired.</summary>
        [TestCaseSource(nameof(All))]
        public void EveryCheckpoint_LoadsYouRested(Checkpoint checkpoint)
        {
            var (state, _) = Apply(checkpoint);
            Assert.That(state.HoursAwake, Is.Zero);
            Assert.That(state.Tired, Is.False);
        }

        [Test]
        public void CheckpointNames_AreUnique()
        {
            var names = new HashSet<string>();
            foreach (var checkpoint in Checkpoints.All)
                Assert.That(names.Add(checkpoint.Name), Is.True, $"Two checkpoints are called {checkpoint.Name}.");
        }

        [Test]
        public void SatWithRosa_CarriesEveryBeatBeforeIt()
        {
            var (state, story) = Apply(Checkpoints.SatWithRosa);
            Assert.That(story.Flag(StoryContract.CheckedIn), Is.True);
            Assert.That(story.Met(StoryContract.People.Kasia), Is.True);
            Assert.That(story.Met(StoryContract.People.Juan), Is.True);
            Assert.That(story.Has(StoryContract.Items.CouponBox), Is.False);
            Assert.That(story.Flag(StoryContract.DidBarBack), Is.True);
            Assert.That(story.Flag(StoryContract.BackRoomOpen), Is.True);
            Assert.That(story.Flag(StoryContract.SatWithRosa), Is.True);
            Assert.That(state.BankrollNow, Is.EqualTo(PlayerState.StartingBankroll + 50 + 60));
            Assert.That(state.Clock.Weekday, Is.EqualTo(System.DayOfWeek.Wednesday), "Rosa deals Wednesday to Sunday");
            Assert.That(state.Scales.Straight, Is.EqualTo(1));
            Assert.That(state.Place, Is.EqualTo(KasiasTap.PlaceId));
        }

        /// <summary>Bridgehead opens after the wedding and Juan's word (Bridgehead.OnMap); the first stop is still to come.</summary>
        [Test]
        public void OverTheBridge_OpensBridgehead_BeforeMeetingMitch()
        {
            var (state, story) = Apply(Checkpoints.OverTheBridge);
            Assert.That(Bridgehead.OnMapFor(story), Is.True);
            Assert.That(story.Met(StoryContract.People.Mitch), Is.False);
            Assert.That(state.Place, Is.EqualTo(Bridgehead.PlaceId));
        }

        /// <summary>The trucker is at the pumps at night, on a later day than the first stop (Bridgehead.TruckerTonight).</summary>
        [Test]
        public void TruckerAtThePumps_IsANightAfterMeetingMitch()
        {
            var (state, story) = Apply(Checkpoints.TruckerAtThePumps);
            Assert.That(story.Met(StoryContract.People.Mitch), Is.True);
            Assert.That(state.Clock.Day, Is.GreaterThan(story.Int(StoryContract.MetMitchDay)));
            Assert.That(state.Clock.Slot, Is.EqualTo(DaySlot.Evening));
            Assert.That(story.Flag(StoryContract.TruckerPassed), Is.False);
        }

        /// <summary>Kasia's coupon job plays on walking in only after day 1 (KasiasTap.Enter).</summary>
        [Test]
        public void NightOneDone_IsTheNextDay()
        {
            var (state, _) = Apply(Checkpoints.NightOneDone);
            Assert.That(state.Clock.Day, Is.GreaterThan(1));
        }

        /// <summary>The bar offers the hall only on the booked day, at night (KasiasTap.WeddingTonight).</summary>
        [Test]
        public void WeddingNight_IsTheBookedSaturdayAtNight()
        {
            var (state, story) = Apply(Checkpoints.WeddingNight);
            Assert.That(state.Clock.Weekday, Is.EqualTo(System.DayOfWeek.Saturday));
            Assert.That(state.Clock.Slot, Is.EqualTo(DaySlot.Evening));
            Assert.That(story.Int(StoryContract.WeddingDay), Is.EqualTo(state.Clock.Day));
            Assert.That(story.Flag(StoryContract.WeddingOver), Is.False);
        }

        [Test]
        public void WorkedTheWedding_IsOverAndPaid()
        {
            var (state, story) = Apply(Checkpoints.WorkedTheWedding);
            Assert.That(story.Flag(StoryContract.WeddingOver), Is.True);
            Assert.That(state.Clock.Weekday, Is.EqualTo(System.DayOfWeek.Sunday));
            Assert.That(state.BankrollNow, Is.EqualTo(PlayerState.StartingBankroll + 50 + 60 + 120));
        }

        /// <summary>Raffy's not on night one any more (Mike, 2026-12-14): he's on the lanes, and the envelope comes two days on.</summary>
        [Test]
        public void Raffy_MeetsYouOnTheLanes_AndTheEnvelopeComesTwoDaysOn()
        {
            var (_, night) = Apply(Checkpoints.NightOneDone);
            Assert.That(night.Met(StoryContract.People.Raffy), Is.False);
            Assert.That(night.Has(StoryContract.Items.RaffyEnvelope), Is.False);

            var (state, story) = Apply(Checkpoints.RaffyOnTheLanes);
            Assert.That(RaffysEnvelope.MeetsRaffyToday(story, state.Clock), Is.True);

            (state, story) = Apply(Checkpoints.RaffysEnvelopeDay);
            Assert.That(RaffysEnvelope.MeetsRaffyToday(story, state.Clock), Is.False);
            Assert.That(RaffysEnvelope.HandsOffToday(story, state.Clock.Day), Is.True);
        }

        /// <summary>Kasia's Tap isn't on the map until Dot sends you there, or you've been (KasiasTap.OnMap).</summary>
        [Test]
        public void TheTap_OpensWhenDotSendsYou()
        {
            var (_, story) = Apply(Checkpoints.CheckedIn);
            Assert.That(KasiasTap.OnMapFor(story), Is.False, "just checked in");
            story.Set(StoryContract.CantSleep, true);
            Assert.That(KasiasTap.OnMapFor(story), Is.False, "lain awake, not asked Dot yet");
            story.Set(StoryContract.AskedDotAboutTheBar, true);
            Assert.That(KasiasTap.OnMapFor(story), Is.True);

            var (_, nightOne) = Apply(Checkpoints.NightOneDone);
            Assert.That(KasiasTap.OnMapFor(nightOne), Is.True, "been there (saves from before Dot sent you)");
        }

        [Test]
        public void Broke_HasNothingAndOwesNothing()
        {
            var (state, _) = Apply(Checkpoints.Broke);
            Assert.That(state.BankrollNow, Is.Zero);
            Assert.That(state.Debts, Is.Zero);
        }

        [Test]
        public void ACheckpoint_SurvivesTheSave()
        {
            var (state, story) = Apply(Checkpoints.CarryingCoupons);
            var reloaded = new StoryBridge(_json, story.SaveJson(), state);
            Assert.That(reloaded.Has(StoryContract.Items.CouponBox), Is.True);
        }

        static (PlayerState state, StoryBridge story) Apply(Checkpoint checkpoint)
        {
            var state = new PlayerState();
            var story = new StoryBridge(_json, null, state);
            checkpoint.Apply(state, story);
            return (state, story);
        }
    }
}
