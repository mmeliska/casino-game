namespace Starflare.Regulars
{
    /// <summary>A regular over by you between games, naming a stake: "Game for ten?"</summary>
    public sealed class Offer<T> where T : class, IRegular
    {
        public readonly T Regular;
        public readonly int Stake;

        public Offer(T regular, int stake)
        {
            Regular = regular;
            Stake = stake;
        }
    }
}
