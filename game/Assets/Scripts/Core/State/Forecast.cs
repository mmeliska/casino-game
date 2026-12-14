using System;

namespace Starflare.State
{
    /// <summary>
    /// Northlight's weather, worked out from the playthrough's weather seed and the clock rather
    /// than saved: random for each playthrough, the same whenever you look at the same hour, and
    /// seasonal (Mike, 2026-11-25).
    ///
    /// Each day is fair, mixed, wet or stormy, by the month's odds, and the sky holds for a
    /// three-hour spell. A wet day rains (or snows) through a run of spells and stays overcast
    /// round them; a stormy day builds to a thunderstorm in the afternoon or evening. Temperatures
    /// follow a Great Lakes city's normals, run warm or cold for a few days at a time, bottom out
    /// at 6:00 and peak at 15:00; wet days are cooler and fair nights colder.
    ///
    /// Snow falls only from late October to early April, and only at
    /// <see cref="SnowAtOrBelow"/> or colder; anything wetter and warmer is rain, and rain never
    /// shows a temperature that cold, so the icon, the number and the plate always agree.
    /// Thunder needs a warm day. The arrival (day 1, A1.1) is always fair, so the game's first
    /// look at the rocket sign is a clear night. The day after (<see cref="RainyDay"/>) always
    /// rains in the daytime, as Kasia's regulars say it will on night one (Mike, 2026-12-14).
    /// </summary>
    public static class Forecast
    {
        /// <summary>Day 2, the morning after night one: always a wet day, its rain starting at 9:00 a.m. or noon, so it's raining at noon.</summary>
        public const int RainyDay = 2;

        /// <summary>How long the sky holds before it can change.</summary>
        public const int SpellMinutes = 3 * 60;

        /// <summary>Snow can fall from Oct 25 to Apr 10, as days of the year from Jan 1 = 0.</summary>
        public const int FirstSnowDay = 297, LastSnowDay = 99;

        /// <summary>The warmest it snows, °F; anything warmer falls as rain.</summary>
        public const int SnowAtOrBelow = 34;

        /// <summary>A stormy day colder than this just rains.</summary>
        const int ThunderAtOrAbove = 60;

        const int SpellsPerDay = GameClock.MinutesPerDay / SpellMinutes;
        const float CoolestHour = 6, WarmestHour = 15;

        // Normal mid-month highs and lows, °F, January to December: a Great Lakes city.
        static readonly float[] NormalHigh = { 31, 35, 46, 58, 69, 79, 84, 82, 75, 62, 48, 36 };
        static readonly float[] NormalLow = { 18, 21, 30, 40, 50, 60, 66, 65, 57, 45, 34, 23 };

        // The odds of each kind of day by month; the rest are mixed.
        static readonly float[] StormyOdds = { 0, 0, .02f, .06f, .10f, .14f, .16f, .14f, .08f, .03f, 0, 0 };
        static readonly float[] WetOdds = { .30f, .28f, .32f, .34f, .32f, .26f, .24f, .24f, .24f, .26f, .30f, .32f };
        static readonly float[] FairOdds = { .28f, .30f, .28f, .30f, .32f, .36f, .40f, .40f, .40f, .36f, .26f, .24f };

        /// <summary>How far a warm or cold run moves the normals, °F, by month: furthest in winter.</summary>
        static readonly float[] Swing = { 12, 12, 11, 9, 8, 7, 6, 6, 7, 9, 10, 12 };

        /// <summary>Warm and cold runs turn every few days.</summary>
        const int DaysPerRun = 4;

        enum Kind { Fair, Mixed, Wet, Stormy }

        // What each roll of a day is for, so no two share a number.
        const int KindRoll = 0, StartRoll = 1, LengthRoll = 2, RunRoll = 3, JitterRoll = 4, SkyRoll = 10;

        public static Weather At(int seed, int day, int minuteOfDay)
        {
            var sky = SkyIn(seed, day, minuteOfDay / SpellMinutes);
            float temperature = TemperatureAt(seed, day, minuteOfDay);
            if (sky == Sky.Snow) temperature = Math.Min(temperature, SnowAtOrBelow);
            else if (sky == Sky.Rain || sky == Sky.Storm) temperature = Math.Max(temperature, SnowAtOrBelow + 1);
            return new Weather(sky, (int)Math.Round(temperature));
        }

