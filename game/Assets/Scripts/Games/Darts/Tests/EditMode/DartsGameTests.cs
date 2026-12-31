using System;
using System.Linq;
using NUnit.Framework;
using Starflare.Darts;
using Starflare.Regulars;

namespace Starflare.Tests
{
    /// <summary>301 and Cricket at Kasia's board, on your own and for a stake.</summary>
    public class DartsGameTests
    {
        static readonly DartsPlayer Leon = new DartsPlayer("Leon", "", DartsPlayer.Decent);

        static void Turn(DartsGame game, params Bed[] beds)
        {
            foreach (var bed in beds) game.Throw(bed);
            if (!game.IsComplete) game.NextTurn();
        }

        static void Pass(DartsGame game) => Turn(game, Bed.Miss, Bed.Miss, Bed.Miss);

        /// <summary>You on 32, on your own: 180, then 89 (triple 20, 19 and 10).</summary>
        static Game301 On32()
        {
            var game = new Game301();
            Turn(game, Bed.Triple(20), Bed.Triple(20), Bed.Triple(20));
            Turn(game, Bed.Triple(20), Bed.Single(19), Bed.Single(10));
            Assert.That(game.Left(DartsGame.You), Is.EqualTo(32));
            return game;
        }

        // 301

        [Test]
        public void At301_YouCountDown_AndFinishOnADouble()
        {
            var game = On32();
            Assert.That(game.Throw(Bed.Double(16)), Is.EqualTo(DartsCall.Won));
            Assert.That(game.IsComplete, Is.True);
            Assert.That(game.Left(DartsGame.You), Is.EqualTo(0));
            Assert.That(game.Thrown(DartsGame.You), Is.EqualTo(7));
            Assert.That(game.Settle(), Is.EqualTo(0), "nothing on it");
        }

        [Test]
        public void At301_PastNothing_OrLeavingOne_OrOutOnASingle_IsBust_AndTheTurnComesBack()
        {
            foreach (var last in new[] { Bed.Single(20), Bed.Single(11), Bed.Single(12) }) // past it, leaves 1, exact but no double
            {
                var game = On32();
                Assert.That(game.Throw(Bed.Single(20)), Is.EqualTo(DartsCall.Scored));
                Assert.That(game.Throw(last), Is.EqualTo(DartsCall.Bust), last.Name);
                Assert.That(game.TurnOver, Is.True, "no third dart");
                Assert.That(game.Left(DartsGame.You), Is.EqualTo(32), "back to where the turn began");
                Assert.That(game.IsComplete, Is.False);
            }
        }

        [Test]
        public void At301_TheDoubleBull_Finishes()
        {
            var game = new Game301();
            Turn(game, Bed.Triple(20), Bed.Triple(20), Bed.Triple(20));
            Turn(game, Bed.Triple(17), Bed.Single(20), Bed.Miss);
            Assert.That(game.Left(DartsGame.You), Is.EqualTo(50));
            Assert.That(game.Throw(Bed.Double(Bed.Bull)), Is.EqualTo(DartsCall.Won));
        }

        // Cricket

        [Test]
        public void AtCricket_ThreeHitsClose_AndThenItScores_UntilTheyCloseItToo()
        {
            var game = new CricketGame(Leon, 5);
            Turn(game, Bed.Triple(20), Bed.Single(20), Bed.Single(14));
            Assert.That(game.Closed(DartsGame.You, 20), Is.True);
            Assert.That(game.Points(DartsGame.You), Is.EqualTo(20));

            Turn(game, Bed.Double(20), Bed.Single(20), Bed.Single(20));
            Assert.That(game.Closed(DartsGame.Them, 20), Is.True);
            Assert.That(game.Points(DartsGame.Them), Is.EqualTo(0), "you'd closed it");

            Turn(game, Bed.Triple(20), Bed.Miss, Bed.Miss);
            Assert.That(game.Points(DartsGame.You), Is.EqualTo(20), "dead now");
        }

        [Test]
        public void AtCricket_OneDartCanCloseAndScore()
        {
            var game = new CricketGame(Leon, 5);
            Turn(game, Bed.Double(19), Bed.Triple(19), Bed.Miss);
            Assert.That(game.Points(DartsGame.You), Is.EqualTo(38), "one hit closed it, two scored");
        }

