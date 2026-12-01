using Starflare.Cards.View;
using UnityEngine;

namespace Starflare.Blackjack
{
    /// <summary>
    /// Where things sit on a blackjack felt, as fractions of the felt picture: x from its left
    /// edge, y down from its top, as you'd measure them on the image. Every felt is drawn to one
    /// template (docs "Table felts", and <c>tools/table_template.py</c>, which draws the guide from
    /// these same numbers), so felts swap without moving a card; a felt drawn a little off can
    /// carry its own copy with a spot nudged.
    /// </summary>
    public sealed class TableSpots
    {
        /// <summary>The felt picture's shape: 16:9, like the wide plates.</summary>
        public float Aspect { get; set; } = 16f / 9f;

        /// <summary>The far rail's top edge. Above it the picture is clear, so the dealer and the room show through.</summary>
        public float RailY { get; set; } = 0.5f;

        /// <summary>The centre of the dealer's cards, just in front of the far rail.</summary>
        public Vector2 DealerCards { get; set; } = new Vector2(0.5f, 0.575f);

        /// <summary>The centre of the printed arc, where the table's rules are lettered.</summary>
        public Vector2 Print { get; set; } = new Vector2(0.5f, 0.655f);

        /// <summary>The centre of your cards.</summary>
        public Vector2 PlayerCards { get; set; } = new Vector2(0.5f, 0.765f);

        /// <summary>
        /// The betting circle's centre: just below your cards, clear of the bar of controls along
        /// the bottom of a landscape screen (Mike, 2026-11-30).
        /// </summary>
        public Vector2 Bet { get; set; } = new Vector2(0.5f, 0.87f);

        /// <summary>The betting circle's radius, as a fraction of the picture's height.</summary>
        public float BetRadius { get; set; } = 0.048f;

        /// <summary>
        /// A card's height facing you, as a fraction of the picture's height: the dealer's, further
        /// off, a little smaller. The two set how fast the felt recedes; lying on it, a card is
        /// also squashed (<see cref="Tilt"/>).
        /// </summary>
        public float DealerCardHeight { get; set; } = 0.1f;

        public float PlayerCardHeight { get; set; } = 0.12f;

        /// <summary>
        /// The least distance from the picture's left edge, as a fraction of its width, at which a
        /// hand's total sits beside its cards; null to sit just right of them. Keeps the totals
        /// clear of a dealer's hand painted on the felt (Rosa's, Mike, 2026-12-01). Not after a split,
        /// when each hand's total sits by its own cards.
        /// </summary>
        public float? TotalsFrom { get; set; }

        /// <summary>After a split, each hand's centre sits this far either side of <see cref="PlayerCards"/>, as a fraction of the width.</summary>
        public float SplitOffset { get; set; } = 0.085f;

        /// <summary>
        /// The column a portrait screen shows, as fractions of the width. Everything you play with
        /// sits inside it; the shoe and the discard tray outside it are cut off in portrait.
        /// </summary>
        public float ColumnLeft { get; set; } = 0.3f;

        public float ColumnRight { get; set; } = 0.7f;

        /// <summary>How far down the dealer's pose the rail cuts it, as a fraction of the pose's height: just above the waist.</summary>
        public float DealerRailCut { get; set; } = 0.42f;

        /// <summary>
        /// The highest the rail may cut the dealer when the screen's short of room, as a fraction of
        /// the pose's height: mid-chest, head and shoulders still clear.
        /// </summary>
        public float DealerHighestCut { get; set; } = 0.33f;

        /// <summary>
        /// The dealer's full height, as a fraction of the felt picture's height: their shoulders
        /// about a fifth of the far rail's width, as someone standing at the table.
        /// </summary>
        public float DealerHeight { get; set; } = 1.4f;

        /// <summary>
        /// A table pose's height (<see cref="BlackjackLook.DealerAtTable"/>), as a fraction of the
        /// felt picture's height: head near the top of the room, as in the reference.
        /// </summary>
        public float TableDealerHeight { get; set; } = 0.46f;

        /// <summary>How far a table pose's hands reach past the far rail onto the felt, as a fraction of the picture's height.</summary>
        public float TableDealerReach { get; set; } = 0.02f;

        /// <summary>
        /// The top of the dealer's hair when they're painted into the picture (Rosa's table), as
        /// a fraction of the picture's height down from its top; null when the dealer stands in
        /// separately. The screen never cuts it off: the table shrinks first, its sides fading to
        /// dark on a wide phone (Mike, 2026-11-30).
        /// </summary>
        public float? HeadTop { get; set; }

        /// <summary>Where the dealer's shoe stands, which cards slide out of: just in front of the far rail, outside the portrait column.</summary>
        public Vector2 Shoe { get; set; } = new Vector2(0.8f, 0.53f);

        /// <summary>How a card lies as it leaves the shoe, in degrees clockwise.</summary>
        public float ShoeTurn { get; set; } = -24;

        /// <summary>Where the discard tray stands, which the last round's cards are swept into.</summary>
        public Vector2 Tray { get; set; } = new Vector2(0.2f, 0.53f);

        /// <summary>
        /// How flat a ring on the felt looks at the betting circle: its height over its width,
        /// measured on the picture. With the two rows' card heights it fixes the felt's
        /// perspective (<see cref="FeltPerspective.Fit"/>), so the cards lie in it.
        /// </summary>
        public float FeltSquash { get; set; } = 0.5f;

        /// <summary>How much of the felt's narrowing a card's far edge takes, 0 (none) to 1 (all of it).</summary>
        public float Keystone { get; set; } = 1;

        /// <summary>
        /// How much of the felt's squash a card takes, 0 (it faces you) to 1 (as flat as the
        /// painted felt, too flat to read on a phone). Between, it lies on the felt and reads.
        /// </summary>
        public float Tilt { get; set; } = 0.6f;

        /// <summary>The flattest a card is ever drawn, its height over its height facing you, so its corner stays readable.</summary>
        public float MinCardSquash { get; set; } = 0.6f;

        /// <summary>The felt's perspective for these spots, which every card dealt on it is drawn in.</summary>
        public FeltPerspective Perspective() => FeltPerspective.Fit(Aspect, DealerCards.y, DealerCardHeight,
            PlayerCards.y, PlayerCardHeight, Bet.y, FeltSquash, Keystone, Tilt, MinCardSquash, DealerCards.x);

        /// <summary>The one template every felt is drawn to.</summary>
        public static TableSpots Template => new TableSpots();
    }
}
