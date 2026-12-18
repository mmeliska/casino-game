using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using Ink;
using NUnit.Framework;
using Starflare.Blackjack;
using Starflare.Game;
using Starflare.State;

namespace Starflare.Tests
{
    /// <summary>
    /// Compiles the real story and checks it against <see cref="StoryContract"/>, so a rename in
    /// Ink or C# fails here rather than in a scene.
    /// </summary>
    public class StoryContractTests
    {
        const string StoryDir = "Assets/Resources/Story";

        static string _json;

        [OneTimeSetUp]
        public void CompileTheStory() => _json = CompileTheGamesStory();

        [Test]
        public void EveryVariableTheCodeUses_IsDeclared()
        {
            var story = new Ink.Runtime.Story(_json);
            foreach (string name in StoryContract.Variables)
                Assert.That(story.variablesState.GlobalVariableExistsWithName(name), Is.True, $"VAR {name} is missing from the story.");
        }

        [Test]
        public void EveryKnotTheCodeStarts_Exists()
        {
            var story = new Ink.Runtime.Story(_json);
            foreach (string knot in StoryContract.Knots.All)
                Assert.That(story.KnotContainerWithName(knot), Is.Not.Null, $"Knot {knot} is missing from the story.");
        }

        [Test]
        public void EveryExternalTheStoryDeclares_IsBound()
        {
            // The bridge validates the bindings as it's built, so this throws if an EXTERNAL is unbound.
            Assert.DoesNotThrow(() => new StoryBridge(_json, savedState: null, new PlayerState()));
        }

        [Test]
        public void Sync_PushesTheSharedNumbers()
        {
            var state = new PlayerState();
            state.SignRegister("Lou", RegisterBox.Ms);
            state.Borrow(50);
            var bridge = new StoryBridge(_json, null, state);

            bridge.Sync(state);
            Assert.That(bridge.Ink.variablesState[StoryContract.PlayerName], Is.EqualTo("Lou"));
            Assert.That(bridge.Ink.variablesState[StoryContract.Bankroll], Is.EqualTo(250));
            Assert.That(bridge.Ink.variablesState[StoryContract.Book], Is.EqualTo(50));
            Assert.That(bridge.Ink.variablesState[StoryContract.Day], Is.EqualTo(1));
            Assert.That(bridge.Ink.variablesState[StoryContract.NextSaturday], Is.EqualTo(6));
            Assert.That(bridge.Ink.variablesState[StoryContract.Hour], Is.EqualTo(20));
            Assert.That(bridge.Ink.variablesState[StoryContract.Slot], Is.EqualTo("evening"));
            Assert.That(bridge.Ink.variablesState[StoryContract.RegisterBox], Is.EqualTo("ms"));
        }

        [Test]
        public void Externals_ChangeThePlayerState()
        {
            string json = Compile(
                "EXTERNAL spend(amount)\nEXTERNAL borrow(amount)\nEXTERNAL repay(amount)\nEXTERNAL sleep()\n" +
                "~ borrow(50)\n~ spend(30)\n~ repay(20)\n~ sleep()\nDone.\n-> END\n", inline: true);
            var state = new PlayerState();
            var bridge = new StoryBridge(json, null, state);

            while (bridge.Ink.canContinue) bridge.Ink.Continue();
            Assert.That(state.BankrollNow, Is.EqualTo(200));
            Assert.That(state.Debts, Is.EqualTo(30));
            Assert.That(state.Clock.Day, Is.EqualTo(2));
        }

        [Test]
        public void WorkEarnAndLean_ChangeThePlayerState()
        {
            string json = Compile(
                "EXTERNAL earn(amount)\nEXTERNAL work(pay, hours)\nEXTERNAL lean(pole)\n" +
                "~ earn(40)\n~ work(60, 4)\n~ lean(\"crooked\")\nDone.\n-> END\n", inline: true);
            var state = new PlayerState();
            var bridge = new StoryBridge(json, null, state);

            while (bridge.Ink.canContinue) bridge.Ink.Continue();
            Assert.That(state.BankrollNow, Is.EqualTo(300));
            Assert.That(state.Clock.TimeLabel, Is.EqualTo("12:00 AM"));
            Assert.That(state.Scales.Straight, Is.EqualTo(-1));
        }

