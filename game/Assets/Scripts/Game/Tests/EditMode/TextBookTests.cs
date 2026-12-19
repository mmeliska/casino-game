using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Starflare.Game;
using Starflare.State;

namespace Starflare.Tests
{
    /// <summary>
    /// Who texts you, and when (Mike, 2026-12-18): reminders of the work you've said yes to and a
    /// word when you miss it, Juan's game and the league's empty seat to answer by text, and news.
    /// A text lapses with no harm; saying yes and not showing is what they remember.
    /// </summary>
    public class TextBookTests
    {
        const int DayLong = GameClock.MinutesPerDay;

        static string _json;

        [OneTimeSetUp]
        public void CompileTheStory() => _json = StoryContractTests.CompileTheGamesStory();

        static (PlayerState state, StoryBridge story) At(Checkpoint checkpoint)
        {
            var state = new PlayerState();
            var story = new StoryBridge(_json, null, state);
            checkpoint.Apply(state, story);
            story.Sync(state);
            return (state, story);
        }

        static void Set(PlayerState state, StoryBridge story, int day, int minute)
        {
            state.Clock.Day = day;
            state.Clock.MinuteOfDay = minute;
            story.Sync(state);
        }

        static int Next(int after, Func<int, bool> ok)
        {
            int day = after + 1;
            while (!ok(day)) day++;
            return day;
        }

        static bool FallsOn(int day, DayOfWeek weekday) => GameClock.WeekdayOf(day) == weekday;

        /// <summary>Everything sent that day, up to a minute before midnight, to someone who's nowhere near the senders.</summary>
        static List<TextMessage> SentOn(PlayerState state, StoryBridge story, int day, Inbox inbox = null, string here = "")
        {
            inbox ??= new Inbox();
            inbox.CheckedAt = Math.Max(inbox.CheckedAt, day * DayLong - 1);
            Set(state, story, day, DayLong - 1);
            return TextBook.Due(story, state.Clock, inbox, here);
        }

        static IEnumerable<string> Ids(IEnumerable<TextMessage> texts) => texts.Select(t => t.Id);

        [Test]
        public void EveryText_HasItsWords_AtMostFifteenEach()
        {
            var (state, story) = At(Checkpoints.WorkedTheWedding);
            Assert.That(TextBook.All.Select(e => e.Id), Is.Unique);
            foreach (var entry in TextBook.All)
            {
                var lines = new List<string>();
                // Several days, as some pick their words by the day.
                for (int day = 20; day < 26; day++)
                {
                    Set(state, story, day, entry.At);
                    lines.Add(story.TextWords(entry.Id));
                    if (!entry.IsInvitation) continue;
                    foreach (bool yes in new[] { true, false })
                    {
                        var (yours, theirs) = story.TextAnswer(entry.Id, yes);
                        lines.Add(yours);
                        lines.Add(theirs);
                    }
                }
                foreach (string line in lines)
                {
                    Assert.That(line, Is.Not.Empty, entry.Id);
                    Assert.That(line.Split(' ').Length, Is.LessThanOrEqualTo(15), $"{entry.Id}: {line}");
                }
            }
        }

        [TestCase(0, false, "a start")]
        [TestCase(500, false, "a start")]
        [TestCase(300, false, "three deliveries")]
        [TestCase(100, false, "the last of it")]
        [TestCase(300, true, "could stop")]
        public void RaffysWords_FollowWhatHeOwes(int owes, bool stopped, string says)
        {
            if (owes == 0) owes = 600;
            var (_, story) = At(Checkpoints.WorkedTheWedding);
            story.Ink.variablesState["raffy_owes"] = owes;
            story.Ink.variablesState["raffy_stopped_paying"] = stopped;
            string words = story.TextWords(StoryContract.Texts.RaffyPays);
            Assert.That(words, Does.Contain(says));
            Assert.That(words.Split(' ').Length, Is.LessThanOrEqualTo(15), words);
        }

        [Test]
        public void ReadingTheTexts_ChangesNothingInTheStory()
        {
            foreach (var checkpoint in Checkpoints.All)
            {
                var (state, story) = At(checkpoint);
                string before = story.SaveJson();
                TextBook.Due(story, state.Clock, new Inbox { CheckedAt = Math.Max(0, state.Clock.Stamp - 7 * DayLong) }, "");
                foreach (var entry in TextBook.All) story.TextWords(entry.Id);
                Assert.That(story.SaveJson(), Is.EqualTo(before), checkpoint.Name);
            }
        }

