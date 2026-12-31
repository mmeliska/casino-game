using System;
using System.Collections.Generic;
using Starflare.Regulars;

namespace Starflare.Darts
{
    /// <summary>
    /// The numbers behind Kasia's board: how your hand sways, how the ring pulses, and what the
    /// regulars bet. All proposed (Claude, 2026-12-31), to tune in playtests; the debug panel
    /// changes the throw's while you play.
    /// </summary>
    [Serializable]
    public sealed class DartsRules : IChallengeTerms
    {
        /// <summary>How far your hand sways as you bring the dart up, and at its steadiest, in millimetres on the board.</summary>
        public double LooseSway = 26, SteadySway = 8;

        /// <summary>Seconds to steady, how long you've held it when your arm starts to tire, and seconds from there to as loose as you began.</summary>
        public double SettleSeconds = 1.0, TiresAfter = 2.4, TireSeconds = 2.5;

        /// <summary>The ring's pulse, there and back, in seconds.</summary>
        public double PulseSeconds = 1.5;

        /// <summary>How far above your aim the hardest throw lands, and below it the softest, in millimetres.</summary>
        public double PowerLift = 42;

        /// <summary>A touch shorter than this isn't a throw, so a stray tap never costs a dart.</summary>
        public double ShortestHold = 0.25;

        /// <summary>A game with someone else stops after this many rounds each, and whoever's ahead has it.</summary>
        public int MaxRounds = 20;

        public int[] Stakes = { 5, 10, 20 };
        public int ChallengeOdds = 4;
        public int StraightLossesToQuit = 3;

        IReadOnlyList<int> IChallengeTerms.Stakes => Stakes;
        int IChallengeTerms.ChallengeOdds => ChallengeOdds;
        int IChallengeTerms.StraightLossesToQuit => StraightLossesToQuit;
    }
}
