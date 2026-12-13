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

        [Test]
        public void KasiasTap_OpensAtNoon_AndClosesAtMidnight_TwoOnFridayAndSaturday()
        {
            Assert.That(Hours.Kasias.IsOn(At(DayOfWeek.Tuesday, 10)), Is.False, "the bar-back stocks it");
            Assert.That(Hours.Kasias.IsOn(At(DayOfWeek.Tuesday, 13)), Is.True);
            Assert.That(Hours.Kasias.IsOn(At(DayOfWeek.Tuesday, 23, 59)), Is.True);
            Assert.That(Hours.Kasias.IsOn(At(DayOfWeek.Tuesday, 1)), Is.False, "Monday's late night: shut at midnight");
            Assert.That(Hours.Kasias.IsOn(At(DayOfWeek.Saturday, 1)), Is.True, "Friday's late night, till 2");
            Assert.That(Hours.Kasias.IsOn(At(DayOfWeek.Sunday, 1, 59)), Is.True, "Saturday's late night, till 2");
            Assert.That(Hours.Kasias.IsOn(At(DayOfWeek.Saturday, 2, 30)), Is.False, "after last call");
            Assert.That(Hours.Kasias.IsOn(At(DayOfWeek.Friday, 1)), Is.False, "Thursday's late night");
        }

        [Test]
        public void RosasTable_IsWednesdayToSundayEvenings_AndFridayAndSaturdayLate()
        {
            Assert.That(Hours.RosasTable.IsOn(At(DayOfWeek.Monday, 20)), Is.False, "her night off");
            Assert.That(Hours.RosasTable.IsOn(At(DayOfWeek.Tuesday, 20)), Is.False, "her night off: a Lanes night");
            Assert.That(Hours.RosasTable.IsOn(At(DayOfWeek.Wednesday, 18)), Is.True);
            Assert.That(Hours.RosasTable.IsOn(At(DayOfWeek.Sunday, 23)), Is.True);
            Assert.That(Hours.RosasTable.IsOn(At(DayOfWeek.Wednesday, 15)), Is.False, "the bar's open, the back room isn't");
            Assert.That(Hours.RosasTable.IsOn(At(DayOfWeek.Thursday, 0, 30)), Is.False, "Wednesday ends at midnight");
            Assert.That(Hours.RosasTable.IsOn(At(DayOfWeek.Saturday, 1)), Is.True, "Friday's late night");
            Assert.That(Hours.RosasTable.IsOn(At(DayOfWeek.Saturday, 2)), Is.False, "last call");
        }

        [Test]
        public void TheDryPlacesClose_TheMotelBridgeheadAndTheFlareNever()
        {
            for (int minute = 0; minute < 7 * GameClock.MinutesPerDay; minute += 30)
            {
                var clock = new GameClock { Day = 1 + minute / GameClock.MinutesPerDay, MinuteOfDay = minute % GameClock.MinutesPerDay };
                Assert.That(Hours.Motel.IsOn(clock) && Hours.Bridgehead.IsOn(clock) && Hours.Flare.IsOn(clock), Is.True, clock.DateLabel);
            }
        }

        [Test]
        public void TheClosedFront_SaysWhenItOpens()
        {
            Assert.That(Hours.OpensLine(Hours.Lanes, At(DayOfWeek.Monday, 7)), Is.EqualTo("Opens at 9:00 AM"));
            Assert.That(Hours.OpensLine(Hours.Kasias, At(DayOfWeek.Tuesday, 1)), Is.EqualTo("Opens at 12:00 PM"), "at 1 a.m., noon is today");
            Assert.That(Hours.OpensLine(Hours.RosasTable, At(DayOfWeek.Tuesday, 20)), Is.EqualTo("Opens tomorrow at 6:00 PM"));
            Assert.That(Hours.OpensLine(Hours.RosasTable, At(DayOfWeek.Monday, 20)), Is.EqualTo("Opens Wednesday at 6:00 PM"));
        }

        /// <summary>A wait stops at the next slot or the next opening you know of, whichever is sooner (plan, section 5).</summary>
        [Test]
        public void AWait_StopsAtTheNextOpening_OrTheNextSlot()
        {
            var lanes = ("Millstone Lanes", Hours.Lanes);
            var kasias = ("Kasia's Tap", Hours.Kasias);

            Assert.That(City.WaitStop(At(DayOfWeek.Monday, 6), new[] { lanes, kasias }), Is.EqualTo((3 * 60, "Millstone Lanes opens")));
            Assert.That(City.WaitStop(At(DayOfWeek.Monday, 10), new[] { lanes, kasias }), Is.EqualTo((2 * 60, "Kasia's Tap opens")),
                "an opening on the slot's edge is said as the opening");
            Assert.That(City.WaitStop(At(DayOfWeek.Monday, 20), new[] { lanes, kasias }), Is.EqualTo((4 * 60, "midnight")),
                "both open: nothing to wait for but the slot");
            Assert.That(City.WaitStop(At(DayOfWeek.Monday, 6, 30), new (string, Schedule)[0]), Is.EqualTo((330, "the afternoon")));
        }

        /// <summary>What the room's waiting lesson says: the soonest place on your map to open, or nothing if one's open.</summary>
        [Test]
        public void TheNextOpening_IsTheSoonestShutPlace()
        {
            var lanes = ("Millstone Lanes", Hours.Lanes);
            var kasias = ("Kasia's Tap", Hours.Kasias);
            Assert.That(City.NextOpeningOf(At(DayOfWeek.Tuesday, 6), new[] { kasias }), Is.EqualTo("Kasia's Tap opens at 12:00 PM"));
            Assert.That(City.NextOpeningOf(At(DayOfWeek.Tuesday, 6), new[] { kasias, lanes }), Is.EqualTo("Millstone Lanes opens at 9:00 AM"));
            Assert.That(City.NextOpeningOf(At(DayOfWeek.Tuesday, 10), new[] { kasias, lanes }), Is.Null, "the Lanes are open");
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
