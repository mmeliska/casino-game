using System;

namespace Starflare.Bowling
{
    /// <summary>
    /// The hours a bowling alley's lanes see bowlers: when the doors open and close, and its league
    /// night. The venue hands them in from its own hours, so the rules don't keep a second copy.
    /// </summary>
    public readonly struct LaneHours
    {
        /// <summary>Minutes after midnight; <see cref="Closes"/> may be 24:00 for a midnight close.</summary>
        public readonly int Opens, Closes;

        public readonly DayOfWeek LeagueDay;

        /// <summary>The league's start and end, minutes after midnight.</summary>
        public readonly int LeagueFrom, LeagueTo;

        public LaneHours(int opens, int closes, DayOfWeek leagueDay, int leagueFrom, int leagueTo)
        {
            Opens = opens;
            Closes = closes;
            LeagueDay = leagueDay;
            LeagueFrom = leagueFrom;
            LeagueTo = leagueTo;
        }
    }
}
