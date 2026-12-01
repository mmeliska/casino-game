using UnityEngine;

namespace Starflare.Cards.View
{
    /// <summary>
    /// The deck's artwork: one atlas holding the 52 faces, the back, a blank card (its edge) and a
    /// patch of solid white (its shadows), drawn by <c>tools/make_deck.py</c>, whose layout this
    /// mirrors. Every way of showing a card, flat in a menu or lying on a felt, draws from it, so
    /// a card looks the same everywhere. The art holds no light or shadow of its own; the room's
    /// is added as it's drawn (<see cref="CardLighting"/>).
    /// </summary>
    public sealed class CardDeck
    {
        /// <summary>The atlas's size and grid, in pixels: 8 cells across, each with a card in its middle.</summary>
        public const int AtlasSize = 2048;

        public const int Columns = 8;
        public const int CellWidth = 256;
        public const int CellHeight = 292;
        public const int CardWidth = 190;
        public const int CardHeight = 266;

        /// <summary>A card's width over its height: 2.5 by 3.5, a real card's.</summary>
        public const float Aspect = (float)CardWidth / CardHeight;

        public const int BackCell = 52;
        public const int BlankCell = 53;
        public const int SolidCell = 54;

        public Texture Texture { get; }

        public CardDeck(Texture texture) => Texture = texture;

        /// <summary>Where a face sits in the atlas: suits in the kit's order, two to ace.</summary>
        public static int Index(Card card) => (int)card.Suit * 13 + (int)card.Rank - (int)Rank.Two;

        /// <summary>The card inside cell <paramref name="n"/>, in texture coordinates (0 to 1, from the bottom left).</summary>
        public static Rect Cell(int n)
        {
            int col = n % Columns, row = n / Columns;
            float left = col * CellWidth + (CellWidth - CardWidth) / 2;
            float top = row * CellHeight + (CellHeight - CardHeight) / 2;
            return new Rect(left / AtlasSize, 1 - (top + CardHeight) / AtlasSize, (float)CardWidth / AtlasSize, (float)CardHeight / AtlasSize);
        }

        public static Rect Face(Card card) => Cell(Index(card));

        public static Rect Back => Cell(BackCell);

        public static Rect Blank => Cell(BlankCell);

        /// <summary>A point in the middle of the white patch: what the shadows are drawn with.</summary>
        public static Vector2 Solid => Cell(SolidCell).center;
    }
}
