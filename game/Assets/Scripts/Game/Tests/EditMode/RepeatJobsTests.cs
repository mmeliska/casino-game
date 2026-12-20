using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Starflare.Game;
using Starflare.State;

namespace Starflare.Tests
{
    /// <summary>
    /// The repeat jobs: Kasia's steady mornings (the days you pick, knocking, missing them and losing
    /// them; Mike, 2026-12-13) and Juan's lane shift, with what each pays whichever way its events go.
    /// </summary>
    public class RepeatJobsTests
    {
        static string _json;

        [OneTimeSetUp]
        public void CompileTheStory() => _json = StoryContractTests.CompileTheGamesStory();

        static (PlayerState state, StoryBridge story) At(Checkpoint checkpoint)
        {
            var state = new PlayerState();
            var story = new StoryBridge(_json, null, state);
            checkpoint.Apply(state, story);
            story.Sync(state);
            return (state, story);
        }

        static string Play(StoryBridge story, string knot)
        {
            story.Ink.ChoosePathString(knot);
            return Continue(story);
        }

        static string Continue(StoryBridge story)
        {
            var text = new System.Text.StringBuilder();
            while (story.Ink.canContinue) text.Append(story.Ink.Continue());
            Assert.That(story.Ink.currentErrors, Is.Null.Or.Empty);
            return text.ToString();
        }

        static string[] Choices(StoryBridge story) => story.Ink.currentChoices.Select(c => c.text.Trim()).ToArray();

        /// <summary>The week's boxes as the checklist draws them, Monday to Sunday.</summary>
        static string Boxes(StoryBridge story) => string.Join(" ", story.Ink.currentChoices
            .Select(c => c.tags?.Find(t => t.StartsWith(StoryPlayer.TickTag)))
            .Where(t => t != null).Select(t => t.Substring(StoryPlayer.TickTag.Length).Trim()));

        static string Choose(StoryBridge story, string text)
        {
            Assert.That(Choices(story), Has.Member(text));
            story.Ink.ChooseChoiceIndex(Array.IndexOf(Choices(story), text));
            return Continue(story);
        }

        [Test]
        public void SheOffersTheMornings_OnADayAfterTheBackDoor_ButNotTheWeddingDay()
        {
            var (state, story) = At(Checkpoints.BackRoomOpen);
            Assert.That(KasiasMornings.OfferedToday(story, state.Clock), Is.False, "the same day");
            state.PassTime(GameClock.MinutesPerDay);
            Assert.That(KasiasMornings.OfferedToday(story, state.Clock), Is.True);
            story.Set(StoryContract.WeddingDay, state.Clock.Day);
            Assert.That(KasiasMornings.OfferedToday(story, state.Clock), Is.False);
        }

        [Test]
        public void YouPickUpToThree_AndTheyStartWithTheNextOne()
        {
            var (state, story) = At(Checkpoints.WorkedTheWedding); // Sunday noon
            story.Set(StoryContract.ShiftDay, state.Clock.Night + 1);
            Play(story, StoryContract.Knots.MorningsOffer);
            Choose(story, "Pick your mornings.");
            Assert.That(Choices(story), Has.No.Member("Shake on it."), "none picked yet");
            Assert.That(Boxes(story), Is.EqualTo("off off off off off off off"));
            foreach (string day in new[] { "Mondays", "Thursdays", "Sundays" }) Choose(story, day);
            Assert.That(Boxes(story), Is.EqualTo("on full full on full full on"), "three's the most");
            Choose(story, "Tuesdays");
            Assert.That(story.HasMorning(DayOfWeek.Tuesday), Is.False, "a fourth doesn't take");
            Choose(story, "Thursdays");
            Assert.That(Boxes(story), Is.EqualTo("on off off off off off on"));
            Assert.That(Choose(story, "Shake on it."), Does.Contain("two mornings a week"));

            Assert.That(story.HasMorning(DayOfWeek.Monday) && story.HasMorning(DayOfWeek.Sunday), Is.True);
            Assert.That(story.HasMorning(DayOfWeek.Thursday), Is.False);
            Assert.That(KasiasMornings.JustMissed(story, state.Clock), Is.Zero, "this morning was before you signed on");
            Assert.That(KasiasMornings.NextDay(story, state.Clock), Is.EqualTo(state.Clock.Day + 1));
        }

