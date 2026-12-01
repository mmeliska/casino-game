using UnityEngine;

namespace Starflare.Cards.View
{
    /// <summary>
    /// A card a game wants on its felt: which card, which side up, and where. The game names each
    /// slot by its place in the round ("d1", the dealer's second card), so the
    /// <see cref="CardLayer"/> can tell a card that stays from one that's new or has moved.
    /// </summary>
    public readonly struct CardSlot
    {
        public readonly string Key;
        public readonly Card Card;
        public readonly bool FaceUp;

        /// <summary>The picture point under the card's centre.</summary>
        public readonly Vector2 Spot;

        /// <summary>How it's turned on the felt, in degrees clockwise.</summary>
        public readonly float Turn;

        public CardSlot(string key, Card card, bool faceUp, Vector2 spot, float turn = 0)
        {
            Key = key;
            Card = card;
            FaceUp = faceUp;
            Spot = spot;
            Turn = turn;
        }
    }
}
