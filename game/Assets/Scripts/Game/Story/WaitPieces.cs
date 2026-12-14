using System;
using System.Collections.Generic;
using Ink.Runtime;
using Starflare.State;

namespace Starflare.Game
{
    /// <summary>
    /// The piece a wait ends on (Mike, 2026-12-13): the city talks while you pass the time. Each way
    /// of waiting has its own pool in waiting.ink, one knot a piece, and the knot's opening tags say
    /// when it can play:
    ///
    /// <c># wait: kasias</c> (its pool, one of <see cref="StoryContract.WaitPools"/>),
    /// <c># slots: afternoon evening</c> (any slot if left out), <c># if: back_room_open</c> (as many
    /// as it needs, all must hold: a true/false variable, <c>not</c> one, <c>met juan</c> or
    /// <c>not met juan</c>, or a function of no arguments that returns true or false),
    /// <c># once</c> for a relevant piece (a tip, the news, a clue: it plays once), and
    /// <c># weight: 2</c>.
    ///
    /// The pick is by weight among the pieces that can play, like the <c>random</c> break-point
    /// events. A flavour piece repeats, but not while it's one of its pool's last
    /// <see cref="Cooldown"/>; once-only pieces count <see cref="OnceWeight"/> unless they say.
    /// The numbers are starting values to tune in playtests.
    /// </summary>
    public static class WaitPieces
    {
        /// <summary>Every piece's knot starts with this.</summary>
        public const string KnotPrefix = "wait_";

        /// <summary>A flavour piece sits out while it's one of its pool's last this many.</summary>
        public const int Cooldown = 2;

        /// <summary>How much a once-only piece weighs unless it says, so the news gets heard.</summary>
        public const int OnceWeight = 3;

        /// <summary>How many recent pieces the record keeps, across the pools.</summary>
        public const int RecentKept = 12;

        /// <summary>One piece and when it can play, read from its knot's tags.</summary>
        public sealed class Piece
        {
            public string Knot, Pool;
            public bool Once;
            public int Weight = 1;

            /// <summary>The slots it can play in; null for any.</summary>
            public HashSet<DaySlot> Slots;

            /// <summary>Its conditions, each a name and whether it must be false.</summary>
            public List<(string name, bool not)> Conditions = new List<(string, bool)>();
        }

        /// <summary>Every piece in the story, in no order.</summary>
        public static List<Piece> Read(Story ink)
        {
            var pieces = new List<Piece>();
            foreach (string knot in ink.mainContentContainer.namedContent.Keys)
            {
                if (!knot.StartsWith(KnotPrefix, StringComparison.Ordinal)) continue;
                var piece = Parse(knot, ink.TagsForContentAtPath(knot));
                if (piece != null) pieces.Add(piece);
            }
            return pieces;
        }

