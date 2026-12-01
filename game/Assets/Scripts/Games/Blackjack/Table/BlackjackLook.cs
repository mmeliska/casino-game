using Starflare.Cards.View;
using UnityEngine;

namespace Starflare.Blackjack
{
    /// <summary>
    /// How a blackjack table looks, handed in by its venue: the table's picture (the room and the
    /// table together, from your seat, drawn to <see cref="TableSpots"/>) and the dealer, who
    /// stands in it cut off at the far rail, or is painted into it (Mike, 2026-11-30). Until a table has its
    /// picture it shows the place's plate behind a plain felt in <see cref="FeltColour"/>; no
    /// dealer is an empty rail.
    /// </summary>
    public sealed class BlackjackLook
    {
        /// <summary>The table's picture: the room and the table from the seat, one picture so the light and perspective agree.</summary>
        public Sprite Scene { get; set; }

        /// <summary>
        /// A table with its dealer painted in (Rosa's) has the picture again for each of her other
        /// expressions (<see cref="DealerMood"/>), the room the same and only she changes
        /// (tools/import_tables.py); any missing shows <see cref="Scene"/>. Such a table has no
        /// separate dealer (Mike, 2026-11-30).
        /// </summary>
        public Sprite SceneReading { get; set; }

        public Sprite SceneTeaching { get; set; }

        public Sprite ScenePleased { get; set; }

        /// <summary>The table's picture for this moment, or <see cref="Scene"/> if that expression isn't drawn.</summary>
        public Sprite SceneFor(DealerMood mood) => Pick(mood, SceneReading, SceneTeaching, ScenePleased) ?? Scene;

        /// <summary>The place's plate, shown only while the table has no picture of its own.</summary>
        public Sprite Room { get; set; }

        /// <summary>Where a portrait screen centres on a wide room plate (Art.Focus).</summary>
        public float RoomFocus { get; set; } = 0.5f;

        /// <summary>A full-length scene pose, standing behind the far rail and cut off along it: the stand-in until <see cref="DealerAtTable"/> is drawn.</summary>
        public Sprite Dealer { get; set; }

        /// <summary>
        /// The dealer drawn for the table: from the waist up, leaning in, hands resting on the
        /// table's edge along the picture's bottom edge, which stands on the far rail. Bigger and
        /// closer than a scene pose, as in the reference (Mike, 2026-11-30).
        /// </summary>
        public Sprite DealerAtTable { get; set; }

        /// <summary>The table pose's other expressions (<see cref="DealerMood"/>), drawn on the same sheet so they share a canvas; any missing shows <see cref="DealerAtTable"/>.</summary>
        public Sprite DealerReading { get; set; }

        public Sprite DealerTeaching { get; set; }

        public Sprite DealerPleased { get; set; }

        /// <summary>The table pose for this moment, or the watching one if that expression isn't drawn.</summary>
        public Sprite DealerFor(DealerMood mood) => Pick(mood, DealerReading, DealerTeaching, DealerPleased) ?? DealerAtTable;

        /// <summary>The picture drawn for a mood, or null (also for a sprite Unity has destroyed).</summary>
        static Sprite Pick(DealerMood mood, Sprite reading, Sprite teaching, Sprite pleased)
        {
            var picked = mood switch
            {
                DealerMood.Reading => reading,
                DealerMood.Teaching => teaching,
                DealerMood.Pleased => pleased,
                _ => null,
            };
            return picked != null ? picked : null;
        }

        /// <summary>The plain felt drawn while a table has no picture yet.</summary>
        public Color FeltColour { get; set; } = new Color(0.05f, 0.33f, 0.2f);

        /// <summary>The felt's printing: the rules lettered along the arc, and the plain felt's betting circle.</summary>
        public Color PrintColour { get; set; } = new Color(0.86f, 0.72f, 0.4f, 0.8f);

        /// <summary>
        /// Whether the rules are lettered on the felt. A casino's felt is printed; a home game's
        /// (Rosa's card table) isn't.
        /// </summary>
        public bool Printed { get; set; } = true;

        /// <summary>The deck's artwork (tools/make_deck.py), from the venue; with none the cards are blank.</summary>
        public Texture Deck { get; set; }

        /// <summary>The room's light on the cards and the shadows they cast on this felt.</summary>
        public CardLighting CardLight { get; set; } = CardLighting.Neutral;

        public TableSpots Spots { get; set; } = TableSpots.Template;

        /// <summary>The plain look: no pictures, green felt, printed.</summary>
        public static BlackjackLook Plain => new BlackjackLook();
    }
}
