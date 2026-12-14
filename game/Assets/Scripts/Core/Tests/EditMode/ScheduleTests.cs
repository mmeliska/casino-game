using System;
using NUnit.Framework;
using Starflare.State;

namespace Starflare.Tests
{
    /// <summary>
    /// Schedules by weekday and slot (Mike, 2026-12-13): "is it on now?" and "when is it next
    /// on?", with late night belonging to the day before. Day 1 is a Monday.
    /// </summary>
    public class ScheduleTests
    {
        const int Monday = 1, Tuesday = 2, Friday = 5, Saturday = 6, Sunday = 7;

        [TestCase(0, DaySlot.LateNight)]
        [TestCase(5 * 60 + 59, DaySlot.LateNight)]
        [TestCase(6 * 60, DaySlot.Morning)]
        [TestCase(12 * 60, DaySlot.Afternoon)]
        [TestCase(18 * 60, DaySlot.Evening)]
        [TestCase(23 * 60 + 59, DaySlot.Evening)]
        public void TheClock_ReadsTheSlotFromTheMinute(int minute, DaySlot slot)
        {
            Assert.That(new GameClock { MinuteOfDay = minute }.Slot, Is.EqualTo(slot));
        }

        [Test]
        public void TheSlots_HavePlayerFacingNames()
        {
            Assert.That(GameClock.NameOf(DaySlot.Evening), Is.EqualTo("evening"));
            Assert.That(GameClock.NameOf(DaySlot.LateNight), Is.EqualTo("late night"));
            Assert.That(GameClock.IdOf(DaySlot.LateNight), Is.EqualTo("late_night"));
        }

        [Test]
        public void LateNight_BelongsToTheDayBefore()
        {
            var sundayOneAm = new GameClock { Day = Sunday, MinuteOfDay = 60 };
            Assert.That(sundayOneAm.Weekday, Is.EqualTo(DayOfWeek.Sunday));
            Assert.That(sundayOneAm.SlotWeekday, Is.EqualTo(DayOfWeek.Saturday));
            Assert.That(new GameClock { Day = Sunday, MinuteOfDay = 6 * 60 }.SlotWeekday, Is.EqualTo(DayOfWeek.Sunday));
        }

        [Test]
        public void AWholeSlot_IsOnFromItsStartToItsEnd()
        {
            var evenings = Schedule.Never.On(DaySlot.Evening);
            Assert.That(evenings.IsOn(Monday, 18 * 60 - 1), Is.False);
            Assert.That(evenings.IsOn(Monday, 18 * 60), Is.True);
            Assert.That(evenings.IsOn(Monday, 23 * 60 + 59), Is.True);
            Assert.That(evenings.IsOn(Tuesday, 0), Is.False);
        }

        [Test]
        public void OnlyTheDaysGiven_AreOn()
        {
            var saturdayLate = Schedule.Never.On(DaySlot.LateNight, DayOfWeek.Saturday);
            Assert.That(saturdayLate.IsOn(Sunday, 60), Is.True, "1 a.m. Sunday is Saturday's late night");
            Assert.That(saturdayLate.IsOn(Saturday, 60), Is.False, "1 a.m. Saturday is Friday's");
        }

        [Test]
        public void AWindowInsideASlot_OpensAndClosesOnTime()
        {
            var lanes = Schedule.Never.On(DaySlot.Morning, 9 * 60, 12 * 60).On(DaySlot.Afternoon);
            Assert.That(lanes.IsOn(Monday, 8 * 60 + 59), Is.False);
            Assert.That(lanes.IsOn(Monday, 9 * 60), Is.True);
            Assert.That(lanes.IsOn(Monday, 13 * 60), Is.True);

            var dice = Schedule.Never.On(DaySlot.LateNight, 0, 4 * 60);
            Assert.That(dice.IsOn(Tuesday, 3 * 60 + 59), Is.True);
            Assert.That(dice.IsOn(Tuesday, 4 * 60), Is.False);
        }

