using System;
using System.Collections.Generic;
using Starflare.Regulars;

namespace Starflare.Darts
{
    /// <summary>What a dart did to the game, for the call: nothing much, went bust, or won it.</summary>
    public enum DartsCall { Scored, Bust, Won }

    /// <summary>
    /// One game at the board: you alone, or you and a regular, three darts a turn, you up first.
    /// What a dart is worth and who's won is the kind of game's (<see cref="Game301"/>,
    /// <see cref="CricketGame"/>). A game with a regular that's still going after
    /// <see cref="DartsRules.MaxRounds"/> rounds goes to whoever's ahead.
    /// </summary>
    public abstract class DartsGame
    {
        public const int You = 0, Them = 1, DartsATurn = 3;

        readonly List<Bed> _turn = new List<Bed>();
        readonly int[] _thrown;
        readonly int _maxRounds;
        int _winner = -1;

        protected DartsGame(DartsPlayer opponent, int stake, int maxRounds)
        {
            if (stake < 0) throw new ArgumentOutOfRangeException(nameof(stake));
            if (stake > 0 && opponent == null) throw new ArgumentException("There's nobody to bet with.", nameof(stake));
            Opponent = opponent;
            Stake = stake;
            _maxRounds = maxRounds;
            Seats = opponent == null ? 1 : 2;
            _thrown = new int[Seats];
        }

        public abstract string Name { get; }

        /// <summary>Who you're playing, or null for a game on your own.</summary>
        public DartsPlayer Opponent { get; }

        public int Stake { get; }
        public int Seats { get; }

        /// <summary>Whose turn it is: <see cref="You"/> or <see cref="Them"/>.</summary>
        public int Up { get; private set; }

        public bool YourTurn => Up == You;
        public int Round { get; private set; } = 1;

        /// <summary>The darts of the turn being thrown.</summary>
        public IReadOnlyList<Bed> Turn => _turn;

        public int DartsLeft => DartsATurn - _turn.Count;

        /// <summary>The turn's thrown (or bust): the darts come out, and it's <see cref="NextTurn"/>.</summary>
        public bool TurnOver { get; private set; }

        public bool IsComplete { get; private set; }

        /// <summary>Darts thrown this game.</summary>
        public int Thrown(int seat) => _thrown[seat];

        public bool Started => _thrown[You] > 0;

        /// <summary>A dart by whoever's up.</summary>
        public DartsCall Throw(Bed bed)
        {
            if (IsComplete) throw new InvalidOperationException("The game's over.");
            if (TurnOver) throw new InvalidOperationException("The turn's over: the darts come out first.");
            _turn.Add(bed);
            _thrown[Up]++;
            var call = Score(Up, bed);
            if (call == DartsCall.Won)
            {
                _winner = Up;
                IsComplete = TurnOver = true;
                return call;
            }
            TurnOver = call == DartsCall.Bust || _turn.Count == DartsATurn;
            if (TurnOver && Opponent != null && Up == Seats - 1 && Round >= _maxRounds)
            {
                _winner = Ahead();
                IsComplete = true;
            }
            return call;
        }

        /// <summary>The darts are out: the next player's up.</summary>
        public void NextTurn()
        {
            if (IsComplete) throw new InvalidOperationException("The game's over.");
            if (!TurnOver) throw new InvalidOperationException("There are darts left to throw.");
            _turn.Clear();
            TurnOver = false;
            Up = (Up + 1) % Seats;
            if (Up == You) Round++;
            BeginTurn(Up);
        }

        /// <summary>A finished game with a regular, from your side.</summary>
        public Outcome Result
        {
            get
            {
                if (!IsComplete) throw new InvalidOperationException("The game isn't over.");
                if (Opponent == null) throw new InvalidOperationException("A game on your own isn't won or lost.");
                return _winner == You ? Outcome.Won : _winner == Them ? Outcome.Lost : Outcome.Push;
            }
        }

        /// <summary>What the game settles for you: the stake, won or lost. The board's free.</summary>
        public int Settle() => Opponent == null || Result == Outcome.Push ? 0 : Result == Outcome.Won ? Stake : -Stake;

        /// <summary>Getting up mid-game once you've thrown concedes it, as at the Lanes.</summary>
        public int WalkOut()
        {
            if (IsComplete) throw new InvalidOperationException("The game's over: it settles.");
            return Started ? -Stake : 0;
        }

        protected virtual void BeginTurn(int seat) { }
        protected abstract DartsCall Score(int seat, Bed bed);

        /// <summary>Who's ahead when the rounds run out, or -1 if it's level.</summary>
        protected abstract int Ahead();
    }
}
