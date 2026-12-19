using System;
using System.Linq;
using NUnit.Framework;
using Starflare.Game;
using Starflare.State;

namespace Starflare.Tests
{
    /// <summary>
    /// People's rosters (Mike, 2026-12-19): Kasia's and Dot's shifts, who has the bar and the desk
    /// when they're off, and the rule that a shift never holds up the story.
    /// </summary>
    public class RostersTests
    {
        static string _json;

        [OneTimeSetUp]
        public void CompileTheStory() => _json = StoryContractTests.CompileTheGamesStory();

        /// <summary>Day 1 is a Monday; the second week, so night one is long past.</summary>
        static GameClock At(DayOfWeek day, int minute) => new GameClock { Day = 7 + (day == DayOfWeek.Sunday ? 7 : (int)day), MinuteOfDay = minute };

        /// <summary>Past her jobs, the wedding and the offer of mornings, so no scene is waiting.</summary>
        static (PlayerState state, StoryBridge story) Settled(DayOfWeek day, int minute)
        {
            var state = new PlayerState();
            var at = At(day, minute);
            state.Clock.Day = at.Day;
            state.Clock.MinuteOfDay = at.MinuteOfDay;
            var story = new StoryBridge(_json, null, state);
            foreach (string who in new[] { StoryContract.People.Dot, StoryContract.People.Kasia, StoryContract.People.Juan }) story.SetMet(who);
            foreach (string flag in new[] { StoryContract.CheckedIn, StoryContract.OfferedCoupons, StoryContract.DidBarBack, StoryContract.BackRoomOpen, StoryContract.WeddingOver, StoryContract.OfferedMornings })
                story.Set(flag, true);
            story.Sync(state);
            return (state, story);
        }

        static string Continue(StoryBridge story)
        {
            var text = new System.Text.StringBuilder();
            while (story.Ink.canContinue) text.Append(story.Ink.Continue());
            return text.ToString();
        }

        static string Play(StoryBridge story, string knot)
        {
            story.Ink.ChoosePathString(knot);
            return Continue(story);
        }

        static string[] Choices(StoryBridge story) => story.Ink.currentChoices.Select(c => c.text).ToArray();

        static string Choose(StoryBridge story, string startsWith)
        {
            int i = story.Ink.currentChoices.FindIndex(c => c.text.StartsWith(startsWith));
            Assert.That(i, Is.GreaterThanOrEqualTo(0), $"No '{startsWith}' in: {string.Join(" / ", Choices(story))}");
            story.Ink.ChooseChoiceIndex(i);
            return Continue(story);
        }

        [TestCase(DayOfWeek.Monday, true, false)]
        [TestCase(DayOfWeek.Tuesday, false, true)]
        [TestCase(DayOfWeek.Wednesday, false, false)]
        [TestCase(DayOfWeek.Thursday, true, false)]
        [TestCase(DayOfWeek.Friday, false, true)]
        [TestCase(DayOfWeek.Saturday, false, true)]
        [TestCase(DayOfWeek.Sunday, false, false)]
        public void Kasia_WorksHerShifts(DayOfWeek day, bool days, bool nights)
        {
            foreach (var (minute, on) in new[] { (12 * 60, days), (17 * 60 + 59, days), (18 * 60, nights), (23 * 60 + 59, nights) })
            {
                var (state, story) = Settled(day, minute);
                Assert.That(Rosters.KasiaIn(story, state.Clock), Is.EqualTo(on), $"{day} {state.Clock.TimeLabel}");
                Assert.That(story.Flag(StoryContract.KasiaIn), Is.EqualTo(on), "the story's told the same");
            }
        }

        [Test]
        public void Kasia_IsOnlyOnShift_WhileTheTapIsOpen()
        {
            for (int day = 8; day < 15; day++)
                for (int minute = 0; minute < GameClock.MinutesPerDay; minute += 30)
                    if (Hours.KasiasShifts.IsOn(day, minute))
                        Assert.That(Hours.Kasias.IsOn(day, minute), Is.True, $"day {day}, {GameClock.TimeLabelAt(minute)}");
        }