        /// <summary>
        /// The bar-back shift (A1.3): she books you for tomorrow night (Mike, 2026-12-13); on the
        /// night it runs till close, and you keep the twenties and take the pay.
        /// </summary>
        [Test]
        public void BarBackShift_BookedForTomorrow_ThenKeepingTheTwenties_PaysAndLeansCrooked()
        {
            var state = new PlayerState();
            var bridge = new StoryBridge(_json, null, state);
            var ink = bridge.Ink;
            bridge.Set(StoryContract.ShiftDay, 2);
            ink.ChoosePathString(StoryContract.Knots.BarBackJob);
            while (ink.canContinue) ink.Continue();
            ink.ChooseChoiceIndex(0); // say you'll be there at eight
            while (ink.canContinue) ink.Continue();
            Assert.That(bridge.Int(StoryContract.BarBackDay), Is.EqualTo(2));
            Assert.That(bridge.Flag(StoryContract.DidBarBack), Is.False, "booked, not worked");

            bridge.Set(StoryContract.ShiftHours, 4);
            ink.ChoosePathString(StoryContract.Knots.BarBackShift);
            while (ink.canContinue) ink.Continue();
            Assert.That(ink.currentChoices.Count, Is.EqualTo(2));
            ink.ChooseChoiceIndex(1); // thumb out two twenties
            while (ink.canContinue) ink.Continue();

            Assert.That(state.BankrollNow, Is.EqualTo(300));
            Assert.That(state.Scales.Straight, Is.EqualTo(-1));
            Assert.That(bridge.Flag(StoryContract.DidBarBack), Is.True);
        }

        /// <summary>A booked night missed: she has a word, books you for tomorrow, and it leans flaky; never taken away.</summary>
        [Test]
        public void BarBackMissed_BooksYouAgain_AndLeansFlaky()
        {
            var state = new PlayerState();
            var bridge = new StoryBridge(_json, null, state);
            bridge.Set(StoryContract.BarBackDay, 2);
            bridge.Set(StoryContract.ShiftDay, 4);
            string text = Play(bridge, StoryContract.Knots.BarBackMissed);
            Assert.That(text, Does.Contain("You were due at eight"));
            Assert.That(bridge.Int(StoryContract.BarBackDay), Is.EqualTo(4));
            Assert.That(state.Scales.Reliable, Is.EqualTo(-1));

            Assert.That(Play(bridge, StoryContract.Knots.BarBackMissed), Does.Contain("I'm counting."));
            Assert.That(bridge.Int(StoryContract.BarBackMisses), Is.EqualTo(2));
        }

        /// <summary>
        /// Broke at the Tap (A1.2): getting up from the machine says nothing now (Mike, 2026-12-14);
        /// a stool at the bar offers Kasia's book, and once you've money again, settling up.
        /// </summary>
        [Test]
        public void Broke_TheStoolOffersKasiasBook_ThenSettlingUp()
        {
            var (state, bridge) = WeddingStory(RegisterBox.Mr, day: 1, hour: 21);
            state.Spend(state.BankrollNow);
            bridge.Sync(state);
            bridge.Set(StoryContract.Broke, true);
            Play(bridge, StoryContract.Knots.Stool);
            Assert.That(Choose(bridge, "Ask about the book."), Does.Contain("I'll put you on the book for $50."));
            Choose(bridge, "Put it on the book. (+$50, owed)");
            Assert.That(state.BankrollNow, Is.EqualTo(50));
            Assert.That(Choices(bridge), Has.None.Contains("on the book"), "once it's on the book");

            state.Earn(100);
            bridge.Sync(state);
            bridge.Set(StoryContract.Broke, false);
            Play(bridge, StoryContract.Knots.Stool);
            Assert.That(Choose(bridge, "Ask about your page in the book."), Does.Contain("Your page in the book is still open"));
            Choose(bridge, "Settle your debt. (-$50)");
            Assert.That(state.BankrollNow, Is.EqualTo(100));
        }

        /// <summary>
        /// The Lanes' closing time: whoever's on the desk tells you; the first time, from either
        /// clerk, the hours; after that, one line.
        /// </summary>
        [Test]
        public void LanesCloses_TeachesTheHoursOnce_FromEitherClerk()
        {
            var (state, bridge) = WeddingStory(RegisterBox.Mr, day: 2, hour: 0);
            bridge.Sync(state);
            string first = Play(bridge, StoryContract.Knots.LanesClosesKristi);
            Assert.That(first, Does.Contain("nine to midnight, every day."));
            Assert.That(first, Does.Not.Contain("back"), "never a word about the back lot");

            string jeff = Play(bridge, StoryContract.Knots.LanesClosesJeff);
            Assert.That(jeff, Does.Contain("Ope, that's midnight already. Lights are going off."));
            Assert.That(jeff, Does.Not.Contain("nine"));
        }

