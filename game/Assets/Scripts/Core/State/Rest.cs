using System;

namespace Starflare.State
{
    /// <summary>
    /// Sleep and staying up too long (time-and-day-slots §6, §7): every number in one place, to tune
    /// through playtests (Mike, 2026-12-13); the debug panel changes them while you play. Not saved:
    /// they're the build's numbers, not the player's, like <see cref="ClockPace"/>.
    ///
    /// Your room asks how long you sleep (<see cref="SleepChoices"/>), and the hours slept buy back
    /// hours awake (Mike, 2026-12-14): a real sleep, <see cref="FullSleepFrom"/> hours or more, takes
    /// <see cref="FullSleepRate"/> hours off for each hour slept; a nap takes <see cref="NapRate"/>.
    /// From <see cref="TiredAt"/> hours awake the tired mark shows by the clock and people remark on
    /// it. Tiredness never touches the cards, the dice or the odds.
    /// </summary>
    public sealed class Rest
    {
        public const int DefaultFullSleepFrom = 6;
        public const int DefaultFullSleepRate = 2;
        public const int DefaultNapRate = 1;
        public const int DefaultTiredAt = 18;
        public const int DefaultExhaustedAt = 24;

        /// <summary>How long the room offers to sleep, in hours (Mike, 2026-12-14).</summary>
        public int[] SleepChoices = { 1, 2, 4, 6, 8 };

        /// <summary>Hours of sleep that count as a real sleep rather than a nap.</summary>
        public int FullSleepFrom = DefaultFullSleepFrom;

        /// <summary>Hours awake each hour of a real sleep takes off: 8 hours clears 16.</summary>
        public int FullSleepRate = DefaultFullSleepRate;

        /// <summary>Hours awake each hour of a nap takes off.</summary>
        public int NapRate = DefaultNapRate;

        /// <summary>Hours awake when the tired mark shows.</summary>
        public int TiredAt = DefaultTiredAt;

        /// <summary>Hours awake when you're exhausted: where the heavier costs start (step 7's scenes).</summary>
        public int ExhaustedAt = DefaultExhaustedAt;

        /// <summary>Minutes awake that <paramref name="hours"/> of sleep take off.</summary>
        public int MinutesRested(int hours)
        {
            if (hours < 0) throw new ArgumentOutOfRangeException(nameof(hours));
            return hours * (hours >= FullSleepFrom ? FullSleepRate : NapRate) * 60;
        }
    }
}
