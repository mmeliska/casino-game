using System;
using System.Linq;
using NUnit.Framework;
using Starflare.Slots;

namespace Starflare.Tests
{
    public class SlotTests
    {
        // Bridgehead's four strips have no blanks. The middle row is the payline, so a symbol at
        // index i is on the line at stop i - 1.
        static int OnLine(int index, int length) => (index - 1 + length) % length;

        static SlotSpin TripleBar(int credits, params int[] symbolIndexes)
        {
            var rules = SlotRules.TripleBar();
            return new SlotSpin(rules, credits, symbolIndexes.Select((i, c) => OnLine(i, rules.Reels[c].Count)).ToArray());
        }

        [Test]
        public void TripleBar_IsTheWorstMachineInTown_AndSaysSoInItsOdds()
        {
            var rules = SlotRules.TripleBar();
            Assert.That(rules.Columns, Is.EqualTo(4), "four reels, as the redrawn store has it");
            var one = SlotOdds.Of(rules, 1);
            var max = SlotOdds.Of(rules, rules.MaxCredits);
            Assert.That(one.ReturnToPlayer, Is.EqualTo(0.8611).Within(0.0005));
            Assert.That(max.ReturnToPlayer, Is.EqualTo(0.8811).Within(0.0005), "betting max earns the 7s' bonus");
            Assert.That(1 / one.HitRate, Is.EqualTo(5.2).Within(0.05), "a win about one pull in five");
            Assert.That(max.ReturnToPlayer, Is.LessThan(0.95), "under the 6/5 poker machine next to it");

            double sevens = rules.Reels.Aggregate(1.0, (p, reel) => p * reel.Count(s => s == "seven") / reel.Count);
            Assert.That(1 / sevens, Is.EqualTo(10000).Within(1), "four 7s once in 10,000 pulls");
            Assert.That(rules.Reels.All(reel => reel.Contains("bell")), Is.True, "the bell from the store's picture");
            Assert.That(rules.Reels.Any(reel => reel.Contains(SlotRules.Blank)), Is.False, "no blanks");
        }

        /// <summary>
        /// The Lanes' Lucky Lanes: about 90% back, like the Ten Pin it replaced (Mike, 2026-12-02,
        /// 2026-12-08), better than Bridgehead's Triple Bar and under the 8/5 poker beside it.
        /// </summary>
        [Test]
        public void LuckyLanes_PaysAboutNinetyPercent_BetterThanTheTripleBar()
        {
            var rules = SlotRules.LuckyLanes();
            Assert.That(rules.Columns, Is.EqualTo(5));
            Assert.That(rules.Lines.Count, Is.EqualTo(5));
            Assert.That(rules.BetFor(1), Is.EqualTo(5), "a dollar on each of five lines");
            var one = SlotOdds.Of(rules, 1);
            Assert.That(one.ReturnToPlayer, Is.EqualTo(0.8959).Within(0.0005));
            Assert.That(1 / one.HitRate, Is.EqualTo(3.08).Within(0.01), "some line pays about one spin in three");
            Assert.That(one.ReturnToPlayer, Is.GreaterThan(SlotOdds.Of(SlotRules.TripleBar(), 3).ReturnToPlayer));
            Assert.That(one.ReturnToPlayer, Is.LessThan(0.97), "under the 8/5 poker machine next to it");
        }

        [Test]
        public void LuckyLanes_PaysFromTheLeft_AndAnyMixOfBallsCounts()
        {
            var rules = SlotRules.LuckyLanes();
            // Middle row at stop s - 1: index 0 is a red ball on reel 1, index 0 a blue ball on reel 2,
            // index 1 a red ball on reel 3, then shoes on reels 4 and 5 (indexes 3, 4).
            var balls = new SlotSpin(rules, 1, new[] { 19, 19, 0, 2, 3 });
            Assert.That(balls.LineSymbols(0), Is.EqualTo(new[] { "redball", "blueball", "redball", "shoes", "shoes" }));
            Assert.That(balls.Wins.Any(w => w.Line == 0 && w.Pay.Label == "ANY BALL x3"), Is.True);
        }