        /// <summary>The room's waiting lesson says when the next place opens, and plays once (the flag).</summary>
        [Test]
        public void NothingOpen_SaysWhenTheNextPlaceOpens()
        {
            var (state, bridge) = WeddingStory(RegisterBox.Mr, day: 2, hour: 6);
            bridge.Sync(state);
            bridge.Set(StoryContract.NextOpen, "Kasia's Tap opens at 12:00 PM");
            string text = Play(bridge, StoryContract.Knots.NothingOpen);
            Assert.That(text, Does.Contain("Kasia's Tap opens at 12:00 PM."));
            Assert.That(text, Does.Contain("The TV or the internet will pass the time until then."));
            Assert.That(bridge.Flag(StoryContract.TaughtWaiting), Is.True);
        }

        /// <summary>
        /// Kasia's closing time with you inside (time redesign): the first time she tells you her
        /// hours, usually on night one; after that, just "That's time."
        /// </summary>
        [Test]
        public void KasiaCloses_TeachesHerHoursOnce()
        {
            var (state, bridge) = WeddingStory(RegisterBox.Mr, day: 2, hour: 0);
            bridge.Sync(state);
            string first = Play(bridge, StoryContract.Knots.KasiaCloses);
            Assert.That(first, Does.Contain("I close at midnight most nights."));
            bridge.Ink.ChoosePathString(StoryContract.Knots.KasiaCloses);
            bridge.Ink.Continue();
            Assert.That(bridge.Ink.currentTags, Has.Member("plate: kasia_bar_night_closed"), "the room's empty, as when she pays you");
            Assert.That(first, Does.Contain("On Fridays and Saturdays I stay open till two."));
            Assert.That(bridge.Ink.currentChoices, Is.Empty);

            string again = Play(bridge, StoryContract.Knots.KasiaCloses);
            Assert.That(again, Does.Contain("Go on home, and I'll see you tomorrow."));
            Assert.That(again, Does.Not.Contain("midnight"));
        }

        /// <summary>Up from a challenge you walked out on: the regular's line comes first, with his name and your stake.</summary>
        [Test]
        public void BowlGetUp_AWalkedOutChallenge_NamesHimAndTheStake()
        {
            var bridge = new StoryBridge(_json, savedState: null, new PlayerState());
            bridge.Set(StoryContract.GamesBowled, 2);
            bridge.Set(StoryContract.WalkedOutOn, "Chuy");
            bridge.Set(StoryContract.WalkedOutStake, 20);
            Assert.That(Play(bridge, StoryContract.Knots.BowlGetUp), Does.Contain("Chuy takes your $20 without a word."));

            bridge.Set(StoryContract.WalkedOutOn, "");
            Assert.That(Play(bridge, StoryContract.Knots.BowlGetUp), Does.Not.Contain("takes your"));
        }

        /// <summary>
        /// Raffy at the Lanes (A1.3, moved from night one; Mike, 2026-12-14): meeting him offers his friendly game;
        /// a couple of days on, he leaves you the envelope and fifty, and Ray's count starts then.
        /// </summary>
        [Test]
        public void Raffy_MeetsYouOnTheLanes_ThenLeavesTheEnvelopeAndFifty()
        {
            var (state, bridge) = WeddingStory(RegisterBox.Ms, day: 3, hour: 20);
            string met = Play(bridge, StoryContract.Knots.RaffyMeets);
            Assert.That(met, Does.Contain("Just for fun, no money."));
            Choose(bridge, "Bowl a game with him.");
            Assert.That(bridge.Flag(StoryContract.RaffyBowls), Is.True);
            Assert.That(bridge.Met(StoryContract.People.Raffy), Is.True);
            Assert.That(bridge.Int(StoryContract.MetRaffyDay), Is.EqualTo(3));
            Assert.That(bridge.Has(StoryContract.Items.RaffyEnvelope), Is.False);

            Assert.That(RaffysEnvelope.HandsOffToday(bridge, 4), Is.False, "not the next day");
            Assert.That(RaffysEnvelope.HandsOffToday(bridge, 5), Is.True);
            state.PassTime(2 * GameClock.MinutesPerDay);
            bridge.Sync(state);
            int cash = state.BankrollNow;
            Assert.That(Play(bridge, StoryContract.Knots.RaffyHandsOff), Does.Contain("Cool? Cool."));
            Assert.That(bridge.Has(StoryContract.Items.RaffyEnvelope), Is.True);
            Assert.That(bridge.Int(StoryContract.EnvelopeDay), Is.EqualTo(5));
            Assert.That(state.BankrollNow, Is.EqualTo(cash + 50));
            Assert.That(RaffysEnvelope.HandsOffToday(bridge, 9), Is.False, "once");
            Assert.That(RaffysEnvelope.DueDay(bridge), Is.EqualTo(5 + RaffysEnvelope.DaysTillRayAsks));
        }

