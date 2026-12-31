namespace Starflare.Darts
{
    /// <summary>
    /// 301: count down to exactly nothing, finishing on a double. Go past it, leave one, or get
    /// there on anything else and the turn's bust: you're back to what you had when it began.
    /// </summary>
    public sealed class Game301 : DartsGame
    {
        public const int Start = 301;

        readonly int[] _left;
        int _turnBegan = Start;

        public Game301(DartsPlayer opponent = null, int stake = 0, int maxRounds = 20) : base(opponent, stake, maxRounds)
        {
            _left = new int[Seats];
            for (int i = 0; i < Seats; i++) _left[i] = Start;
        }

        public override string Name => "301";

        public int Left(int seat) => _left[seat];

        protected override void BeginTurn(int seat) => _turnBegan = _left[seat];

        protected override DartsCall Score(int seat, Bed bed)
        {
            int left = _left[seat] - bed.Score;
            if (left == 0 && bed.IsDouble)
            {
                _left[seat] = 0;
                return DartsCall.Won;
            }
            if (left < 2)
            {
                _left[seat] = _turnBegan;
                return DartsCall.Bust;
            }
            _left[seat] = left;
            return DartsCall.Scored;
        }

        protected override int Ahead() => _left[You] < _left[Them] ? You : _left[Them] < _left[You] ? Them : -1;
    }
}
