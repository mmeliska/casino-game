using System;
using Starflare.Regulars;

namespace Starflare.Darts
{
    /// <summary>
    /// A regular at Kasia's board: a name, a face and how close they throw. They pick their
    /// targets the way you would (<see cref="DartsSense"/>), at any score and any stake, and miss
    /// by their own spread every time: never better because you're ahead.
    /// </summary>
    public sealed class DartsPlayer : IRegular
    {
        /// <summary>The three kinds of player at the Tap, as the spread of their darts in millimetres (proposed, to tune).</summary>
        public const double Easy = 38, Decent = 27, Sharp = 18;

        public string Name { get; }
        public string Face { get; }

        /// <summary>How far off a dart lands, a standard deviation each way, in millimetres.</summary>
        public double Spread { get; }

        public DartsPlayer(string name, string face, double spread)
        {
            if (spread <= 0) throw new ArgumentOutOfRangeException(nameof(spread));
            Name = name;
            Face = face;
            Spread = spread;
        }

        /// <summary>A sharp player starts at the middle stake, everyone else at the smallest.</summary>
        public int StakeStep => Spread <= Sharp ? 1 : 0;

        /// <summary>Their next dart.</summary>
        public Spot Throw(DartsGame game, Random rng)
        {
            if (game == null) throw new ArgumentNullException(nameof(game));
            if (rng == null) throw new ArgumentNullException(nameof(rng));
            return DartBoard.Middle(DartsSense.Aim(game)) + new Spot(Gauss(rng) * Spread, Gauss(rng) * Spread);
        }

        static double Gauss(Random rng)
        {
            double u = 1 - rng.NextDouble(), v = rng.NextDouble();
            return Math.Sqrt(-2 * Math.Log(u)) * Math.Cos(2 * Math.PI * v);
        }
    }
}