        /// <summary>Opening the envelope shows what's in it and moves no money: that's for A1.5.</summary>
        [TestCase(3, "Hold this till Friday, he said.")]
        [TestCase(8, "It's past Friday. Nobody's come for it.")]
        public void OpenEnvelope_ShowsTheCashAndTheDrive_AndKeepsTheCashInIt(int day, string last)
        {
            var (state, bridge) = WeddingStory(RegisterBox.Mr, day: day, hour: 23);
            bridge.SetHas(StoryContract.Items.RaffyEnvelope);
            string text = Play(bridge, StoryContract.Knots.OpenEnvelope);

            Assert.That(text, Does.Contain("Two thousand even."));
            Assert.That(text, Does.Contain("thumb drive"));
            Assert.That(text, Does.Contain(last));
            Assert.That(bridge.Flag(StoryContract.OpenedEnvelope), Is.True);
            Assert.That(bridge.Has(StoryContract.Items.RaffyEnvelope), Is.True);
            Assert.That(state.BankrollNow, Is.EqualTo(PlayerState.StartingBankroll));
        }

        /// <summary>
        /// Night one (A1.2): lying awake in your room sends you to Dot. She doesn't bring the bar up
        /// herself: asking about it is one of her desk's questions, with the rocket if you didn't ask
        /// about it at check-in (Mike, 2026-12-14). She sends you to the phone's map, and the question
        /// leaves the list once asked.
        /// </summary>
        [Test]
        public void NightOne_TheRoomSendsYouToDot_AndDotToThePhone()
        {
            var (_, bridge) = WeddingStory(RegisterBox.Mr, day: 1, hour: 19);
            string office = Play(bridge, StoryContract.Knots.Office);
            Assert.That(office, Does.Not.Contain("Kasia's Tap"), "before you've lain awake, Dot's just at the desk");
            Assert.That(Choices(bridge), Is.EqualTo(new[]
                { "Ask about the neon rocket across the river.", "Lean on the desk and ask what's new.", "Head back out to the lot." }));

            string room = Play(bridge, StoryContract.Knots.TurnIn);
            Assert.That(room, Does.Contain("You can't sleep."));
            Assert.That(room, Does.Contain("Maybe you should go ask Dot about the bar."));
            Assert.That(bridge.Flag(StoryContract.CantSleep), Is.True);

            office = Play(bridge, StoryContract.Knots.Office);
            Assert.That(office, Does.Not.Contain("Kasia's Tap"), "she waits to be asked");
            Assert.That(Choices(bridge)[0], Is.EqualTo("Ask about the bar up the block."));
            Assert.That(Choices(bridge), Has.Member("Ask about the neon rocket across the river."));

            string dot = Choose(bridge, "Ask about the bar up the block.");
            Assert.That(dot, Does.Contain("Kasia's Tap"));
            Assert.That(dot, Does.Contain("Check your phone, hon."));
            Assert.That(bridge.Flag(StoryContract.AskedDotAboutTheBar), Is.True);
            Assert.That(Choices(bridge), Has.No.Member("Ask about the bar up the block."), "asked, so it's gone");
            Assert.That(Choices(bridge), Has.Member("Ask about the neon rocket across the river."), "still there to ask");

            Assert.That(Play(bridge, StoryContract.Knots.TurnIn), Does.Contain("on your phone's map"));
            Play(bridge, StoryContract.Knots.Office);
            Assert.That(Choices(bridge), Has.No.Member("Ask about the bar up the block."));

            bridge.SetMet(StoryContract.People.Kasia);
            Assert.That(Play(bridge, StoryContract.Knots.Office), Does.Not.Contain("Kasia's Tap"));
            Assert.That(Choices(bridge), Has.Member("Ask about Kasia's Tap."), "the usual desk, where you can ask about her now");
        }