        /// <summary>Nobody on the main line is more than one sleep away: in today or tomorrow, whatever the day.</summary>
        [Test]
        public void Kasia_IsNeverMoreThanOneSleepAway()
        {
            for (int day = 8; day < 15; day++)
                Assert.That(Hours.KasiasShifts.WindowsOn(day).Count + Hours.KasiasShifts.WindowsOn(day + 1).Count, Is.GreaterThan(0), $"day {day}");
        }

        [Test]
        public void Kasia_IsIn_WheneverTheStoryNeedsHer()
        {
            var (state, story) = Settled(DayOfWeek.Sunday, 20 * 60);
            Assert.That(Rosters.KasiaIn(story, state.Clock), Is.False, "her day off, nothing waiting");

            story.Set(StoryContract.OfferedMornings, false);
            Assert.That(Rosters.KasiaIn(story, state.Clock), Is.True, "she has the mornings to offer");
            story.Set(StoryContract.OfferedMornings, true);

            story.Set(StoryContract.DidBarBack, false);
            story.Set(StoryContract.BarBackDay, state.Clock.Day);
            Assert.That(Rosters.KasiaIn(story, state.Clock), Is.True, "your shift's tonight");
            story.Set(StoryContract.BarBackDay, state.Clock.Day + 1);
            Assert.That(Rosters.KasiaIn(story, state.Clock), Is.False, "your shift's tomorrow");
            story.Set(StoryContract.DidBarBack, true);

            story.Set(StoryContract.WeddingOver, false);
            story.Set(StoryContract.WeddingDay, state.Clock.Day);
            Assert.That(Rosters.KasiaIn(story, state.Clock), Is.True, "the wedding's tonight");
        }

        [Test]
        public void NightOne_HasThemBothIn_AllNight()
        {
            var state = new PlayerState();
            var story = new StoryBridge(_json, null, state);
            story.SetMet(StoryContract.People.Kasia);
            foreach (var (day, minute) in new[] { (1, 21 * 60), (2, 30) })
            {
                state.Clock.Day = day;
                state.Clock.MinuteOfDay = minute;
                Assert.That(Rosters.KasiaIn(story, state.Clock), Is.True);
                Assert.That(Rosters.DotIn(story, state.Clock), Is.True);
            }
        }

        [TestCase(DayOfWeek.Sunday, 14 * 60, "tomorrow at noon")]
        [TestCase(DayOfWeek.Monday, 20 * 60, "tomorrow at six")]
        [TestCase(DayOfWeek.Tuesday, 13 * 60, "at six")]
        [TestCase(DayOfWeek.Wednesday, 20 * 60, "tomorrow at noon")]
        [TestCase(DayOfWeek.Thursday, 20 * 60, "tomorrow at six")]
        public void TheStandIn_SaysWhenKasiasBack(DayOfWeek day, int minute, string back) =>
            Assert.That(Rosters.BackWhen(Hours.KasiasShifts, At(day, minute)), Is.EqualTo(back));

        /// <summary>Who puts you out is whoever had the bar as it shut, even if you played on past it.</summary>
        [TestCase(DayOfWeek.Tuesday, 5, Rosters.Sam)]
        [TestCase(DayOfWeek.Wednesday, 5, Rosters.Kasia)]
        [TestCase(DayOfWeek.Wednesday, 7 * 60, Rosters.Kasia)]
        [TestCase(DayOfWeek.Thursday, 5, Rosters.Sam)]
        [TestCase(DayOfWeek.Friday, 5, Rosters.Chris)]
        [TestCase(DayOfWeek.Saturday, 2 * 60 + 5, Rosters.Kasia)]
        [TestCase(DayOfWeek.Sunday, 2 * 60 + 5, Rosters.Kasia)]
        [TestCase(DayOfWeek.Monday, 5, Rosters.Chris)]
        public void WhoeverHadTheBar_ClosesIt(DayOfWeek day, int minute, string who) =>
            Assert.That(Rosters.ClosedUp(At(day, minute)), Is.EqualTo(who));

        [Test]
        public void Chris_SaysWhoHeIs_Once_ThenSaysHello()
        {
            var (_, story) = Settled(DayOfWeek.Sunday, 20 * 60);
            string first = Play(story, StoryContract.Knots.ChrisWalkIn);
            Assert.That(first, Does.Contain("I'm Chris").And.Contain("back tomorrow at noon"));
            Assert.That(Play(story, StoryContract.Knots.ChrisWalkIn), Does.Contain("CHRIS:").And.Not.Contain("I'm Chris"));
        }

