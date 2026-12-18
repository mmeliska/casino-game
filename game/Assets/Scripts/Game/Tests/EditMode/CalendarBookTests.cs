using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Starflare.Game;
using Starflare.Phone;
using Starflare.State;

namespace Starflare.Tests
{
    /// <summary>
    /// The Calendar shows what you know (Mike, 2026-12-13): your bookings first, then what's on
    /// once someone's told you, then the hours of the places on your map. Day 1 is a Monday.
    /// </summary>
    public class CalendarBookTests
    {
        const int Monday = 1, Tuesday = 2, Wednesday = 3;

        static string _json;

        [OneTimeSetUp]
        public void CompileTheStory() => _json = StoryContractTests.CompileTheGamesStory();

        static readonly CalendarBook.Known Kasias = new CalendarBook.Known(KasiasTap.PlaceId, "Kasia's Tap", Hours.Kasias);
        static readonly CalendarBook.Known Lanes = new CalendarBook.Known(MillstoneLanes.PlaceId, "Millstone Lanes", Hours.Lanes);
        static readonly CalendarBook.Known Motel = new CalendarBook.Known(SlackWaterMotel.PlaceId, "Slack Water Motel", Hours.Motel);

        static (PlayerState state, StoryBridge story) At(int day, int hour)
        {
            var state = new PlayerState();
            state.Clock.Day = day;
            state.Clock.MinuteOfDay = hour * 60;
            return (state, new StoryBridge(_json, null, state));
        }

        static PhoneCalendar.Day DayOf(List<PhoneCalendar.Day> days, string heading) =>
            days.First(d => d.Heading.StartsWith(heading));

        [Test]
        public void ItLooksAWeekAhead_FromToday()
        {
            var (state, story) = At(Monday, 15);
            var days = CalendarBook.Build(state, story, new[] { Kasias });

            Assert.That(days, Has.Count.EqualTo(CalendarBook.DaysAhead));
            Assert.That(days[0].Heading, Does.StartWith("Today · Mon"));
            Assert.That(days[1].Heading, Does.StartWith("Tomorrow · Tue"));
            Assert.That(days[2].Heading, Does.StartWith("Wed"));
        }

        [Test]
        public void AfterMidnight_TheNightBefore_IsStillTonight()
        {
            var (state, story) = At(Tuesday, 1);
            var days = CalendarBook.Build(state, story, new[] { Kasias });
            Assert.That(days[0].Heading, Does.StartWith("Tonight · Mon"));
            Assert.That(days[1].Heading, Does.StartWith("Today · Tue"));
        }

        [Test]
        public void ThePlacesOnYourMap_ShowTheirHours_ButNotTheOnesThatNeverClose()
        {
            var (state, story) = At(Monday, 15);
            var days = CalendarBook.Build(state, story, new[] { Kasias, Motel });
            var friday = days.First(d => d.Heading.StartsWith("Fri")).Entries;
            var monday = days[0].Entries;

            Assert.That(monday.Select(e => (e.Time, e.What)), Does.Contain(("12:00 PM – 12:00 AM", "Kasia's Tap is open")));
            Assert.That(friday.Select(e => (e.Time, e.What)), Does.Contain(("12:00 PM – 2:00 AM", "Kasia's Tap is open")), "last call at two on a Friday");
            Assert.That(days.SelectMany(d => d.Entries), Has.None.Matches<PhoneCalendar.Entry>(e => e.What.Contains("Slack Water")));
        }

        [Test]
        public void WhatsOn_ShowsOnceYouKnowOfIt()
        {
            var (state, story) = At(Monday, 15);
            var before = CalendarBook.Build(state, story, new[] { Kasias }).SelectMany(d => d.Entries).Select(e => e.What).ToList();
            Assert.That(before, Has.None.Contains("League night"));
            Assert.That(before, Has.None.Contains("Rosa"));
            Assert.That(before, Has.None.Contains("Juan"));

            story.Set(StoryContract.BackRoomOpen, true);
            story.Set(StoryContract.SawLateGame, true);
            var days = CalendarBook.Build(state, story, new[] { Kasias, Lanes });
            var tuesday = DayOf(days, "Tomorrow").Entries.Select(e => (e.Time, e.What)).ToList();
            var wednesday = days.First(d => d.Heading.StartsWith("Wed")).Entries.Select(e => e.What).ToList();

            Assert.That(tuesday, Does.Contain(("7:00 PM – 10:00 PM", "League night at Millstone Lanes")));
            Assert.That(tuesday.Select(t => t.What), Has.None.Contains("Rosa"), "she takes Tuesdays off");
            Assert.That(wednesday, Does.Contain("Rosa deals in Kasia's back room"));
            Assert.That(tuesday, Does.Contain(("12:00 AM – 4:00 AM", "Juan's game behind the Lanes")));
        }

        [Test]
        public void YourBookings_ComeFirst_InGold()
        {
            var (state, story) = At(Monday, 15);
            story.Set(StoryContract.BarBackDay, Tuesday);
            story.Set(StoryContract.WeddingDay, 6);
            var days = CalendarBook.Build(state, story, new[] { Kasias });

            var shift = DayOf(days, "Tomorrow").Entries[0];
            Assert.That((shift.Time, shift.What, shift.Yours), Is.EqualTo(("8:00 PM", "Bar-back shift at Kasia's Tap", true)));
            var wedding = days.First(d => d.Heading.StartsWith("Sat")).Entries[0];
            Assert.That((wedding.Time, wedding.Yours), Is.EqualTo(("6:00 PM", true)));
            Assert.That(wedding.What, Does.Contain("wedding"));

            story.Set(StoryContract.DidBarBack, true);
            story.Set(StoryContract.WeddingOver, true);
            Assert.That(CalendarBook.Build(state, story, new[] { Kasias }).SelectMany(d => d.Entries), Has.None.Matches<PhoneCalendar.Entry>(e => e.Yours), "done is done");
        }

        [Test]
        public void YourMornings_AreOnTheirDays_TillTheyreOver()
        {
            var (state, story) = At(Monday, 7);
            story.SetMorning(System.DayOfWeek.Monday);
            story.SetMorning(System.DayOfWeek.Thursday);
            string[] Mornings() => CalendarBook.Build(state, story, new[] { Kasias })
                .Where(d => d.Entries.Any(e => e.Yours && e.What == "Morning shift at Kasia's Tap")).Select(d => d.Heading.Split(',')[0]).ToArray();
            Assert.That(Mornings(), Is.EqualTo(new[] { "Today · Mon", "Thu" }));
            state.Clock.MinuteOfDay = Hours.MorningShiftLatest;
            Assert.That(Mornings(), Is.EqualTo(new[] { "Thu" }), "today's is gone");
        }

        [Test]
        public void ADayWithNothingYouKnowOf_IsEmpty()
        {
            var (state, story) = At(Wednesday, 9);
            var days = CalendarBook.Build(state, story, new CalendarBook.Known[0]);
            Assert.That(days.All(d => d.Entries.Count == 0), Is.True);
        }
    }
}