        static string[] Choices(StoryBridge bridge) => bridge.Ink.currentChoices.ConvertAll(c => c.text).ToArray();

        static string Choose(StoryBridge bridge, string choice)
        {
            int i = bridge.Ink.currentChoices.FindIndex(c => c.text == choice);
            Assert.That(i, Is.GreaterThanOrEqualTo(0), $"No choice '{choice}'");
            bridge.Ink.ChooseChoiceIndex(i);
            return Play(bridge);
        }

        [Test]
        public void BackRoomInvite_SayingYes_BooksTheNextSaturday()
        {
            var (_, bridge) = WeddingStory(RegisterBox.Mr, day: 2, hour: 10);
            Play(bridge, StoryContract.Knots.BackRoomInvite);
            bridge.Ink.ChooseChoiceIndex(0); // say you'll be there
            Play(bridge);

            Assert.That(bridge.Int(StoryContract.WeddingDay), Is.EqualTo(6));
            Assert.That(bridge.Int(StoryContract.WeddingAskedDay), Is.EqualTo(2));
            Assert.That(bridge.Flag(StoryContract.BackRoomOpen), Is.True);
        }

        /// <summary>A no and then a no-show: one more chance, then it's over without you.</summary>
        [Test]
        public void Wedding_SayingNoThenMissingIt_EndsIt()
        {
            var (state, bridge) = WeddingStory(RegisterBox.Mr, day: 2, hour: 10);
            Play(bridge, StoryContract.Knots.BackRoomInvite);
            bridge.Ink.ChooseChoiceIndex(1); // weddings aren't your thing
            Play(bridge);
            Assert.That(bridge.Flag(StoryContract.WeddingOver), Is.False);

            state.Clock.Day = 3;
            bridge.Sync(state);
            Play(bridge, StoryContract.Knots.WeddingAsk);
            bridge.Ink.ChooseChoiceIndex(0); // say you'll be there
            Play(bridge);
            Assert.That(bridge.Int(StoryContract.WeddingDay), Is.EqualTo(6));

            state.Clock.Day = 7;
            bridge.Sync(state);
            Play(bridge, StoryContract.Knots.WeddingMissed);
            Assert.That(bridge.Flag(StoryContract.WeddingOver), Is.True);
            Assert.That(bridge.Flag(StoryContract.WorkedWedding), Is.False);
            Assert.That(bridge.Ink.currentChoices, Is.Empty);
        }

        /// <summary>A first no-show: Kasia rebooks for the Saturday after, once.</summary>
        [Test]
        public void Wedding_MissedOnce_Rebooks()
        {
            var (_, bridge) = WeddingStory(RegisterBox.Mr, day: 7, hour: 20);
            bridge.Set(StoryContract.WeddingDay, 6);
            Play(bridge, StoryContract.Knots.WeddingMissed);
            bridge.Ink.ChooseChoiceIndex(0); // say you'll be there
            Play(bridge);

            Assert.That(bridge.Int(StoryContract.WeddingDay), Is.EqualTo(13));
            Assert.That(bridge.Int(StoryContract.WeddingMisses), Is.EqualTo(1));
            Assert.That(bridge.Flag(StoryContract.WeddingOver), Is.False);
        }