        [Test]
        public void ABookedShift_IsRemindedOf_AndMissedWhenYouDontShow()
        {
            var (state, story) = At(Checkpoints.BarBackBooked);
            int day = story.Int(StoryContract.BarBackDay);
            var sent = SentOn(state, story, day);
            Assert.That(Ids(sent), Is.EqualTo(new[] { StoryContract.Texts.ShiftToday, StoryContract.Texts.ShiftMissed }));
            Assert.That(sent[0].Stamp, Is.EqualTo(day * DayLong + 14 * 60));
            Assert.That(sent[0].Place, Is.EqualTo(KasiasTap.PlaceId));
            Assert.That(sent[0].IsInvitation, Is.False, "a job's agreed in person");

            Assert.That(SentOn(state, story, day, here: KasiasTap.PlaceId), Is.Empty, "she's right there");
            story.Set(StoryContract.DidBarBack, true);
            Assert.That(Ids(SentOn(state, story, day)), Has.No.Member(StoryContract.Texts.ShiftMissed), "worked");
            story.Set(StoryContract.DidBarBack, false);
            story.Set(StoryContract.BarBackDay, 0);
            Assert.That(SentOn(state, story, day), Is.Empty, "called off, and the reminder with it");
        }

        [Test]
        public void TheWedding_IsRemindedOf_AndMissedTheMorningAfter()
        {
            var (state, story) = At(Checkpoints.BackRoomOpen);
            int day = story.Int(StoryContract.WeddingDay);
            Assert.That(Ids(SentOn(state, story, day)), Has.Member(StoryContract.Texts.WeddingToday));
            Assert.That(Ids(SentOn(state, story, day + 1)), Has.Member(StoryContract.Texts.WeddingMissed));
            story.Set(StoryContract.WeddingOver, true);
            Assert.That(Ids(SentOn(state, story, day + 1)), Has.No.Member(StoryContract.Texts.WeddingMissed));
        }

        [Test]
        public void YourMornings_AreRemindedOfTheNightBefore_AndStopOnceTheyreLost()
        {
            var (state, story) = At(Checkpoints.FirstMorning);
            int monday = state.Clock.Day;
            Assert.That(Ids(SentOn(state, story, monday - 1)), Has.Member(StoryContract.Texts.MorningTomorrow), "Monday's yours");
            var sent = Ids(SentOn(state, story, monday)).ToList();
            Assert.That(sent, Has.Member(StoryContract.Texts.MorningMissed));
            Assert.That(sent, Has.No.Member(StoryContract.Texts.MorningTomorrow), "Tuesday isn't");
            Assert.That(Ids(SentOn(state, story, monday + 4)), Has.Member(StoryContract.Texts.MorningMissed), "Friday, the third in a row");
            Assert.That(Ids(SentOn(state, story, monday + 6)), Has.No.Member(StoryContract.Texts.MorningTomorrow), "they've gone to someone else");
            Assert.That(Ids(SentOn(state, story, monday + 7)), Has.No.Member(StoryContract.Texts.MorningMissed));
        }

        [Test]
        public void Juan_AsksYouDownOnAThursday_OnceYouveBowledAFew_AndNotEveryWeek()
        {
            var (state, story) = At(Checkpoints.JuansInvitation);
            int thursday = state.Clock.Day;
            story.Set(StoryContract.LaneGames, TextBook.GamesBeforeJuanAsks - 1);
            Assert.That(Ids(SentOn(state, story, thursday)), Has.No.Member(StoryContract.Texts.JuanGame), "not yet");
            story.Set(StoryContract.LaneGames, TextBook.GamesBeforeJuanAsks);
            Assert.That(Ids(SentOn(state, story, thursday + 1)), Has.No.Member(StoryContract.Texts.JuanGame), "a Friday");

            var inbox = new Inbox();
            var sent = SentOn(state, story, thursday, inbox);
            Assert.That(Ids(sent), Has.Member(StoryContract.Texts.JuanGame));
            inbox.Deliver(sent, state.Clock.Stamp);
            Assert.That(Ids(SentOn(state, story, thursday + 7, inbox)), Has.No.Member(StoryContract.Texts.JuanGame));
            Assert.That(Ids(SentOn(state, story, thursday + 14, inbox)), Has.Member(StoryContract.Texts.JuanGame));
        }

        (PlayerState state, StoryBridge story, Inbox inbox, TextMessage text) Invited()
        {
            var (state, story) = At(Checkpoints.JuansInvitation);
            var inbox = Inbox.StartingAt(state.Clock.Stamp);
            Set(state, story, state.Clock.Day, 15 * 60 + 30);
            inbox.Deliver(TextBook.Due(story, state.Clock, inbox, KasiasTap.PlaceId), state.Clock.Stamp);
            return (state, story, inbox, inbox.LastOf(StoryContract.Texts.JuanGame));
        }

