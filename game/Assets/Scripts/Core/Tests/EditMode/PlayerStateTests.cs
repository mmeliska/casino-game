using System;
using NUnit.Framework;
using Starflare.State;
using UnityEngine;

namespace Starflare.Tests
{
    public class PlayerStateTests
    {
        [Test]
        public void BestBankroll_OnlyGoesUp()
        {
            var state = new PlayerState();
            state.ApplyRoundResult(100, 0);
            Assert.That(state.BestBankroll, Is.EqualTo(300));

            state.ApplyRoundResult(-150, 0);
            Assert.That(state.BankrollNow, Is.EqualTo(150));
            Assert.That(state.BestBankroll, Is.EqualTo(300));
        }

        /// <summary>A sale from a venue's box settles the cash and keeps the box, in one change.</summary>
        [Test]
        public void ABoxSale_KeepsTheBox_AndSettlesLikeARound()
        {
            var state = new PlayerState();
            int changes = 0;
            state.Changed += () => changes++;
            var box = new TicketBox { Id = "kasias-tap", Number = 1, TicketsLeft = 290, WinnersLeft = new[] { 1, 2, 7, 38 } };

            state.ApplyBoxSale(box, 4, 3);

            Assert.That(changes, Is.EqualTo(1));
            Assert.That(state.BankrollNow, Is.EqualTo(PlayerState.StartingBankroll + 4));
            Assert.That(state.RoundsPlayed, Is.EqualTo(1));
            Assert.That(state.BoxAt("kasias-tap").TicketsLeft, Is.EqualTo(290));
            Assert.That(state.BoxAt("bridgehead"), Is.Null);

            box.TicketsLeft = 280;
            Assert.That(state.BoxAt("kasias-tap").TicketsLeft, Is.EqualTo(290), "the state kept its own copy");
            state.BoxAt("kasias-tap").WinnersLeft[0] = 0;
            Assert.That(state.BoxAt("kasias-tap").WinnersLeft[0], Is.EqualTo(1), "and hands out copies");

            state.ApplyBoxSale(new TicketBox { Id = "kasias-tap", Number = 2, TicketsLeft = 300, WinnersLeft = new[] { 1, 2, 8, 40 } }, -10, 0);
            Assert.That(state.Boxes.Count, Is.EqualTo(1), "one box per venue");
            Assert.That(state.BoxAt("kasias-tap").Number, Is.EqualTo(2));
        }

        [Test]
        public void BestBankroll_CountsOnlyYourOwnMoney()
        {
            var state = new PlayerState { Debts = 100 };
            state.ApplyRoundResult(50, 0);
            Assert.That(state.OwnMoney, Is.EqualTo(150));
            Assert.That(state.BestBankroll, Is.EqualTo(PlayerState.StartingBankroll));
        }

        /// <summary>The bug this clock fixed: play through the afternoon and it's night.</summary>
        [Test]
        public void Rounds_RunTheClockOnIntoTheNextPart()
        {
            var state = new PlayerState();
            state.ToNextMorning();
            state.PassTime(GameClock.AfternoonStart - GameClock.MorningStart + 5 * 60);
            for (int i = 0; i < 12; i++) state.ApplyRoundResult(0, 10);

            Assert.That(state.RoundsPlayed, Is.EqualTo(12));
            Assert.That(state.Clock.TimeLabel, Is.EqualTo("7:00 PM"));
            Assert.That(state.Clock.Slot, Is.EqualTo(DaySlot.Evening));
            Assert.That(state.Clock.Day, Is.EqualTo(2));
        }

        [TestCase(0, DaySlot.LateNight)]
        [TestCase(359, DaySlot.LateNight)]
        [TestCase(360, DaySlot.Morning)]
        [TestCase(720, DaySlot.Afternoon)]
        [TestCase(1079, DaySlot.Afternoon)]
        [TestCase(1080, DaySlot.Evening)]
        [TestCase(1439, DaySlot.Evening)]
        public void Clock_ReadsThePartFromTheHour(int minuteOfDay, DaySlot part)
        {
            Assert.That(new GameClock { MinuteOfDay = minuteOfDay }.Slot, Is.EqualTo(part));
        }