        [Test]
        public void YouPickHowManyLines_TheFirstOnesPlay_AndOnlyTheyPay()
        {
            var rules = SlotRules.LuckyLanes();
            Assert.That(rules.BetFor(2, 3), Is.EqualTo(6), "two credits on each of three lines");
            Assert.Throws<ArgumentOutOfRangeException>(() => rules.BetFor(1, 6));
            Assert.Throws<ArgumentOutOfRangeException>(() => rules.BetFor(1, 0));

            // Balls across the middle row, line 1.
            var stops = new[] { 19, 19, 0, 2, 3 };
            var one = new SlotSpin(rules, 1, stops, 1);
            Assert.That(one.Lines, Is.EqualTo(1));
            Assert.That(one.Bet, Is.EqualTo(1));
            Assert.That(one.Wins.Single().Line, Is.EqualTo(0));

            var all = new SlotSpin(rules, 1, stops);
            Assert.That(all.Lines, Is.EqualTo(5));
            Assert.That(all.Bet, Is.EqualTo(5));
            Assert.That(all.Wins.Count, Is.GreaterThanOrEqualTo(one.Wins.Count));
            for (int lines = 1; lines <= 5; lines++)
                Assert.That(new SlotSpin(rules, 1, stops, lines).Wins.All(w => w.Line < lines), Is.True);
        }

        [Test]
        public void TripleBar_FourSevens_Pay200ForOne_And1200AtMaxBet()
        {
            Assert.That(TripleBar(1, 0, 0, 0, 0).Payout, Is.EqualTo(200));
            Assert.That(TripleBar(2, 0, 0, 0, 0).Payout, Is.EqualTo(400));
            Assert.That(TripleBar(3, 0, 0, 0, 0).Payout, Is.EqualTo(1200));
            Assert.That(TripleBar(3, 0, 0, 0, 0).Net, Is.EqualTo(1197));
            Assert.That(TripleBar(1, 0, 0, 0, 0).LineSymbols(0), Is.EqualTo(new[] { "seven", "seven", "seven", "seven" }));
            Assert.That(TripleBar(3, 0, 0, 0, 1).Payout, Is.EqualTo(120), "three 7s and a bell: 40 a credit, no max bonus");
        }

        [Test]
        public void ALine_PaysOnlyItsBestMatch()
        {
            var cherries = TripleBar(1, 1, 2, 1, 3);
            Assert.That(cherries.LineSymbols(0), Is.EqualTo(new[] { "cherry", "cherry", "cherry", "cherry" }));
            Assert.That(cherries.Payout, Is.EqualTo(20), "four cherries, not four plus three plus two");
            Assert.That(cherries.Wins.Single().Pay.Label, Is.EqualTo("CHERRY x4"));

            Assert.That(TripleBar(1, 8, 6, 7, 4).Payout, Is.EqualTo(100), "four triple bars");
            Assert.That(TripleBar(1, 8, 6, 7, 1).Payout, Is.EqualTo(20), "three triple bars and a bell");
            Assert.That(TripleBar(1, 8, 7, 7, 4).Payout, Is.EqualTo(0), "a triple bar, a cherry, then bars");
            Assert.That(TripleBar(1, 2, 3, 7, 1).Payout, Is.EqualTo(2), "one of each bar is any bar");
            Assert.That(TripleBar(1, 2, 3, 7, 4).Payout, Is.EqualTo(5), "four bars of any kind");
        }

        [Test]
        public void Bells_PayThreeOrFourFromTheLeft()
        {
            Assert.That(TripleBar(1, 4, 4, 3, 1).Payout, Is.EqualTo(30), "four bells");
            Assert.That(TripleBar(1, 4, 4, 3, 0).Payout, Is.EqualTo(8), "three bells");
            Assert.That(TripleBar(1, 4, 4, 0, 1).Payout, Is.EqualTo(0), "two bells pay nothing");
        }

        [Test]
        public void Cherries_CountFromTheLeftReel()
        {
            Assert.That(TripleBar(1, 1, 1, 0, 0).Payout, Is.EqualTo(0), "one cherry on the left reel pays nothing on four reels");
            Assert.That(TripleBar(1, 1, 2, 2, 0).Payout, Is.EqualTo(2), "two from the left");
            Assert.That(TripleBar(1, 1, 2, 1, 0).Payout, Is.EqualTo(5), "three from the left");
            Assert.That(TripleBar(1, 2, 2, 1, 3).Payout, Is.EqualTo(0), "cherries not starting on the left reel pay nothing");
        }

        [Test]
        public void TheWindow_ShowsTheStripAroundEachStop_WrappingRound()
        {
            var rules = SlotRules.TripleBar();
            var spin = new SlotSpin(rules, 1, new[] { 19, 0, 1, 0 });
            Assert.That(spin.At(0, 0), Is.EqualTo("cherry"), "the last stop, above the 7");
            Assert.That(spin.At(0, 1), Is.EqualTo("seven"));
            Assert.That(spin.At(0, 2), Is.EqualTo("cherry"));
            Assert.That(spin.At(1, 0), Is.EqualTo("seven"));
            Assert.That(spin.At(2, 1), Is.EqualTo("bar1"));
        }

