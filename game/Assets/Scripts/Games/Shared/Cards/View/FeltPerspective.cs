using UnityEngine;

namespace Starflare.Cards.View
{
    /// <summary>
    /// How a table's felt lies in its picture, so a card dealt onto it lies flat in the same
    /// perspective as the painted felt: smaller and flatter further off, its far edge a touch
    /// narrower than its near one. Picture points are fractions of the picture (x from its left,
    /// y down from its top), as a table's spots are measured.
    ///
    /// It is a camera one unit above the felt, looking level, the horizon at
    /// <see cref="Horizon"/>: a felt point at distance Z shows at y = horizon + focal / Z. Two
    /// rows with their card sizes fix the horizon, and how squashed a ring looks on the painted
    /// felt fixes the focal length (<see cref="Fit"/>). The real perspective of a painted table
    /// squashes a card too flat to read, so <see cref="Horizontal"/> and <see cref="Vertical"/>
    /// say how much of it to apply, from none (a card facing you, only sized for its distance)
    /// to all, and no card is squashed past <see cref="MinSquash"/>.
    /// </summary>
    public sealed class FeltPerspective
    {
        /// <summary>The nearest a felt point may be to the horizon, so a spot drawn above it still lands somewhere.</summary>
        const float Closest = 0.02f;

        /// <summary>The picture's width over its height.</summary>
        public float Aspect { get; }

        /// <summary>The horizon's height in the picture, down from its top; above the picture (negative) for a gentle tilt.</summary>
        public float Horizon { get; }

        /// <summary>The focal length, in picture heights.</summary>
        public float Focal { get; }

        /// <summary>Where lines running straight away from you meet, across the picture.</summary>
        public float VanishX { get; }

        /// <summary>How much of the far edge's narrowing to apply, 0 to 1.</summary>
        public float Horizontal { get; }

        /// <summary>How much of the felt's squash to apply, 0 to 1.</summary>
        public float Vertical { get; }

        /// <summary>The flattest a card may look: its height over its height facing you.</summary>
        public float MinSquash { get; }

        /// <summary>A card's width on the felt, in the felt's own units.</summary>
        public float CardWidth { get; }

        public FeltPerspective(float aspect, float horizon, float focal, float vanishX, float cardWidth,
            float horizontal = 1, float vertical = 1, float minSquash = 0)
        {
            Aspect = aspect;
            Horizon = horizon;
            Focal = Mathf.Max(0.01f, focal);
            VanishX = vanishX;
            CardWidth = cardWidth;
            Horizontal = Mathf.Clamp01(horizontal);
            Vertical = Mathf.Clamp01(vertical);
            MinSquash = Mathf.Clamp01(minSquash);
        }

        /// <summary>
        /// The felt of a picture, from where two rows of cards sit and how tall a card is on each
        /// (as fractions of the picture's height, facing you), and how a ring painted on the felt
        /// at <paramref name="ringY"/> is squashed (its height over its width, measured on the
        /// picture). Equal card heights on the two rows give a felt with almost no depth.
        /// </summary>
        public static FeltPerspective Fit(float aspect, float farY, float farCardHeight, float nearY, float nearCardHeight,
            float ringY, float ringSquash, float horizontal, float vertical, float minSquash, float vanishX = 0.5f)
        {
            // A card's size is in proportion to its distance below the horizon.
            float horizon = nearCardHeight - farCardHeight > 0.0001f
                ? (nearCardHeight * farY - farCardHeight * nearY) / (nearCardHeight - farCardHeight)
                : nearY - 1000;
            // A ring at distance Z looks 1/Z as tall as it is wide, and Z = focal / (y - horizon).
            float focal = (ringY - horizon) / Mathf.Max(0.01f, ringSquash);
            // The card's width in felt units: its width on the picture at the near row, over that row's scale.
            float cardWidth = nearCardHeight * CardDeck.Aspect / Mathf.Max(Closest, nearY - horizon);
            return new FeltPerspective(aspect, horizon, focal, vanishX, cardWidth, horizontal, vertical, minSquash);
        }

        /// <summary>A picture point on the felt, in the felt's units: x across, y up, z away from you.</summary>
        public Vector3 ToFelt(Vector2 spot)
        {
            float z = Focal / Mathf.Max(Closest, spot.y - Horizon);
            return new Vector3((spot.x - VanishX) * Aspect * z / Focal, 0, z);
        }

        /// <summary>Where a point over the felt shows in the picture, in full perspective.</summary>
        public Vector2 ToPicture(Vector3 felt)
        {
            float z = Mathf.Max(0.0001f, felt.z);
            return new Vector2(VanishX + Focal * felt.x / z / Aspect, Horizon + Focal * (1 - felt.y) / z);
        }

        /// <summary>How big one felt unit looks at this spot, facing you, in picture heights.</summary>
        public float Scale(Vector2 spot) => Mathf.Max(Closest, spot.y - Horizon);

        /// <summary>A card's width at this spot, facing you, as a fraction of the picture's width.</summary>
        public float CardWidthAt(float y) => CardWidth * Mathf.Max(Closest, y - Horizon) / Aspect;

        /// <summary>How squashed a card lying here looks in full perspective: its height over its height facing you.</summary>
        public float FeltSquash(Vector2 spot) => Scale(spot) / Focal;

        /// <summary>How squashed a card lying here is drawn: the felt's squash, as much as <see cref="Vertical"/> takes, never past <see cref="MinSquash"/>.</summary>
        public float Squash(Vector2 spot) => Mathf.Max(MinSquash, 1 - Vertical * (1 - FeltSquash(spot)));

        /// <summary>The share of the felt's squash that leaves a card lying here at <see cref="Squash"/>.</summary>
        public float VerticalAt(Vector3 centre)
        {
            float squash = FeltSquash(ToPicture(centre));
            if (squash >= 1) return Vertical;
            return Mathf.Min(Vertical, (1 - MinSquash) / (1 - squash));
        }

        /// <summary>
        /// Where a point of a card centred on <paramref name="centre"/> (a felt point) is drawn:
        /// between the card facing you, sized for its distance, and the card in full perspective,
        /// by <see cref="Horizontal"/> across and <paramref name="vertical"/> (<see cref="VerticalAt"/>) up and down.
        /// </summary>
        public Vector2 Place(Vector3 point, Vector3 centre, float vertical)
        {
            var c = ToPicture(new Vector3(centre.x, 0, centre.z));
            float k = Focal / Mathf.Max(0.0001f, centre.z);
            // Facing you: across is across, away from you is up the picture, and so is up off the felt.
            var flat = new Vector2(c.x + k * (point.x - centre.x) / Aspect, c.y - k * (point.z - centre.z) - k * point.y);
            var full = ToPicture(point);
            return new Vector2(flat.x + (full.x - flat.x) * Horizontal, flat.y + (full.y - flat.y) * vertical);
        }

        /// <summary>The spot a share of the way from one to another, measured across the felt rather than the picture.</summary>
        public Vector2 Lerp(Vector2 from, Vector2 to, float t)
        {
            var a = ToFelt(from);
            var b = ToFelt(to);
            var p = ToPicture(Vector3.LerpUnclamped(a, b, t));
            return new Vector2(p.x, p.y);
        }
    }
}