        /// <summary>
        /// Ticked Ms.: the bride's brother asks first. Looking past him at the maid of honor
        /// brings her offer, which Kasia carries quietly (Mike, 2026-11-06).
        /// </summary>
        [Test]
        public void Wedding_Ms_LookingPastTheBrother_BringsTheMaidOfHonorsQuietOffer()
        {
            var (state, bridge) = WeddingStory(RegisterBox.Ms, day: 6, hour: 18);
            Play(bridge, StoryContract.Knots.Wedding);
            bridge.Ink.ChooseChoiceIndex(0); // take the tray
            string first = Play(bridge);
            Assert.That(first, Does.Contain("The bride's brother asked if you'd dance. I'll cover your tables."));
            Assert.That(bridge.Ink.currentChoices.Count, Is.EqualTo(4));
            Assert.That(bridge.Ink.currentChoices[2].text, Is.EqualTo("Look past him at the maid of honor."));

            bridge.Ink.ChooseChoiceIndex(2); // look past him
            string second = Play(bridge);
            Assert.That(second, Does.Contain("The maid of honor asked me to ask you, quietly."));
            Assert.That(bridge.Ink.currentChoices[3].text, Is.EqualTo("Tell Kasia you're not that kind of gal."));
            bridge.Ink.ChooseChoiceIndex(0); // apron off before Kasia finishes
            string dance = Play(bridge);
            Assert.That(dance, Does.Contain("I asked Kasia to ask you. It was easier that way."));
            Assert.That(dance, Does.Contain("MAID OF HONOR: Thanks. I wasn't sure anybody would say yes."));

            Assert.That(bridge.Ink.variablesState[StoryContract.DancedWith], Is.EqualTo("maid_of_honor"));
            Assert.That(bridge.Flag(StoryContract.DanceKeen), Is.True);
            Assert.That(bridge.Flag(StoryContract.WorkedWedding), Is.True);
            Assert.That(bridge.Flag(StoryContract.WeddingOver), Is.True);
            Assert.That(state.BankrollNow, Is.EqualTo(PlayerState.StartingBankroll + 120));
            Assert.That(state.Clock.Day, Is.EqualTo(7));
            Assert.That(state.Clock.TimeLabel, Is.EqualTo("1:00 AM"));
        }

        /// <summary>Ticked Mr.: on the clock to the maid of honor ends it; the bride's brother never asks.</summary>
        [Test]
        public void Wedding_Mr_OnTheClock_FinishesTheShiftWithoutASecondOffer()
        {
            var (state, bridge) = WeddingStory(RegisterBox.Mr, day: 6, hour: 21);
            Play(bridge, StoryContract.Knots.Wedding);
            bridge.Ink.ChooseChoiceIndex(1); // take the bus tub
            string busser = Play(bridge);
            Assert.That(busser, Does.Contain("Starflare"));
            Assert.That(busser, Does.Contain("Bridgehead"));
            Assert.That(busser, Does.Contain("The maid of honor asked"));
            bridge.Ink.ChooseChoiceIndex(3); // on the clock
            Assert.That(Play(bridge), Does.Not.Contain("bride's brother"));

            Assert.That(bridge.Ink.currentChoices, Is.Empty);
            Assert.That(bridge.Ink.variablesState[StoryContract.DancedWith], Is.EqualTo(""));
            Assert.That(bridge.Ink.variablesState[StoryContract.WeddingRole], Is.EqualTo("busser"));
            Assert.That(state.BankrollNow, Is.EqualTo(PlayerState.StartingBankroll + 95));
            Assert.That(state.Clock.TimeLabel, Is.EqualTo("1:00 AM"));
        }

        /// <summary>Ticked Mr.: the quiet offer can be turned down as "not that kind of guy", and the shift finishes.</summary>
        [Test]
        public void Wedding_Mr_NotThatKindOfGuy_FinishesTheShift()
        {
            var (_, bridge) = WeddingStory(RegisterBox.Mr, day: 6, hour: 18);
            Play(bridge, StoryContract.Knots.Wedding);
            bridge.Ink.ChooseChoiceIndex(0); // take the tray
            Play(bridge);
            bridge.Ink.ChooseChoiceIndex(2); // look past her at the bride's brother
            Assert.That(Play(bridge), Does.Contain("The bride's brother asked me to ask you, quietly."));
            Assert.That(bridge.Ink.currentChoices[3].text, Is.EqualTo("Tell Kasia you're not that kind of guy."));
            bridge.Ink.ChooseChoiceIndex(3);
            Assert.That(Play(bridge), Does.Contain("Fair enough. I'll tell him you're on the clock."));

            Assert.That(bridge.Ink.variablesState[StoryContract.DancedWith], Is.EqualTo(""));
            Assert.That(bridge.Flag(StoryContract.WorkedWedding), Is.True);
        }

        /// <summary>No answer on the register: both ask at once; pick one or neither.</summary>
        [Test]
        public void Wedding_PreferNotToAnswer_OffersBothAtOnce()
        {
            var (_, bridge) = WeddingStory(RegisterBox.PreferNotToAnswer, day: 6, hour: 18);
            Play(bridge, StoryContract.Knots.Wedding);
            bridge.Ink.ChooseChoiceIndex(0); // take the tray
            Assert.That(Play(bridge), Does.Contain("both asked if you'd dance."));
            Assert.That(bridge.Ink.currentChoices.Count, Is.EqualTo(3));
            bridge.Ink.ChooseChoiceIndex(1); // the bride's brother
            Play(bridge);

            Assert.That(bridge.Ink.variablesState[StoryContract.DancedWith], Is.EqualTo("brides_brother"));
        }