        /// <summary>A five-reel, three-row machine with three lines, one of them a V.</summary>
        static SlotRules FiveByThree() => new SlotRules("test", "TEST", 3,
            Enumerable.Repeat(new[] { "A", "B", "C", "D" }, 5).ToArray(),
            new[] { new[] { 1, 1, 1, 1, 1 }, new[] { 0, 0, 0, 0, 0 }, new[] { 0, 1, 2, 1, 0 } },
            new[] { new SlotPay("A x5", 5, 50, "A"), new SlotPay("A x3", 3, 5, "A"), new SlotPay("B x2", 2, 1, "B") });

        [Test]
        public void AnyGrid_BetsEveryLine_AndPaysEachLineThatWins()
        {
            var rules = FiveByThree();
            Assert.That(rules.Columns, Is.EqualTo(5));
            Assert.That(rules.BetFor(2), Is.EqualTo(6), "two credits on each of three lines");

            var flat = new SlotSpin(rules, 2, new[] { 0, 0, 0, 0, 0 });
            Assert.That(flat.Wins.Select(w => w.Line), Is.EqualTo(new[] { 0, 1 }), "B x5 on the middle row, A x5 on the top; the V reads A B C");
            Assert.That(flat.Payout, Is.EqualTo(2 * 1 + 2 * 50));
            Assert.That(flat.IsWinningCell(4, 0), Is.True, "all five A's on the top row");
            Assert.That(flat.IsWinningCell(2, 1), Is.False, "the middle row's B x2 is the first two only");

            // The V: A on reel 1 at the top, A on reel 2 in the middle, A on reel 3 at the bottom.
            var v = new SlotSpin(rules, 1, new[] { 0, 3, 2, 3, 0 });
            Assert.That(v.LineSymbols(2), Is.EqualTo(new[] { "A", "A", "A", "A", "A" }));
            Assert.That(v.Wins.Single(w => w.Line == 2).Credits, Is.EqualTo(50));
        }

        [Test]
        public void APull_IsFair_AndOnlyWhatYouCanCover()
        {
            var rules = SlotRules.TripleBar();
            var random = new Random(7);
            var seen = new int[20];
            for (int i = 0; i < 20 * 200; i++) seen[SlotSpin.Pull(rules, 1, 100, random).Stops[0]]++;
            Assert.That(seen.Min(), Is.GreaterThan(140), "every stop comes up about as often as any other");

            Assert.That(() => SlotSpin.Pull(rules, 3, 2, random), Throws.InvalidOperationException);
            Assert.That(() => SlotSpin.Pull(rules, 4, 100, random), Throws.InstanceOf<ArgumentOutOfRangeException>());
            Assert.That(() => new SlotSpin(rules, 1, new[] { 0, 0 }), Throws.ArgumentException);
        }

        [Test]
        public void AMachine_RefusesReelsAndLinesThatDontFit()
        {
            var pays = new[] { new SlotPay("A", 1, 2, "A") };
            Assert.That(() => new SlotRules("x", "X", 3, new[] { new[] { "A", "B" } }, new[] { new[] { 1 } }, pays),
                Throws.ArgumentException, "a strip shorter than the window");
            Assert.That(() => new SlotRules("x", "X", 1, new[] { new[] { "A" } }, new[] { new[] { 1 } }, pays),
                Throws.ArgumentException, "a line through a row that isn't there");
            Assert.That(() => new SlotRules("x", "X", 1, new[] { new[] { "A" } }, new[] { new[] { 0, 0 } }, pays),
                Throws.ArgumentException, "a line across more reels than the machine has");
            Assert.That(() => new SlotRules("x", "X", 1, new[] { new[] { "A" } }, new[] { new[] { 0 } }, new[] { new SlotPay("AA", 2, 2, "A") }),
                Throws.ArgumentException, "a pay counting more reels than there are");
        }

        // ---- The reels on screen ----

