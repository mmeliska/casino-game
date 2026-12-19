using System.Collections.Generic;
using Starflare.Phone;
using Starflare.State;

namespace Starflare.Game
{
    /// <summary>
    /// What the phone's Calendar shows: the days ahead with what you know is on (Mike,
    /// 2026-12-13: "your shifts, appointments you've been told about, and what's on in each slot
    /// that you know about"). Your own bookings come first; then what's on around town, once
    /// someone's told you (league night once the Lanes are on your map, Rosa's nights once Kasia
    /// has sent you to the back room, Juan's game once you've seen it); then the hours of the
    /// places on your map that keep hours. A late night is listed under the day before, as the
    /// slots count it.
    /// </summary>
    public static class CalendarBook
    {
        /// <summary>How many days the Calendar looks ahead, today included.</summary>
        public const int DaysAhead = 7;

        /// <summary>A place on your map, by its id, with its name and hours.</summary>
        public readonly struct Known
        {
            public readonly string Id, Name;
            public readonly Schedule Hours;

            public Known(string id, string name, Schedule hours)
            {
                Id = id;
                Name = name;
                Hours = hours;
            }
        }

        public static List<PhoneCalendar.Day> Build(PlayerState state, StoryBridge story, IEnumerable<Known> known)
        {
            var places = new List<Known>(known);
            bool lanesKnown = places.Exists(p => p.Id == MillstoneLanes.PlaceId);
            var clock = state.Clock;
            var days = new List<PhoneCalendar.Day>();
            for (int day = clock.Night; day < clock.Night + DaysAhead; day++)
            {
                var entries = new List<(bool yours, int at, PhoneCalendar.Entry entry)>();
                void Add(bool yours, int at, string time, string what) =>
                    entries.Add((yours, at, new PhoneCalendar.Entry(time, what, yours)));
                void AddWindows(Schedule hours, string what)
                {
                    foreach (var (from, to) in hours.WindowsOn(day)) Add(false, from, Span(from, to), what);
                }

                // Yours.
                if (story.Int(StoryContract.BarBackDay) == day && !story.Flag(StoryContract.DidBarBack))
                    Add(true, Hours.BarBackStarts, GameClock.TimeLabelAt(Hours.BarBackStarts), "Bar-back shift at Kasia's Tap");
                if (KasiasMornings.IsAhead(story, clock, day))
                    Add(true, Hours.MorningShiftStarts, GameClock.TimeLabelAt(Hours.MorningShiftStarts), "Morning shift at Kasia's Tap");
                if (story.Int(StoryContract.WeddingDay) == day && !story.Flag(StoryContract.WeddingOver))
                    Add(true, Hours.WeddingAt, GameClock.TimeLabelAt(Hours.WeddingAt), story.Int(StoryContract.WeddingMisses) == 0
                        ? "The mill foreman's daughter's wedding, upstairs at Kasia's" : "A wedding, upstairs at Kasia's");

                if (MillstoneLanes.JuanGameAhead(story, clock, day))
                    Add(true, Hours.JuanGameAt, GameClock.TimeLabelAt(Hours.JuanGameAt), "A game with Juan at Millstone Lanes");
                if (MillstoneLanes.SubAhead(story, clock, day))
                    Add(true, Hours.LeagueFrom, GameClock.TimeLabelAt(Hours.LeagueFrom), "Bowl for Chuy's team at Millstone Lanes");

                // On around town.
                if (lanesKnown) AddWindows(Hours.League, "League night at Millstone Lanes");
                if (MillstoneLanes.LaneShiftKnown(story, clock)) AddWindows(Hours.LaneShift, "Juan takes someone on for the lane shift");
                if (story.Flag(StoryContract.BackRoomOpen)) AddWindows(Hours.RosasTable, "Rosa deals in Kasia's back room");
                if (story.Flag(StoryContract.SawLateGame) || story.Flag(StoryContract.RolledWithJuan))
                    AddWindows(Hours.Dice, "Juan's game behind the Lanes");

                // The hours of the places that keep them.
                foreach (var place in places)
                {
                    var windows = place.Hours.WindowsOn(day);
                    if (AllDay(windows)) continue;
                    if (windows.Count == 0) Add(false, GameClock.MinutesPerDay * 2, "Closed", place.Name);
                    foreach (var (from, to) in windows) Add(false, from, Span(from, to), $"{place.Name} is open");
                }

                entries.Sort((a, b) => a.yours != b.yours ? (a.yours ? -1 : 1) : a.at.CompareTo(b.at));
                var list = new List<PhoneCalendar.Entry>();
                foreach (var e in entries) list.Add(e.entry);
                days.Add(new PhoneCalendar.Day(Heading(day, clock.Day), list));
            }
            return days;
        }

        /// <summary>"Today · Wed, May 6, Year 1"; at 1:00 a.m. the night before is still "Tonight".</summary>
        public static string Heading(int day, int today)
        {
            string date = new GameClock { Day = day }.DateLabel;
            string when = (day - today) switch
            {
                -1 => "Tonight",
                0 => "Today",
                1 => "Tomorrow",
                _ => null,
            };
            return when == null ? date : $"{when} · {date}";
        }

        /// <summary>"9:00 AM – 12:00 AM".</summary>
        static string Span(int from, int to) => $"{GameClock.TimeLabelAt(from)} – {GameClock.TimeLabelAt(to)}";

        /// <summary>Open round the clock, like the motel: not worth a line.</summary>
        static bool AllDay(IReadOnlyList<(int from, int to)> windows) =>
            windows.Count == 1 && windows[0].from == GameClock.MorningStart && windows[0].to == GameClock.MorningStart + GameClock.MinutesPerDay;
    }
}
