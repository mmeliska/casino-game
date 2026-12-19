using System;
using Starflare.State;

namespace Starflare.Game
{
    /// <summary>
    /// Kasia's steady job (Mike, 2026-12-13): stocking the bar before she opens, on the weekdays you
    /// picked, up to three. You knock at the shut front from half past seven till nine. A morning you
    /// don't show up for is lost pay; three in a row and they go to someone else until you ask. The
    /// story keeps the days and the count (kasias_tap.ink); this reads them against the clock.
    /// </summary>
    public static class KasiasMornings
    {
        /// <summary>Miss this many in a row and they go to someone else.</summary>
        public const int MissesToLose = 3;

        /// <summary>
        /// She offers them as you walk in, on a day after she's sent you through the back door, but
        /// not on the day of the wedding she's booked you for.
        /// </summary>
        public static bool OfferedToday(StoryBridge story, GameClock clock) =>
            story.Flag(StoryContract.BackRoomOpen) && !story.Flag(StoryContract.OfferedMornings)
            && clock.Day > story.Int(StoryContract.WeddingAskedDay) && clock.Day != story.Int(StoryContract.WeddingDay);

        /// <summary>You've a morning on this day: one of your weekdays, after the last one counted.</summary>
        public static bool IsYours(StoryBridge story, int day) =>
            day > story.Int(StoryContract.MorningsChecked) && story.HasMorning(GameClock.WeekdayOf(day));

        /// <summary>Time to knock: one of your mornings, half past seven till nine, and they're still yours.</summary>
        public static bool KnockNow(StoryBridge story, GameClock clock) =>
            IsYours(story, clock.Day) && clock.MinuteOfDay >= Hours.MorningShiftFrom
            && clock.MinuteOfDay < Hours.MorningShiftLatest && !Lost(story, clock);

        /// <summary>
        /// The mornings gone by since she last counted: today's is gone at nine. It stops at the one
        /// that loses them, so a month away is three missed, not twelve.
        /// </summary>
        public static int JustMissed(StoryBridge story, GameClock clock)
        {
            int left = MissesToLose - story.Int(StoryContract.MorningsMissed), missed = 0;
            for (int day = story.Int(StoryContract.MorningsChecked) + 1; day <= clock.Day && missed < left; day++)
            {
                if (day == clock.Day && clock.MinuteOfDay < Hours.MorningShiftLatest) break;
                if (IsYours(story, day)) missed++;
            }
            return missed;
        }

        /// <summary>You didn't show up on this day, and it was still yours to miss: she hadn't already given them away.</summary>
        public static bool MissedOn(StoryBridge story, int day)
        {
            if (!IsYours(story, day)) return false;
            int before = story.Int(StoryContract.MorningsMissed);
            for (int d = story.Int(StoryContract.MorningsChecked) + 1; d < day && before < MissesToLose; d++)
                if (IsYours(story, d)) before++;
            return before < MissesToLose;
        }

        /// <summary>You've missed three in a row, whether or not she's told you yet.</summary>
        public static bool Lost(StoryBridge story, GameClock clock) =>
            story.Int(StoryContract.MorningsMissed) + JustMissed(story, clock) >= MissesToLose;

        /// <summary>You have mornings, and haven't missed so many that they're gone.</summary>
        public static bool Yours(StoryBridge story, GameClock clock) => story.HasMornings && !Lost(story, clock);

        /// <summary>The day of your next morning, today's till nine; null if you have none.</summary>
        public static int? NextDay(StoryBridge story, GameClock clock)
        {
            if (!Yours(story, clock)) return null;
            int first = clock.MinuteOfDay < Hours.MorningShiftLatest ? clock.Day : clock.Day + 1;
            // A week on at most, and one more day if today's is already worked.
            for (int day = first; day <= first + 7; day++)
                if (IsYours(story, day)) return day;
            return null;
        }

        /// <summary>Whether the Calendar lists a morning on this day, today's till it's over.</summary>
        public static bool IsAhead(StoryBridge story, GameClock clock, int day) =>
            Yours(story, clock) && IsYours(story, day) && day >= clock.Day
            && (day > clock.Day || clock.MinuteOfDay < Hours.MorningShiftLatest);

        /// <summary>The story's name for a weekday's morning: "monday".</summary>
        public static string NameOf(DayOfWeek day) => day.ToString().ToLowerInvariant();
    }
}
