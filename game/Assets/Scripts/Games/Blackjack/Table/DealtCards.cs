using System;
using System.Collections.Generic;
using Starflare.Cards.View;
using UnityEngine;

namespace Starflare.Blackjack
{
    /// <summary>
    /// A round's cards as they lie on the felt: the dealer's row in front of the dealer, your hand
    /// (or after a split, your hands side by side) nearer you, above the betting circle. Listed in
    /// the order a dealer deals them, yours and theirs in turn for the first two (the hole card
    /// face down until it's turned), then each hit as it comes, then the dealer's draws, so the
    /// <see cref="CardLayer"/> deals them one after another.
    /// </summary>
    public static class DealtCards
    {
        /// <summary>The room a hand's total takes beside its cards, with a gap, as a fraction of the picture's width.</summary>
        public const float TotalRoom = 0.083f;

        /// <param name="widthAt">A card's width at a height on the felt, as a fraction of the picture's width.</param>
        /// <param name="handRights">Filled with the right edge of each of your hands, for its total.</param>
        /// <param name="dealerRight">The right edge of the dealer's row.</param>
        public static List<CardSlot> Lay(BlackjackRound round, TableSpots spots, Func<float, float> widthAt,
            List<float> handRights, out float dealerRight)
        {
            var slots = new List<CardSlot>();
            handRights.Clear();
            dealerRight = spots.DealerCards.x;
            if (round == null) return slots;

            var dealer = round.Dealer.Cards;
            float dealerWidth = widthAt(spots.DealerCards.y);
            var dealerXs = HandFan.Lay(dealer.Count, spots.DealerCards.x, dealerWidth, float.MaxValue, out dealerRight);
            CardSlot Dealer(int i) => new CardSlot("d" + i, dealer[i], i == 0 || round.DealerHoleRevealed,
                new Vector2(dealerXs[i], spots.DealerCards.y));

            int hands = round.Hands.Count;
            float playerWidth = widthAt(spots.PlayerCards.y);
            // Split hands share the row, squeezed to fit their spots; a hand that can't squeeze
            // further (every corner still showing) pushes the next along, so no hand or total
            // lies on another. The group stays centred on your spot.
            float widest = hands > 1 ? 2 * spots.SplitOffset - TotalRoom : float.MaxValue;
            var spans = new float[hands];
            var centres = new float[hands];
            for (int h = 0; h < hands; h++)
            {
                var fan = HandFan.Lay(round.Hands[h].Cards.Count, 0, playerWidth, widest, out float edge);
                spans[h] = fan.Length == 0 ? 0 : 2 * edge;
                centres[h] = h == 0 ? 0 : centres[h - 1] + Mathf.Max(2 * spots.SplitOffset, spans[h - 1] / 2 + TotalRoom + spans[h] / 2);
            }
            float shift = spots.PlayerCards.x - (centres[0] + centres[hands - 1]) / 2;

            var rows = new List<CardSlot>[hands];
            for (int h = 0; h < hands; h++)
            {
                var cards = round.Hands[h].Cards;
                float centre = centres[h] + shift;
                var xs = HandFan.Lay(cards.Count, centre, playerWidth, widest, out float right);
                handRights.Add(right);
                rows[h] = new List<CardSlot>();
                for (int i = 0; i < cards.Count; i++)
                    rows[h].Add(new CardSlot($"h{h}.{i}", cards[i], true, new Vector2(xs[i], spots.PlayerCards.y)));
            }

            // Yours, theirs, yours, theirs; then the rest of your first hand, your other hands, the dealer's draws.
            var first = rows.Length > 0 ? rows[0] : new List<CardSlot>();
            for (int i = 0; i < 2; i++)
            {
                if (i < first.Count) slots.Add(first[i]);
                if (i < dealer.Count) slots.Add(Dealer(i));
            }
            for (int i = 2; i < first.Count; i++) slots.Add(first[i]);
            for (int h = 1; h < hands; h++) slots.AddRange(rows[h]);
            for (int i = 2; i < dealer.Count; i++) slots.Add(Dealer(i));
            return slots;
        }
    }
}