        /// <summary>
        /// What the TV says about a day, 6:00 a.m. to midnight: its wettest sky if it rains, snows
        /// or storms at any point, otherwise the sky at noon, and the temperature at the warmest
        /// hour. Worked out from the same spells as <see cref="At"/>, so the forecast comes true
        /// (Mike, 2026-12-13: "tomorrow's weather, true to the forecast").
        /// </summary>
        public static (Sky sky, int high) Outlook(int seed, int day)
        {
            Sky wettest = Sky.Clear;
            for (int spell = GameClock.MorningStart / SpellMinutes; spell < SpellsPerDay; spell++)
            {
                var sky = At(seed, day, spell * SpellMinutes).Sky;
                if (Wetness(sky) > Wetness(wettest)) wettest = sky;
            }
            var outlook = Wetness(wettest) > 0 ? wettest : At(seed, day, GameClock.AfternoonStart).Sky;
            return (outlook, At(seed, day, (int)WarmestHour * 60).Temperature);
        }

        /// <summary>Rain, then snow, then a storm count wetter than any cloud.</summary>
        static int Wetness(Sky sky) => sky switch
        {
            Sky.Storm => 3,
            Sky.Snow => 2,
            Sky.Rain => 1,
            _ => 0,
        };

        /// <summary>Whether snow can fall on this day of the year at all (<see cref="FirstSnowDay"/> to <see cref="LastSnowDay"/>).</summary>
        public static bool SnowSeason(int dayOfYear) => dayOfYear >= FirstSnowDay || dayOfYear <= LastSnowDay;

        /// <summary>
        /// Minutes from now to the start of the next spell with this sky, within a year, or -1
        /// if there's none (snow in summer looks ahead to the winter). For the debug panel.
        /// </summary>
        public static int MinutesUntil(int seed, int day, int minuteOfDay, Sky sky)
        {
            int spell = minuteOfDay / SpellMinutes;
            for (int ahead = 1; ahead <= GameClock.DaysPerYear * SpellsPerDay; ahead++)
            {
                int next = spell + ahead;
                if (SkyIn(seed, day + next / SpellsPerDay, next % SpellsPerDay) == sky)
                    return next * SpellMinutes - minuteOfDay;
            }
            return -1;
        }

        /// <summary>The sky for a spell. Rain turns to snow when the spell's middle is cold enough in the snow season, and a storm to plain rain when it's cool.</summary>
        static Sky SkyIn(int seed, int day, int spell)
        {
            var sky = CloudsIn(seed, day, spell);
            if (sky != Sky.Rain && sky != Sky.Storm) return sky;
            float middle = TemperatureAt(seed, day, spell * SpellMinutes + SpellMinutes / 2);
            if (middle <= SnowAtOrBelow && SnowSeason(GameClock.DayOfYearOf(day))) return Sky.Snow;
            if (sky == Sky.Storm && middle < ThunderAtOrAbove) return Sky.Rain;
            return sky;
        }

        static Sky CloudsIn(int seed, int day, int spell)
        {
            float roll = Roll(seed, day, SkyRoll + spell);
            switch (KindOf(seed, day))
            {
                case Kind.Fair:
                    return roll < 0.7f ? Sky.Clear : Sky.PartlyCloudy;
                case Kind.Mixed:
                    return roll < 0.2f ? Sky.Clear : roll < 0.6f ? Sky.PartlyCloudy : Sky.Cloudy;
                case Kind.Wet:
                {
                    // Six to twelve hours of it, starting any time of day; the day's end cuts it short.
                    // The rainy day's starts in daylight, so the regulars are right while you're up.
                    int start = day == RainyDay
                        ? 3 + (int)(Roll(seed, day, StartRoll) * 2)
                        : (int)(Roll(seed, day, StartRoll) * SpellsPerDay);
                    int length = 2 + (int)(Roll(seed, day, LengthRoll) * 3);
                    return spell >= start && spell < start + length ? Sky.Rain : Sky.Cloudy;
                }
                default:
                {
                    // Clear early, clouds building, the storm breaking at noon, 3:00 or 6:00 p.m.
                    // for three to six hours, and overcast after.
                    int start = 4 + (int)(Roll(seed, day, StartRoll) * 3);
                    int length = 1 + (int)(Roll(seed, day, LengthRoll) * 2);
                    return spell < 2 ? Sky.Clear
                        : spell < start ? Sky.PartlyCloudy
                        : spell < start + length ? Sky.Storm
                        : Sky.Cloudy;
                }
            }
        }

