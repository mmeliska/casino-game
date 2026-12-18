using NUnit.Framework;
using Starflare.Game;
using Starflare.State;

namespace Starflare.Tests
{
    /// <summary>
    /// Kasia's bar-back shift, booked for a night (A1.3; Mike, 2026-12-13): she offers it for
    /// tomorrow night, eight till close; on the night the bar has "Tie on the apron" from 7:30
    /// to 9:00; after that the night's missed, and walking in she books you again.
    /// </summary>
    public class BarBackShiftTests
    {
        static string _json;

        [OneTimeSetUp]
        public void CompileTheStory() => _json = StoryContractTests.CompileTheGamesStory();

        static (PlayerState state, StoryBridge story) Booked()
        {
            var state = new PlayerState();
            var story = new StoryBridge(_json, null, state);
            Checkpoints.BarBackBooked.Apply(state, story);
            return (state, story);
        }

        [Test]
        public void NotBookedYet_WalkingIn_SheOffersTheShift()
        {
            var state = new PlayerState();
            var story = new StoryBridge(_json, null, state);
            Checkpoints.JuanHasTheBox.Apply(state, story);
            Assert.That(KasiasTap.BarBackKnot(story, state.Clock), Is.EqualTo(StoryContract.Knots.BarBackJob));
            Assert.That(KasiasTap.ShiftTonight(story, state.Clock), Is.False);
        }

        [Test]
        public void TheBookedNight_TheApronsOn_FromHalfPastSevenTillNine()
        {
            var (state, story) = Booked();
            Assert.That(KasiasTap.ShiftTonight(story, state.Clock), Is.True, "7:30 on the night");
            Assert.That(KasiasTap.BarBackKnot(story, state.Clock), Is.EqualTo(StoryContract.Knots.WalkIn));
            Assert.That(KasiasTap.ShiftMissed(story, state.Clock), Is.False);

            state.PassTime(89);
            Assert.That(KasiasTap.ShiftTonight(story, state.Clock), Is.True, "8:59");
            state.PassTime(1);
            Assert.That(KasiasTap.ShiftTonight(story, state.Clock), Is.False, "nine: too late");
            Assert.That(KasiasTap.ShiftMissed(story, state.Clock), Is.True);
            Assert.That(KasiasTap.BarBackKnot(story, state.Clock), Is.EqualTo(StoryContract.Knots.BarBackMissed));
        }

        [Test]
        public void TheDayBefore_ItsNotTonight_AndNotMissed()
        {
            var (state, story) = Booked();
            var dayBefore = new GameClock { Day = state.Clock.Day - 1, MinuteOfDay = Hours.BarBackFrom };
            Assert.That(KasiasTap.ShiftTonight(story, dayBefore), Is.False);
            Assert.That(KasiasTap.ShiftMissed(story, dayBefore), Is.False);
        }

        [Test]
        public void ADayLater_ItsMissed_AndOnceWorkedNeverAgain()
        {
            var (state, story) = Booked();
            state.PassTime(GameClock.MinutesPerDay);
            Assert.That(KasiasTap.ShiftMissed(story, state.Clock), Is.True);

            story.Set(StoryContract.DidBarBack, true);
            Assert.That(KasiasTap.ShiftMissed(story, state.Clock), Is.False);
            Assert.That(KasiasTap.ShiftTonight(story, state.Clock), Is.False);
        }

        /// <summary>Either way with the wallet, she pays you after close, with the chairs up (Mike, 2026-12-18).</summary>
        [TestCase(0)]
        [TestCase(1)]
        public void ShePaysYou_InTheClosedBar(int choice)
        {
            var (_, story) = Booked();
            var ink = story.Ink;
            ink.ChoosePathString(StoryContract.Knots.BarBackShift);
            while (ink.canContinue)
            {
                ink.Continue();
                Assert.That(ink.currentTags, Has.No.Member("plate: kasia_bar_night_closed"), "still open");
            }
            ink.ChooseChoiceIndex(choice);
            string line = "";
            while (ink.canContinue) line = ink.Continue();
            Assert.That(line, Does.StartWith("KASIA: Here's your sixty."));
            Assert.That(ink.currentTags, Has.Member("plate: kasia_bar_night_closed"));
            Assert.That(Art.Plate("kasia_bar_night_closed"), Is.Not.Null);
        }

        /// <summary>The shift runs till close: four hours from eight on a weeknight, six on a Friday (till 2:00 a.m.).</summary>
        [Test]
        public void TheShift_RunsTillSheCloses()
        {
            Assert.That(Hours.Kasias.MinutesUntilOff(1, 20 * 60), Is.EqualTo(4 * 60), "Monday");
            Assert.That(Hours.Kasias.MinutesUntilOff(5, 20 * 60), Is.EqualTo(6 * 60), "Friday");
        }
    }
}