        [Test]
        public void Chris_NeverLends()
        {
            var (state, story) = Settled(DayOfWeek.Sunday, 20 * 60);
            state.Spend(state.BankrollNow);
            story.Sync(state);
            story.Set(StoryContract.Broke, true);
            Play(story, StoryContract.Knots.ChrisStool);
            Assert.That(Choose(story, "Ask about the book"), Does.Contain("only one who puts people on it"));
            Assert.That(state.KasiasBook, Is.EqualTo(0));
        }

        [Test]
        public void Chris_TakesWhatYouOweKasia()
        {
            var (state, story) = Settled(DayOfWeek.Sunday, 20 * 60);
            state.Borrow(50);
            story.Sync(state);
            int cash = state.BankrollNow;
            Play(story, StoryContract.Knots.ChrisStool);
            Choose(story, "Ask about your page");
            Choose(story, "Settle your debt");
            Assert.That(state.KasiasBook, Is.EqualTo(0));
            Assert.That(state.BankrollNow, Is.EqualTo(cash - 50));
            Assert.That(Choices(story), Has.None.StartsWith("Ask about your page"), "the page is closed");
        }

        [Test]
        public void Chris_CantTakeWhatYouHaventGot()
        {
            var (state, story) = Settled(DayOfWeek.Sunday, 20 * 60);
            state.Borrow(50);
            state.Spend(state.BankrollNow - 10);
            story.Sync(state);
            Play(story, StoryContract.Knots.ChrisStool);
            Choose(story, "Ask about your page");
            Assert.That(Choices(story), Has.None.StartsWith("Settle your debt"));
            Assert.That(Choices(story), Has.Some.StartsWith("Get up"), "back to the talk");
        }

        [Test]
        public void Sam_SaysWhoSheIs_Once_ThenSaysHello()
        {
            var (_, story) = Settled(DayOfWeek.Sunday, 14 * 60);
            string first = Play(story, StoryContract.Knots.SamWalkIn);
            Assert.That(first, Does.Contain("I'm Samantha").And.Contain("back tomorrow at noon"));
            Assert.That(Play(story, StoryContract.Knots.SamWalkIn), Does.Contain("SAM:").And.Not.Contain("I'm Samantha"));
        }

        /// <summary>Each line carries its own expression, so no one answers you in the face they made at the last joke.</summary>
        [TestCase("sam_stool", "sam_neutral", "sam_jab")]
        [TestCase("chris_stool", "chris_neutral", "chris_neutral")]
        public void AStandInsFace_FollowsTheirLines(string stool, string first, string second)
        {
            var (_, story) = Settled(DayOfWeek.Sunday, 14 * 60);
            Play(story, stool);
            for (int asked = 0; asked < 2; asked++)
            {
                story.Ink.ChooseChoiceIndex(story.Ink.currentChoices.FindIndex(c => c.text.StartsWith("Ask when Kasia's back")));
                string pose = null;
                var poses = new System.Collections.Generic.List<string>();
                while (story.Ink.canContinue)
                {
                    string line = story.Ink.Continue();
                    foreach (string tag in story.Ink.currentTags)
                        if (tag.StartsWith("pose: ")) pose = tag.Substring(6);
                    if (line.Trim().Length > 0) poses.Add(pose);
                }
                Assert.That(poses, Is.EqualTo(new[] { first, second }), "asked " + asked);
            }
        }

        [Test]
        public void Sam_NeverLends()
        {
            var (state, story) = Settled(DayOfWeek.Sunday, 14 * 60);
            state.Spend(state.BankrollNow);
            story.Sync(state);
            story.Set(StoryContract.Broke, true);
            Play(story, StoryContract.Knots.SamStool);
            Assert.That(Choose(story, "Ask about the book"), Does.Contain("She decides who goes in it"));
            Assert.That(state.KasiasBook, Is.EqualTo(0));
        }