        [Test]
        public void AReel_KicksUp_Spins_AndLandsExactlyOnItsStop()
        {
            var reel = new ReelMotion(22, 5);
            reel.Spin(17, 1.0);
            reel.Advance(ReelMotion.KickSeconds / 2);
            Assert.That(reel.Position, Is.GreaterThan(5), "the kick up as the handle goes");

            double passedStop = double.MaxValue;
            double t = ReelMotion.KickSeconds / 2;
            while (reel.Turning && t < 5)
            {
                reel.Advance(1 / 60.0);
                t += 1 / 60.0;
                if (t > 1.0) passedStop = Math.Min(passedStop, reel.Position);
            }
            Assert.That(reel.Turning, Is.False);
            Assert.That(reel.Position, Is.EqualTo(17));
            Assert.That(reel.Top, Is.EqualTo(17));
            Assert.That(passedStop, Is.LessThan(17), "it swings past the stop and settles back");
            Assert.That(t, Is.EqualTo(1.0 + ReelMotion.LandingSeconds).Within(0.2));
        }

        [Test]
        public void TappingStop_LandsTheReelSooner_NeverLater()
        {
            var reel = new ReelMotion(22);
            reel.Spin(3, 2.0);
            reel.Advance(0.3);
            reel.StopWithin(0);
            reel.StopWithin(5);
            double t = 0;
            while (reel.Turning && t < 3) { reel.Advance(1 / 60.0); t += 1 / 60.0; }
            Assert.That(t, Is.LessThan(ReelMotion.LandingSeconds + 0.25));
            Assert.That(reel.Top, Is.EqualTo(3));
        }

        [Test]
        public void AReel_WrapsRoundItsStrip()
        {
            var reel = new ReelMotion(4, 0);
            reel.Spin(2, 0.5);
            for (int i = 0; i < 200 && reel.Turning; i++)
            {
                reel.Advance(1 / 60.0);
                Assert.That(reel.Top, Is.InRange(0, 3));
                Assert.That(reel.Offset, Is.InRange(0, 1));
            }
            Assert.That(reel.Top, Is.EqualTo(2));
        }

        // ---- The bulbs ----

        [Test]
        public void AWin_FlashesEveryBulbTogether()
        {
            for (double t = 0; t < 1; t += 0.05)
            {
                bool first = LightShow.IsLit(LightPattern.Win, 0, 22, t);
                Assert.That(Enumerable.Range(0, 22).All(b => LightShow.IsLit(LightPattern.Win, b, 22, t) == first));
            }
            Assert.That(LightShow.IsLit(LightPattern.Win, 0, 22, 0), Is.Not.EqualTo(LightShow.IsLit(LightPattern.Win, 0, 22, LightShow.WinStep)));
        }

        [Test]
        public void TheChase_LightsOneBulbInThreeWhileSpinning_AndMovesOn()
        {
            int Lit(LightPattern p, double t) => Enumerable.Range(0, 21).Count(b => LightShow.IsLit(p, b, 21, t));
            Assert.That(Lit(LightPattern.Spinning, 0), Is.EqualTo(7));
            Assert.That(Lit(LightPattern.Idle, 0), Is.EqualTo(6), "one in four, slower, waiting for a pull");
            Assert.That(LightShow.IsLit(LightPattern.Spinning, 0, 21, 0), Is.True);
            Assert.That(LightShow.IsLit(LightPattern.Spinning, 1, 21, LightShow.SpinStep), Is.True, "the lit bulb has moved one along");
            Assert.That(LightShow.IsLit(LightPattern.Spinning, 0, 21, LightShow.SpinStep), Is.False);
        }

        [Test]
        public void TheJackpot_FlashesTheHalvesAgainstEachOther()
        {
            Assert.That(LightShow.IsLit(LightPattern.Jackpot, 0, 22, 0), Is.Not.EqualTo(LightShow.IsLit(LightPattern.Jackpot, 1, 22, 0)));
            Assert.That(LightShow.IsLit(LightPattern.Jackpot, 0, 22, 0), Is.Not.EqualTo(LightShow.IsLit(LightPattern.Jackpot, 0, 22, LightShow.JackpotStep)));
        }

        [Test]
        public void TheTripleBarsReels_AreDarkLikeTheStores_AndItsSymbolsShowOnThem()
        {
            // The redrawn store's machine has dark reels (Mike, 2026-12-20); painted symbols
            // must still stand out on them while the pictures are missing.
            var look = SlotLook.TripleBar();
            float face = Bright(look.ReelFace);
            Assert.That(face, Is.LessThan(0.15f));
            foreach (var id in new[] { "seven", "bar3", "bar2", "bar1", "bell" })
                Assert.That(Bright(look.For(id).Ink) - face, Is.GreaterThan(0.15f), id);
        }

        static float Bright(UnityEngine.Color c) => 0.2126f * c.r + 0.7152f * c.g + 0.0722f * c.b;
    }
}
