namespace Starflare.Bowling
{
    /// <summary>
    /// The lane's controls by the id a scene's "# point:" tag names them by, so Juan can point at
    /// each one through his first frame with you.
    /// </summary>
    public static class BowlingControls
    {
        /// <summary>The ball on the approach, dragged along the foul line.</summary>
        public const string Stand = "stand";
        public const string StandLeft = "stand_left";
        public const string StandRight = "stand_right";

        /// <summary>The ball in your hand, if you have more than one: a tap switches to the next.</summary>
        public const string Ball = "ball";

        /// <summary>The aim meter: a tap starts the sweep over the arrows, the next stops it.</summary>
        public const string Aim = "aim";
        public const string Hook = "hook";
        public const string Speed = "speed";

        public const string TakeGame = "take_game";
        public const string WaveOff = "wave_off";

        /// <summary>After a challenge: his word read, back to your own lane.</summary>
        public const string Continue = "continue";

        /// <summary>Between games: another game.</summary>
        public const string Bowl = "bowl";

        /// <summary>As you step up to throw: ask the venue's teacher (Juan) for advice.</summary>
        public const string Advice = "advice";

        /// <summary>Leave: works any time in Juan's frame, even while he's talking.</summary>
        public const string GetUp = Starflare.Ui.Coaching.Leave;

        public static readonly string[] All = { Stand, StandLeft, StandRight, Ball, Aim, Hook, Speed, TakeGame, WaveOff, Continue, Bowl, Advice, GetUp };
    }
}
