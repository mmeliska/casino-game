using System;
using Starflare.State;

namespace Starflare.Game
{
    /// <summary>
    /// Every place's hours and every timed thing in the city, in one place (Mike, 2026-12-13:
    /// every number is a setting). They're starting values for playtests, from the GDD's "Time
    /// and pacing" and the place pages' "Hours" paragraphs: change them here, not where they're read.
    /// The slots' own bounds are in <see cref="GameClock"/>.
    /// </summary>
    public static class Hours
    {
        // ---- Millstone Lanes ----

        /// <summary>The Lanes open at 9:00 a.m., the one opening inside a slot (Mike, 2026-12-13) ...</summary>
        public const int LanesOpen = 9 * 60;

        /// <summary>... and close at midnight: "after the last frame".</summary>
        public const int LanesClose = 24 * 60;

        /// <summary>League night: Tuesdays, 7 to 10 (Mike, 2026-11-23), then open bowling till midnight.</summary>
        public const DayOfWeek LeagueDay = DayOfWeek.Tuesday;
        public const int LeagueFrom = 19 * 60, LeagueTo = 22 * 60;

        /// <summary>
        /// The front desk's two back-to-back shifts: the morning clerk opens, and the night clerk
        /// takes over at 4 p.m. and closes (proposed).
        /// </summary>
        public const int DeskShiftChange = 16 * 60;

        /// <summary>Juan's late game out back: from the Lanes' midnight close till he picks up the chalk about 4:00 a.m. (Mike, 2026-12-13).</summary>
        public const int DiceFrom = 0, DiceTo = 4 * 60;

        /// <summary>The Lanes' doors: 9:00 a.m. to midnight, every day. Places don't keep hours yet; lane wear reads them.</summary>
        public static readonly Schedule Lanes = Schedule.Never
            .On(DaySlot.Morning, LanesOpen, GameClock.AfternoonStart)
            .On(DaySlot.Afternoon)
            .On(DaySlot.Evening, GameClock.EveningStart, LanesClose);

        /// <summary>The league has every lane.</summary>
        public static readonly Schedule League = Schedule.Never.On(DaySlot.Evening, LeagueFrom, LeagueTo, LeagueDay);

        /// <summary>The morning clerk's shift, from the Lanes' opening to the shift change; the night clerk has the rest.</summary>
        public static readonly Schedule MorningDesk = Schedule.Never
            .On(DaySlot.Morning)
            .On(DaySlot.Afternoon, GameClock.AfternoonStart, DeskShiftChange);

        /// <summary>The late game is on, every night of the week.</summary>
        public static readonly Schedule Dice = Schedule.Never.On(DaySlot.LateNight, DiceFrom, DiceTo);
    }
}
