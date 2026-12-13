using System;
using NUnit.Framework;
using Starflare.Game;
using Starflare.State;

namespace Starflare.Tests
{
    /// <summary>
    /// The city's hours as they stand after the time redesign (Mike, 2026-12-13): the dice from
    /// the Lanes' midnight close to about 4 a.m., the Lanes 9:00 a.m. to midnight, league night
    /// Tuesday 7 to 10, the desk's shift
    /// change at 4 p.m.
    /// </summary>
    public class HoursTests
    {
        /// <summary>The next such weekday on or after day 1 (a Monday), at an hour and minute.</summary>
        static GameClock At(DayOfWeek weekday, int hour, int minute = 0)
        {
            int day = 1;
            while (GameClock.WeekdayOf(day) != weekday) day++;
            return new GameClock { Day = day, MinuteOfDay = hour * 60 + minute };
        }

        [TestCase(0, 30, true)]
        [TestCase(22, 30, false)]
        [TestCase(4, 30, false)]
        public void TheDice_RunAfterTheLanesClose(int hour, int minute, bool on)
        {
            foreach (DayOfWeek day in Enum.GetValues(typeof(DayOfWeek)))
                Assert.That(MillstoneBackLot.GameOn(At(day, hour, minute)), Is.EqualTo(on), day.ToString());
        }

        [Test]
        public void LeagueNight_IsTuesdaySevenToTen()
        {
            Assert.That(MillstoneLanes.LeagueOn(At(DayOfWeek.Tuesday, 18, 59)), Is.False);
            Assert.That(MillstoneLanes.LeagueOn(At(DayOfWeek.Tuesday, 19)), Is.True);
            Assert.That(MillstoneLanes.LeagueOn(At(DayOfWeek.Tuesday, 21, 59)), Is.True);
            Assert.That(MillstoneLanes.LeagueOn(At(DayOfWeek.Tuesday, 22)), Is.False, "open bowling till midnight");
            Assert.That(MillstoneLanes.LeagueOn(At(DayOfWeek.Wednesday, 20)), Is.False);
        }

        [Test]
        public void TheLanes_OpenAtNine_AndCloseAtMidnight()
        {
            Assert.That(Hours.Lanes.IsOn(At(DayOfWeek.Monday, 8, 59)), Is.False);
            Assert.That(Hours.Lanes.IsOn(At(DayOfWeek.Monday, 9)), Is.True);
            Assert.That(Hours.Lanes.IsOn(At(DayOfWeek.Monday, 23, 59)), Is.True);
            Assert.That(Hours.Lanes.IsOn(At(DayOfWeek.Tuesday, 0)), Is.False);
            Assert.That(Hours.Lanes.MinutesUntilOn(At(DayOfWeek.Monday, 6)), Is.EqualTo(3 * 60), "until 9:00, when the Lanes open");
        }
    }
}
