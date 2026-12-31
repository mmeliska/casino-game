using NUnit.Framework;
using Starflare.Regulars;

namespace Starflare.Tests
{
    /// <summary>Regulars' bets, whatever the game: the stake they name and when they come over.</summary>
    public class ChallengesTests
    {
        sealed class Someone : IRegular
        {
            public string Name => "Leon";
            public string Face => "";
            public int StakeStep { get; set; }
        }

        sealed class Terms : IChallengeTerms
        {
            public System.Collections.Generic.IReadOnlyList<int> Stakes => new[] { 5, 10, 20 };
            public int ChallengeOdds { get; set; } = 4;
            public int StraightLossesToQuit => 3;
        }

        [TestCase(0, 0, 0, 500, 5)]
        [TestCase(1, 0, 0, 500, 10)]
        [TestCase(1, 1, 0, 500, 20)]
        [TestCase(1, 0, 1, 500, 5)]
        [TestCase(1, 5, 0, 500, 20)]
        [TestCase(1, 0, 0, 7, 5)]
        [TestCase(1, 0, 0, 4, null)]
        public void TheStake_StartsWithThem_MovesWithTonight_AndNeverPassesYourCash(int step, int won, int lost, int bankroll, int? stake) =>
            Assert.That(Challenges<Someone>.StakeAgainst(new Someone { StakeStep = step }, new NightRecord { Won = won, Lost = lost }, bankroll, new[] { 5, 10, 20 }),
                Is.EqualTo(stake));

        [Test]
        public void AfterAnOffer_TheNextGameNeverBringsOne()
        {
            var leon = new Someone();
            var challenges = new Challenges<Someone>(new Terms { ChallengeOdds = 2 }, 1);
            for (int i = 0; i < 5; i++)
            {
                Assert.That(challenges.AfterGame(new[] { leon }, 100)?.Regular, Is.SameAs(leon));
                Assert.That(challenges.AfterGame(new[] { leon }, 100), Is.Null);
            }
        }

        [Test]
        public void ThreeStraightLosses_AndTheyreDone()
        {
            var leon = new Someone();
            var challenges = new Challenges<Someone>(new Terms { ChallengeOdds = 2 }, 1);
            for (int i = 0; i < 3; i++) challenges.Settled(leon, Outcome.Won);
            Assert.That(challenges.IsDone(leon), Is.True);
            Assert.That(challenges.AfterGame(new[] { leon }, 100), Is.Null);
            Assert.That(challenges.IsDone(new Someone()), Is.True, "the same person, made afresh by the venue");
        }
    }
}
