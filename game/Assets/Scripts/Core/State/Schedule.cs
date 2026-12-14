using System;
using System.Collections.Generic;

namespace Starflare.State
{
    /// <summary>
    /// When something is on, by weekday and slot (Mike, 2026-12-13): "the dice are late night",
    /// "Rosa deals Wednesday to Sunday evenings", "league night is Tuesday, 7 to 10". Each of the
    /// week's 28 cells is off, on for the whole slot, or on between an opening and a closing time
    /// inside the slot (the Lanes open at 9:00 a.m.; the dice break up about 4:00 a.m.).
    ///
    /// The weekday is the slot's day, so late night belongs to the day before: the dice on
    /// "Saturday" run from midnight into Sunday morning (<see cref="GameClock.SlotWeekday"/>).
    ///
    /// Design data: a schedule never changes once built (each <c>On</c> returns a new one), so a
    /// place can keep its hours in a static readonly field.
    /// </summary>
    public sealed class Schedule
    {
        const int Days = 7, Slots = 4;
        const int SlotsAWeek = Days * Slots;

        /// <summary>Each cell's window in minutes after midnight, or null when it's off.</summary>
        readonly (int from, int to)?[] _cells;

        Schedule((int from, int to)?[] cells) => _cells = cells;

        /// <summary>On at no hour of the week, to build from.</summary>
        public static Schedule Never => new Schedule(new (int, int)?[SlotsAWeek]);

        /// <summary>On every hour of the week: the places that never close.</summary>
        public static Schedule Always =>
            Never.On(DaySlot.Morning).On(DaySlot.Afternoon).On(DaySlot.Evening).On(DaySlot.LateNight);

        /// <summary>On for the whole slot on these days, every day if none are given.</summary>
        public Schedule On(DaySlot slot, params DayOfWeek[] days) =>
            On(slot, GameClock.StartOf(slot), GameClock.EndOf(slot), days);

        /// <summary>
        /// On from <paramref name="from"/> to <paramref name="to"/> (minutes after midnight, both
        /// inside the slot; the evening may run to 24:00) on these days, every day if none are given.
        /// </summary>
        public Schedule On(DaySlot slot, int from, int to, params DayOfWeek[] days)
        {
            if (from < GameClock.StartOf(slot) || to > GameClock.EndOf(slot) || from >= to)
                throw new ArgumentOutOfRangeException(nameof(from), $"{from} to {to} isn't inside the {GameClock.NameOf(slot)}.");
            var cells = ((int, int)?[])_cells.Clone();
            if (days.Length == 0) days = AllDays;
            foreach (var day in days) cells[Cell(day, slot)] = (from, to);
            return new Schedule(cells);
        }

        static readonly DayOfWeek[] AllDays =
        {
            DayOfWeek.Sunday, DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday,
            DayOfWeek.Thursday, DayOfWeek.Friday, DayOfWeek.Saturday,
        };

        /// <summary>Is it on now?</summary>
        public bool IsOn(GameClock clock) => IsOn(clock.Day, clock.MinuteOfDay);

        /// <summary>Is it on at this day and minute?</summary>
        public bool IsOn(int day, int minuteOfDay)
        {
            var slot = GameClock.SlotAt(minuteOfDay);
            var window = _cells[Cell(SlotWeekday(day, minuteOfDay), slot)];
            return window is { } w && minuteOfDay >= w.from && minuteOfDay < w.to;
        }

        /// <summary>
        /// When is it next on? Minutes from now until it starts: 0 if it's on now, null if it's
        /// never on. For "until 9:00, when the Lanes open".
        /// </summary>
        public int? MinutesUntilOn(GameClock clock) => MinutesUntilOn(clock.Day, clock.MinuteOfDay);

        /// <inheritdoc cref="MinutesUntilOn(GameClock)"/>
        public int? MinutesUntilOn(int day, int minuteOfDay)
        {
            long now = (long)day * GameClock.MinutesPerDay + minuteOfDay;
            var slot = GameClock.SlotAt(minuteOfDay);
            long slotStart = (long)day * GameClock.MinutesPerDay + GameClock.StartOf(slot);

            // This slot, then each after it round the week, and this one again a week on.
            for (int i = 0; i <= SlotsAWeek; i++)
            {
                int slotDay = (int)Math.Floor(slotStart / (double)GameClock.MinutesPerDay);
                int slotMinute = (int)(slotStart - (long)slotDay * GameClock.MinutesPerDay);
                if (_cells[Cell(SlotWeekday(slotDay, slotMinute), GameClock.SlotAt(slotMinute))] is { } w)
                {
                    long opens = slotStart + w.from - slotMinute, closes = slotStart + w.to - slotMinute;
                    if (closes > now) return (int)Math.Max(0, opens - now);
                }
                slotStart += GameClock.MinutesPerSlot;
            }
            return null;
        }

        /// <summary>
        /// How long it stays on from now, across slots it runs straight on into (Friday's evening
        /// into its late night till 2:00 a.m.): 0 if it's off now. For a shift that runs to close.
        /// </summary>
        public int MinutesUntilOff(GameClock clock) => MinutesUntilOff(clock.Day, clock.MinuteOfDay);

        /// <inheritdoc cref="MinutesUntilOff(GameClock)"/>
        public int MinutesUntilOff(int day, int minuteOfDay)
        {
            long now = (long)day * GameClock.MinutesPerDay + minuteOfDay, at = now;
            // At most once round the week: something on every hour never goes off.
            for (int i = 0; i <= SlotsAWeek; i++)
            {
                int atDay = (int)Math.Floor(at / (double)GameClock.MinutesPerDay);
                int atMinute = (int)(at - (long)atDay * GameClock.MinutesPerDay);
                var window = _cells[Cell(SlotWeekday(atDay, atMinute), GameClock.SlotAt(atMinute))];
                if (!(window is { } w) || atMinute < w.from || atMinute >= w.to) return (int)(at - now);
                at += w.to - atMinute;
            }
            return (int)(at - now);
        }

        /// <summary>
        /// When it's on in this day's four slots, 6:00 a.m. round to 6:00 a.m., as windows in
        /// minutes after the day's midnight, joined where one slot runs straight on into the next.
        /// A late night counts past 24:00, so Friday at Kasia's is 12:00 to 26:00, last call at
        /// 2:00 a.m. For the phone's Calendar, which lists a day's hours under that day.
        /// </summary>
        public IReadOnlyList<(int from, int to)> WindowsOn(int day)
        {
            var windows = new List<(int from, int to)>();
            var weekday = GameClock.WeekdayOf(day);
            foreach (var slot in DaySlotsInOrder)
            {
                if (!(_cells[Cell(weekday, slot)] is { } w)) continue;
                int offset = slot == DaySlot.LateNight ? GameClock.MinutesPerDay : 0;
                int from = w.from + offset, to = w.to + offset;
                int last = windows.Count - 1;
                if (last >= 0 && windows[last].to == from) windows[last] = (windows[last].from, to);
                else windows.Add((from, to));
            }
            return windows;
        }

        static readonly DaySlot[] DaySlotsInOrder = { DaySlot.Morning, DaySlot.Afternoon, DaySlot.Evening, DaySlot.LateNight };

        static DayOfWeek SlotWeekday(int day, int minuteOfDay) =>
            GameClock.WeekdayOf(minuteOfDay < GameClock.MorningStart ? day - 1 : day);

        static int Cell(DayOfWeek day, DaySlot slot) => (int)day * Slots + (int)slot;
    }
}
