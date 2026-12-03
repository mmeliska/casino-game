using System;
using System.Linq;
using NUnit.Framework;
using Starflare.Bowling;
using Starflare.Game;
using Starflare.State;

namespace Starflare.Tests
{
    /// <summary>
    /// Millstone Lanes' bowling calendar and what the venue hands the lane (bowling spec): the
    /// league's Tuesday nights, the short Tuesdays, the lane by the night, Juan's standing, and
    /// tonight's regulars and sub-night teams.
    /// </summary>
    public class LanesTests
    {
        static GameClock At(DayOfWeek weekday, int hour, int minute = 0)
        {
            int day = 7 + (int)weekday;
            return new GameClock { Day = day, MinuteOfDay = hour * 60 + minute };
        }

        [TestCase(DayOfWeek.Tuesday, 18, 59, false)]
        [TestCase(DayOfWeek.Tuesday, 19, 0, true)]
        [TestCase(DayOfWeek.Tuesday, 21, 59, true)]
        [TestCase(DayOfWeek.Tuesday, 22, 0, false)]
        [TestCase(DayOfWeek.Wednesday, 20, 0, false)]
        public void TheLeague_HasTheLanes_TuesdaysSevenToTen(DayOfWeek day, int hour, int minute, bool on)
        {
            Assert.That(MillstoneLanes.LeagueOn(At(day, hour, minute)), Is.EqualTo(on));
        }

        [Test]
        public void LeagueNight_ShowsTheLanesFull_WhereTheArtIsDrawn()
        {
            Func<string, bool> drawn = tag => tag == "lanes_lanes_night" || tag == "lanes_league_night";
            Assert.That(MillstoneLanes.LanesView(At(DayOfWeek.Tuesday, 20), drawn), Is.EqualTo("lanes_league"));
            Assert.That(MillstoneLanes.LanesView(At(DayOfWeek.Tuesday, 22), drawn), Is.EqualTo("lanes_lanes"));
            Assert.That(MillstoneLanes.LanesView(At(DayOfWeek.Wednesday, 20), drawn), Is.EqualTo("lanes_lanes"));
        }

        [Test]
        public void LeagueNight_WithoutTheArt_ShowsTheEverydayLanes()
        {
            Func<string, bool> drawn = tag => tag == "lanes_lanes_night";
            Assert.That(MillstoneLanes.LanesView(At(DayOfWeek.Tuesday, 20), drawn), Is.EqualTo("lanes_lanes"));
        }

        [Test]
        public void ATeamsShort_AboutOneTuesdayInThree_AndOnlyBetweenSixThirtyAndSevenThirty()
        {
            int shortOnes = 0, tuesdays = 0;
            for (int day = 2; day < 2 + 7 * 300; day += 7)
            {
                tuesdays++;
                if (MillstoneLanes.ShortTuesday(day)) shortOnes++;
            }
            Assert.That(shortOnes / (double)tuesdays, Is.InRange(0.25, 0.42));

            int a = Enumerable.Range(0, 100).Select(i => 2 + 7 * i).First(MillstoneLanes.ShortTuesday);
            Assert.That(MillstoneLanes.ShortTonight(new GameClock { Day = a, MinuteOfDay = 18 * 60 + 45 }), Is.True);
            Assert.That(MillstoneLanes.ShortTonight(new GameClock { Day = a, MinuteOfDay = 18 * 60 + 29 }), Is.False);
            Assert.That(MillstoneLanes.ShortTonight(new GameClock { Day = a, MinuteOfDay = 19 * 60 + 30 }), Is.False);
            Assert.That(MillstoneLanes.ShortTonight(new GameClock { Day = a, MinuteOfDay = 18 * 60 + 45 }),
                Is.EqualTo(MillstoneLanes.ShortTonight(new GameClock { Day = a, MinuteOfDay = 18 * 60 + 45 })), "the same on a reload");
        }

        /// <summary>
        /// Jeff and Kristi swap mornings and nights every day: whoever closed last night opens this
        /// morning, and the hours after midnight are still the night clerk's (Mike, 2026-12-02).
        /// </summary>
        [Test]
        public void TheDesk_TheTwoClerksSwapShiftsEveryDay()
        {
            static GameClock At(int day, int minute) => new GameClock { Day = day, MinuteOfDay = minute };
            for (int day = 2; day < 10; day++)
            {
                string morning = MillstoneLanes.ClerkOn(At(day, 9 * 60));
                string night = MillstoneLanes.ClerkOn(At(day, 20 * 60));
                Assert.That(night, Is.Not.EqualTo(morning), "Never on together.");
                Assert.That(MillstoneLanes.ClerkOn(At(day, MillstoneLanes.ShiftChange - 1)), Is.EqualTo(morning));
                Assert.That(MillstoneLanes.ClerkOn(At(day, MillstoneLanes.ShiftChange)), Is.EqualTo(night));
                Assert.That(MillstoneLanes.ClerkOn(At(day + 1, 2 * 60)), Is.EqualTo(night), "After midnight, still last night's shift.");
                Assert.That(MillstoneLanes.ClerkOn(At(day + 1, 9 * 60)), Is.EqualTo(night), "Whoever closed opens.");
            }
            Assert.That(new[] { MillstoneLanes.ClerkOn(At(4, 9 * 60)), MillstoneLanes.ClerkOn(At(5, 9 * 60)) },
                Is.EquivalentTo(new[] { MillstoneLanes.Jeff, MillstoneLanes.Kristi }));
        }

