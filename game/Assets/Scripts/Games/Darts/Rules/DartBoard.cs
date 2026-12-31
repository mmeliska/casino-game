using System;

namespace Starflare.Darts
{
    /// <summary>
    /// A regulation board, in millimetres: the twenty numbers round it with 20 at the top, the
    /// double and triple rings, and the bull. What's drawn and what scores both read it, so a dart
    /// always counts for what it's seen to be stuck in.
    /// </summary>
    public static class DartBoard
    {
        /// <summary>Clockwise from the top.</summary>
        public static readonly int[] Numbers = { 20, 1, 18, 4, 13, 6, 10, 15, 2, 17, 3, 19, 7, 16, 8, 11, 14, 9, 12, 5 };

        public const double DoubleBull = 6.35, Bull = 15.9;
        public const double TripleInner = 99, TripleOuter = 107;
        public const double DoubleInner = 162, DoubleOuter = 170;

        /// <summary>The whole board, with its black surround and the numbers on it.</summary>
        public const double Edge = 225;

        public const double WedgeDegrees = 18;

        /// <summary>What a dart here is stuck in.</summary>
        public static Bed At(Spot spot)
        {
            double r = Math.Sqrt(spot.X * spot.X + spot.Y * spot.Y);
            if (r <= DoubleBull) return Bed.Double(Bed.Bull);
            if (r <= Bull) return Bed.Single(Bed.Bull);
            if (r > DoubleOuter) return Bed.Miss;
            // Clockwise from straight up, the 20's wedge half either side of it.
            double degrees = Math.Atan2(spot.X, spot.Y) * 180 / Math.PI + WedgeDegrees / 2;
            if (degrees < 0) degrees += 360;
            int number = Numbers[(int)(degrees / WedgeDegrees) % Numbers.Length];
            int times = r >= DoubleInner ? 2 : r >= TripleInner && r <= TripleOuter ? 3 : 1;
            return new Bed(number, times);
        }

        /// <summary>The middle of a bed: for a single, the wide part outside the triple.</summary>
        public static Spot Middle(Bed bed)
        {
            if (bed.Number == Bed.Bull || bed.IsMiss) return new Spot(0, 0);
            double r = bed.Times == 3 ? (TripleInner + TripleOuter) / 2
                : bed.Times == 2 ? (DoubleInner + DoubleOuter) / 2
                : (TripleOuter + DoubleInner) / 2;
            double a = Array.IndexOf(Numbers, bed.Number) * WedgeDegrees * Math.PI / 180;
            return new Spot(Math.Sin(a) * r, Math.Cos(a) * r);
        }
    }
}
