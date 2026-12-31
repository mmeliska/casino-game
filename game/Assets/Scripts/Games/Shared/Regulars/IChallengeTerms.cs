using System.Collections.Generic;

namespace Starflare.Regulars
{
    /// <summary>A game's numbers for its regulars' bets, as its own rules hold them (starting values to tune).</summary>
    public interface IChallengeTerms
    {
        /// <summary>What a regular can name for a game, smallest first.</summary>
        IReadOnlyList<int> Stakes { get; }

        /// <summary>About one game in this many, a regular comes over (never twice running).</summary>
        int ChallengeOdds { get; }

        /// <summary>Losses in a row to you before a regular's done for the night.</summary>
        int StraightLossesToQuit { get; }
    }
}
