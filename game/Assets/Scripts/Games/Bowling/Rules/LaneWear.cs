using System;

namespace Starflare.Bowling
{
    /// <summary>
    /// How many balls a lane has seen since Juan oiled it, from the clock: the venue's helper at
    /// sit-down, so the lane is computed, not saved. He oils every afternoon at 5 (proposed); from
    /// opening a couple of morning bowlers an hour, a few in the afternoon, more in the evening,
    /// and the league's sixty an hour on league night. Nobody bowls while the doors are shut
    /// (9:00 a.m. to midnight at Millstone, Mike, 2026-12-13). Counted by the hour, so an opening
    /// or closing between hours counts from the hour it falls in.
    /// </summary>
    public static class LaneWear
    {
        public const int OiledAt = 17 * 60;

        /// <summary>Balls an hour on one lane, by when it is (proposed starting values).</summary>
        public const int MorningBalls = 2, AfternoonBalls = 5, EveningBalls = 10, LeagueBalls = 60;

        /// <summary>The evening crowd comes in after work.</summary>
        public const int EveningFrom = 17 * 60;

        /// <summary>Balls an hour on one lane, by the hour that starts at <paramref name="hour"/>.</summary>
        public static int BallsAnHour(DayOfWeek day, int hour, LaneHours hours)
        {
            int minute = hour * 60;
            if (minute < hours.Opens / 60 * 60 || minute >= hours.Closes) return 0;
            if (day == hours.LeagueDay && minute >= hours.LeagueFrom && minute < hours.LeagueTo) return LeagueBalls;
            if (minute >= EveningFrom) return EveningBalls;
            if (minute >= 12 * 60) return AfternoonBalls;
            return MorningBalls;
        }

        /// <summary>Balls since the last oiling, at this weekday and minute of the day.</summary>
        public static int BallsSinceOiling(DayOfWeek weekday, int minuteOfDay, LaneHours hours)
        {
            var day = minuteOfDay >= OiledAt ? weekday : (DayOfWeek)(((int)weekday + 6) % 7);
            int minute = OiledAt;
            int elapsed = minuteOfDay >= OiledAt ? minuteOfDay - OiledAt : minuteOfDay + 24 * 60 - OiledAt;
            double balls = 0;
            while (elapsed > 0)
            {
                int hour = minute / 60;
                int step = Math.Min(elapsed, 60 - minute % 60);
                balls += BallsAnHour(day, hour, hours) * step / 60.0;
                elapsed -= step;
                minute += step;
                if (minute >= 24 * 60)
                {
                    minute -= 24 * 60;
                    day = (DayOfWeek)(((int)day + 1) % 7);
                }
            }
            return (int)Math.Round(balls);
        }
    }
}