        [Test]
        public void Sam_TakesWhatYouOweKasia()
        {
            var (state, story) = Settled(DayOfWeek.Sunday, 14 * 60);
            state.Borrow(50);
            story.Sync(state);
            int cash = state.BankrollNow;
            Play(story, StoryContract.Knots.SamStool);
            Choose(story, "Ask about your page");
            Choose(story, "Settle your debt");
            Assert.That(state.KasiasBook, Is.EqualTo(0));
            Assert.That(state.BankrollNow, Is.EqualTo(cash - 50));
            Assert.That(Choices(story), Has.None.StartsWith("Ask about your page"), "the page is closed");
        }

        [Test]
        public void Sam_CantTakeWhatYouHaventGot()
        {
            var (state, story) = Settled(DayOfWeek.Sunday, 14 * 60);
            state.Borrow(50);
            state.Spend(state.BankrollNow - 10);
            story.Sync(state);
            Play(story, StoryContract.Knots.SamStool);
            Choose(story, "Ask about your page");
            Assert.That(Choices(story), Has.None.StartsWith("Settle your debt"));
            Assert.That(Choices(story), Has.Some.StartsWith("Get up"), "back to the talk");
        }

        /// <summary>The bar's week: someone's on every open hour and nobody when it's shut, and there are two only with Kasia on Friday and Saturday nights.</summary>
        [Test]
        public void TheBarsWeek_IsSharedByThree()
        {
            int kasia = 0, sam = 0, chris = 0;
            for (int day = 8; day < 15; day++)
                for (int minute = 0; minute < GameClock.MinutesPerDay; minute += 30)
                {
                    string when = $"day {day}, {GameClock.TimeLabelAt(minute)}";
                    var clock = new GameClock { Day = day, MinuteOfDay = minute };
                    bool kasias = Hours.KasiasShifts.IsOn(clock), sams = Hours.SamsShifts.IsOn(clock), chriss = Hours.ChrissShifts.IsOn(clock);
                    int on = (kasias ? 1 : 0) + (sams ? 1 : 0) + (chriss ? 1 : 0);
                    bool busy = kasias && (clock.Night == 12 || clock.Night == 13);
                    Assert.That(on, Is.EqualTo(!Hours.Kasias.IsOn(clock) ? 0 : busy ? 2 : 1), when);
                    Assert.That(Rosters.BesideKasia(clock), Is.EqualTo(!busy ? null : clock.Night == 12 ? Rosters.Chris : Rosters.Sam), when);
                    if (kasias) kasia += 30;
                    if (sams) sam += 30;
                    if (chriss) chris += 30;
                }
            Assert.That((kasia / 60, sam / 60, chris / 60), Is.EqualTo((34, 38, 32)));
        }

        /// <summary>Two behind the bar: from either's stool you can ask for the other, back and forth, and the story knows who you're with.</summary>
        [TestCase(DayOfWeek.Friday, Rosters.Chris, "Chris", "I'm Chris")]
        [TestCase(DayOfWeek.Saturday, Rosters.Sam, "Sam", "I'm Samantha")]
        public void OnABusyNight_YouCanAskForTheOther(DayOfWeek day, string who, string name, string intro)
        {
            var (_, story) = Settled(day, 20 * 60);
            Play(story, StoryContract.Knots.Stool);
            Assert.That(Choose(story, $"Ask for {name}"), Does.Contain("KASIA:").And.Contain(intro), "never met, so they say who they are");
            Assert.That(story.Text(StoryContract.TalkingTo), Is.EqualTo(who));
            Assert.That(Choices(story), Has.None.StartsWith("Ask when Kasia's back"), "she's right there");
            Assert.That(Choose(story, "Ask about the book"), Does.Contain("ask for her"));

            Assert.That(Choose(story, "Ask for Kasia"), Does.Contain("KASIA:"));
            Assert.That(story.Text(StoryContract.TalkingTo), Is.EqualTo(Rosters.Kasia));
            Assert.That(Choose(story, $"Ask for {name}"), Does.Not.Contain(intro), "only once");
        }

