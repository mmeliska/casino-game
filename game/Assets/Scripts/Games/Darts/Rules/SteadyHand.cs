using System;

namespace Starflare.Darts
{
    /// <summary>
    /// One dart in your hand, from the touch to letting go (Mike, 2026-12-31): you aim, your hand
    /// sways about the aim, steadying and then tiring, and a pulsing ring says how hard you'd
    /// throw. Let go as the ring turns gold, halfway between wide and small, and the dart goes where you're pointing; while
    /// it's wide you throw hard and land high, while it's small you throw soft and land low.
    /// Where the hand is and how wide the ring is when you let go is the whole of it: nothing
    /// random is added after.
    /// </summary>
    public sealed class SteadyHand
    {
        const double Slow = 0.55, Quick = 0.93;

        readonly DartsRules _rules;
        readonly double _a, _b, _c, _d;

        public SteadyHand(DartsRules rules, Random rng)
        {
            _rules = rules ?? throw new ArgumentNullException(nameof(rules));
            if (rng == null) throw new ArgumentNullException(nameof(rng));
            double Turn() => rng.NextDouble() * 2 * Math.PI;
            _a = Turn();
            _b = Turn();
            _c = Turn();
            _d = Turn();
        }

        /// <summary>How far the hand can sway this long into the hold: steadying, steady, then tiring.</summary>
        public double Reach(double seconds)
        {
            double loose = seconds < _rules.SettleSeconds ? 1 - Smooth(seconds / _rules.SettleSeconds)
                : seconds > _rules.TiresAfter ? Smooth((seconds - _rules.TiresAfter) / _rules.TireSeconds)
                : 0;
            return _rules.SteadySway + (_rules.LooseSway - _rules.SteadySway) * loose;
        }

        /// <summary>Where the hand has swayed to, off your aim.</summary>
        public Spot Sway(double seconds)
        {
            double reach = Reach(seconds), t = seconds * 2 * Math.PI;
            return new Spot(
                reach * (0.65 * Math.Sin(Slow * t + _a) + 0.35 * Math.Sin(Quick * t + _b)),
                reach * (0.65 * Math.Sin(Slow * 1.13 * t + _c) + 0.35 * Math.Sin(Quick * 0.89 * t + _d)));
        }

        /// <summary>How hard you'd throw now: 0 just right, 1 the hardest (the ring at its widest, where it starts), -1 the softest.</summary>
        public double Power(double seconds) => Math.Cos(2 * Math.PI * seconds / _rules.PulseSeconds);

        /// <summary>Where the dart lands if you let go now.</summary>
        public Spot Land(Spot aim, double seconds) =>
            aim + Sway(seconds) + new Spot(0, Power(seconds) * _rules.PowerLift);

        static double Smooth(double t)
        {
            t = Math.Max(0, Math.Min(1, t));
            return t * t * (3 - 2 * t);
        }
    }
}