        [Test]
        public void AWindow_MustSitInsideItsSlot()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => Schedule.Never.On(DaySlot.Morning, 5 * 60, 9 * 60));
            Assert.Throws<ArgumentOutOfRangeException>(() => Schedule.Never.On(DaySlot.Evening, 20 * 60, 20 * 60));
            Assert.DoesNotThrow(() => Schedule.Never.On(DaySlot.Evening, 18 * 60, 24 * 60));
        }

        [Test]
        public void Always_IsOnAtEveryHour_AndNever_AtNone()
        {
            for (int minute = 0; minute < GameClock.MinutesPerDay; minute += 30)
            {
                Assert.That(Schedule.Always.IsOn(Monday, minute), Is.True);
                Assert.That(Schedule.Never.IsOn(Monday, minute), Is.False);
            }
            Assert.That(Schedule.Never.MinutesUntilOn(Monday, 0), Is.Null);
        }

        [Test]
        public void On_ReturnsANewSchedule_AndLeavesTheOldOneAlone()
        {
            var none = Schedule.Never;
            var mornings = none.On(DaySlot.Morning);
            Assert.That(none.IsOn(Monday, 7 * 60), Is.False);
            Assert.That(mornings.IsOn(Monday, 7 * 60), Is.True);
        }

        [Test]
        public void WhenItsOn_ItsNextOnNow()
        {
            Assert.That(Schedule.Never.On(DaySlot.Afternoon).MinutesUntilOn(Monday, 13 * 60), Is.EqualTo(0));
        }

        [Test]
        public void NextOn_CountsToTheOpeningInsideASlot()
        {
            var lanes = Schedule.Never.On(DaySlot.Morning, 9 * 60, 12 * 60);
            Assert.That(lanes.MinutesUntilOn(Monday, 6 * 60), Is.EqualTo(3 * 60), "until 9:00, when the Lanes open");
            Assert.That(lanes.MinutesUntilOn(Monday, 12 * 60), Is.EqualTo(21 * 60), "tomorrow at nine");
        }

        [Test]
        public void NextOn_CrossesMidnight_IntoLateNight()
        {
            var dice = Schedule.Never.On(DaySlot.LateNight, 0, 4 * 60);
            Assert.That(dice.MinutesUntilOn(Monday, 22 * 60 + 30), Is.EqualTo(90));
            Assert.That(dice.MinutesUntilOn(Tuesday, 4 * 60 + 30), Is.EqualTo(19 * 60 + 30), "closed for the night: the next midnight");
        }

        [Test]
        public void NextOn_WaitsForTheRightWeekday()
        {
            var league = Schedule.Never.On(DaySlot.Evening, 19 * 60, 22 * 60, DayOfWeek.Tuesday);
            Assert.That(league.MinutesUntilOn(Monday, 19 * 60), Is.EqualTo(GameClock.MinutesPerDay));
            Assert.That(league.MinutesUntilOn(Tuesday, 22 * 60), Is.EqualTo(7 * GameClock.MinutesPerDay - 3 * 60), "next Tuesday at seven");
        }

        [Test]
        public void NextOn_FindsSaturdaysLateNight_OnSundayMorning()
        {
            var saturdayLate = Schedule.Never.On(DaySlot.LateNight, DayOfWeek.Saturday);
            Assert.That(saturdayLate.MinutesUntilOn(Saturday, 23 * 60), Is.EqualTo(60));
            Assert.That(saturdayLate.MinutesUntilOn(Sunday, 60), Is.EqualTo(0));
        }
    
        /// <summary>A shift to close: Kasia's runs into Friday's late night, and stops at midnight other nights.</summary>
        [Test]
        public void UntilOff_RunsOnAcrossSlots_ToTheClose()
        {
            var kasias = Schedule.Never.On(DaySlot.Afternoon).On(DaySlot.Evening)
                .On(DaySlot.LateNight, 0, 2 * 60, DayOfWeek.Friday, DayOfWeek.Saturday);
            Assert.That(kasias.MinutesUntilOff(Monday, 20 * 60), Is.EqualTo(4 * 60));
            Assert.That(kasias.MinutesUntilOff(Friday, 20 * 60), Is.EqualTo(6 * 60), "till 2:00 a.m.");
            Assert.That(kasias.MinutesUntilOff(Monday, 13 * 60), Is.EqualTo(11 * 60), "the afternoon runs into the evening");
            Assert.That(kasias.MinutesUntilOff(Monday, 9 * 60), Is.Zero, "shut");
            Assert.That(Schedule.Always.MinutesUntilOff(Monday, 0), Is.GreaterThanOrEqualTo(7 * GameClock.MinutesPerDay), "never goes off");
        }

        [Test]
        public void ADaysWindows_JoinAcrossSlots_AndCountTheLateNightPastMidnight()
        {
            var kasias = Schedule.Never
                .On(DaySlot.Afternoon)
                .On(DaySlot.Evening)
                .On(DaySlot.LateNight, 0, 2 * 60, DayOfWeek.Friday);

            Assert.That(kasias.WindowsOn(Friday), Is.EqualTo(new[] { (12 * 60, 26 * 60) }));
            Assert.That(kasias.WindowsOn(Monday), Is.EqualTo(new[] { (12 * 60, 24 * 60) }));
        }

        [Test]
        public void ADaysWindows_KeepAGapApart_AndAnOffDayHasNone()
        {
            var split = Schedule.Never
                .On(DaySlot.Morning, 9 * 60, 12 * 60, DayOfWeek.Tuesday)
                .On(DaySlot.Evening, 19 * 60, 22 * 60, DayOfWeek.Tuesday);

            Assert.That(split.WindowsOn(Tuesday), Is.EqualTo(new[] { (9 * 60, 12 * 60), (19 * 60, 22 * 60) }));
            Assert.That(split.WindowsOn(Monday), Is.Empty);
        }
    }
}
