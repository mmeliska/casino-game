namespace Starflare.Blackjack
{
    /// <summary>
    /// Which of a dealer's table poses shows, from what the table knows: never the story
    /// (Mike, 2026-11-30). A pose that isn't drawn falls back to <see cref="Watching"/>.
    /// </summary>
    public enum DealerMood
    {
        /// <summary>Calm, watching you: while you bet.</summary>
        Watching,

        /// <summary>Eyes down on the cards: while a hand is played.</summary>
        Reading,

        /// <summary>A hand turned palm-up, explaining: while a teacher coaches over the table.</summary>
        Teaching,

        /// <summary>The faintest approving look: after you win a hand.</summary>
        Pleased,
    }

    public static class DealerMoods
    {
        /// <param name="coached">A teacher is talking or pointing at a control.</param>
        /// <param name="betting">Between hands.</param>
        /// <param name="lastNet">The hand just settled, or null before the first.</param>
        public static DealerMood For(bool coached, bool betting, int? lastNet) =>
            coached ? DealerMood.Teaching
            : !betting ? DealerMood.Reading
            : lastNet > 0 ? DealerMood.Pleased
            : DealerMood.Watching;
    }
}
