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
        // ---- The places that never close ----

        /// <summary>
        /// The motel, Bridgehead and the Flare never close: the dry side's late answer is the
        /// place by the bridge, and the casinos never shut (Mike, 2026-12-13).
        /// </summary>
        public static readonly Schedule Motel = Schedule.Always, Bridgehead = Schedule.Always, Flare = Schedule.Always;

        // ---- Kasia's Tap ----

        /// <summary>Last call on Friday and Saturday nights: 2:00 a.m. (proposed). Other nights she closes at midnight.</summary>
        public const int KasiasLastCall = 2 * 60;

        /// <summary>
        /// Kasia's doors: noon to midnight every day, the afternoon and evening (Mike, 2026-12-13),
        /// and Friday's and Saturday's late nights till last call. Mornings the bar-back stocks it.
        /// </summary>
        public static readonly Schedule Kasias = Schedule.Never
            .On(DaySlot.Afternoon)
            .On(DaySlot.Evening)
            .On(DaySlot.LateNight, GameClock.LateNightStart, KasiasLastCall, DayOfWeek.Friday, DayOfWeek.Saturday);

        /// <summary>
        /// Rosa's table in the back room: Wednesday to Sunday evenings, and Friday's and Saturday's
        /// late nights till Kasia's last call. She takes Monday and Tuesday off, so Tuesday is a
        /// Lanes night (Mike, 2026-12-13).
        /// </summary>
        /// <summary>
        /// The bar-back shift she books you for: eight till close (Mike, 2026-12-13). "Tie on the
        /// apron" is at the bar from half past seven, so you can come in early, until nine; after
        /// that the night counts as missed.
        /// </summary>
        public const int BarBackFrom = 19 * 60 + 30, BarBackLatest = 21 * 60;

        /// <summary>When the bar-back shift starts, as she books it and the Calendar shows it: eight o'clock.</summary>
        public const int BarBackStarts = 20 * 60;

        /// <summary>
        /// Her steady mornings: eight till she opens at noon (proposed, to tune). You can knock from
        /// half past seven until nine; after that the morning's missed.
        /// </summary>
        public const int MorningShiftFrom = 7 * 60 + 30, MorningShiftStarts = 8 * 60, MorningShiftLatest = 9 * 60;

        /// <summary>Kasia's wedding: upstairs at six o'clock, the start of the evening (A1.4).</summary>
        public const int WeddingAt = GameClock.EveningStart;

        public static readonly Schedule RosasTable = Schedule.Never
            .On(DaySlot.Evening, DayOfWeek.Wednesday, DayOfWeek.Thursday, DayOfWeek.Friday, DayOfWeek.Saturday, DayOfWeek.Sunday)
            .On(DaySlot.LateNight, GameClock.LateNightStart, KasiasLastCall, DayOfWeek.Friday, DayOfWeek.Saturday);

        /// <summary>
        /// Kasia's own shifts (Mike, 2026-12-19): days on Monday and Thursday, noon to six; nights on
        /// Tuesday, Friday and Saturday, six till close; Sunday and Wednesday off. Sam and Chris
        /// have the rest between them (<see cref="SamsShifts"/>, <see cref="ChrissShifts"/>). She's in whenever the story needs her, too (<see cref="Rosters"/>).
        /// </summary>
        public static readonly Schedule KasiasShifts = Schedule.Never
            .On(DaySlot.Afternoon, DayOfWeek.Monday, DayOfWeek.Thursday)
            .On(DaySlot.Evening, DayOfWeek.Tuesday, DayOfWeek.Friday, DayOfWeek.Saturday)
            .On(DaySlot.LateNight, GameClock.LateNightStart, KasiasLastCall, DayOfWeek.Friday, DayOfWeek.Saturday);

        /// <summary>
        /// Sam's and Chris's shifts. Between them they have every hour Kasia's off, some afternoons and
        /// some evenings each, and on Friday and Saturday nights one of them works alongside her (Mike,
        /// 2026-12-19): Chris on Friday, Sam on Saturday (which is whose proposed, Claude, to tune).
        /// </summary>
        public static readonly Schedule SamsShifts = Schedule.Never
            .On(DaySlot.Afternoon, DayOfWeek.Tuesday, DayOfWeek.Friday, DayOfWeek.Sunday)
            .On(DaySlot.Evening, DayOfWeek.Monday, DayOfWeek.Wednesday, DayOfWeek.Saturday)
            .On(DaySlot.LateNight, GameClock.LateNightStart, KasiasLastCall, DayOfWeek.Saturday);

        /// <summary>The rest of the bar's week (<see cref="SamsShifts"/>).</summary>
        public static readonly Schedule ChrissShifts = Schedule.Never
            .On(DaySlot.Afternoon, DayOfWeek.Wednesday, DayOfWeek.Saturday)
            .On(DaySlot.Evening, DayOfWeek.Thursday, DayOfWeek.Friday, DayOfWeek.Sunday)
            .On(DaySlot.LateNight, GameClock.LateNightStart, KasiasLastCall, DayOfWeek.Friday);

        // ---- The Slack Water's desk ----

        /// <summary>The desk changes hands at 2:00 p.m. (Thursday to Saturday) and at 10:00 p.m. (proposed, to tune), and at six in the morning.</summary>
        public const int DeskAfternoonChange = 14 * 60, DeskNightChange = 22 * 60;

        /// <summary>
        /// The desk is staggered: Curtis and Doreen work about 40 hours a week each and Dot picks up
        /// the rest (Mike, 2026-12-19), 88 of the week's 168. She always starts at six in the morning:
        /// till ten at night Sunday to Wednesday, and till two Thursday to Saturday, when Doreen comes
        /// on (the times are proposed, Claude, 2026-12-19, to tune).
        /// </summary>
        public static readonly Schedule DotsShifts = Schedule.Never
            .On(DaySlot.Morning)
            .On(DaySlot.Afternoon, DayOfWeek.Sunday, DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday)
            .On(DaySlot.Afternoon, GameClock.AfternoonStart, DeskAfternoonChange, DayOfWeek.Thursday, DayOfWeek.Friday, DayOfWeek.Saturday)
            .On(DaySlot.Evening, GameClock.EveningStart, DeskNightChange, DayOfWeek.Sunday, DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday);

        /// <summary>
        /// Curtis, the desk's third (Mike, 2026-12-19): Tuesday to Saturday nights, ten till
        /// six. Doreen has the rest: two till ten Thursday to Saturday, and Sunday and Monday nights,
        /// whenever it isn't Dot or Curtis (swapped, Mike, 2026-12-19; the times to tune).
        /// </summary>
        public static readonly Schedule CurtissShifts = Schedule.Never
            .On(DaySlot.Evening, DeskNightChange, GameClock.MinutesPerDay, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday, DayOfWeek.Friday, DayOfWeek.Saturday)
            .On(DaySlot.LateNight, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday, DayOfWeek.Friday, DayOfWeek.Saturday);

        // ---- Millstone Lanes ----

        /// <summary>The Lanes open at 9:00 a.m., the one opening inside a slot (Mike, 2026-12-13) ...</summary>
        public const int LanesOpen = 9 * 60;

        /// <summary>... and close at midnight: "after the last frame".</summary>
        public const int LanesClose = 24 * 60;

        /// <summary>League night: Tuesdays, 7 to 10 (Mike, 2026-11-23), then open bowling till midnight.</summary>
        public const DayOfWeek LeagueDay = DayOfWeek.Tuesday;
        public const int LeagueFrom = 19 * 60, LeagueTo = 22 * 60;

        /// <summary>
        /// The game Juan texts you about, some Thursdays (proposed, Claude, 2026-12-18): eight
        /// o'clock, and he's ready from half past seven and holds the lane till nine.
        /// </summary>
        public const DayOfWeek JuanGameDay = DayOfWeek.Thursday;
        public const int JuanGameFrom = 19 * 60 + 30, JuanGameAt = 20 * 60, JuanGameLatest = 21 * 60;

        /// <summary>
        /// The front desk's two back-to-back shifts: the morning clerk opens, and the night clerk
        /// takes over at 4 p.m. and closes (proposed).
        /// </summary>
        public const int DeskShiftChange = 16 * 60;

        /// <summary>Juan's late game out back: from the Lanes' midnight close till he picks up the chalk about 4:00 a.m. (Mike, 2026-12-13).</summary>
        public const int DiceFrom = 0, DiceTo = 4 * 60;

        /// <summary>
        /// The Lanes' doors: 9:00 a.m. to midnight, every day; lane wear reads them too. The back
        /// lot is outside them: you walk round from the lot out front when the doors are shut.
        /// </summary>
        public static readonly Schedule Lanes = Schedule.Never
            .On(DaySlot.Morning, LanesOpen, GameClock.AfternoonStart)
            .On(DaySlot.Afternoon)
            .On(DaySlot.Evening, GameClock.EveningStart, LanesClose);

        /// <summary>The league has every lane.</summary>
        public static readonly Schedule League = Schedule.Never.On(DaySlot.Evening, LeagueFrom, LeagueTo, LeagueDay);

        /// <summary>
        /// When Juan takes someone on for his lane shift: noon till two, on league day and going into
        /// the weekend (proposed, Claude, 2026-12-18). You can finish a morning at Kasia's and make it.
        /// </summary>
        public static readonly Schedule LaneShift = Schedule.Never
            .On(DaySlot.Afternoon, GameClock.AfternoonStart, 14 * 60, DayOfWeek.Tuesday, DayOfWeek.Friday, DayOfWeek.Saturday);

        /// <summary>How long the lane shift runs.</summary>
        public const int LaneShiftHours = 4;

        /// <summary>The morning clerk's shift, from the Lanes' opening to the shift change; the night clerk has the rest.</summary>
        public static readonly Schedule MorningDesk = Schedule.Never
            .On(DaySlot.Morning)
            .On(DaySlot.Afternoon, GameClock.AfternoonStart, DeskShiftChange);

        /// <summary>The late game is on, every night of the week.</summary>
        public static readonly Schedule Dice = Schedule.Never.On(DaySlot.LateNight, DiceFrom, DiceTo);

        // ---- Saying it ----

        /// <summary>
        /// When a shut place next opens, as the line on its closed front says it: "Opens at 9:00 AM",
        /// "Opens tomorrow at 12:00 PM", "Opens Wednesday at 6:00 PM". Days are the calendar's, so
        /// at 1:00 a.m. noon is today.
        /// </summary>
        public static string OpensLine(Schedule hours, GameClock clock)
        {
            int? until = hours.MinutesUntilOn(clock);
            if (until == null) return "Closed";
            int at = clock.MinuteOfDay + until.Value;
            int days = at / GameClock.MinutesPerDay;
            string time = GameClock.TimeLabelAt(at);
            return days switch
            {
                0 => $"Opens at {time}",
                1 => $"Opens tomorrow at {time}",
                _ => $"Opens {GameClock.WeekdayOf(clock.Day + days)} at {time}",
            };
        }
    }
}