        [TestCase(DayOfWeek.Friday, StoryContract.Knots.ChrisWalkIn, "She's down the other end")]
        [TestCase(DayOfWeek.Saturday, StoryContract.Knots.SamWalkIn, "That's Kasia at the other end")]
        public void OnABusyNight_TheyDontSayWhenKasiasBack(DayOfWeek day, string hello, string says)
        {
            var (_, story) = Settled(day, 20 * 60);
            Assert.That(Play(story, hello), Does.Contain(says).And.Not.Contain("back "));
        }

        [TestCase(DayOfWeek.Tuesday)]
        [TestCase(DayOfWeek.Monday)]
        public void WithOneOn_ThereIsNobodyElseToAskFor(DayOfWeek day)
        {
            var (_, story) = Settled(day, day == DayOfWeek.Monday ? 14 * 60 : 20 * 60);
            Play(story, StoryContract.Knots.Stool);
            Assert.That(Choices(story), Has.None.StartsWith("Ask for "));
        }

        [TestCase(5 * 60 + 59, "CURTIS:")]
        [TestCase(6 * 60, "DOT:")]
        [TestCase(21 * 60 + 59, "DOT:")]
        [TestCase(22 * 60, "CURTIS:")]
        [TestCase(0, "CURTIS:")]
        public void TheDesk_IsCurtiss_FromTenToSix(int minute, string who)
        {
            var (_, story) = Settled(DayOfWeek.Wednesday, minute);
            Assert.That(Play(story, StoryContract.Knots.Office), Does.Contain(who));
        }

        /// <summary>Doreen's shifts (swapped with Curtis's, Mike, 2026-12-19): two till ten Thursday to Saturday, and his nights off (late night is the day before's).</summary>
        [TestCase(DayOfWeek.Thursday, 13 * 60 + 59, "DOT:")]
        [TestCase(DayOfWeek.Thursday, 14 * 60, "DOREEN:")]
        [TestCase(DayOfWeek.Thursday, 21 * 60 + 59, "DOREEN:")]
        [TestCase(DayOfWeek.Thursday, 22 * 60, "CURTIS:")]
        [TestCase(DayOfWeek.Saturday, 18 * 60, "DOREEN:")]
        [TestCase(DayOfWeek.Sunday, 21 * 60 + 59, "DOT:")]
        [TestCase(DayOfWeek.Sunday, 22 * 60, "DOREEN:")]
        [TestCase(DayOfWeek.Monday, 2 * 60, "DOREEN:")]
        [TestCase(DayOfWeek.Tuesday, 2 * 60, "DOREEN:")]
        [TestCase(DayOfWeek.Wednesday, 2 * 60, "CURTIS:")]
        [TestCase(DayOfWeek.Sunday, 2 * 60, "CURTIS:")]
        public void Doreen_HasTheAfternoonsAndCurtissNightsOff(DayOfWeek day, int minute, string who)
        {
            var (_, story) = Settled(day, minute);
            Assert.That(Play(story, StoryContract.Knots.Office), Does.Contain(who));
        }

        /// <summary>Lines that can come at any hour say "today" by day (Mike, 2026-12-19). They're shuffled, so each is asked for enough times to hear them all.</summary>
        [TestCase(14, "today", "tonight")]
        [TestCase(21, "tonight", "today")]
        public void Tonight_IsToday_ByDay(int hour, string says, string never)
        {
            // Thursday afternoon and Tuesday night are both Kasia's.
            var (_, story) = Settled(hour == 14 ? DayOfWeek.Thursday : DayOfWeek.Tuesday, hour * 60);
            story.Set(StoryContract.SittingNet, -5);
            string heard = "";
            for (int i = 0; i < 12; i++) heard += Play(story, "flare_get_up");
            Play(story, StoryContract.Knots.Stool);
            for (int i = 0; i < 4; i++) heard += Choose(story, "Ask what the regulars are saying");
            heard += Play(story, "pete_first") + Play(story, "juan_comes_over.easy");
            foreach (string line in new[] { "It only went one ", "going fast ", "You're down ", "running dry " })
                Assert.That(heard, Does.Contain(line + says).And.Not.Contain(line + never));
        }

