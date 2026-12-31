namespace Starflare.Regulars
{
    /// <summary>
    /// Someone you can meet at a venue's game night after night, who may come over with a bet: a
    /// bowler on the next lane, a darts player at Kasia's board. How they play is their game's.
    /// </summary>
    public interface IRegular
    {
        string Name { get; }

        /// <summary>The face's id, for the venue's art; the rules never load it.</summary>
        string Face { get; }

        /// <summary>Where they start in the game's stakes, 0 for the smallest: the better they play, the more they name.</summary>
        int StakeStep { get; }
    }
}
