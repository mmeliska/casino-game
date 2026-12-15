using System;
using System.Collections.Generic;
using NUnit.Framework;
using Starflare.Game;
using Starflare.State;

namespace Starflare.Tests
{
    /// <summary>
    /// "Always something to do" (time redesign, section 4; Mike, 2026-12-13): at every slot of the
    /// week and every stage of the story, at least one place you can reach is open with a game or a
    /// job. Every open place has a game that needs nobody (the machines at Kasia's, the Lanes,
    /// Bridgehead), so a place's own hours stand for its machines; Rosa's table and Juan's dice are
    /// checked on their own hours. Walks all 28 cells (7 weekdays by 4 slots) at each stage, as the
    /// debug checkpoints bring a game there.
    /// </summary>
    public class SomethingToDoTests
    {
        static string _json;

        [OneTimeSetUp]
        public void CompileTheStory() => _json = StoryContractTests.CompileTheGamesStory();

        /// <summary>What there is to play, when you can reach it, and its hours.</summary>
        static readonly (string what, Func<StoryBridge, bool> reachable, Schedule hours)[] Games =
        {
            ("Kasia's machines", KasiasTap.OnMapFor, Hours.Kasias),
            ("Rosa's table", s => s.Flag(StoryContract.BackRoomOpen), Hours.RosasTable),
            ("the Lanes", MillstoneLanes.OnMapFor, Hours.Lanes),
            // Round the back from the lot out front, shut or not (MillstoneLanes.ShowOutside).
            ("Juan's dice", s => s.Met(StoryContract.People.Juan), Hours.Dice),
            ("Bridgehead", Bridgehead.OnMapFor, Hours.Bridgehead),
            ("the Flare", TheFlare.OnMapFor, Hours.Flare),
        };

        /// <summary>The stages: night one; after the coupon run, the Lanes; after the wedding, Bridgehead; over the bridge, the Flare.</summary>
        static IEnumerable<Checkpoint> Stages => new[]
        {
            Checkpoints.NightOneDone, Checkpoints.JuanHasTheBox, Checkpoints.WorkedTheWedding, Checkpoints.AtTheFlare,
        };

        /// <summary>
        /// The gaps the design allows, before the Lanes are on the map: late night, when the answer
        /// is sleep (plan, section 4), and the morning after night one, before Kasia's opens at
        /// noon, which teaches waiting (the room's <c>nothing_open</c>; Mike, 2026-12-13).
        /// </summary>
        static bool GapAllowed(StoryBridge story, DaySlot slot) =>
            !MillstoneLanes.OnMapFor(story) && (slot == DaySlot.LateNight || slot == DaySlot.Morning);

        /// <summary>Sampled through each cell: open at any of these minutes counts for the slot.</summary>
        const int Step = 15;

        [TestCaseSource(nameof(Stages))]
        public void EverySlotOfTheWeek_HasSomethingOpen(Checkpoint stage)
        {
            var state = new PlayerState();
            var story = new StoryBridge(_json, null, state);
            stage.Apply(state, story);

            var empty = new List<string>();
            for (int day = 1; day <= 7; day++)
                foreach (DaySlot slot in Enum.GetValues(typeof(DaySlot)))
                {
                    if (GapAllowed(story, slot)) continue;
                    if (!SomethingOpen(story, day, slot))
                        empty.Add($"{GameClock.WeekdayOf(day)} {GameClock.NameOf(slot)}");
                }
            Assert.That(empty, Is.Empty, $"Nothing open at {stage}");
        }

        /// <summary>The stages add what they should, so the walk above is over the right places.</summary>
        [Test]
        public void EachStage_AddsItsPlace()
        {
            Assert.That(Reachable(Checkpoints.NightOneDone), Is.EquivalentTo(new[] { "Kasia's machines" }));
            Assert.That(Reachable(Checkpoints.JuanHasTheBox), Is.EquivalentTo(new[] { "Kasia's machines", "the Lanes", "Juan's dice" }));
            Assert.That(Reachable(Checkpoints.WorkedTheWedding),
                Is.EquivalentTo(new[] { "Kasia's machines", "Rosa's table", "the Lanes", "Juan's dice" }), "Bridgehead waits for Juan's word");
            Assert.That(Reachable(Checkpoints.OverTheBridge),
                Is.EquivalentTo(new[] { "Kasia's machines", "Rosa's table", "the Lanes", "Juan's dice", "Bridgehead" }));
            Assert.That(Reachable(Checkpoints.AtTheFlare), Does.Contain("the Flare"));
        }

        /// <summary>The one gap the design allows by name: late night before the Lanes, on a weeknight.</summary>
        [Test]
        public void NightOne_LateOnAWeeknight_HasNothingOpen_SoYouSleep()
        {
            var state = new PlayerState();
            var story = new StoryBridge(_json, null, state);
            Checkpoints.NightOneDone.Apply(state, story);
            Assert.That(SomethingOpen(story, 2, DaySlot.LateNight), Is.False, "Tuesday's late night");
            Assert.That(SomethingOpen(story, 5, DaySlot.LateNight), Is.True, "Friday's: Kasia's till 2");
        }

        static bool SomethingOpen(StoryBridge story, int day, DaySlot slot)
        {
            // Late night's minutes are the next calendar day's: the slot belongs to the day before.
            int calendarDay = slot == DaySlot.LateNight ? day + 1 : day;
            for (int minute = GameClock.StartOf(slot); minute < GameClock.EndOf(slot); minute += Step)
                foreach (var (_, reachable, hours) in Games)
                    if (reachable(story) && hours.IsOn(calendarDay, minute)) return true;
            return false;
        }

        static List<string> Reachable(Checkpoint stage)
        {
            var state = new PlayerState();
            var story = new StoryBridge(_json, null, state);
            stage.Apply(state, story);
            var names = new List<string>();
            foreach (var (what, reachable, _) in Games)
                if (reachable(story)) names.Add(what);
            return names;
        }
    }
}