        [Test]
        public void SayingYesToJuan_GoesOnTheCalendar_AndTheTextTakesYouThere()
        {
            var (state, story, inbox, text) = Invited();
            var offered = TextBook.Threads(inbox, state.Clock, id => id, _ => null).Single().Texts.Single();
            Assert.That(offered.CanReply, Is.True);
            Assert.That(offered.When, Is.EqualTo("Today 3:00 PM"));
            Assert.That(offered.PlaceId, Is.Empty, "nowhere to go till you've said yes");

            TextBook.Reply(story, state.Clock, inbox, text, yes: true);

            Assert.That(story.Int(StoryContract.JuanGameDay), Is.EqualTo(state.Clock.Day));
            var shown = TextBook.Threads(inbox, state.Clock, id => id, _ => null).Single().Texts.Single();
            Assert.That(shown.CanReply, Is.False);
            Assert.That(shown.Yours, Is.EqualTo("I'll be there."));
            Assert.That(shown.Theirs, Is.Not.Empty);
            Assert.That(shown.PlaceId, Is.EqualTo(MillstoneLanes.PlaceId));
            var lanes = new CalendarBook.Known(MillstoneLanes.PlaceId, "Millstone Lanes", Hours.Lanes);
            var mine = CalendarBook.Build(state, story, new[] { lanes })[0].Entries.Where(e => e.Yours).Select(e => e.What);
            Assert.That(mine, Has.Some.Contains("A game with Juan"));

            Assert.That(MillstoneLanes.JuanGameOn(story, state.Clock), Is.False, "not till he's holding the lane");
            Set(state, story, state.Clock.Day, Hours.JuanGameAt);
            Assert.That(MillstoneLanes.JuanGameOn(story, state.Clock), Is.True);
            Assert.That(Ids(SentOn(state, story, state.Clock.Day)), Has.Member(StoryContract.Texts.JuanGameMissed), "and you didn't show");
        }

        [TestCase(true)]
        [TestCase(false)]
        public void SayingNo_OrNothing_DoesNoHarm(bool sayNo)
        {
            var (state, story, inbox, text) = Invited();
            if (sayNo) TextBook.Reply(story, state.Clock, inbox, text, yes: false);
            int day = state.Clock.Day;
            Assert.That(Ids(SentOn(state, story, day, inbox)), Has.No.Member(StoryContract.Texts.JuanGameMissed));
            var shown = TextBook.Threads(inbox, state.Clock, id => id, _ => null).Single().Texts.Single();
            Assert.That(shown.CanReply, Is.False, "it's lapsed");
            TextBook.Reply(story, state.Clock, inbox, text, yes: true);
            Assert.That(story.Int(StoryContract.JuanGameDay), Is.Zero, "too late to say yes");
            Assert.That(story.Int(StoryContract.JuanNoShows), Is.Zero);
        }

        [Test]
        public void ChuysTeam_TextsOnlySomeoneWhosSubbed_AndYourAnswerStandsAtTheLanes()
        {
            var (state, story) = At(Checkpoints.WorkedTheWedding);
            int tuesday = Next(state.Clock.Day, d => FallsOn(d, Hours.LeagueDay) && MillstoneLanes.ShortTuesday(d));
            Assert.That(Ids(SentOn(state, story, tuesday)), Has.No.Member(StoryContract.Texts.LeagueSub), "the first ask is in person");
            story.Set(StoryContract.SubNights, 1);
            int full = Next(state.Clock.Day, d => FallsOn(d, Hours.LeagueDay) && !MillstoneLanes.ShortTuesday(d));
            Assert.That(Ids(SentOn(state, story, full)), Has.No.Member(StoryContract.Texts.LeagueSub), "they've got everyone");

            foreach (bool yes in new[] { false, true })
            {
                story.Set(StoryContract.SubAskedDay, -1);
                var inbox = Inbox.StartingAt(tuesday * DayLong + 14 * 60);
                Set(state, story, tuesday, 15 * 60);
                inbox.Deliver(TextBook.Due(story, state.Clock, inbox, ""), state.Clock.Stamp);
                TextBook.Reply(story, state.Clock, inbox, inbox.LastOf(StoryContract.Texts.LeagueSub), yes);
                Assert.That(MillstoneLanes.SubbingNow(story, state.Clock), Is.False, "three o'clock's too early to bowl");
                Set(state, story, tuesday, 18 * 60 + 45);
                Assert.That(MillstoneLanes.SubAskDue(story, state.Clock), Is.False, "already answered");
                Assert.That(MillstoneLanes.SubbingNow(story, state.Clock), Is.EqualTo(yes));
            }
            Assert.That(Ids(SentOn(state, story, tuesday)), Has.Member(StoryContract.Texts.LeagueSubMissed));
        }