        [Test]
        public void AtCricket_EverythingClosed_ButBehind_PlaysOn()
        {
            var game = new CricketGame(Leon, 5);
            Pass(game);
            Turn(game, Bed.Triple(20), Bed.Triple(20), Bed.Miss); // Leon has 60 and 20s closed
            foreach (int number in new[] { 20, 19, 18, 17, 16, 15 })
            {
                Turn(game, Bed.Triple(number), Bed.Miss, Bed.Miss);
                Pass(game);
            }
            Turn(game, Bed.Double(Bed.Bull), Bed.Single(Bed.Bull), Bed.Double(Bed.Bull));
            Assert.That(game.AllClosed(DartsGame.You), Is.True);
            Assert.That(game.IsComplete, Is.False, "50 to 60");
            Pass(game);
            Assert.That(game.Throw(Bed.Single(Bed.Bull)), Is.EqualTo(DartsCall.Won));
            Assert.That(game.Result, Is.EqualTo(Outcome.Won));
        }

        [Test]
        public void AtCricket_OnYourOwn_ItsClosingThemAll_AndNothingScores()
        {
            var game = new CricketGame();
            foreach (int number in new[] { 20, 19, 18, 17, 16, 15 }) Turn(game, Bed.Triple(number), Bed.Triple(number), Bed.Miss);
            Assert.That(game.Points(DartsGame.You), Is.EqualTo(0));
            game.Throw(Bed.Double(Bed.Bull));
            Assert.That(game.Throw(Bed.Single(Bed.Bull)), Is.EqualTo(DartsCall.Won));
        }

        // Turns and money

        [Test]
        public void TurnsAlternate_YouFirst_ThreeDartsEach()
        {
            var game = new Game301(Leon, 10);
            Assert.That(game.YourTurn, Is.True);
            game.Throw(Bed.Single(1));
            game.Throw(Bed.Single(1));
            Assert.That(game.TurnOver, Is.False);
            game.Throw(Bed.Single(1));
            Assert.That(game.TurnOver, Is.True);
            Assert.Throws<InvalidOperationException>(() => game.Throw(Bed.Single(1)));
            game.NextTurn();
            Assert.That(game.YourTurn, Is.False);
            Pass(game);
            Assert.That(game.YourTurn, Is.True);
            Assert.That(game.Round, Is.EqualTo(2));
        }

        [Test]
        public void TheStake_GoesToTheWinner()
        {
            var game = new Game301(Leon, 10, maxRounds: 1);
            Turn(game, Bed.Single(20), Bed.Miss, Bed.Miss);
            Turn(game, Bed.Single(5), Bed.Miss, Bed.Miss);
            Assert.That(game.IsComplete, Is.True, "out of rounds");
            Assert.That(game.Result, Is.EqualTo(Outcome.Won), "you'd less left");
            Assert.That(game.Settle(), Is.EqualTo(10));

            game = new Game301(Leon, 10, maxRounds: 1);
            Pass(game);
            Turn(game, Bed.Single(5), Bed.Miss, Bed.Miss);
            Assert.That(game.Settle(), Is.EqualTo(-10));

            game = new Game301(Leon, 10, maxRounds: 1);
            Pass(game);
            Pass(game);
            Assert.That(game.Result, Is.EqualTo(Outcome.Push));
            Assert.That(game.Settle(), Is.EqualTo(0));
        }

        [Test]
        public void OutOfRoundsAtCricket_PointsDecide_ThenHits()
        {
            var game = new CricketGame(Leon, 5, maxRounds: 1);
            Turn(game, Bed.Single(20), Bed.Miss, Bed.Miss);
            Turn(game, Bed.Double(20), Bed.Miss, Bed.Miss);
            Assert.That(game.Result, Is.EqualTo(Outcome.Lost));

            game = new CricketGame(Leon, 5, maxRounds: 1);
            Turn(game, Bed.Triple(15), Bed.Single(15), Bed.Miss);
            Turn(game, Bed.Triple(20), Bed.Triple(19), Bed.Miss);
            Assert.That(game.Result, Is.EqualTo(Outcome.Won), "15 points beat more hits");
        }

        [Test]
        public void WalkingOut_CostsTheStake_OnceYouveThrown()
        {
            var game = new Game301(Leon, 10);
            Assert.That(game.WalkOut(), Is.EqualTo(0));
            game.Throw(Bed.Single(1));
            Assert.That(game.WalkOut(), Is.EqualTo(-10));
            var alone = new Game301();
            alone.Throw(Bed.Single(1));
            Assert.That(alone.WalkOut(), Is.EqualTo(0));
        }

        [Test]
        public void NobodyBetsAlone() => Assert.Throws<ArgumentException>(() => new Game301(null, 5));

        // What to throw at

