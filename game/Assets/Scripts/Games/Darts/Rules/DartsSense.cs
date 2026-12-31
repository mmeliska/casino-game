using System;

namespace Starflare.Darts
{
    /// <summary>
    /// What anyone who plays in a bar would throw at next: the regulars aim by it, and the board's
    /// hint ("32 left. Double 16 finishes it.") reads it too.
    /// </summary>
    public static class DartsSense
    {
        /// <summary>The numbers worth leaving at 301, the best first: they halve to another double when you miss inside.</summary>
        static readonly int[] GoodLeaves = { 32, 40, 16, 24, 36, 20, 8, 12, 28, 4, 18, 38, 34, 30, 26, 22, 14, 10, 6, 2 };

        public static Bed Aim(DartsGame game) => game switch
        {
            Game301 down => Aim301(down.Left(down.Up)),
            CricketGame cricket => AimCricket(cricket, cricket.Up),
            _ => throw new ArgumentException("Not a game anyone here plays.", nameof(game)),
        };

        /// <summary>The double that finishes from here with one dart, or null.</summary>
        public static Bed? Finish(int left) =>
            left == 50 ? Bed.Double(Bed.Bull) : left >= 2 && left <= 40 && left % 2 == 0 ? Bed.Double(left / 2) : (Bed?)null;

        static Bed Aim301(int left)
        {
            if (left != 50 && Finish(left) is Bed finish) return finish;
            // A triple 20 can't bust from here.
            if (left >= 62) return Bed.Triple(20);
            foreach (int leave in GoodLeaves)
                if (left - leave >= 1 && left - leave <= 20) return Bed.Single(left - leave);
            return Bed.Single(20);
        }

        static Bed AimCricket(CricketGame game, int seat)
        {
            bool behind = game.Opponent != null && game.Points(seat) < game.Points(1 - seat);
            if (behind || game.AllClosed(seat))
                foreach (int number in CricketGame.Numbers)
                    if (game.ScoresFor(seat, number)) return Best(number);
            foreach (int number in CricketGame.Numbers)
                if (!game.Closed(seat, number)) return Best(number);
            return Best(Bed.Bull);
        }

        static Bed Best(int number) => number == Bed.Bull ? Bed.Double(number) : Bed.Triple(number);
    }
}