        /// <summary>The date changes at midnight: past midnight on Saturday is Sunday (Mike, 2026-11-05).</summary>
        [Test]
        public void Clock_ChangesTheDateAtMidnight()
        {
            var clock = new GameClock { MinuteOfDay = 23 * 60 };
            clock.Advance(90);
            Assert.That(clock.Day, Is.EqualTo(2));
            Assert.That(clock.TimeLabel, Is.EqualTo("12:30 AM"));
            Assert.That(clock.Slot, Is.EqualTo(DaySlot.LateNight));
        }

        /// <summary>The phone counts through a trip that runs past midnight without a clock of its own.</summary>
        [TestCase(19 * 60 + 5, "7:05 PM")]
        [TestCase(23 * 60 + 50 + 30, "12:20 AM")]
        [TestCase(-10, "11:50 PM")]
        [TestCase(12 * 60 + 15, "12:15 PM")]
        public void Clock_LabelsAnyMinute(int minuteOfDay, string label)
        {
            Assert.That(GameClock.TimeLabelAt(minuteOfDay), Is.EqualTo(label));
        }

        [TestCase(7 * 60, 5 * 60, DaySlot.Afternoon)]
        [TestCase(15 * 60, 3 * 60, DaySlot.Evening)]
        [TestCase(20 * 60, 4 * 60, DaySlot.LateNight)]
        [TestCase(1 * 60, 5 * 60, DaySlot.Morning)]
        public void Clock_KnowsHowLongUntilTheNextPart(int minuteOfDay, int minutes, DaySlot next)
        {
            var clock = new GameClock { MinuteOfDay = minuteOfDay };
            Assert.That(clock.NextSlot, Is.EqualTo(next));
            Assert.That(clock.MinutesToNextSlot, Is.EqualTo(minutes));
            clock.Advance(clock.MinutesToNextSlot);
            Assert.That(clock.Slot, Is.EqualTo(next));
        }

        [Test]
        public void Waiting_MovesTheClock_AndNoTimeIsNoChange()
        {
            var state = new PlayerState();
            int changes = 0;
            state.Changed += () => changes++;
            state.PassTime(0);
            Assert.That(changes, Is.EqualTo(0));
            state.PassTime(45);
            Assert.That(state.Clock.TimeLabel, Is.EqualTo("8:45 PM"));
            Assert.That(changes, Is.EqualTo(1));
            Assert.Throws<ArgumentOutOfRangeException>(() => state.PassTime(-1));
        }

        [Test]
        public void Travel_TakesItsMinutes_ButStayingPutTakesNone()
        {
            var state = new PlayerState();
            state.MoveTo(state.Place, 30);
            Assert.That(state.Clock.TimeLabel, Is.EqualTo("8:00 PM"));
            state.MoveTo("kasias-tap", 30);
            Assert.That(state.Clock.TimeLabel, Is.EqualTo("8:30 PM"));
        }

        [Test]
        public void NewGame_StartsAtEightOnTheFirstNightWith200()
        {
            var state = new PlayerState();
            Assert.That(state.BankrollNow, Is.EqualTo(200));
            Assert.That(state.Clock.Day, Is.EqualTo(1));
            Assert.That(state.Clock.Slot, Is.EqualTo(DaySlot.Evening));
            Assert.That(state.Clock.TimeLabel, Is.EqualTo("8:00 PM"));
        }