        /// <summary>A signed-in player on <paramref name="day"/> at <paramref name="hour"/>, the story synced to them.</summary>
        static (PlayerState state, StoryBridge bridge) WeddingStory(RegisterBox box, int day, int hour)
        {
            var state = new PlayerState();
            state.SignRegister("Lou", box);
            state.Clock.Day = day;
            state.Clock.MinuteOfDay = hour * 60;
            var bridge = new StoryBridge(_json, null, state);
            bridge.Sync(state);
            return (state, bridge);
        }

        /// <summary>Starts <paramref name="knot"/>, or carries on from a choice, up to the next choice or the end; returns the text.</summary>
        static string Play(StoryBridge bridge, string knot = null)
        {
            if (knot != null) bridge.Ink.ChoosePathString(knot);
            var text = new System.Text.StringBuilder();
            while (bridge.Ink.canContinue) text.Append(bridge.Ink.Continue());
            return text.ToString();
        }

        /// <summary>Every "# point:" in Kasia's back room names a control the blackjack table has.</summary>
        [Test]
        public void EveryPointInTheBackRoom_NamesABlackjackControl()
        {
            string source = File.ReadAllText(Path.Combine(StoryDir, "kasias_tap.ink"));
            var points = Regex.Matches(source, @"#\s*point:\s*(\w+)");
            Assert.That(points.Count, Is.GreaterThan(0));
            foreach (Match point in points)
                Assert.That(BlackjackControls.All, Does.Contain(point.Groups[1].Value), $"# point: {point.Groups[1].Value}");
        }

        [Test]
        public void FlagNames_AreTheStorysTrueFalseVariables()
        {
            var flags = new List<string>(new StoryBridge(_json, null, new PlayerState()).FlagNames());
            Assert.That(flags, Does.Contain(StoryContract.CheckedIn));
            Assert.That(flags, Does.Contain(StoryContract.SatWithRosa));
            Assert.That(flags, Does.Not.Contain(StoryContract.Bankroll));
            Assert.That(flags, Does.Not.Contain(StoryContract.PlayerName));
        }

        [Test]
        public void ASavedStoryState_ComesBack()
        {
            var state = new PlayerState();
            var first = new StoryBridge(_json, null, state);
            first.SetMet(StoryContract.People.Kasia);
            var second = new StoryBridge(_json, first.SaveJson(), state);
            Assert.That(second.Met(StoryContract.People.Kasia), Is.True);
        }

        [Test]
        public void TheMetList_IsTheCast()
        {
            var story = new Ink.Runtime.Story(_json);
            Assert.That(story.listDefinitions.TryListGetDefinition(StoryContract.Met, out var cast), Is.True);
            var items = new List<string>();
            foreach (var item in cast.items) items.Add(item.Key.itemName);
            Assert.That(items, Is.EquivalentTo(StoryContract.People.All));
        }

        [Test]
        public void NoOneHasAMetFlagOfTheirOwn_AnyMore()
        {
            var story = new Ink.Runtime.Story(_json);
            foreach (string who in StoryContract.People.All)
                Assert.That(story.variablesState.GlobalVariableExistsWithName("met_" + who), Is.False, $"met_{who}: use the met list.");
        }

        [Test]
        public void Met_StartsEmpty_AndMarksAndUnmarksAMeeting()
        {
            var bridge = new StoryBridge(_json, null, new PlayerState());
            Assert.That(bridge.PeopleMet(), Is.Empty);

            bridge.SetMet(StoryContract.People.Jeff);
            bridge.SetMet(StoryContract.People.Dot);
            Assert.That(bridge.Met(StoryContract.People.Jeff), Is.True);
            Assert.That(bridge.Met(StoryContract.People.Kristi), Is.False);
            Assert.That(bridge.PeopleMet(), Is.EqualTo(new[] { StoryContract.People.Dot, StoryContract.People.Jeff }), "In the cast's order.");

            bridge.SetMet(StoryContract.People.Jeff, false);
            Assert.That(bridge.Met(StoryContract.People.Jeff), Is.False);
            Assert.That(bridge.Met(StoryContract.People.Dot), Is.True);
        }

