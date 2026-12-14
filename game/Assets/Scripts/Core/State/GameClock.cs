using System;

namespace Starflare.State
{
    /// <summary>
    /// The four slots of the day (Mike, 2026-12-13): morning 6:00 a.m. to noon, afternoon noon to
    /// 6:00 p.m., evening 6:00 p.m. to midnight, late night midnight to 6:00 a.m. Places and people
    /// keep their hours by slot and weekday (<see cref="Schedule"/>). The numbers are the old
    /// morning, afternoon, night and before dawn, which version 2 saves stored.
    /// </summary>
    public enum DaySlot { Morning, Afternoon, Evening, LateNight }

    public enum Season { Spring, Summer, Fall, Winter }

    /// <summary>
    /// The in-game clock. It runs straight through the hours, and the slot of the day is read
    /// from the hour: late night from midnight, morning from 6:00, afternoon from noon, evening
    /// from 6:00 p.m. The date changes at midnight, so playing past midnight on Saturday makes
    /// it Sunday (Mike, 2026-11-05). Time moves only on what you do: play (see <see cref="Sitting"/>),
    /// travel, jobs, waiting and sleep.
    ///
    /// Days fall on a calendar: day 1 is Monday, May 4 of year 1, the night you arrive, and year 2
    /// starts the next Jan 1. Years have 365 days, no leap years. Seasons follow the months:
    /// spring is March to May, summer June to August, fall September to November, winter
    /// December to February.
    ///
    /// The clock also carries the playthrough's weather seed: the weather is read wherever the
    /// clock is (the plates, the top bars), so it rides along rather than being handed round
    /// separately (<see cref="Forecast"/>).
    /// </summary>
    [Serializable]
    public sealed class GameClock
    {
        public const int MinutesPerDay = 24 * 60;
        public const int MinutesPerSlot = 6 * 60;
        public const int DaysPerYear = 365;

        // Where the slots start: the one place their bounds are set.
        public const int LateNightStart = 0;
        public const int MorningStart = 6 * 60;
        public const int AfternoonStart = 12 * 60;
        public const int EveningStart = 18 * 60;

        static readonly int[] DaysInMonth = { 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };
        static readonly string[] MonthNames = { "Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec" };

        /// <summary>Day 1's place in year 1, counting Jan 1 as 0: May 4.</summary>
        const int ArrivalDayOfYear = 31 + 28 + 31 + 30 + 3;

        public int Day = 1;

        /// <summary>Picks this playthrough's weather (<see cref="Forecast"/>); set once, at a new game.</summary>
        public int WeatherSeed;

        /// <summary>Minutes since midnight.</summary>
        public int MinuteOfDay = MorningStart;

        /// <summary>Evening and late night: the night plates, and the moon on the weather icon.</summary>
        public bool AfterDark => Slot == DaySlot.Evening || Slot == DaySlot.LateNight;

        /// <summary>The weather right now: the icon by the clock, the temperature, the rain and snow plates.</summary>
        public Weather Weather => Forecast.At(WeatherSeed, Day, MinuteOfDay);

        public DaySlot Slot => SlotAt(MinuteOfDay);

        /// <summary>The slot any minute of the day falls in.</summary>
        public static DaySlot SlotAt(int minuteOfDay) =>
            minuteOfDay < MorningStart ? DaySlot.LateNight
            : minuteOfDay < AfternoonStart ? DaySlot.Morning
            : minuteOfDay < EveningStart ? DaySlot.Afternoon
            : DaySlot.Evening;

        /// <summary>
        /// Which night it is, for things counted once a night (heat): the day's number, but the
        /// late night still belongs to the night before, so midnight at the late game doesn't
        /// start a new night.
        /// </summary>
        public int Night => MinuteOfDay < MorningStart ? Day - 1 : Day;

        /// <summary>
        /// The weekday schedules go by: late night belongs to the day before, so 1 a.m. on Sunday
        /// is Saturday's late night (Mike, 2026-12-13).
        /// </summary>
        public DayOfWeek SlotWeekday => WeekdayOf(Night);

        /// <summary>A day number's weekday: day 1 is a Monday.</summary>
        public static DayOfWeek WeekdayOf(int day) => (DayOfWeek)((day % 7 + 7) % 7);

        /// <summary>Where each slot starts, minutes after midnight.</summary>
        public static int StartOf(DaySlot slot) => slot switch
        {
            DaySlot.LateNight => LateNightStart,
            DaySlot.Morning => MorningStart,
            DaySlot.Afternoon => AfternoonStart,
            _ => EveningStart,
        };

        /// <summary>Where each slot ends, minutes after midnight: evening ends at 24:00, not 0:00.</summary>
        public static int EndOf(DaySlot slot) => slot == DaySlot.Evening ? MinutesPerDay : StartOf(NextOf(slot));

        /// <summary>The slot after this one: evening runs into late night.</summary>
        public static DaySlot NextOf(DaySlot slot) => slot switch
        {
            DaySlot.LateNight => DaySlot.Morning,
            DaySlot.Morning => DaySlot.Afternoon,
            DaySlot.Afternoon => DaySlot.Evening,
            _ => DaySlot.LateNight,
        };

