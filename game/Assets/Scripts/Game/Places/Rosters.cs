using Starflare.State;

namespace Starflare.Game
{
    /// <summary>
    /// Who's in (Mike, 2026-12-19): people have shifts (<see cref="Hours"/>), and someone else has the
    /// bar or the desk when they're off. A shift never holds up the story: whenever a scene needs
    /// someone, they're in. The Lanes' clerks swap by the day, so theirs is
    /// <see cref="MillstoneLanes.ClerkOn"/>.
    /// </summary>
    public static class Rosters
    {
        /// <summary>Kasia's at the bar: her shift, night one, a night she's booked you for, or a scene waiting for you.</summary>
        public static bool KasiaIn(StoryBridge story, GameClock clock) =>
            Hours.KasiasShifts.IsOn(clock) || KasiasTap.NeedsKasia(story, clock);

        /// <summary>Who can have the bar, as the story's <c>bar_with</c> and <c>talking_to</c> name them.</summary>
        public const string Kasia = StoryContract.People.Kasia, Sam = StoryContract.People.Sam, Chris = StoryContract.People.Chris;

        /// <summary>Who has the bar when Kasia's off.</summary>
        public static string StandIn(GameClock clock) => Hours.SamsShifts.IsOn(clock) ? Sam : Chris;

        /// <summary>
        /// Who's working alongside Kasia on one of her own shifts, Friday and Saturday nights (Mike,
        /// 2026-12-19), or null when she has the bar to herself. A scene that brings her in on
        /// someone else's shift is hers alone.
        /// </summary>
        public static string BesideKasia(GameClock clock) =>
            !Hours.KasiasShifts.IsOn(clock) ? null
            : Hours.SamsShifts.IsOn(clock) ? Sam
            : Hours.ChrissShifts.IsOn(clock) ? Chris : null;

        /// <summary>
        /// Who had the bar as it shut; Kasia, if she was one of two. The Tap is only ever shut
        /// between midnight and noon, so that's the end of the evening before, however long you played past it.
        /// </summary>
        public static string ClosedUp(GameClock clock)
        {
            int day = clock.Day - 1, last = GameClock.MinutesPerDay - 1;
            return Hours.KasiasShifts.IsOn(day, last) ? Kasia : Hours.SamsShifts.IsOn(day, last) ? Sam : Chris;
        }

        /// <summary>
        /// Dot's at the desk: her hours, and any hour till you've met Kasia, since on night one she's
        /// who sends you there. The office scene also has her in when she's something to say to you.
        /// </summary>
        public static bool DotIn(StoryBridge story, GameClock clock) =>
            Hours.DotsShifts.IsOn(clock) || clock.Night == 1 || !story.Met(StoryContract.People.Kasia);

        /// <summary>When someone's next shift starts, as their stand-in says it: "at six", "tomorrow at noon", "Friday at six".</summary>
        public static string BackWhen(Schedule shifts, GameClock clock)
        {
            int at = clock.MinuteOfDay + (shifts.MinutesUntilOn(clock) ?? 0);
            int days = at / GameClock.MinutesPerDay;
            string time = (at % GameClock.MinutesPerDay) switch
            {
                GameClock.AfternoonStart => "at noon",
                GameClock.MorningStart => "at six",
                GameClock.EveningStart => "at six",
                _ => $"at {GameClock.TimeLabelAt(at)}",
            };
            return days switch
            {
                0 => time,
                1 => $"tomorrow {time}",
                _ => $"{GameClock.WeekdayOf(clock.Day + days)} {time}",
            };
        }
    }
}
