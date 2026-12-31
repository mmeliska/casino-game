using System;

namespace Starflare.Darts
{
    /// <summary>
    /// Cricket: only 20 down to 15 and the bull count. Three hits close a number (a double is two
    /// hits, a triple three); past that it scores for you until they close it too. Close
    /// everything with at least as many points and you've won. On your own it's closing them all.
    /// </summary>
    public sealed class CricketGame : DartsGame
    {
        public static readonly int[] Numbers = { 20, 19, 18, 17, 16, 15, Bed.Bull };
        public const int ToClose = 3;

        readonly int[,] _marks;
        readonly int[] _points;

        public CricketGame(DartsPlayer opponent = null, int stake = 0, int maxRounds = 20) : base(opponent, stake, maxRounds)
        {
            _marks = new int[Seats, Numbers.Length];
            _points = new int[Seats];
        }

        public override string Name => "Cricket";

        /// <summary>Hits on a number, up to the three that close it.</summary>
        public int Marks(int seat, int number) => _marks[seat, IndexOf(number)];

        public bool Closed(int seat, int number) => Marks(seat, number) >= ToClose;
        public int Points(int seat) => _points[seat];

        /// <summary>It would score for this player: closed by them, and still open to the other.</summary>
        public bool ScoresFor(int seat, int number) => Opponent != null && Closed(seat, number) && !Closed(1 - seat, number);

        public bool AllClosed(int seat) => TotalMarks(seat) == Numbers.Length * ToClose;

        protected override DartsCall Score(int seat, Bed bed)
        {
            int at = Array.IndexOf(Numbers, bed.Number);
            if (at < 0) return DartsCall.Scored;
            for (int hit = 0; hit < bed.Times; hit++)
            {
                if (_marks[seat, at] < ToClose) _marks[seat, at]++;
                else if (ScoresFor(seat, bed.Number)) _points[seat] += bed.Number;
            }
            return AllClosed(seat) && (Opponent == null || _points[seat] >= _points[1 - seat]) ? DartsCall.Won : DartsCall.Scored;
        }

        /// <summary>Points, then hits.</summary>
        protected override int Ahead()
        {
            int by = _points[You] - _points[Them];
            if (by == 0) by = TotalMarks(You) - TotalMarks(Them);
            return by > 0 ? You : by < 0 ? Them : -1;
        }

        int TotalMarks(int seat)
        {
            int total = 0;
            for (int i = 0; i < Numbers.Length; i++) total += _marks[seat, i];
            return total;
        }

        static int IndexOf(int number)
        {
            int at = Array.IndexOf(Numbers, number);
            return at >= 0 ? at : throw new ArgumentOutOfRangeException(nameof(number), "That number doesn't count at cricket.");
        }
    }
}
