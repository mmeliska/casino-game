namespace Starflare.Cards.View
{
    /// <summary>
    /// A hand's cards in a row across the felt, centred on the hand's spot: side by side while
    /// there are three or fewer, then overlapping, each showing its corner, so the row stays
    /// about three cards wide however many are dealt; narrower still when it must leave room for
    /// another hand beside it. Widths are fractions of the picture's width.
    /// </summary>
    public static class HandFan
    {
        /// <summary>From one card's centre to the next's while they lie side by side, in card widths: a small gap.</summary>
        public const float Apart = 1.06f;

        /// <summary>From the first card's centre to the last's once they overlap, in card widths.</summary>
        public const float Fanned = 2.2f;

        /// <summary>The least of each card that stays showing when the row's squeezed, in card widths: its corner.</summary>
        public const float Corner = 0.24f;

        /// <summary>The centres of a row of <paramref name="count"/> cards, no wider overall than <paramref name="widest"/>.</summary>
        public static float[] Lay(int count, float centre, float cardWidth, float widest, out float right)
        {
            var xs = new float[count];
            if (count == 0)
            {
                right = centre;
                return xs;
            }
            float step = count <= 3 ? cardWidth * Apart : cardWidth * Fanned / (count - 1);
            if (count > 1 && (count - 1) * step + cardWidth > widest)
                step = System.Math.Max(cardWidth * Corner, (widest - cardWidth) / (count - 1));
            float first = centre - (count - 1) * step / 2;
            for (int i = 0; i < count; i++) xs[i] = first + i * step;
            right = xs[count - 1] + cardWidth / 2;
            return xs;
        }
    }
}