        /// <summary>"Night, hon" only at night (Mike, 2026-12-19), whatever the weather.</summary>
        [Test]
        public void Dot_SaysNight_OnlyAtNight([Values(8, 14, 19, 20, 21)] int hour, [Values("clear", "rain", "snow")] string sky)
        {
            var (_, story) = Settled(DayOfWeek.Monday, hour * 60);
            story.Set(StoryContract.Sky, sky);
            Play(story, StoryContract.Knots.Office);
            string bye = Choose(story, "Head back out");
            Assert.That(bye, Does.Contain("DOT:"));
            Assert.That(bye.Contains("Night"), Is.EqualTo(hour >= 20), bye);
        }

        /// <summary>Doreen works days and nights, so what she says fits the hour.</summary>
        [TestCase(DayOfWeek.Thursday, 15 * 60, "Dot's off for the day")]
        [TestCase(DayOfWeek.Sunday, 23 * 60, "Dot's asleep")]
        [TestCase(DayOfWeek.Monday, 2 * 60, "Dot's asleep")]
        public void Doreen_SaysWhereDotIs_ByTheHour(DayOfWeek day, int minute, string says)
        {
            var (_, story) = Settled(day, minute);
            Assert.That(Play(story, StoryContract.Knots.Office), Does.Contain(says));
            string bye = Choose(story, "Head back out");
            Assert.That(bye.Contains("Good night") || bye.Contains("Sleep well"), Is.EqualTo(says == "Dot's asleep"), bye);
        }

        /// <summary>Each stand-in's talk comes back to the desk, and says when Dot's next on.</summary>
        [TestCase(14 * 60)]
        [TestCase(2 * 60)]
        public void AskingWhenDotsBack_ComesBackToTheDesk(int minute)
        {
            var (_, story) = Settled(DayOfWeek.Thursday, minute);
            Play(story, StoryContract.Knots.Office);
            foreach (string ask in Choices(story).Where(c => !c.StartsWith("Head back")).ToArray())
            {
                string said = Choose(story, ask);
                if (ask.StartsWith("Ask when")) Assert.That(said, Does.Contain("at six"));
                Assert.That(Choices(story), Has.Some.StartsWith("Head back out"), ask);
            }
        }

        /// <summary>Nobody's down for the desk at the same time as Dot.</summary>
        [Test]
        public void CurtisAndDot_NeverShareAShift()
        {
            for (int day = 8; day < 15; day++)
                for (int minute = 0; minute < GameClock.MinutesPerDay; minute += 30)
                    Assert.That(Hours.CurtissShifts.IsOn(day, minute) && Hours.DotsShifts.IsOn(day, minute), Is.False, $"day {day}, {GameClock.TimeLabelAt(minute)}");
        }

        /// <summary>About 40 hours a week each for Curtis and Doreen, and Dot picks up the rest (Mike, 2026-12-19).</summary>
        [Test]
        public void TheDesksWeek_IsForty_Forty_AndDotHasTheRest()
        {
            int dot = 0, curtis = 0, doreen = 0;
            for (int day = 8; day < 15; day++)
                for (int minute = 0; minute < GameClock.MinutesPerDay; minute += 30)
                    if (Hours.DotsShifts.IsOn(day, minute)) dot += 30;
                    else if (Hours.CurtissShifts.IsOn(day, minute)) curtis += 30;
                    else doreen += 30;
            Assert.That((dot / 60, curtis / 60, doreen / 60), Is.EqualTo((88, 40, 40)));
        }

        [Test]
        public void Dot_IsUp_WhenShesSomethingToSay()
        {
            var (_, story) = Settled(DayOfWeek.Thursday, 2 * 60);
            story.SetMet(StoryContract.People.Pete);
            Assert.That(Play(story, StoryContract.Knots.Office), Does.Contain("DOT:").And.Not.Contain("DOREEN:").And.Not.Contain("CURTIS:"));
        }

        /// <summary>Her asides in the wait pieces play only while she's there.</summary>
        [Test]
        public void KasiasWaitPieces_NeedHerIn()
        {
            var (_, story) = Settled(DayOfWeek.Sunday, 14 * 60);
            foreach (var piece in WaitPieces.Read(story.Ink).Where(p => p.Pool == StoryContract.WaitPools.Kasias))
                if (Play(story, piece.Knot).Contains("KASIA:"))
                    Assert.That(piece.Conditions, Has.Member((StoryContract.KasiaIn, false)), piece.Knot);
        }
    }
}
