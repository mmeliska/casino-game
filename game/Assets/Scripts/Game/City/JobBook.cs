using System;
using System.Collections.Generic;
using Starflare.Phone;
using Starflare.State;
using Starflare.Ui;
using UnityEngine;

namespace Starflare.Game
{
    /// <summary>
    /// What the phone's Jobs shows (Mike, 2026-12-18): the jobs you've said yes to, the ones still
    /// open to you, turned down or not, and the one-time jobs you've done, with what they paid. You
    /// take a job in person, never here. An employer's jobs are listed once you've met them and they
    /// have work (gdd.md, "Jobs, the phone and inventory").
    /// </summary>
    public static class JobBook
    {
        /// <param name="placeName">A place id's name.</param>
        /// <param name="face">The pose to cut an employer's face from, by its tag; null where there's none.</param>
        public static List<PhoneJobs.Job> Build(StoryBridge story, GameClock clock, Func<string, string> placeName, Func<string, Sprite> face)
        {
            var jobs = new List<PhoneJobs.Job>();
            void Add(string id, string name, PhoneJobs.Group group, string who, string place, string when, string pay) =>
                jobs.Add(new PhoneJobs.Job(id, name, group, Cast.NameOf(who), face(Cast.FacePose(who)), place, placeName(place),
                    when, pay, story.AboutJob(id)));
            void Kasias(string id, string name, PhoneJobs.Group group, string when, string pay) =>
                Add(id, name, group, StoryContract.People.Kasia, KasiasTap.PlaceId, when, pay);

            // What you can still do comes soonest first within its group by this order: booked nights,
            // the standing mornings, then Juan's.
            if (!story.Flag(StoryContract.DidBarBack))
            {
                int booked = story.Int(StoryContract.BarBackDay);
                if (booked > 0)
                    Kasias(StoryContract.Jobs.BarBack, BarBackName, PhoneJobs.Group.Yours, KasiasTap.ShiftMissed(story, clock) ? MissedIt
                        : $"{NightOf(booked, clock)}, {GameClock.TimeLabelAt(Hours.BarBackStarts)} till close", UiKit.Money(Wages.BarBack));
                else if (story.Flag(StoryContract.OfferedBarBack))
                    Kasias(StoryContract.Jobs.BarBack, BarBackName, PhoneJobs.Group.Open, AskKasia, UiKit.Money(Wages.BarBack));
            }

            if (!story.Flag(StoryContract.WeddingOver))
            {
                int booked = story.Int(StoryContract.WeddingDay);
                string pay = $"{UiKit.Money(Wages.Wedding)} plus tips";
                if (booked > 0)
                    Kasias(StoryContract.Jobs.Wedding, WeddingName, PhoneJobs.Group.Yours, clock.Day > booked ? MissedIt
                        : $"{NightOf(booked, clock)}, {GameClock.TimeLabelAt(Hours.WeddingAt)}", pay);
                else if (story.Int(StoryContract.WeddingMisses) > 0)
                    Kasias(StoryContract.Jobs.Wedding, WeddingName, PhoneJobs.Group.Open, AskKasia, pay);
            }

            if (story.Flag(StoryContract.OfferedMornings))
            {
                string pay = $"{UiKit.Money(Wages.Morning)}, or {UiKit.Money(Wages.MorningTired)} if you're tired";
                if (!story.HasMornings) Kasias(StoryContract.Jobs.Mornings, MorningsName, PhoneJobs.Group.Open, AskKasia, pay);
                else if (KasiasMornings.NextDay(story, clock) is int next)
                    Kasias(StoryContract.Jobs.Mornings, MorningsName, PhoneJobs.Group.Yours,
                        $"{DayOf(next, clock)}, {GameClock.TimeLabelAt(Hours.MorningShiftStarts)} till noon", pay);
                else Kasias(StoryContract.Jobs.Mornings, MorningsName, PhoneJobs.Group.Yours, "You missed three. Talk to Kasia", pay);
            }

            if (story.Flag(StoryContract.OfferedCoupons) && !story.Met(StoryContract.People.Juan))
            {
                if (story.Has(StoryContract.Items.CouponBox))
                    Add(StoryContract.Jobs.Errand, ErrandName, PhoneJobs.Group.Yours, StoryContract.People.Kasia, MillstoneLanes.PlaceId, "Any time they're open", AFavor);
                else Kasias(StoryContract.Jobs.Errand, "An errand for Kasia", PhoneJobs.Group.Open, AskKasia, AFavor);
            }

            if (MillstoneLanes.LaneShiftKnown(story, clock))
                Add(StoryContract.Jobs.LaneShift, "Lane shift", PhoneJobs.Group.Open, StoryContract.People.Juan, MillstoneLanes.PlaceId,
                    LaneShiftWhen(story, clock), UiKit.Money(Wages.LaneShift));

            // Done, the latest first.
            if (story.Flag(StoryContract.WorkedWedding))
                Kasias(StoryContract.Jobs.Wedding, WeddingName, PhoneJobs.Group.Done, "", UiKit.Money(Wages.Wedding
                    + (story.Text(StoryContract.WeddingRole) == "busser" ? Wages.BusserTips : Wages.ServerTips)));
            if (story.Flag(StoryContract.DidBarBack))
                Kasias(StoryContract.Jobs.BarBack, BarBackName, PhoneJobs.Group.Done, "", UiKit.Money(Wages.BarBack));
            if (story.Met(StoryContract.People.Juan))
                Add(StoryContract.Jobs.Errand, ErrandName, PhoneJobs.Group.Done, StoryContract.People.Kasia, MillstoneLanes.PlaceId, "", AFavor);
            return jobs;
        }

        const string BarBackName = "Bar-back shift", WeddingName = "A wedding upstairs", MorningsName = "Kasia's mornings",
            ErrandName = "Coupons for Juan", AskKasia = "Ask Kasia", MissedIt = "You missed it. Talk to Kasia", AFavor = "A favor";

        /// <summary>"Today, start by 2:00 PM": when Juan next takes someone on, past today's if you've worked it. Only the latest start, as a span would read as the shift's length.</summary>
        static string LaneShiftWhen(StoryBridge story, GameClock clock)
        {
            int day = clock.Day, minute = clock.MinuteOfDay;
            if (story.Int(StoryContract.LaneShiftDay) == day) (day, minute) = (day + 1, 0);
            int until = Hours.LaneShift.MinutesUntilOn(day, minute) ?? 0;
            day += (minute + until) / GameClock.MinutesPerDay;
            int latest = Hours.LaneShift.WindowsOn(day)[0].to;
            return $"{DayOf(day, clock)}, start by {GameClock.TimeLabelAt(latest)}";
        }

        /// <summary>"Today", "Tomorrow", "Friday", or a week off "Next Friday".</summary>
        static string DayOf(int day, GameClock clock) => (day - clock.Day) switch
        {
            0 => "Today",
            1 => "Tomorrow",
            < 7 => GameClock.WeekdayOf(day).ToString(),
            _ => $"Next {GameClock.WeekdayOf(day)}",
        };

        /// <summary>An evening's day: "Tonight", "Tomorrow night", "Saturday night".</summary>
        static string NightOf(int day, GameClock clock) => day == clock.Day ? "Tonight" : $"{DayOf(day, clock)} night";
    }
}
