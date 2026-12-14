using System;
using System.Collections.Generic;
using NUnit.Framework;
using Starflare.Game;
using Starflare.State;

namespace Starflare.Tests
{
    /// <summary>
    /// Each wait ends on a piece from its pool (Mike, 2026-12-13): picked by weight among the ones
    /// that fit the slot and the story, relevant ones once, flavour ones not twice running. The
    /// pools themselves (waiting.ink) are checked against the real story.
    /// </summary>
    public class WaitPiecesTests
    {
        static string _json;

        [OneTimeSetUp]
        public void CompileTheStory() => _json = StoryContractTests.CompileTheGamesStory();

        static WaitPieces.Piece Piece(string knot, params string[] tags) =>
            WaitPieces.Parse(knot, new List<string>(tags) { "wait: " + knot.Split('_')[1] });

        static WaitPieces.Piece PickFrom(IEnumerable<WaitPieces.Piece> pieces, DaySlot slot = DaySlot.Evening,
            Func<string, bool> holds = null, IReadOnlyList<string> recent = null, ICollection<string> heard = null, int seed = 0) =>
            WaitPieces.Pick(pieces, "kasias", slot, holds ?? (_ => true), recent ?? new List<string>(), heard ?? new HashSet<string>(), new Random(seed));

        [Test]
        public void ThePieceTags_AreRead()
        {
            var piece = WaitPieces.Parse("wait_kasias_rosa", new[]
            {
                "wait: kasias", "once", "slots: afternoon evening", "if: back_room_open", "if: not sat_with_rosa", "plate: kasia_bar",
            });

            Assert.That(piece.Pool, Is.EqualTo("kasias"));
            Assert.That(piece.Once, Is.True);
            Assert.That(piece.Weight, Is.EqualTo(WaitPieces.OnceWeight), "once-only pieces weigh more unless they say");
            Assert.That(piece.Slots, Is.EquivalentTo(new[] { DaySlot.Afternoon, DaySlot.Evening }));
            Assert.That(piece.Conditions, Is.EqualTo(new[] { ("back_room_open", false), ("sat_with_rosa", true) }));
        }

        [Test]
        public void AKnotWithoutAWaitTag_IsntAPiece_AndABadTagThrows()
        {
            Assert.That(WaitPieces.Parse("wait_if_lanes_known", new[] { "plate: x" }), Is.Null);
            Assert.Throws<FormatException>(() => WaitPieces.Parse("wait_tv_x", new[] { "wait: tv", "slots: dusk" }));
            Assert.Throws<FormatException>(() => WaitPieces.Parse("wait_tv_x", new[] { "wait: tv", "weight: lots" }));
        }

        [Test]
        public void OnlyPiecesThatFit_ThePoolTheSlotAndTheStory_Play()
        {
            var pieces = new[]
            {
                Piece("wait_tv_news"),
                Piece("wait_kasias_lunch", "slots: afternoon"),
                Piece("wait_kasias_rosa", "if: back_room_open"),
                Piece("wait_kasias_regular"),
            };
            for (int seed = 0; seed < 50; seed++)
                Assert.That(PickFrom(pieces, holds: name => name != "back_room_open", seed: seed).Knot, Is.EqualTo("wait_kasias_regular"));
        }

        [Test]
        public void ARelevantPiece_PlaysOnce()
        {
            var pieces = new[] { Piece("wait_kasias_tip", "once"), Piece("wait_kasias_regular") };
            for (int seed = 0; seed < 50; seed++)
                Assert.That(PickFrom(pieces, heard: new HashSet<string> { "wait_kasias_tip" }, seed: seed).Knot, Is.EqualTo("wait_kasias_regular"));
        }

        [Test]
        public void AFlavourPiece_SitsOut_WhileItsOneOfThePoolsLast()
        {
            var pieces = new[] { Piece("wait_kasias_a"), Piece("wait_kasias_b"), Piece("wait_kasias_c") };
            // Other pools' pieces in between don't count against the cooldown.
            var recent = new List<string> { "wait_kasias_a", "wait_tv_news", "wait_kasias_b", "wait_tv_ads" };
            for (int seed = 0; seed < 50; seed++)
                Assert.That(PickFrom(pieces, recent: recent, seed: seed).Knot, Is.EqualTo("wait_kasias_c"));
        }

        [Test]
        public void WhenEverythingThatFitsWasJustPlayed_TheOldestPlays()
        {
            var pieces = new[] { Piece("wait_kasias_a"), Piece("wait_kasias_b") };
            var recent = new List<string> { "wait_kasias_b", "wait_kasias_a" };
            Assert.That(PickFrom(pieces, recent: recent).Knot, Is.EqualTo("wait_kasias_b"));
        }

        [Test]
        public void AnEmptyPool_GivesNothing()
        {
            Assert.That(PickFrom(new[] { Piece("wait_tv_news") }), Is.Null);
        }

        [Test]
        public void PiecesArePicked_ByWeight()
        {
            var pieces = new[] { Piece("wait_kasias_heavy", "weight: 3"), Piece("wait_kasias_light") };
            int heavy = 0;
            var random = new Random(7);
            for (int i = 0; i < 4000; i++)
                if (WaitPieces.Pick(pieces, "kasias", DaySlot.Evening, _ => true, new List<string>(), new HashSet<string>(), random).Knot == "wait_kasias_heavy")
                    heavy++;
            Assert.That(heavy / 4000f, Is.EqualTo(0.75f).Within(0.03f));
        }

