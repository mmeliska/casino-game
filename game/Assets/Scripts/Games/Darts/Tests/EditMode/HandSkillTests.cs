using System;
using NUnit.Framework;
using Starflare.Darts;

namespace Starflare.Tests
{
    /// <summary>
    /// How the throw plays, by a pretend thumb: it follows the sway a little late and lets go a
    /// little off the ring's mark. A guide for tuning until it's been played.
    /// </summary>
    public class HandSkillTests
    {
        /// <summary>Average for three darts at the triple 20, letting go this many seconds off (a standard deviation).</summary>
        static double Average(DartsRules rules, double timing, double pointing, out double doubles)
        {
            var rng = new Random(11);
            double Gauss() => Math.Sqrt(-2 * Math.Log(1 - rng.NextDouble())) * Math.Cos(2 * Math.PI * rng.NextDouble());
            const int darts = 6000;
            double score = 0, hit = 0;
            for (int i = 0; i < darts; i++)
            {
                var hand = new SteadyHand(rules, rng);
                double mark = rules.PulseSeconds * 0.75, t = Math.Max(0, mark + Gauss() * timing);
                // The thumb takes out the sway as it was at the mark, give or take.
                var sway = hand.Sway(mark);
                Spot For(Bed bed) => DartBoard.Middle(bed) + new Spot(-sway.X + Gauss() * pointing, -sway.Y + Gauss() * pointing);
                score += DartBoard.At(hand.Land(For(Bed.Triple(20)), t)).Score;
                if (DartBoard.At(hand.Land(For(Bed.Double(16)), t)).Equals(Bed.Double(16))) hit++;
            }
            doubles = hit / darts;
            return score / darts * 3;
        }

        [Test]
        public void ASteadyThumb_BeatsAHurriedOne_AndNeitherIsPerfect()
        {
            var rules = new DartsRules();
            double last = double.MaxValue;
            foreach (var (name, timing, pointing) in new[] { ("sharp", 0.03, 4.0), ("fair", 0.06, 8.0), ("new", 0.12, 14.0) })
            {
                double average = Average(rules, timing, pointing, out double doubles);
                TestContext.WriteLine($"{name}: {average:0} for three, {doubles:P0} at a double");
                Assert.That(average, Is.LessThan(last));
                last = average;
                if (name == "sharp") Assert.That(average, Is.InRange(70, 140));
                if (name == "new") Assert.That(average, Is.GreaterThan(20), "a beginner still scores");
            }
        }
    }
}