        [Test]
        public void At301_NoAim_CanBustOrStrandYou()
        {
            for (int left = 2; left <= 301; left++)
            {
                var game = new Game301();
                Assert.That(LeaveOn(game, left), Is.True, $"can't get to {left}");
                var aim = DartsSense.Aim(game);
                int after = left - aim.Score;
                Assert.That(after == 0 ? aim.IsDouble : after >= 2, Is.True, $"{left}: {aim.Name}");
                if (left <= 40 && left % 2 == 0) Assert.That(aim, Is.EqualTo(Bed.Double(left / 2)));
            }
        }

        /// <summary>Counts a game down to this in single ones and triples, a turn at a time.</summary>
        static bool LeaveOn(Game301 game, int left)
        {
            for (int darts = 0; darts < 400 && game.Left(0) > left; darts++)
            {
                int over = game.Left(0) - left;
                game.Throw(over >= 60 ? Bed.Triple(20) : over >= 20 ? Bed.Single(20) : Bed.Single(over));
                if (game.TurnOver) game.NextTurn();
            }
            return game.Left(0) == left;
        }

        [Test]
        public void TheHint_IsTheDoubleThatFinishes()
        {
            Assert.That(DartsSense.Finish(32), Is.EqualTo(Bed.Double(16)));
            Assert.That(DartsSense.Finish(50), Is.EqualTo(Bed.Double(Bed.Bull)));
            Assert.That(DartsSense.Finish(2), Is.EqualTo(Bed.Double(1)));
            Assert.That(DartsSense.Finish(33), Is.Null);
            Assert.That(DartsSense.Finish(42), Is.Null);
        }

        [Test]
        public void AtCricket_TheyCloseFromTheTop_AndScoreWhenBehind()
        {
            var game = new CricketGame(Leon, 5);
            Assert.That(DartsSense.Aim(game), Is.EqualTo(Bed.Triple(20)));
            Turn(game, Bed.Triple(19), Bed.Triple(19), Bed.Miss);
            Turn(game, Bed.Triple(20), Bed.Miss, Bed.Miss);
            Pass(game);
            Assert.That(DartsSense.Aim(game), Is.EqualTo(Bed.Triple(20)), "57 behind with 20s open to score on");
        }

        // The regulars

        static double WinShare(double first, double second, Func<DartsPlayer, DartsGame> make, out double rounds)
        {
            var one = new DartsPlayer("One", "", first);
            var two = new DartsPlayer("Two", "", second);
            var rng = new Random(5);
            const int games = 400;
            double won = 0, total = 0;
            for (int g = 0; g < games; g++)
            {
                var game = make(two);
                while (!game.IsComplete)
                {
                    game.Throw(DartBoard.At((game.YourTurn ? one : two).Throw(game, rng)));
                    if (game.TurnOver && !game.IsComplete) game.NextTurn();
                }
                total += game.Round;
                won += game.Result == Outcome.Won ? 1 : game.Result == Outcome.Push ? 0.5 : 0;
            }
            rounds = total / games;
            return won / games;
        }

        [Test]
        public void TheSharpPlayer_UsuallyBeatsTheEasyOne_AtEitherGame_InABarsTime()
        {
            foreach (var (name, make) in new (string, Func<DartsPlayer, DartsGame>)[]
                { ("301", p => new Game301(p, 5)), ("Cricket", p => new CricketGame(p, 5)) })
            {
                double[] kinds = { DartsPlayer.Easy, DartsPlayer.Decent, DartsPlayer.Sharp };
                foreach (double kind in kinds)
                {
                    double even = WinShare(kind, kind, make, out double rounds);
                    TestContext.WriteLine($"{name} spread {kind}: first thrower wins {even:P0}, {rounds:0.0} rounds");
                    Assert.That(even, Is.InRange(0.42, 0.68), "throwing first is an edge, not the game");
                }
                double share = WinShare(DartsPlayer.Sharp, DartsPlayer.Easy, make, out double r);
                TestContext.WriteLine($"{name} sharp v easy {share:P0}, {r:0.0} rounds");
                Assert.That(share, Is.GreaterThan(0.75));
            }
        }

        [Test]
        public void ASharpPlayer_NamesMore()
        {
            Assert.That(new DartsPlayer("A", "", DartsPlayer.Sharp).StakeStep, Is.EqualTo(1));
            Assert.That(new DartsPlayer("B", "", DartsPlayer.Decent).StakeStep, Is.EqualTo(0));
        }

        [Test]
        public void EveryLine_KeepsTheWritingRules()
        {
            foreach (string line in DartsTalk.All())
            {
                Assert.That(line.Split(' ').Length, Is.LessThanOrEqualTo(15), line);
                Assert.That(line.ToLowerInvariant(), Does.Not.Contain("vig").And.Not.Contain("dry"), line);
            }
            Assert.That(DartsTalk.All().Distinct().Count(), Is.GreaterThan(15));
        }
    }
}
