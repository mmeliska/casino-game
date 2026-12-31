using System;

namespace Starflare.Darts
{
    /// <summary>What a dart is stuck in: a number and whether it counts once, twice or three times. 25 is the bull; a miss is nothing.</summary>
    public readonly struct Bed : IEquatable<Bed>
    {
        public const int Bull = 25;

        /// <summary>1 to 20, <see cref="Bull"/>, or 0 off the board.</summary>
        public readonly int Number;

        /// <summary>1, 2 or 3; 0 for a miss.</summary>
        public readonly int Times;

        public Bed(int number, int times)
        {
            Number = number;
            Times = times;
        }

        public static readonly Bed Miss = new Bed(0, 0);
        public static Bed Single(int number) => new Bed(number, 1);
        public static Bed Double(int number) => new Bed(number, 2);
        public static Bed Triple(int number) => new Bed(number, 3);

        public int Score => Number * Times;
        public bool IsMiss => Times == 0;

        /// <summary>The double ring, or the double bull: what a game of 301 finishes on.</summary>
        public bool IsDouble => Times == 2;

        /// <summary>As it's said at the board: "Triple 20", "Double bull", "Miss".</summary>
        public string Name
        {
            get
            {
                if (IsMiss) return "Miss";
                string number = Number == Bull ? "bull" : Number.ToString();
                return Times == 3 ? "Triple " + number : Times == 2 ? "Double " + number : Number == Bull ? "Bull" : number;
            }
        }

        /// <summary>As it's chalked, short: "T20", "DB", "–".</summary>
        public string Short
        {
            get
            {
                if (IsMiss) return "–";
                string number = Number == Bull ? "B" : Number.ToString();
                return (Times == 3 ? "T" : Times == 2 ? "D" : "") + number;
            }
        }

        public bool Equals(Bed other) => Number == other.Number && Times == other.Times;
        public override bool Equals(object obj) => obj is Bed other && Equals(other);
        public override int GetHashCode() => Number * 4 + Times;
        public override string ToString() => Name;
    }
}