        [Test]
        public void Met_RefusesANameThatIsntInTheCast()
        {
            var bridge = new StoryBridge(_json, null, new PlayerState());
            Assert.Throws<System.ArgumentException>(() => bridge.Met("jef"));
            Assert.Throws<System.ArgumentException>(() => bridge.SetMet("met_jeff"));
        }

        [Test]
        public void TheStoryMarksAMeeting_AndTheCodeSeesIt()
        {
            var bridge = new StoryBridge(_json, null, new PlayerState());
            bridge.Ink.ChoosePathString(StoryContract.Knots.CheckingIn);
            while (bridge.Ink.canContinue || bridge.Ink.currentChoices.Count > 0)
            {
                if (bridge.Ink.canContinue) bridge.Ink.Continue();
                else bridge.Ink.ChooseChoiceIndex(0);
            }
            Assert.That(bridge.Flag(StoryContract.CheckedIn), Is.True);
            Assert.That(bridge.Met(StoryContract.People.Dot), Is.True);
        }

        /// <summary>A1.1: sliding Dot a twenty when she asks what brings you leans you generous, like the trucker's twenty.</summary>
        [Test]
        public void TheTwentyAcrossDotsDesk_LeansGenerous()
        {
            var state = new PlayerState();
            var bridge = new StoryBridge(_json, null, state);
            bridge.Sync(state);
            bridge.Ink.ChoosePathString(StoryContract.Knots.CheckingIn);
            while (bridge.Ink.canContinue) bridge.Ink.Continue();
            int twenty = bridge.Ink.currentChoices.FindIndex(c => c.text.StartsWith("Slide a twenty"));
            bridge.Ink.ChooseChoiceIndex(twenty);
            while (bridge.Ink.canContinue) bridge.Ink.Continue();
            Assert.That(state.BankrollNow, Is.EqualTo(PlayerState.StartingBankroll - 20));
            Assert.That(state.Scales.Generous, Is.EqualTo(1));
        }

        [Test]
        public void ASaveFromBeforeTheMetList_KeepsWhoYouveMet()
        {
            // A story save as the game wrote it before 2026-12-03: a met_<id> flag per person.
            var first = new StoryBridge(_json, null, new PlayerState());
            first.Set(StoryContract.CantSleep, true);
            string old = Regex.Replace(first.SaveJson(), "\"variablesState\"\\s*:\\s*\\{",
                m => m.Value + "\"met_kasia\":true,\"met_jeff\":true,\"met_kristi\":false,\"checked_in\":true,\"ray_asking\":true,");

            var loaded = new StoryBridge(_json, old, new PlayerState());
            Assert.That(loaded.PeopleMet(), Is.EquivalentTo(new[]
            {
                StoryContract.People.Kasia, StoryContract.People.Jeff, StoryContract.People.Dot, StoryContract.People.Ray,
            }));
            Assert.That(loaded.Flag(StoryContract.CantSleep), Is.True, "The rest of the save still loads.");
        }

        /// <summary>The game's story, compiled from source; other fixtures that need it use this too.</summary>
        internal static string CompileTheGamesStory() => Compile(Path.Combine(StoryDir, "northlight.ink"));

        static string Compile(string pathOrSource, bool inline = false)
        {
            var errors = new List<string>();
            string source = inline ? pathOrSource : File.ReadAllText(pathOrSource);
            var compiler = new Compiler(source, new Compiler.Options
            {
                sourceFilename = inline ? "inline.ink" : Path.GetFileName(pathOrSource),
                fileHandler = new FolderFileHandler(inline ? "." : Path.GetDirectoryName(pathOrSource)),
                errorHandler = (message, type) => { if (type == ErrorType.Error) errors.Add(message); },
            });
            var story = compiler.Compile();
            Assert.That(errors, Is.Empty, "The story has compile errors.");
            return story.ToJson();
        }

        /// <summary>Resolves INCLUDEs against the story's folder.</summary>
        sealed class FolderFileHandler : IFileHandler
        {
            readonly string _folder;
            public FolderFileHandler(string folder) => _folder = folder;
            public string ResolveInkFilename(string includeName) => Path.Combine(_folder, includeName);
            public string LoadInkFileContents(string fullFilename) => File.ReadAllText(fullFilename);
        }
    }
}