        [Test]
        public void YouKnock_FromHalfPastSevenTillNine_OnYourDays()
        {
            var (state, story) = At(Checkpoints.FirstMorning);
            Assert.That(KasiasMornings.KnockNow(story, state.Clock), Is.True, "7:30 Monday");
            state.PassTime(89);
            Assert.That(KasiasMornings.KnockNow(story, state.Clock), Is.True, "8:59");
            Assert.That(KasiasMornings.JustMissed(story, state.Clock), Is.Zero);
            state.PassTime(1);
            Assert.That(KasiasMornings.KnockNow(story, state.Clock), Is.False, "nine");
            Assert.That(KasiasMornings.JustMissed(story, state.Clock), Is.EqualTo(1));
            state.PassTime(GameClock.MinutesPerDay - 60);
            Assert.That(KasiasMornings.KnockNow(story, state.Clock), Is.False, "Tuesday isn't yours");
        }

        [Test]
        public void MissingThreeInARow_GivesThemAway_TillYouAsk()
        {
            var (state, story) = At(Checkpoints.FirstMorning);
            int reliable = state.Scales.Reliable;
            state.PassTime(30 * GameClock.MinutesPerDay);
            Assert.That(KasiasMornings.JustMissed(story, state.Clock), Is.EqualTo(KasiasMornings.MissesToLose), "a month away is three, not twelve");
            Assert.That(KasiasMornings.Yours(story, state.Clock), Is.False);
            story.Set(StoryContract.MorningsJustMissed, KasiasMornings.JustMissed(story, state.Clock));
            story.Set(StoryContract.ShiftDay, state.Clock.Night + 1);
            Play(story, StoryContract.Knots.MorningsSkipped);
            Assert.That(story.HasMornings, Is.False);
            Assert.That(story.Flag(StoryContract.MorningsLost), Is.True);
            Assert.That(state.Scales.Reliable, Is.EqualTo(reliable - 3));
            Assert.That(KasiasMornings.JustMissed(story, state.Clock), Is.Zero);

            Play(story, StoryContract.Knots.Stool);
            Choose(story, "Ask for the mornings back.");
            Choose(story, "Fridays");
            Choose(story, "Shake on it.");
            Assert.That(story.Flag(StoryContract.MorningsLost), Is.False);
            Assert.That(KasiasMornings.Yours(story, state.Clock), Is.True);
        }

        [Test]
        public void OneMissed_ThenWorkingOne_StartsTheCountAgain()
        {
            var (state, story) = At(Checkpoints.FirstMorning);
            state.PassTime(2 * GameClock.MinutesPerDay); // Wednesday 7:30, Monday missed
            Assert.That(KasiasMornings.KnockNow(story, state.Clock), Is.True);
            story.Set(StoryContract.MorningsJustMissed, KasiasMornings.JustMissed(story, state.Clock));
            story.Set(StoryContract.ShiftMinutes, 4 * 60);
            story.Sync(state);
            Play(story, StoryContract.Knots.MorningShift);
            Assert.That(story.Int(StoryContract.MorningsMissed), Is.Zero);
            Assert.That(KasiasMornings.JustMissed(story, state.Clock), Is.Zero);
        }

        static IEnumerable<TestCaseData> Shifts()
        {
            // worked before, choice (or -1 for a quiet shift), tired, what it costs you
            foreach (bool tired in new[] { false, true })
            {
                foreach (int worked in new[] { 0, 3 })
                    foreach (int choice in new[] { 0, 1 }) yield return new TestCaseData(worked, choice, tired, 0);
                yield return new TestCaseData(6, 0, tired, 12);
                yield return new TestCaseData(6, 1, tired, 0);
                yield return new TestCaseData(1, -1, tired, 0);
                yield return new TestCaseData(9, -1, tired, 0);
            }
        }