        [Test]
        public void JuansNews_ComesTwoDaysAfterTheWedding_UnlessHesToldYou()
        {
            var (state, story) = At(Checkpoints.WorkedTheWedding);
            int day = Math.Max(story.Int(StoryContract.WeddingDay), story.Int(StoryContract.WeddingAskedDay)) + TextBook.DaysTillJuansNews;
            Assert.That(Ids(SentOn(state, story, day)), Has.Member(StoryContract.Texts.JuanNews));
            Assert.That(Ids(SentOn(state, story, day + 1)), Has.No.Member(StoryContract.Texts.JuanNews), "once");
            story.Set(StoryContract.JuanToldFlare, true);
            Assert.That(Ids(SentOn(state, story, day)), Has.No.Member(StoryContract.Texts.JuanNews));
        }

        [Test]
        public void Rosa_TextsOnAWednesday_OnceYouveSatWithHer()
        {
            var (state, story) = At(Checkpoints.SatWithRosa);
            int wednesday = Next(state.Clock.Day, d => FallsOn(d, DayOfWeek.Wednesday));
            Assert.That(Ids(SentOn(state, story, wednesday)), Has.Member(StoryContract.Texts.RosaTonight));
            story.Set(StoryContract.DidBarBack, false);
            story.Set(StoryContract.BarBackDay, wednesday);
            Assert.That(Ids(SentOn(state, story, wednesday)), Has.No.Member(StoryContract.Texts.RosaTonight), "Kasia has you that night");
            story.Set(StoryContract.BarBackDay, 0);
            story.Set(StoryContract.SatWithRosa, false);
            Assert.That(Ids(SentOn(state, story, wednesday)), Has.No.Member(StoryContract.Texts.RosaTonight));
        }

        [Test]
        public void NobodyYouHaventMet_HasYourNumber()
        {
            var state = new PlayerState();
            var story = new StoryBridge(_json, null, state);
            story.Set(StoryContract.BarBackDay, 3);
            story.Set(StoryContract.LaneGames, 50);
            for (int day = 1; day < 15; day++) Assert.That(SentOn(state, story, day), Is.Empty);
        }

        static string PlayJuan(StoryBridge story, string knot)
        {
            story.Ink.ChoosePathString(knot);
            var text = new System.Text.StringBuilder();
            while (story.Ink.canContinue) text.Append(story.Ink.Continue());
            return text.ToString();
        }

        [Test]
        public void StandingJuanUp_HeSaysSoOnce_AndItCostsYouALittleWithHim()
        {
            var (state, story) = At(Checkpoints.JuansInvitation);
            int day = state.Clock.Day;
            story.Set(StoryContract.JuanGameDay, day);
            Set(state, story, day + 1, 15 * 60);
            Assert.That(PlayJuan(story, StoryContract.Knots.Juan), Does.Contain("I held a lane for you"));
            Assert.That(story.Int(StoryContract.JuanNoShows), Is.EqualTo(1));
            Assert.That(story.Int(StoryContract.JuanGameDay), Is.Zero);
            Assert.That(PlayJuan(story, StoryContract.Knots.Juan), Does.Not.Contain("I held a lane for you"));
        }

        [Test]
        public void StandingTheLeagueUp_HeSaysSoOnce()
        {
            var (state, story) = At(Checkpoints.JuansInvitation);
            story.Set(StoryContract.SubTonightDay, state.Clock.Day);
            Assert.That(PlayJuan(story, StoryContract.Knots.Juan), Does.Not.Contain("bowled one short"), "the night isn't over");
            Set(state, story, state.Clock.Day + 1, 15 * 60);
            Assert.That(PlayJuan(story, StoryContract.Knots.Juan), Does.Contain("bowled one short"));
            Assert.That(story.Int(StoryContract.SubTonightDay), Is.EqualTo(-1));
            Assert.That(PlayJuan(story, StoryContract.Knots.Juan), Does.Not.Contain("bowled one short"));
        }

        [Test]
        public void ContactsListsATextAmongTheConversations_MarkedAsOne()
        {
            var (state, story, inbox, text) = Invited();
            TextBook.Reply(story, state.Clock, inbox, text, yes: false);
            var juan = ContactBook.Build(story, new ConversationLog(), inbox, id => id, _ => null).Single(c => c.Id == StoryContract.People.Juan);
            var talk = juan.Talks.Single();
            Assert.That(talk.Where, Is.EqualTo(ContactBook.ByText));
            Assert.That(talk.Lines.Select(l => l.Text), Is.EqualTo(new[] { text.Text, "Not tonight.", text.TheirAnswer }));
        }
    }
}