        /// <summary>
        /// A piece from its knot's opening tags; null if it has no <c># wait:</c> tag (a helper
        /// knot that happens to share the prefix). A malformed tag throws, so a typo fails loudly.
        /// </summary>
        public static Piece Parse(string knot, IEnumerable<string> tags)
        {
            Piece piece = null;
            int? weight = null;
            var rest = new List<(string kind, string value)>();
            if (tags != null)
                foreach (string tag in tags)
                {
                    int colon = tag.IndexOf(':');
                    string kind = (colon < 0 ? tag : tag.Substring(0, colon)).Trim().ToLowerInvariant();
                    string value = colon < 0 ? "" : tag.Substring(colon + 1).Trim();
                    if (kind == "wait") piece = new Piece { Knot = knot, Pool = value };
                    else rest.Add((kind, value));
                }
            if (piece == null) return null;

            foreach (var (kind, value) in rest)
                switch (kind)
                {
                    case "once":
                        piece.Once = true;
                        break;
                    case "weight":
                        if (!int.TryParse(value, out int w) || w < 1)
                            throw new FormatException($"{knot}: '# weight: {value}' isn't a whole number of 1 or more.");
                        weight = w;
                        break;
                    case "slots":
                        piece.Slots = new HashSet<DaySlot>();
                        foreach (string id in value.Split(new[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries))
                            piece.Slots.Add(SlotOf(knot, id));
                        break;
                    case "if":
                        bool not = value.StartsWith("not ", StringComparison.Ordinal);
                        string name = (not ? value.Substring(4) : value).Trim();
                        if (name.Length == 0) throw new FormatException($"{knot}: '# if:' names nothing.");
                        piece.Conditions.Add((name, not));
                        break;
                }
            piece.Weight = weight ?? (piece.Once ? OnceWeight : 1);
            return piece;
        }

        static DaySlot SlotOf(string knot, string id)
        {
            foreach (DaySlot slot in Enum.GetValues(typeof(DaySlot)))
                if (GameClock.IdOf(slot) == id) return slot;
            throw new FormatException($"{knot}: '{id}' isn't a slot (morning, afternoon, evening, late_night).");
        }

        /// <summary>
        /// The piece to play: one of <paramref name="pool"/>'s that can play in this slot, whose
        /// conditions hold, that isn't a heard once-only piece or a flavour piece on cooldown,
        /// picked by weight. If every one that fits is on cooldown, the one played longest ago
        /// plays. Null if the pool has nothing for now.
        /// </summary>
        public static Piece Pick(IEnumerable<Piece> pieces, string pool, DaySlot slot, Func<string, bool> holds,
            IReadOnlyList<string> recent, ICollection<string> heard, Random random)
        {
            var poolRecent = new List<string>();
            foreach (var knot in recent)
                if (KnotPool(knot) == pool) poolRecent.Add(knot);
            var cooling = new HashSet<string>(poolRecent.GetRange(Math.Max(0, poolRecent.Count - Cooldown), Math.Min(Cooldown, poolRecent.Count)));

            var ready = new List<Piece>();
            var cooled = new List<Piece>();
            foreach (var piece in pieces)
            {
                if (piece.Pool != pool) continue;
                if (piece.Slots != null && !piece.Slots.Contains(slot)) continue;
                if (piece.Once && heard.Contains(piece.Knot)) continue;
                if (!Holds(piece, holds)) continue;
                (cooling.Contains(piece.Knot) ? cooled : ready).Add(piece);
            }

            if (ready.Count == 0)
            {
                // Everything that fits was just played: the oldest of them, so it doesn't stutter.
                foreach (var knot in poolRecent)
                {
                    var piece = cooled.Find(p => p.Knot == knot);
                    if (piece != null) return piece;
                }
                return null;
            }

            int total = 0;
            foreach (var piece in ready) total += piece.Weight;
            int roll = random.Next(total);
            foreach (var piece in ready)
            {
                roll -= piece.Weight;
                if (roll < 0) return piece;
            }
            return ready[ready.Count - 1];
        }

        static bool Holds(Piece piece, Func<string, bool> holds)
        {
            foreach (var (name, not) in piece.Conditions)
                if (holds(name) == not) return false;
            return true;
        }

        /// <summary>The pool a piece's knot is named for: <c>wait_kasias_rosa_nights</c> is Kasia's.</summary>
        static string KnotPool(string knot)
        {
            if (!knot.StartsWith(KnotPrefix, StringComparison.Ordinal)) return null;
            int end = knot.IndexOf('_', KnotPrefix.Length);
            return end < 0 ? null : knot.Substring(KnotPrefix.Length, end - KnotPrefix.Length);
        }

        /// <summary>
        /// Picks the piece for a wait that's just ended and notes it in the story's record
        /// (<see cref="StoryContract.WaitRecent"/>, <see cref="StoryContract.WaitHeard"/>), so the
        /// save keeps it. Null if the pool has nothing for now. The roll comes from the day and the
        /// minute, so no random state is kept.
        /// </summary>
        public static string Choose(IEnumerable<Piece> pieces, StoryBridge story, PlayerState state, string pool)
        {
            var recent = new List<string>(Words(story.Text(StoryContract.WaitRecent)));
            var heard = new HashSet<string>(Words(story.Text(StoryContract.WaitHeard)));
            var clock = state.Clock;
            var random = new Random(clock.Day * GameClock.MinutesPerDay + clock.MinuteOfDay + StableHash(pool));
            var piece = Pick(pieces, pool, clock.Slot, name => Condition(story, name), recent, heard, random);
            if (piece == null) return null;

            recent.Add(piece.Knot);
            if (recent.Count > RecentKept) recent.RemoveRange(0, recent.Count - RecentKept);
            story.Set(StoryContract.WaitRecent, string.Join(" ", recent));
            if (piece.Once)
            {
                heard.Add(piece.Knot);
                story.Set(StoryContract.WaitHeard, string.Join(" ", heard));
            }
            return piece.Knot;
        }

        /// <summary>
        /// Whether a piece's condition holds in the story: a true/false variable, <c>met</c>
        /// someone, or a function of no arguments. Anything else throws, so a typo fails loudly.
        /// </summary>
        public static bool Condition(StoryBridge story, string name)
        {
            if (name.StartsWith("met ", StringComparison.Ordinal)) return story.Met(name.Substring(4).Trim());
            if (story.Ink.variablesState[name] is bool flag) return flag;
            if (story.Ink.HasFunction(name) && story.Ink.EvaluateFunction(name) is bool result) return result;
            throw new ArgumentException($"Wait piece condition '{name}' isn't a true/false variable, 'met <id>' or a function returning true/false.");
        }

        static IEnumerable<string> Words(string list) =>
            list.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

        /// <summary>string.GetHashCode changes between runs; this doesn't.</summary>
        static int StableHash(string text)
        {
            int hash = 17;
            foreach (char c in text) hash = hash * 31 + c;
            return hash;
        }
    }
}
