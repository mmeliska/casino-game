using NUnit.Framework;
using Starflare.State;
using UnityEngine;

namespace Starflare.Tests
{
    /// <summary>
    /// Sleep for the hours you pick, buying back hours awake, and the tired mark (time-and-day-slots
    /// §6, §7; Mike, 2026-12-14): a real sleep, 6 hours or more, takes 2 hours off an hour, a nap 1.
    /// </summary>
    public class RestTests
    {
        /// <summary>A state on day 3 at <paramref name="minuteOfDay"/>, this many hours awake.</summary>
        static PlayerState At(int minuteOfDay, int hoursAwake = 0)
        {
            var state = new PlayerState();
            state.Clock.Day = 3;
            state.Clock.MinuteOfDay = minuteOfDay;
            state.SetHoursAwake(hoursAwake);
            return state;
        }

        /// <summary>Hours slept, and the hours awake left after 20 awake: naps one for one, six or more two for one.</summary>
        [TestCase(1, 19)]
        [TestCase(2, 18)]
        [TestCase(4, 16)]
        [TestCase(6, 8)]
        [TestCase(8, 4)]
        public void Sleep_BuysBackHoursAwake(int hours, int left)
        {
            var state = At(2 * 60, hoursAwake: 20);
            state.Sleep(hours);
            Assert.That(state.HoursAwake, Is.EqualTo(left));
        }

        /// <summary>You sleep what you pick, whatever the hour: no 6:00 floor, no oversleeping (Mike, 2026-12-14).</summary>
        [TestCase(17 * 60, 8, 1 * 60, 4)]
        [TestCase(22 * 60, 8, 6 * 60, 4)]
        [TestCase(3 * 60, 8, 11 * 60, 3)]
        [TestCase(14 * 60, 2, 16 * 60, 3)]
        public void Sleep_MovesTheClockTheHoursPicked(int bed, int hours, int wake, int day)
        {
            var state = At(bed, hoursAwake: 30);
            state.Sleep(hours);
            Assert.That(state.Clock.MinuteOfDay, Is.EqualTo(wake));
            Assert.That(state.Clock.Day, Is.EqualTo(day));
        }

        [Test]
        public void Sleep_NeverGoesBelowRested()
        {
            var state = At(22 * 60, hoursAwake: 6);
            state.Sleep(8);
            Assert.That(state.MinutesAwake, Is.EqualTo(0));
            state.PassTime(60);
            Assert.That(state.HoursAwake, Is.EqualTo(1));
        }

        /// <summary>The minutes count too: 18:30 awake, a one-hour nap leaves 17:30.</summary>
        [Test]
        public void Sleep_KeepsTheMinutes()
        {
            var state = At(2 * 60, hoursAwake: 18);
            state.PassTime(30);
            state.Sleep(1);
            Assert.That(state.MinutesAwake, Is.EqualTo(17 * 60 + 30));
        }

        [Test]
        public void Sleep_ZeroHours_IsRefused() =>
            Assert.That(() => At(0).Sleep(0), Throws.InstanceOf<System.ArgumentOutOfRangeException>());

        /// <summary>Waiting, play, trips and jobs all count as time awake (§5).</summary>
        [Test]
        public void EverythingThatMovesTheClock_CountsAsTimeAwake()
        {
            var state = At(8 * 60);
            state.PassTime(60);
            state.ApplyRoundResult(0, 60);
            state.MoveTo("kasias-tap", 60);
            state.WorkShift(60, 4);
            Assert.That(state.HoursAwake, Is.EqualTo(7));
        }

        [Test]
        public void HoursAwake_RunPastMidnight()
        {
            var state = At(20 * 60);
            state.PassTime(7 * 60 + 59);
            Assert.That(state.HoursAwake, Is.EqualTo(7));
            Assert.That(state.MinutesAwake, Is.EqualTo(7 * 60 + 59));
        }

        [Test]
        public void TiredMark_ShowsAtEighteenHours_ExhaustedAtTwentyFour()
        {
            var state = At(6 * 60);
            state.PassTime(17 * 60 + 59);
            Assert.That(state.Tired, Is.False);
            state.PassTime(1);
            Assert.That(state.Tired, Is.True);
            Assert.That(state.Exhausted, Is.False);
            state.PassTime(6 * 60);
            Assert.That(state.Exhausted, Is.True);
        }

        /// <summary>A nap can lift the tired mark for a while: 19 awake, two hours' nap, 17.</summary>
        [Test]
        public void ANap_LiftsTheMark()
        {
            var state = At(14 * 60, hoursAwake: 19);
            state.Sleep(2);
            Assert.That(state.Tired, Is.False);
            Assert.That(state.HoursAwake, Is.EqualTo(17));
        }

        /// <summary>Every number is a setting (Mike, 2026-12-13): changing them changes the rules.</summary>
        [Test]
        public void TheNumbers_AreSettings()
        {
            var state = At(0, hoursAwake: 20);
            state.Rest = new Rest { FullSleepFrom = 4, FullSleepRate = 3, NapRate = 0, TiredAt = 2 };
            state.Sleep(2);
            Assert.That(state.HoursAwake, Is.EqualTo(20), "naps buy nothing here");
            state.Sleep(4);
            Assert.That(state.HoursAwake, Is.EqualTo(8));
            Assert.That(state.Tired, Is.True);
        }

        [Test]
        public void TheRoom_OffersOneToEightHours() =>
            Assert.That(new Rest().SleepChoices, Is.EqualTo(new[] { 1, 2, 4, 6, 8 }));

        /// <summary>Checkpoints and the debug panel count days with it: the next 6:00 a.m. whatever the hour, fully rested.</summary>
        [TestCase(10 * 60, 4)]
        [TestCase(23 * 60, 4)]
        [TestCase(2 * 60, 3)]
        public void ToNextMorning_LandsOnSix(int from, int day)
        {
            var state = At(from, hoursAwake: 30);
            state.ToNextMorning();
            Assert.That(state.Clock.TimeLabel, Is.EqualTo("6:00 AM"));
            Assert.That(state.Clock.Day, Is.EqualTo(day));
            Assert.That(state.HoursAwake, Is.EqualTo(0));
        }

        /// <summary>Moderately tired on arrival, with enough in you to last till 2:00 a.m. (Mike, 2026-12-14).</summary>
        [Test]
        public void NewGame_ArrivesTwelveHoursAwake()
        {
            var state = new PlayerState();
            Assert.That(state.HoursAwake, Is.EqualTo(12));
            state.PassTime(6 * 60 - 1);
            Assert.That(state.Tired, Is.False);
            state.PassTime(1);
            Assert.That(state.Clock.TimeLabel, Is.EqualTo("2:00 AM"));
            Assert.That(state.Tired, Is.True);
        }

        [Test]
        public void SetHoursAwake_RaisesChanged()
        {
            var state = new PlayerState();
            int changes = 0;
            state.Changed += () => changes++;
            state.SetHoursAwake(19);
            Assert.That(state.Tired, Is.True);
            Assert.That(changes, Is.EqualTo(1));
        }

        [Test]
        public void HoursAwake_SurviveAJsonRoundTrip_AndTheNumbersDont()
        {
            var state = new PlayerState();
            state.Rest.TiredAt = 3;
            state.PassTime(90);
            state.SetHoursAwake(5);
            var loaded = JsonUtility.FromJson<PlayerState>(JsonUtility.ToJson(state));
            Assert.That(loaded.HoursAwake, Is.EqualTo(5));
            Assert.That(loaded.Rest.TiredAt, Is.EqualTo(Rest.DefaultTiredAt));
        }
    }
}