        static Kind KindOf(int seed, int day)
        {
            if (day == 1) return Kind.Fair;
            if (day == RainyDay) return Kind.Wet;
            int month = Month(day);
            float roll = Roll(seed, day, KindRoll);
            if ((roll -= StormyOdds[month]) < 0) return Kind.Stormy;
            if ((roll -= WetOdds[month]) < 0) return Kind.Wet;
            if ((roll -= FairOdds[month]) < 0) return Kind.Fair;
            return Kind.Mixed;
        }

        /// <summary>
        /// The temperature at any minute: up from the day's low at 6:00 to its high at 15:00, then
        /// down to the next day's low, so it runs smoothly through midnight.
        /// </summary>
        static float TemperatureAt(int seed, int day, int minuteOfDay)
        {
            float hour = minuteOfDay / 60f;
            const float fall = 24 - WarmestHour + CoolestHour;
            if (hour < CoolestHour) return Between(High(seed, day - 1), Low(seed, day), (hour + 24 - WarmestHour) / fall);
            if (hour < WarmestHour) return Between(Low(seed, day), High(seed, day), (hour - CoolestHour) / (WarmestHour - CoolestHour));
            return Between(High(seed, day), Low(seed, day + 1), (hour - WarmestHour) / fall);
        }

        static float High(int seed, int day) => Normal(NormalHigh, day) + Run(seed, day) + KindOf(seed, day) switch
        {
            Kind.Fair => 2,
            Kind.Wet => -4,
            Kind.Stormy => 3,
            _ => 0,
        };

        static float Low(int seed, int day) => Normal(NormalLow, day) + Run(seed, day) + KindOf(seed, day) switch
        {
            Kind.Fair => -3,
            Kind.Wet => 2,
            Kind.Stormy => 3,
            _ => 0,
        };

        /// <summary>A normal for the day, between the mid-month values either side of it.</summary>
        static float Normal(float[] byMonth, int day)
        {
            float position = GameClock.DayOfYearOf(day) / (GameClock.DaysPerYear / 12f) - 0.5f;
            int before = (int)Math.Floor(position);
            float t = position - before;
            float from = byMonth[(before + 12) % 12], to = byMonth[(before + 13) % 12];
            return from + (to - from) * t;
        }

        /// <summary>
        /// How far above or below normal the day runs: a warm or cold run that turns every few
        /// days, eased from one to the next, and a few degrees of its own.
        /// </summary>
        static float Run(int seed, int day)
        {
            int run = (int)Math.Floor(day / (float)DaysPerRun);
            float from = Roll(seed, run, RunRoll) * 2 - 1, to = Roll(seed, run + 1, RunRoll) * 2 - 1;
            float swing = Between(from, to, (day - run * DaysPerRun) / (float)DaysPerRun);
            float jitter = (Roll(seed, day, JitterRoll) * 2 - 1) * 3;
            return swing * Swing[Month(day)] + jitter;
        }

        /// <summary>The month a day falls in, 0 for January.</summary>
        static int Month(int day) => GameClock.MonthOf(GameClock.DayOfYearOf(day)) - 1;

        /// <summary>From <paramref name="from"/> to <paramref name="to"/>, eased at both ends, as <paramref name="t"/> goes from 0 to 1.</summary>
        static float Between(float from, float to, float t) => from + (to - from) * (1 - (float)Math.Cos(Math.PI * t)) / 2;

        /// <summary>A number from 0 up to 1, the same every time for the same seed, day and roll.</summary>
        static float Roll(int seed, int day, int roll)
        {
            unchecked
            {
                uint hash = Mix((uint)seed);
                hash = Mix(hash ^ (uint)day * 0x85EBCA77u);
                hash = Mix(hash ^ (uint)roll * 0xC2B2AE3Du);
                return (hash >> 8) / 16777216f;
            }
        }

        static uint Mix(uint value)
        {
            unchecked
            {
                value ^= value >> 16;
                value *= 0x7FEB352Du;
                value ^= value >> 15;
                value *= 0x846CA68Bu;
                value ^= value >> 16;
                return value;
            }
        }
    }
}
