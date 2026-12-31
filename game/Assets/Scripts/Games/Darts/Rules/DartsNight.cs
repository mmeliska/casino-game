using System;
using System.Collections.Generic;
using Starflare.Regulars;

namespace Starflare.Darts
{
    /// <summary>
    /// A night at the board: who's in to play, and how their games against you have gone. The
    /// venue keeps it for the night and hands it over each time you step up, so someone who's lost
    /// three straight stays done when you've been to the bar and back.
    /// </summary>
    public sealed class DartsNight
    {
        public DartsNight(DartsRules rules, IReadOnlyList<DartsPlayer> present, int seed)
        {
            Challenges = new Challenges<DartsPlayer>(rules, seed);
            Present = present ?? throw new ArgumentNullException(nameof(present));
            Rng = new Random(unchecked(seed * 7919 + 1));
        }

        public Challenges<DartsPlayer> Challenges { get; }
        public IReadOnlyList<DartsPlayer> Present { get; }

        /// <summary>The night's own luck: your sway and the regulars' misses.</summary>
        public Random Rng { get; }
    }
}