        [Test]
        public void Borrowing_AddsCashAndDebt_ButNotBestBankroll()
        {
            var state = new PlayerState();
            state.ApplyRoundResult(-200, 0);
            state.Borrow(50);

            Assert.That(state.BankrollNow, Is.EqualTo(50));
            Assert.That(state.Debts, Is.EqualTo(50));
            Assert.That(state.OwnMoney, Is.EqualTo(0));
            Assert.That(state.BestBankroll, Is.EqualTo(PlayerState.StartingBankroll));

            state.ApplyRoundResult(100, 0);
            state.Repay(50);
            Assert.That(state.BankrollNow, Is.EqualTo(100));
            Assert.That(state.Debts, Is.EqualTo(0));
        }

        [Test]
        public void Repay_NeedsTheCashAndAnOpenDebt()
        {
            var state = new PlayerState();
            Assert.Throws<ArgumentOutOfRangeException>(() => state.Repay(10));

            state.Borrow(50);
            state.ApplyRoundResult(-240, 0);
            Assert.Throws<InvalidOperationException>(() => state.Repay(50));
        }

        [Test]
        public void Clock_ShowsTheTimeOfDay()
        {
            var clock = new GameClock();
            Assert.That(clock.TimeLabel, Is.EqualTo("6:00 AM"));
            clock.Advance(24);
            Assert.That(clock.TimeLabel, Is.EqualTo("6:24 AM"));
        }

        [Test]
        public void ToNextMorning_StartsANewDay()
        {
            var clock = new GameClock();
            clock.Advance(100);
            clock.ToNextMorning();

            Assert.That(clock.Day, Is.EqualTo(2));
            Assert.That(clock.Slot, Is.EqualTo(DaySlot.Morning));
            Assert.That(clock.TimeLabel, Is.EqualTo("6:00 AM"));
        }

        /// <summary>Turning in at 2 a.m. after Saturday night: the date's already Sunday, so you wake Sunday.</summary>
        [Test]
        public void ToNextMorning_BeforeDawn_WakesTheSameDate()
        {
            var clock = new GameClock { Day = 5, MinuteOfDay = 2 * 60 };
            clock.ToNextMorning();
            Assert.That(clock.Day, Is.EqualTo(5));
            Assert.That(clock.TimeLabel, Is.EqualTo("6:00 AM"));
        }

        [Test]
        public void Clock_StartsOnMayFourthInSpring()
        {
            var clock = new GameClock();
            Assert.That(clock.DateLabel, Is.EqualTo("Mon, May 4, Year 1"));
            Assert.That(clock.Season, Is.EqualTo(Season.Spring));
        }

        [TestCase(28, "Sun, May 31, Year 1", Season.Spring)]
        [TestCase(29, "Mon, Jun 1, Year 1", Season.Summer)]
        [TestCase(121, "Tue, Sep 1, Year 1", Season.Fall)]
        [TestCase(212, "Tue, Dec 1, Year 1", Season.Winter)]
        [TestCase(242, "Thu, Dec 31, Year 1", Season.Winter)]
        [TestCase(243, "Fri, Jan 1, Year 2", Season.Winter)]
        [TestCase(301, "Sun, Feb 28, Year 2", Season.Winter)]
        [TestCase(302, "Mon, Mar 1, Year 2", Season.Spring)]
        [TestCase(608, "Sat, Jan 1, Year 3", Season.Winter)]
        public void Clock_DatesFollowTheCalendar(int day, string date, Season season)
        {
            var clock = new GameClock { Day = day };
            Assert.That(clock.DateLabel, Is.EqualTo(date));
            Assert.That(clock.Season, Is.EqualTo(season));
        }

        [TestCase(1, DayOfWeek.Monday, 6)]
        [TestCase(5, DayOfWeek.Friday, 6)]
        [TestCase(6, DayOfWeek.Saturday, 13)]
        [TestCase(7, DayOfWeek.Sunday, 13)]
        [TestCase(243, DayOfWeek.Friday, 244)]
        public void Clock_KnowsTheWeekdayAndTheNextSaturday(int day, DayOfWeek weekday, int nextSaturday)
        {
            var clock = new GameClock { Day = day };
            Assert.That(clock.Weekday, Is.EqualTo(weekday));
            Assert.That(clock.NextSaturday, Is.EqualTo(nextSaturday));
        }

