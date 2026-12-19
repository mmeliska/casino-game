using System;
using System.Collections.Generic;
using Starflare.Phone;
using Starflare.State;
using UnityEngine;

namespace Starflare.Game
{
    /// <summary>
    /// Who texts you, and when (Mike, 2026-12-18). Each text has an hour it's sent and a rule for
    /// the days it's sent on, read off the story when the hour comes round. Nothing sits in a queue,
    /// so a scene that books a shift has scheduled its reminder, and one that calls it off has
    /// called off the reminder too. The words are in messages.ink.
    ///
    /// The city asks what's come due each time a place's screen comes up, so a text never lands
    /// mid-game, mid-scene or while you sleep; it's there when you look up, marked with the time it
    /// was sent. Nobody texts you while you're standing in the same place as them.
    /// </summary>
    public static class TextBook
    {
        // ---- The numbers, to tune in playtests ----

        /// <summary>Games bowled at the Lanes before Juan asks you down for one: "a few".</summary>
        public const int GamesBeforeJuanAsks = 3;

        /// <summary>At least this long between Juan's invitations, and between Rosa's texts.</summary>
        public const int DaysBetweenInvitations = 14, DaysBetweenRosas = 14;

        /// <summary>How long after Kasia's wedding is settled Juan texts about the Starflare, if you haven't been in.</summary>
        public const int DaysTillJuansNews = 2;

        /// <summary>Too late to set out for somewhere that shuts at midnight.</summary>
        const int LastTrip = 23 * 60 + 30;

        /// <summary>What a rule reads: the story and clock as they are, the texts so far, and the day it's asked about.</summary>
        public readonly struct Moment
        {
            public readonly StoryBridge Story;
            public readonly GameClock Clock;
            public readonly Inbox Inbox;
            public readonly int Day;

            public Moment(StoryBridge story, GameClock clock, Inbox inbox, int day)
            {
                Story = story;
                Clock = clock;
                Inbox = inbox;
                Day = day;
            }

            public bool Is(DayOfWeek weekday) => GameClock.WeekdayOf(Day) == weekday;

            /// <summary>This text hasn't come in the last so many days.</summary>
            public bool NotLately(string id, int days)
            {
                var last = Inbox.LastOf(id);
                return last == null || Day - last.Stamp / GameClock.MinutesPerDay >= days;
            }

            /// <summary>Kasia's booked you for the bar-back shift that night, so nobody else asks for it.</summary>
            public bool ShiftThatNight =>
                !Story.Flag(StoryContract.DidBarBack) && Story.Int(StoryContract.BarBackDay) == Day;
        }

        /// <summary>One text someone can send.</summary>
        public sealed class Entry
        {
            public string Id, From;

            /// <summary>Where they are, and where the text sends you while there's time (<see cref="GoBy"/>).</summary>
            public string Place;

            /// <summary>The minute of the day it's sent.</summary>
            public int At;

            /// <summary>The days it's sent on.</summary>
            public Func<Moment, bool> On;

            /// <summary>The minute that day after which there's no point setting out; 0 for nowhere to go.</summary>
            public int GoBy;

            /// <summary>An invitation's: the minute that day it lapses, and what your answer does.</summary>
            public int ReplyBy;
            public Action<StoryBridge, int, bool> Answered;

            public bool IsInvitation => Answered != null;
        }

        static Entry Kasia(string id, int at, Func<Moment, bool> on, int goBy = 0) =>
            new Entry { Id = id, From = StoryContract.People.Kasia, Place = KasiasTap.PlaceId, At = at, On = on, GoBy = goBy };

        static Entry Juan(string id, int at, Func<Moment, bool> on, int goBy = 0, int replyBy = 0, Action<StoryBridge, int, bool> answered = null) =>
            new Entry { Id = id, From = StoryContract.People.Juan, Place = MillstoneLanes.PlaceId, At = at, On = on, GoBy = goBy, ReplyBy = replyBy, Answered = answered };

