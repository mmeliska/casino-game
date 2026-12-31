using System;
using NUnit.Framework;
using Starflare.Darts;

namespace Starflare.Tests
{
    /// <summary>The throw (Mike, 2026-12-31): a hand that steadies then tires, and a pulsing ring for how hard.</summary>
    public class SteadyHandTests
    {
        readonly DartsRules _rules = new DartsRules();

        SteadyHand Hand(int seed = 1) => new SteadyHand(_rules, new Random(seed));

        [Test]
        public void TheHand_Steadies_HoldsStill_ThenTires()
        {
            var hand = Hand();
            Assert.That(hand.Reach(0), Is.EqualTo(_rules.LooseSway).Within(1e-9));
            Assert.That(hand.Reach(_rules.SettleSeconds), Is.EqualTo(_rules.SteadySway).Within(1e-9));
            Assert.That(hand.Reach(_rules.TiresAfter), Is.EqualTo(_rules.SteadySway).Within(1e-9));
            Assert.That(hand.Reach(_rules.TiresAfter + _rules.TireSeconds), Is.EqualTo(_rules.LooseSway).Within(1e-9));
            Assert.That(hand.Reach(60), Is.EqualTo(_rules.LooseSway).Within(1e-9), "no looser than you began");
        }

        [Test]
        public void TheSway_NeverPassesItsReach()
        {
            for (int seed = 0; seed < 20; seed++)
                for (double t = 0; t < 8; t += 0.05)
                {
                    var sway = Hand(seed).Sway(t);
                    double reach = Hand(seed).Reach(t);
                    Assert.That(Math.Abs(sway.X), Is.LessThanOrEqualTo(reach + 1e-9));
                    Assert.That(Math.Abs(sway.Y), Is.LessThanOrEqualTo(reach + 1e-9));
                }
        }

        [Test]
        public void TheRing_SaysHowHard_WideLandsHigh_SmallLandsLow_OnItsMarkGoesWhereYouPoint()
        {
            var hand = Hand();
            double p = _rules.PulseSeconds;
            Assert.That(hand.Power(p), Is.EqualTo(1).Within(1e-9), "widest");
            Assert.That(hand.Power(p * 1.5), Is.EqualTo(-1).Within(1e-9), "smallest");
            Assert.That(hand.Power(p * 1.25), Is.EqualTo(0).Within(1e-9), "on its mark");

            var aim = new Spot(5, 103);
            Spot Pointing(double t) => aim + hand.Sway(t);
            Assert.That(hand.Land(aim, p).Y, Is.EqualTo(Pointing(p).Y + _rules.PowerLift).Within(1e-9));
            Assert.That(hand.Land(aim, p * 1.5).Y, Is.EqualTo(Pointing(p * 1.5).Y - _rules.PowerLift).Within(1e-9));
            Assert.That(hand.Land(aim, p * 1.25).Y, Is.EqualTo(Pointing(p * 1.25).Y).Within(1e-6));
            Assert.That(hand.Land(aim, p).X, Is.EqualTo(Pointing(p).X).Within(1e-9), "how hard never moves it sideways");
        }

        [Test]
        public void TheRing_MeetsItsMark_WhileTheHandIsSteady()
        {
            int marks = 0;
            for (double t = _rules.PulseSeconds / 4; t < _rules.TiresAfter; t += _rules.PulseSeconds / 2)
                if (t >= _rules.SettleSeconds) marks++;
            Assert.That(marks, Is.GreaterThanOrEqualTo(2), "a second chance before your arm tires");
        }

        [Test]
        public void TheSameHand_ThrowsTheSameDart()
        {
            var a = Hand(7).Land(new Spot(0, 0), 1.3);
            var b = Hand(7).Land(new Spot(0, 0), 1.3);
            Assert.That(a.X, Is.EqualTo(b.X));
            Assert.That(a.Y, Is.EqualTo(b.Y));
        }
    }
}