        // Day 4 is Thursday, 5 Friday, 6 Saturday, 7 Sunday.
        [TestCase(4, GameClock.EveningStart, false)]
        [TestCase(5, GameClock.AfternoonStart, false)]
        [TestCase(5, GameClock.EveningStart, true)]
        [TestCase(6, 60, true)]
        [TestCase(6, GameClock.EveningStart, true)]
        [TestCase(7, 60, true)]
        [TestCase(7, GameClock.MorningStart, false)]
        [TestCase(7, GameClock.EveningStart, false)]
        public void Clock_KnowsAWeekendNight_SmallHoursIncluded(int day, int minute, bool weekend)
        {
            var clock = new GameClock { Day = day, MinuteOfDay = minute };
            Assert.That(clock.WeekendNight, Is.EqualTo(weekend));
        }

        [Test]
        public void State_SurvivesAJsonRoundTrip()
        {
            var state = new PlayerState();
            state.ApplyRoundResult(250, 24);
            state.ToNextMorning();

            var loaded = JsonUtility.FromJson<PlayerState>(JsonUtility.ToJson(state));
            Assert.That(loaded.BankrollNow, Is.EqualTo(450));
            Assert.That(loaded.BestBankroll, Is.EqualTo(450));
            Assert.That(loaded.RoundsPlayed, Is.EqualTo(1));
            Assert.That(loaded.Clock.Day, Is.EqualTo(2));
        }

        /// <summary>Kasia's bar-back shift (A1.3): sixty in cash, and about four hours.</summary>
        [Test]
        public void AShift_PaysInCash_AndTakesItsHours()
        {
            var state = new PlayerState();
            state.ApplyRoundResult(0, 30);
            state.WorkShift(60, 4);
            Assert.That(state.BankrollNow, Is.EqualTo(260));
            Assert.That(state.BestBankroll, Is.EqualTo(260));
            Assert.That(state.Clock.TimeLabel, Is.EqualTo("12:30 AM"));
            Assert.That(state.Clock.Day, Is.EqualTo(2));
        }

        /// <summary>Kasia's mornings end as she opens, not a whole number of hours after you knock.</summary>
        [Test]
        public void AShiftToTheMinute_EndsOnTheMinute()
        {
            var state = new PlayerState();
            int before = state.Clock.Stamp, cash = state.BankrollNow;
            state.WorkMinutes(60, 255);
            Assert.That(state.BankrollNow, Is.EqualTo(cash + 60));
            Assert.That(state.Clock.Stamp, Is.EqualTo(before + 255));
            Assert.Throws<ArgumentOutOfRangeException>(() => state.WorkMinutes(60, -1));
        }

        [Test]
        public void Leaning_MovesOneScale_TowardThatPole()
        {
            var state = new PlayerState();
            state.Lean("crooked");
            state.Lean("crooked");
            state.Lean("generous");
            state.Lean("flaky");
            Assert.That(state.Scales.Straight, Is.EqualTo(-2));
            Assert.That(state.Scales.Generous, Is.EqualTo(1));
            Assert.That(state.Scales.Reliable, Is.EqualTo(-1));
            Assert.That(state.Scales.Ruthless, Is.EqualTo(0));

            var loaded = JsonUtility.FromJson<PlayerState>(JsonUtility.ToJson(state));
            Assert.That(loaded.Scales.Straight, Is.EqualTo(-2));
        }

        [Test]
        public void EveryPole_IsAScaleStep()
        {
            var state = new PlayerState();
            foreach (string pole in Scales.Poles) state.Lean(pole);
            Assert.That(state.Scales.Generous + state.Scales.Reliable + state.Scales.Ruthless + state.Scales.Straight, Is.EqualTo(0));
        }