        [Test]
        public void Choosing_NotesThePieceInTheStorysRecord()
        {
            var state = new PlayerState();
            var bridge = new StoryBridge(_json, null, state);
            var pieces = new[] { Piece("wait_kasias_tip", "once") };

            Assert.That(WaitPieces.Choose(pieces, bridge, state, "kasias"), Is.EqualTo("wait_kasias_tip"));
            Assert.That(bridge.Text(StoryContract.WaitRecent), Is.EqualTo("wait_kasias_tip"));
            Assert.That(bridge.Text(StoryContract.WaitHeard), Is.EqualTo("wait_kasias_tip"));
            Assert.That(WaitPieces.Choose(pieces, bridge, state, "kasias"), Is.Null, "heard once, it's gone");
        }

        [Test]
        public void TheRecord_KeepsOnlyTheLatestPieces()
        {
            var state = new PlayerState();
            var bridge = new StoryBridge(_json, null, state);
            var pieces = new List<WaitPieces.Piece>();
            for (int i = 0; i < 20; i++) pieces.Add(Piece($"wait_kasias_p{i}"));
            for (int i = 0; i < 20; i++)
            {
                WaitPieces.Choose(pieces, bridge, state, "kasias");
                state.PassTime(60);
            }
            Assert.That(bridge.Text(StoryContract.WaitRecent).Split(' '), Has.Length.EqualTo(WaitPieces.RecentKept));
        }

        // ---- The pools in waiting.ink ----

        /// <summary>The slots each way of waiting can happen in: when its place is open.</summary>
        static readonly Dictionary<string, DaySlot[]> OpenSlots = new Dictionary<string, DaySlot[]>
        {
            [StoryContract.WaitPools.Tv] = AllSlots,
            [StoryContract.WaitPools.Internet] = AllSlots,
            [StoryContract.WaitPools.Bridgehead] = AllSlots,
            [StoryContract.WaitPools.Flare] = AllSlots,
            [StoryContract.WaitPools.Kasias] = new[] { DaySlot.Afternoon, DaySlot.Evening, DaySlot.LateNight },
            [StoryContract.WaitPools.Lanes] = new[] { DaySlot.Morning, DaySlot.Afternoon, DaySlot.Evening },
        };

        static DaySlot[] AllSlots => new[] { DaySlot.Morning, DaySlot.Afternoon, DaySlot.Evening, DaySlot.LateNight };

        [Test]
        public void EveryPieceInTheStory_IsInAPool_NamedForIt_WithAPlate()
        {
            var story = new Ink.Runtime.Story(_json);
            var pieces = WaitPieces.Read(story);
            Assert.That(pieces, Is.Not.Empty);
            foreach (var piece in pieces)
            {
                Assert.That(StoryContract.WaitPools.All, Does.Contain(piece.Pool), piece.Knot);
                Assert.That(piece.Knot, Does.StartWith($"wait_{piece.Pool}_"), piece.Knot);
                Assert.That(story.TagsForContentAtPath(piece.Knot), Has.Some.StartsWith("plate:"), $"{piece.Knot} has no # plate:");
            }
        }

        [Test]
        public void EveryConditionInThePools_MeansSomething()
        {
            var bridge = new StoryBridge(_json, null, new PlayerState());
            foreach (var piece in WaitPieces.Read(bridge.Ink))
            foreach (var (name, _) in piece.Conditions)
                Assert.DoesNotThrow(() => WaitPieces.Condition(bridge, name), $"{piece.Knot}: # if: {name}");
        }

        [Test]
        public void EveryWayOfWaiting_HasAnEverydayPiece_ForEverySlotItsPlaceIsOpen()
        {
            var pieces = WaitPieces.Read(new Ink.Runtime.Story(_json));
            foreach (var pool in OpenSlots)
            foreach (var slot in pool.Value)
            {
                bool any = pieces.Exists(p => p.Pool == pool.Key && !p.Once && p.Conditions.Count == 0 && (p.Slots == null || p.Slots.Contains(slot)));
                Assert.That(any, Is.True, $"{pool.Key} has nothing that always plays in the {GameClock.NameOf(slot)}");
            }
        }

        [Test]
        public void EveryPiece_PlaysThrough_InEverySlotItAllows()
        {
            var state = new PlayerState();
            var bridge = new StoryBridge(_json, null, state);
            foreach (var piece in WaitPieces.Read(bridge.Ink))
            foreach (var slot in piece.Slots ?? new HashSet<DaySlot>(AllSlots))
            {
                state.Clock.MinuteOfDay = GameClock.StartOf(slot) + 60;
                bridge.Sync(state);
                bridge.Ink.ChoosePathString(piece.Knot);
                string text = "";
                Assert.DoesNotThrow(() => { while (bridge.Ink.canContinue) text += bridge.Ink.Continue(); }, piece.Knot);
                Assert.That(text.Trim(), Is.Not.Empty, $"{piece.Knot} says nothing in the {GameClock.NameOf(slot)}");
                Assert.That(bridge.Ink.currentChoices, Is.Empty, $"{piece.Knot} offers a choice; wait pieces don't");
            }
        }

        [Test]
        public void TheForecast_IsTheNextDaytimes()
        {
            var state = new PlayerState();
            var bridge = new StoryBridge(_json, null, state);
            state.Clock.Day = 10;
            state.Clock.MinuteOfDay = 20 * 60;
            bridge.Sync(state);
            var (sky, high) = Forecast.Outlook(state.Clock.WeatherSeed, 11);
            Assert.That(bridge.Text(StoryContract.ForecastSky), Is.EqualTo(StoryBridge.SkyName(sky)));
            Assert.That(bridge.Int(StoryContract.ForecastHigh), Is.EqualTo(high));

            state.Clock.MinuteOfDay = 2 * 60;
            bridge.Sync(state);
            Assert.That(bridge.Int(StoryContract.ForecastHigh), Is.EqualTo(Forecast.Outlook(state.Clock.WeatherSeed, 10).high), "before 6:00 it's today's");
        }
    }
}
