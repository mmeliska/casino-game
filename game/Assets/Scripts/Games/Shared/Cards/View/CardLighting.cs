using UnityEngine;

namespace Starflare.Cards.View
{
    /// <summary>
    /// The light a room puts on the cards dealt in it, handed in by the venue with its table's
    /// picture: a tint and brightness for the room, a pool of light round the lamp that falls off
    /// towards the felt's edges, and the shadows that hold a card to the felt. Shadows sit close
    /// under the card's edges: a tight contact shadow all round and a softer one cast away from
    /// the lamp. Nothing here is painted into the card's artwork, so one deck serves every room.
    /// </summary>
    public sealed class CardLighting
    {
        /// <summary>The room's colour on the card: white for a neutral light, warm for a lamp.</summary>
        public Color Tint { get; set; } = Color.white;

        /// <summary>How bright the card is under the lamp, 0 to 1.</summary>
        public float Brightness { get; set; } = 1;

        /// <summary>Where the lamp's pool of light is brightest, as a picture point.</summary>
        public Vector2 Pool { get; set; } = new Vector2(0.5f, 0.7f);

        /// <summary>How far the pool reaches before it has fallen off fully, in picture heights.</summary>
        public float PoolRadius { get; set; } = 1;

        /// <summary>How much darker a card is at the pool's edge than under the lamp, 0 to 1.</summary>
        public float Falloff { get; set; }

        /// <summary>
        /// Which way, and how far, the cast shadow falls from the card, in card widths on the felt:
        /// x to the right, y towards you. A card lifted off the felt casts it further and softer.
        /// </summary>
        public Vector2 ShadowOffset { get; set; } = new Vector2(0.02f, 0.05f);

        /// <summary>How soft the cast shadow's edge is, in card widths.</summary>
        public float ShadowSoftness { get; set; } = 0.06f;

        /// <summary>How dark the cast shadow is, 0 to 1.</summary>
        public float ShadowOpacity { get; set; } = 0.4f;

        /// <summary>How dark the contact shadow is right along the card's edge, 0 to 1.</summary>
        public float ContactOpacity { get; set; } = 0.35f;

        /// <summary>How thick the card's edge shows along its near side, in card widths: a touch more than a real card's, to be seen.</summary>
        public float Thickness { get; set; } = 0.014f;

        /// <summary>The colour of the card's edge, under the same light as its face.</summary>
        public Color Edge { get; set; } = new Color(0.62f, 0.58f, 0.52f);

        /// <summary>White light, no falloff: a menu's or a plain felt's.</summary>
        public static CardLighting Neutral => new CardLighting();

        /// <summary>The light on a card at this picture point: the tint and brightness, less the pool's falloff.</summary>
        public Color At(Vector2 spot, float aspect)
        {
            var off = new Vector2((spot.x - Pool.x) * aspect, spot.y - Pool.y);
            float reach = Mathf.Clamp01(off.magnitude / Mathf.Max(0.01f, PoolRadius));
            float light = Brightness * (1 - Falloff * reach * reach);
            return new Color(Tint.r * light, Tint.g * light, Tint.b * light, Tint.a);
        }
    }
}