        public DaySlot NextSlot => NextOf(Slot);

        /// <summary>The slot's player-facing name (Mike, 2026-12-13): "late night", not "before dawn".</summary>
        public static string NameOf(DaySlot slot) => slot switch
        {
            DaySlot.Morning => "morning",
            DaySlot.Afternoon => "afternoon",
            DaySlot.Evening => "evening",
            _ => "late night",
        };

        /// <summary>The slot's name for the story's <c>slot</c> variable: "morning" to "late_night".</summary>
        public static string IdOf(DaySlot slot) => NameOf(slot).Replace(' ', '_');

        /// <summary>How long until the next slot starts, for "until evening".</summary>
        public int MinutesToNextSlot => ((StartOf(NextSlot) - MinuteOfDay) % MinutesPerDay + MinutesPerDay) % MinutesPerDay;

        /// <summary>Days since Jan 1 of year 1.</summary>
        int DaysSinceYearOne => ArrivalDayOfYear + Day - 1;

        /// <summary>Any day's place in its year, Jan 1 as 0, for the weather's seasons.</summary>
        public static int DayOfYearOf(int day) => ((ArrivalDayOfYear + day - 1) % DaysPerYear + DaysPerYear) % DaysPerYear;

        /// <summary>The month a day of the year falls in, 1 for January to 12 for December.</summary>
        public static int MonthOf(int dayOfYear) => DateOf(dayOfYear).month;

        public int Year => DaysSinceYearOne / DaysPerYear + 1;

        /// <summary>The month, 1 for January to 12 for December.</summary>
        public int Month => MonthAndDay.month;

        public int DayOfMonth => MonthAndDay.day;

        // March to May is spring (Season 0), so the season is the month counted from March, in threes.
        public Season Season => (Season)((Month + 9) % 12 / 3);

        (int month, int day) MonthAndDay => DateOf(DaysSinceYearOne % DaysPerYear);

        static (int month, int day) DateOf(int dayOfYear)
        {
            int day = dayOfYear, month = 0;
            while (day >= DaysInMonth[month]) day -= DaysInMonth[month++];
            return (month + 1, day + 1);
        }

        /// <summary>Clock time as h:mm, on a 24-hour clock.</summary>
        public string TimeLabel => TimeLabelAt(MinuteOfDay);

        /// <summary>
        /// Any time as h:mm AM/PM, the way a phone shows it (Mike, 2026-11-24), wrapping past
        /// midnight; the phone counts through a trip with it before the trip is taken.
        /// </summary>
        public static string TimeLabelAt(int minuteOfDay)
        {
            int minute = (minuteOfDay % MinutesPerDay + MinutesPerDay) % MinutesPerDay;
            int hour = minute / 60;
            int shown = hour % 12 == 0 ? 12 : hour % 12;
            return $"{shown}:{minute % 60:00} {(hour < 12 ? "AM" : "PM")}";
        }

        /// <summary>
        /// Day 1 is a Monday (Mike, 2026-11-06), and the week runs on through the years, so
        /// Kasia's wedding falls on a Saturday night the player can plan for (A1.4).
        /// </summary>
        public DayOfWeek Weekday => WeekdayOf(Day);

        /// <summary>
        /// Friday or Saturday night, the busy nights at the bars, counting the small hours as the
        /// night before (<see cref="Night"/>): 1 a.m. on Sunday is still Saturday night.
        /// </summary>
        public bool WeekendNight
        {
            get
            {
                if (!AfterDark) return false;
                var night = SlotWeekday;
                return night == DayOfWeek.Friday || night == DayOfWeek.Saturday;
            }
        }

        /// <summary>The day number of the next Saturday after today: a week on if today is Saturday.</summary>
        public int NextSaturday => Day + (12 - (int)Weekday) % 7 + 1;

        /// <summary>The date, e.g. "Mon, May 4, Year 1".</summary>
        public string DateLabel => $"{Weekday.ToString().Substring(0, 3)}, {MonthNames[Month - 1]} {DayOfMonth}, Year {Year}";

        /// <summary>Moves the clock on, past midnight into the next day if it gets there.</summary>
        public void Advance(int minutes)
        {
            if (minutes < 0) throw new ArgumentOutOfRangeException(nameof(minutes));
            int total = MinuteOfDay + minutes;
            Day += total / MinutesPerDay;
            MinuteOfDay = total % MinutesPerDay;
        }

        /// <summary>
        /// Minutes since midnight before day 0: one number for any moment, so how long between two
        /// is a subtraction (hours awake).
        /// </summary>
        public int Stamp => Day * MinutesPerDay + MinuteOfDay;

        /// <summary>
        /// To the next 6:00 a.m., however long that is: the same date if it's before dawn. For
        /// counting days forward (checkpoints, the debug panel, a scene's <c>sleep()</c>), not the room.
        /// </summary>
        public void ToNextMorning()
        {
            if (MinuteOfDay >= MorningStart) Day++;
            MinuteOfDay = MorningStart;
        }
    }
}