        [Test]
        public void NewGame_StartsUnsignedAtTheMotel()
        {
            var state = new PlayerState();
            Assert.That(state.HasSigned, Is.False);
            Assert.That(state.Place, Is.EqualTo("slack-water"));
        }

        [Test]
        public void SigningTheRegister_KeepsTheTrimmedNameAndBox()
        {
            var state = new PlayerState();
            state.SignRegister("  Sam Novak ", RegisterBox.PreferNotToAnswer);

            Assert.That(state.HasSigned, Is.True);
            Assert.That(state.Name, Is.EqualTo("Sam Novak"));
            Assert.That(state.Box, Is.EqualTo(RegisterBox.PreferNotToAnswer));

            var loaded = JsonUtility.FromJson<PlayerState>(JsonUtility.ToJson(state));
            Assert.That(loaded.Name, Is.EqualTo("Sam Novak"));
            Assert.That(loaded.Box, Is.EqualTo(RegisterBox.PreferNotToAnswer));
        }

        [Test]
        public void SigningTheRegister_NeedsANameAndABox_AndHappensOnce()
        {
            var state = new PlayerState();
            Assert.Throws<ArgumentException>(() => state.SignRegister("   ", RegisterBox.Ms));
            Assert.Throws<ArgumentException>(() => state.SignRegister("Sam", RegisterBox.Unticked));

            state.SignRegister("Sam", RegisterBox.Ms);
            Assert.Throws<InvalidOperationException>(() => state.SignRegister("Alex", RegisterBox.Mr));
            Assert.That(state.Name, Is.EqualTo("Sam"));
        }

        [Test]
        public void RetickingTheBox_NeedsASignedRegister_AndKeepsTheName()
        {
            var state = new PlayerState();
            Assert.Throws<InvalidOperationException>(() => state.RetickBox(RegisterBox.Mr));

            state.SignRegister("Sam", RegisterBox.Ms);
            int changes = 0;
            state.Changed += () => changes++;
            state.RetickBox(RegisterBox.Mr);
            Assert.That(state.Box, Is.EqualTo(RegisterBox.Mr));
            Assert.That(state.Name, Is.EqualTo("Sam"));
            Assert.That(changes, Is.EqualTo(1));
            Assert.Throws<ArgumentException>(() => state.RetickBox(RegisterBox.Unticked));
        }

        [Test]
        public void Changed_FiresOncePerSettledChange()
        {
            var state = new PlayerState();
            int changes = 0;
            state.Changed += () => changes++;

            state.SignRegister("Sam", RegisterBox.Mr);
            state.ApplyRoundResult(10, 5);
            state.Spend(5);
            state.Earn(5);
            state.Borrow(20);
            state.Repay(20);
            state.Sleep(8);
            state.MoveTo("kasias-tap");
            state.WorkShift(60, 4);
            state.Lean("straight");
            state.PassTime(60);
            Assert.That(changes, Is.EqualTo(11));
        }

        [Test]
        public void Changed_DoesNotFireForARefusedChange_OrStayingPut()
        {
            var state = new PlayerState();
            int changes = 0;
            state.Changed += () => changes++;

            Assert.Throws<InvalidOperationException>(() => state.Spend(1000));
            Assert.Throws<ArgumentOutOfRangeException>(() => state.Repay(1));
            Assert.Throws<ArgumentException>(() => state.SignRegister("", RegisterBox.Mr));
            state.MoveTo(state.Place);
            Assert.Throws<ArgumentException>(() => state.Lean("lucky"));
            Assert.That(changes, Is.EqualTo(0));
        }

        [Test]
        public void Changed_IsNotSaved()
        {
            var state = new PlayerState();
            state.Changed += () => throw new Exception("should not be serialised");
            Assert.That(JsonUtility.ToJson(state), Does.Not.Contain("Changed"));
        }
    }
}
