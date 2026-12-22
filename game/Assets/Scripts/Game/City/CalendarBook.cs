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
    /// has sent you to the back room, Juan's game once you've seen it). A place's opening hours
    /// aren't here: they're for the Map, later (Mike, 2026-12-21). A late night is listed under
    /// the day before, as the slots count it.
    /// </summary>
    public static class CalendarBook
    {
        /// <summary>How many days the Calendar looks ahead, today included.</summary>
        public const int DaysAhead = 7;

        public static List<PhoneCalendar.Day> Build(PlayerState state, StoryBridge story)
        {
            bool lanesKnown = MillstoneLanes.OnMapFor(story);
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
    }
}