        [TestCaseSource(nameof(Shifts))]
        public void AMorning_Pays_AndEndsAsSheOpens(int worked, int choice, bool tired, int cost)
        {
            var (state, story) = At(Checkpoints.FirstMorning);
            state.PassTime(30); // eight o'clock
            state.SetHoursAwake(tired ? state.Rest.TiredAt : 0);
            story.Set(StoryContract.MorningsWorked, worked);
            story.Set(StoryContract.ShiftMinutes, 4 * 60);
            story.Sync(state);
            int cash = state.BankrollNow;
            Play(story, StoryContract.Knots.MorningShift);
            Finish(story, choice);
            Assert.That(state.BankrollNow - cash, Is.EqualTo((tired ? Wages.MorningTired : Wages.Morning) - cost));
            Assert.That(Hours.Kasias.IsOn(state.Clock), Is.True, "you finish as she opens");
            Assert.That(story.Int(StoryContract.MorningsWorked), Is.EqualTo(worked + 1));
            Assert.That(KasiasMornings.KnockNow(story, state.Clock), Is.False);
            Assert.That(KasiasMornings.JustMissed(story, state.Clock), Is.Zero);
        }

        [TestCase(0)]
        [TestCase(15)]
        [TestCase(80)]
        public void AMorning_EndsAtNoon_WheneverYouKnocked(int minutesAfterHalfPastSeven)
        {
            var (state, story) = At(Checkpoints.FirstMorning);
            state.PassTime(minutesAfterHalfPastSeven);
            Assert.That(KasiasMornings.KnockNow(story, state.Clock), Is.True);
            story.Set(StoryContract.MorningsWorked, 1);
            story.Set(StoryContract.ShiftMinutes, Hours.Kasias.MinutesUntilOn(state.Clock) ?? 0);
            Play(story, StoryContract.Knots.MorningShift);
            Assert.That(state.Clock.TimeLabel, Is.EqualTo("12:00 PM"));
        }

        [TestCase(0, 0, 10)]
        [TestCase(0, 1, 0)]
        [TestCase(1, -1, 0)]
        [TestCase(3, 0, 0)]
        [TestCase(3, 1, 0)]
        [TestCase(6, 0, 0)]
        [TestCase(6, 1, 0)]
        public void ALaneShift_Pays_OnceADay(int worked, int choice, int cost)
        {
            var (state, story) = At(Checkpoints.LaneShift);
            Assert.That(MillstoneLanes.LaneShiftOn(story, state.Clock), Is.True);
            story.Set(StoryContract.LaneShiftsWorked, worked);
            story.Set(StoryContract.ShiftHours, Hours.LaneShiftHours);
            int cash = state.BankrollNow, before = state.Clock.Stamp;
            Play(story, StoryContract.Knots.LaneShift);
            Finish(story, choice);
            Assert.That(state.BankrollNow - cash, Is.EqualTo(Wages.LaneShift - cost));
            Assert.That(state.Clock.Stamp - before, Is.EqualTo(Hours.LaneShiftHours * 60));
            state.Clock.MinuteOfDay = GameClock.AfternoonStart;
            Assert.That(MillstoneLanes.LaneShiftOn(story, state.Clock), Is.False, "once a day");
        }

        static void Finish(StoryBridge story, int choice)
        {
            Assert.That(story.Ink.currentChoices.Count, Is.EqualTo(choice < 0 ? 0 : 2));
            if (choice < 0) return;
            story.Ink.ChooseChoiceIndex(choice);
            Continue(story);
            Assert.That(story.Ink.currentChoices, Is.Empty);
        }

        /// <summary>The one-time jobs say their pay in words, so this holds them to what Jobs shows.</summary>
        [TestCase("server", Wages.ServerTips)]
        [TestCase("busser", Wages.BusserTips)]
        public void TheOneTimeJobs_PayWhatJobsSays(string role, int tips)
        {
            var (state, story) = At(Checkpoints.WeddingNight);
            story.Set(StoryContract.WeddingRole, role);
            int cash = state.BankrollNow;
            Play(story, StoryContract.Knots.Wedding + ".finish");
            Assert.That(state.BankrollNow - cash, Is.EqualTo(Wages.Wedding + tips));

            (state, story) = At(Checkpoints.BarBackBooked);
            cash = state.BankrollNow;
            Play(story, StoryContract.Knots.BarBackShift + ".paid");
            Assert.That(state.BankrollNow - cash, Is.EqualTo(Wages.BarBack));
        }
    }
}