        /// <summary>Every text in the game. A new one is an entry here, its id in <see cref="StoryContract.Texts"/> and its words in messages.ink.</summary>
        public static readonly Entry[] All =
        {
            // Kasia: the work you've said yes to, and a word when you don't show.
            Kasia(StoryContract.Texts.ShiftToday, 14 * 60, m => m.ShiftThatNight, Hours.BarBackLatest),
            Kasia(StoryContract.Texts.ShiftMissed, Hours.BarBackLatest + 30, m => m.ShiftThatNight),
            Kasia(StoryContract.Texts.WeddingToday, 13 * 60, m => WeddingBooked(m, m.Day), LastTrip),
            Kasia(StoryContract.Texts.WeddingMissed, 10 * 60, m => WeddingBooked(m, m.Day - 1)),
            Kasia(StoryContract.Texts.MorningTomorrow, GameClock.EveningStart,
                m => KasiasMornings.Yours(m.Story, m.Clock) && KasiasMornings.IsYours(m.Story, m.Day + 1)),
            Kasia(StoryContract.Texts.MorningMissed, Hours.MorningShiftLatest + 30, m => KasiasMornings.MissedOn(m.Story, m.Day)),

            // Juan: a game some Thursdays, the league's empty seat, and the Starflare.
            Juan(StoryContract.Texts.JuanGame, 15 * 60,
                m => m.Is(Hours.JuanGameDay) && m.Story.Int(StoryContract.LaneGames) >= GamesBeforeJuanAsks
                    && m.Story.Int(StoryContract.JuanGameDay) == 0 && !m.ShiftThatNight
                    && m.NotLately(StoryContract.Texts.JuanGame, DaysBetweenInvitations),
                goBy: Hours.JuanGameLatest, replyBy: Hours.JuanGameAt,
                answered: (story, day, yes) => { if (yes) story.Set(StoryContract.JuanGameDay, day); }),
            Juan(StoryContract.Texts.JuanGameMissed, Hours.JuanGameLatest + 30, m => m.Story.Int(StoryContract.JuanGameDay) == m.Day),
            Juan(StoryContract.Texts.LeagueSub, 15 * 60,
                m => m.Is(Hours.LeagueDay) && MillstoneLanes.ShortTuesday(m.Day) && m.Story.Int(StoryContract.SubNights) > 0
                    && m.Story.Int(StoryContract.SubAskedDay) != m.Day && m.Story.Int(StoryContract.SubTonightDay) <= 0 && !m.ShiftThatNight,
                goBy: Hours.LeagueTo - 60, replyBy: MillstoneLanes.SubAskTo,
                // Answered either way, he doesn't ask again at the lanes that night.
                answered: (story, day, yes) =>
                {
                    story.Set(StoryContract.SubAskedDay, day);
                    if (yes) story.Set(StoryContract.SubTonightDay, day);
                }),
            Juan(StoryContract.Texts.LeagueSubMissed, Hours.LeagueTo + 15, m => m.Story.Int(StoryContract.SubTonightDay) == m.Day),
            Juan(StoryContract.Texts.JuanNews, GameClock.AfternoonStart,
                m => MillstoneLanes.JuanHasNews(m.Story)
                    && m.Day == Math.Max(m.Story.Int(StoryContract.WeddingDay), m.Story.Int(StoryContract.WeddingAskedDay)) + DaysTillJuansNews,
                goBy: LastTrip),

            // Raffy: the day after each payment, the next is at the Lanes.
            new Entry
            {
                Id = StoryContract.Texts.RaffyPays, From = StoryContract.People.Raffy, Place = MillstoneLanes.PlaceId, At = 11 * 60, GoBy = LastTrip,
                On = m => RaffysEnvelope.RaffyPaysToday(m.Story, m.Day) && m.Day == m.Story.Int(StoryContract.RaffyPaidDay) + 1,
            },

            // Rosa: now and then, the first of her nights.
            new Entry
            {
                Id = StoryContract.Texts.RosaTonight, From = StoryContract.People.Rosa, Place = KasiasTap.PlaceId, At = 16 * 60, GoBy = LastTrip,
                On = m => m.Is(DayOfWeek.Wednesday) && m.Story.Flag(StoryContract.SatWithRosa) && !m.ShiftThatNight
                    && m.NotLately(StoryContract.Texts.RosaTonight, DaysBetweenRosas),
            },
        };

        static bool WeddingBooked(Moment m, int day) =>
            !m.Story.Flag(StoryContract.WeddingOver) && day > 0 && m.Story.Int(StoryContract.WeddingDay) == day;

