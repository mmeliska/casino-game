using System;
using System.Collections.Generic;

namespace Starflare.Regulars
{
    /// <summary>
    /// Who comes over tonight, and when: about one game in four once you've played one, never
    /// two in a row, only a regular who's in tonight, and never one who's lost three straight
    /// to you tonight ("I'm out. Go bowl Chuy."). Seeded, so a night plays the same on a reload.
    /// It's the table's own event, between rounds; it needs no story.
    /// Bowling's (2026-11-23) and darts' (2026-12-31).
    /// </summary>
    public sealed class Challenges<T> where T : class, IRegular
    {
        readonly IChallengeTerms _terms;
        readonly Random _rng;
        /// <summary>By face and name, not the object: a venue may make its regulars afresh each time you sit down.</summary>
        readonly Dictionary<(string face, string name), NightRecord> _records = new Dictionary<(string face, string name), NightRecord>();
        bool _offeredLast;

        public Challenges(IChallengeTerms terms, int seed)
        {
            _terms = terms ?? throw new ArgumentNullException(nameof(terms));
            _rng = new Random(seed);
        }

        public int GamesPlayed { get; private set; }

        public NightRecord RecordOf(T regular)
        {
            var key = (regular.Face, regular.Name);
            if (!_records.TryGetValue(key, out var record)) _records[key] = record = new NightRecord();
            return record;
        }

        /// <summary>They've lost three straight to you: done for the night.</summary>
        public bool IsDone(T regular) => RecordOf(regular).LosingRun >= _terms.StraightLossesToQuit;

        /// <summary>
        /// A game's just finished: maybe someone comes over. After an offer (taken or waved off),
        /// never; otherwise one in three, which comes to about one game in four over a night.
        /// </summary>
        public Offer<T> AfterGame(IReadOnlyList<T> present, int bankroll)
        {
            GamesPlayed++;
            if (_offeredLast)
            {
                _offeredLast = false;
                return null;
            }
            if (_rng.Next(_terms.ChallengeOdds - 1) != 0) return null;
            var willing = new List<Offer<T>>();
            if (present != null)
                foreach (var regular in present)
                {
                    if (IsDone(regular)) continue;
                    int? stake = StakeAgainst(regular, RecordOf(regular), bankroll, _terms.Stakes);
                    if (stake.HasValue) willing.Add(new Offer<T>(regular, stake.Value));
                }
            if (willing.Count == 0) return null;
            _offeredLast = true;
            return willing[_rng.Next(willing.Count)];
        }

        /// <summary>
        /// The stake a regular names: where they start (<see cref="IRegular.StakeStep"/>), a step up
        /// if they're ahead of you tonight and a step down if they're behind, and never more than
        /// you've got. Nothing if you can't cover the smallest.
        /// </summary>
        public static int? StakeAgainst(T regular, NightRecord record, int bankroll, IReadOnlyList<int> stakes)
        {
            int step = regular.StakeStep;
            if (record != null)
            {
                if (record.Won > record.Lost) step++;
                else if (record.Lost > record.Won) step--;
            }
            step = Math.Max(0, Math.Min(stakes.Count - 1, step));
            while (step >= 0 && stakes[step] > bankroll) step--;
            return step < 0 ? (int?)null : stakes[step];
        }

        /// <summary>A challenge game's result, from your side, onto their record.</summary>
        public void Settled(T regular, Outcome yours)
        {
            var record = RecordOf(regular);
            switch (yours)
            {
                case Outcome.Won:
                    record.Lost++;
                    record.LosingRun++;
                    break;
                case Outcome.Lost:
                    record.Won++;
                    record.LosingRun = 0;
                    break;
                default:
                    record.Pushed++;
                    break;
            }
        }
    }
}
