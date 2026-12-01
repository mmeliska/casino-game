using UnityEngine;

namespace Starflare.Cards.View
{
    /// <summary>
    /// Where a card is and how it lies, the view state a <see cref="CardView"/> draws from. On a
    /// felt the spot is a picture point (fractions of the picture, y down); flat, the card fills
    /// its own rectangle and the spot is unused.
    /// </summary>
    public struct CardPose
    {
        /// <summary>The picture point under the card's centre.</summary>
        public Vector2 Spot;

        /// <summary>How far it's turned on the felt, in degrees clockwise as you look down on it.</summary>
        public float Turn;

        /// <summary>How high it's lifted off the felt, in card widths.</summary>
        public float Lift;

        /// <summary>Which side is up: 0 the back, 1 the face; in between, it's turning over along its long edge.</summary>
        public float Face;

        /// <summary>Its size, as a share of the deck's card.</summary>
        public float Scale;

        public CardPose(Vector2 spot, float turn, bool faceUp)
        {
            Spot = spot;
            Turn = turn;
            Lift = 0;
            Face = faceUp ? 1 : 0;
            Scale = 1;
        }

        public bool SameAs(CardPose other) =>
            (Spot - other.Spot).sqrMagnitude < 1e-8f && Mathf.Abs(Mathf.DeltaAngle(Turn, other.Turn)) < 0.01f
            && Mathf.Abs(Lift - other.Lift) < 1e-4f && Mathf.Abs(Face - other.Face) < 1e-4f && Mathf.Abs(Scale - other.Scale) < 1e-4f;
    }
}