        static Entry Of(string id) => Array.Find(All, e => e.Id == id) ?? throw new ArgumentException($"No text is called '{id}'.", nameof(id));

        /// <summary>
        /// The texts sent since the inbox was last looked at, up to now, except from anyone who's
        /// right <paramref name="here"/>. The story's shared numbers should be up to date (<see cref="StoryBridge.Sync"/>).
        /// </summary>
        public static List<TextMessage> Due(StoryBridge story, GameClock clock, Inbox inbox, string here)
        {
            var due = new List<TextMessage>();
            if (clock.Stamp <= inbox.CheckedAt) return due;
            for (int day = inbox.CheckedAt / GameClock.MinutesPerDay; day <= clock.Day; day++)
            {
                var moment = new Moment(story, clock, inbox, day);
                int midnight = day * GameClock.MinutesPerDay;
                foreach (var entry in All)
                {
                    int sent = midnight + entry.At;
                    if (sent <= inbox.CheckedAt || sent > clock.Stamp) continue;
                    if (entry.Place == here || !story.Met(entry.From) || !entry.On(moment)) continue;
                    due.Add(Write(story, entry, midnight));
                }
            }
            return due;
        }

        static TextMessage Write(StoryBridge story, Entry entry, int midnight)
        {
            var text = new TextMessage
            {
                Id = entry.Id, From = entry.From, Stamp = midnight + entry.At, Text = story.TextWords(entry.Id),
                Place = entry.GoBy > 0 ? entry.Place : "", GoBy = midnight + entry.GoBy,
            };
            if (!entry.IsInvitation) return text;
            text.Yes = story.TextAnswer(entry.Id, true).yours;
            text.No = story.TextAnswer(entry.Id, false).yours;
            text.ReplyBy = midnight + entry.ReplyBy;
            return text;
        }

        /// <summary>You answer an invitation: the story hears it first, as the inbox's change is what saves.</summary>
        public static void Reply(StoryBridge story, GameClock clock, Inbox inbox, TextMessage text, bool yes)
        {
            if (!text.CanReply(clock.Stamp)) return;
            string theirs = story.TextAnswer(text.Id, yes).theirs;
            Of(text.Id).Answered(story, text.Stamp / GameClock.MinutesPerDay, yes);
            inbox.Reply(text, yes, theirs, clock.Stamp);
        }

        /// <summary>What the phone's Messages shows: a thread for everyone who's texted, whoever texted last first.</summary>
        /// <param name="placeName">A place id's name.</param>
        /// <param name="face">The pose to cut someone's face from, by its tag; null where there's none.</param>
        public static List<PhoneMessages.Thread> Threads(Inbox inbox, GameClock clock, Func<string, string> placeName, Func<string, Sprite> face)
        {
            var threads = new List<PhoneMessages.Thread>();
            var seen = new HashSet<string>();
            for (int i = inbox.Messages.Count - 1; i >= 0; i--)
            {
                string who = inbox.Messages[i].From;
                if (!seen.Add(who)) continue;
                var texts = new List<PhoneMessages.Text>();
                int unread = 0;
                foreach (var text in inbox.From(who))
                {
                    if (!text.Read) unread++;
                    bool go = text.CanGo(clock.Stamp);
                    texts.Add(new PhoneMessages.Text(When(text.Stamp, clock), text.Text, text.YourAnswer, text.TheirAnswer,
                        text.CanReply(clock.Stamp) ? (text.Yes, text.No) : default, go ? text.Place : "", go ? placeName(text.Place) : ""));
                }
                threads.Add(new PhoneMessages.Thread(who, Cast.NameOf(who), face(Cast.FacePose(who)), texts, unread));
            }
            return threads;
        }

        /// <summary>"Today 3:00 PM", "Yesterday 3:00 PM", "Thu, May 14 · 3:00 PM".</summary>
        public static string When(int stamp, GameClock clock)
        {
            int day = Math.DivRem(stamp, GameClock.MinutesPerDay, out int minute);
            string time = GameClock.TimeLabelAt(minute);
            if (day == clock.Day) return $"Today {time}";
            if (day == clock.Day - 1) return $"Yesterday {time}";
            string date = new GameClock { Day = day }.DateLabel;
            return $"{date.Substring(0, date.LastIndexOf(','))} · {time}";
        }
    }
}