        [Test]
        public void JuansStanding_CountsSubNightsDouble_AndOpenBowlingNever()
        {
            Assert.That(MillstoneLanes.Standing(subNights: 1, challengesWon: 0), Is.EqualTo(MillstoneLanes.Warmer));
            Assert.That(MillstoneLanes.Standing(subNights: 0, challengesWon: 2), Is.EqualTo(MillstoneLanes.Warmer));
            Assert.That(MillstoneLanes.Standing(subNights: 3, challengesWon: 0), Is.EqualTo(MillstoneLanes.Easy));
            Assert.That(MillstoneLanes.Standing(0, 0), Is.EqualTo(0));
        }

        /// <summary>The clerk's lane is 1 to 20, any of them, the same on a reload; lane six plays its own oil (Mike, 2026-12-02).</summary>
        [Test]
        public void TheClerksLane_IsOneToTwenty_AndLaneSixPlaysItsOwnOil()
        {
            var lanes = Enumerable.Range(0, 2000).Select(m => MillstoneLanes.LaneFor(new GameClock { Day = 10 + m / 300, MinuteOfDay = 17 * 60 + m % 300 })).ToList();
            Assert.That(lanes.All(l => l >= 1 && l <= MillstoneLanes.LaneCount), Is.True);
            Assert.That(lanes.Distinct().Count(), Is.EqualTo(20));
            var clock = At(DayOfWeek.Wednesday, 20);
            Assert.That(MillstoneLanes.LaneFor(clock), Is.EqualTo(MillstoneLanes.LaneFor(clock)), "the same on a reload");

            var rules = new BowlingRules();
            var six = MillstoneLanes.Tonight(clock, false, rules, 6);
            var five = MillstoneLanes.Tonight(clock, false, rules, 5);
            var seven = MillstoneLanes.Tonight(clock, false, rules, 17);
            Assert.That(six.Oil.UnitsAt(10, 20), Is.Not.EqualTo(five.Oil.UnitsAt(10, 20)), "lane six's own pattern");
            Assert.That(seven.Oil.UnitsAt(10, 20), Is.EqualTo(five.Oil.UnitsAt(10, 20)), "every other lane the house shot");
        }

        [Test]
        public void AnOpenNight_HasChuyAndTwoFaces_OnALaneWornByTheClock()
        {
            var rules = new BowlingRules();
            var early = MillstoneLanes.Tonight(At(DayOfWeek.Wednesday, 17), false, rules, 1);
            var late = MillstoneLanes.Tonight(At(DayOfWeek.Wednesday, 22, 30), false, rules, 1);
            Assert.That(early.Regulars.Select(b => b.Average), Is.EqualTo(new[] { 185, 160, 135 }));
            Assert.That(early.Regulars[0].Name, Is.EqualTo("Chuy"));
            Assert.That(early.Regulars.Select(b => b.Name), Is.Unique);
            Assert.That(early.Match, Is.Null);
            Assert.That(late.Oil.UnitsAt(10, 20), Is.LessThan(early.Oil.UnitsAt(10, 20)), "The evening's balls have worn the track.");
        }

        [Test]
        public void ASubNight_PutsChuyOnYourTeam_AgainstFour()
        {
            var setup = MillstoneLanes.Tonight(At(DayOfWeek.Tuesday, 18, 45), true, new BowlingRules(), MillstoneLanes.SubLane);
            Assert.That(setup.Match, Is.Not.Null);
            Assert.That(setup.Match.Mates[0].Name, Is.EqualTo("Chuy"));
            Assert.That(setup.Match.Mates.Count, Is.EqualTo(3));
            Assert.That(setup.Match.Opponents.Count, Is.EqualTo(4));
            Assert.That(setup.Match.Mates.Concat(setup.Match.Opponents).Select(b => b.Name), Is.Unique);
            Assert.That(setup.Match.Mates.Concat(setup.Match.Opponents).All(b => b.Average >= 130 && b.Average <= 190), Is.True);
            Assert.That(setup.Match.Games, Is.EqualTo(3));
            Assert.That(setup.Match.SidePot, Is.EqualTo(5));
        }

        [Test]
        public void TheCheckpoints_LandOnTheirNights()
        {
            var state = new PlayerState();
            var story = StoryBridge.Load(null, state);
            Checkpoints.ShortABowler.Apply(state, story);
            Assert.That(MillstoneLanes.ShortTonight(state.Clock), Is.True, "the sub ask is about to fire");
            Assert.That(state.Place, Is.EqualTo(MillstoneLanes.PlaceId));

            state = new PlayerState();
            story = StoryBridge.Load(null, state);
            Checkpoints.LeagueToJuan.Apply(state, story);
            Assert.That(MillstoneLanes.Standing(story.Int(StoryContract.SubNights), story.Int(StoryContract.ChallengesWon)), Is.EqualTo(MillstoneLanes.Easy));
            Assert.That(state.Clock.Weekday, Is.EqualTo(DayOfWeek.Wednesday));
        }
    }
}
