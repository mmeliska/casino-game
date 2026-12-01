using UnityEngine;

namespace Starflare.Blackjack
{
    /// <summary>
    /// Where the felt and the dealer go on a screen of any shape, in canvas units from its
    /// bottom-left corner. Landscape shows the felt's whole width down to the screen's bottom,
    /// under a bar of controls, with the betting circle just above the bar; portrait shows its
    /// centre column bigger, standing on a band of controls (Mike, 2026-11-30). Either way the
    /// felt drops (cutting off only the near rail, never the betting circle) or shrinks to leave
    /// the dealer room above it, and the dealer is cut by the far rail and kept clear of the
    /// header. Plain arithmetic, so it's tested without a screen.
    /// </summary>
    public static class TableLayout
    {
        /// <summary>The least of the screen's height kept above the far rail for the dealer and the room.</summary>
        public const float MinDealerShare = 0.22f;

        /// <summary>The gap kept between the top of the dealer's head and whatever's above.</summary>
        public const float HeadRoom = 16f;

        /// <remarks>
        /// A picture with the dealer painted in (<see cref="TableSpots.HeadTop"/>) is never cut
        /// above their hair, so on a wide phone it shrinks narrower than the screen.
        /// </remarks>
        /// <param name="screen">The safe area's size.</param>
        /// <param name="band">The height of the controls along the bottom: the band the felt stands on in portrait, the bar it lies under in landscape.</param>
        /// <param name="top">How high the dealer can reach: the screen's top, or the header's bottom.</param>
        public static Rect Felt(Vector2 screen, bool landscape, float band, float top, TableSpots spots)
        {
            if (landscape) return Wide(screen, band, top, spots);
            float column = spots.ColumnRight - spots.ColumnLeft;
            float width = landscape ? screen.x : screen.x / column;
            float height = width / spots.Aspect;

            // Lowest the felt may sit: its near rail cut away up to the betting circle's edge.
            float betEdge = Mathf.Min(1f, spots.Bet.y + spots.BetRadius);
            float railHigh = top - MinDealerShare * screen.y;
            float tallest = (railHigh - band) / Mathf.Max(0.01f, betEdge - spots.RailY);
            // A dealer painted in keeps their whole head on screen, above the betting circle.
            if (spots.HeadTop is float head)
                tallest = Mathf.Min(tallest, (top - band) / Mathf.Max(0.01f, betEdge - head));
            if (height > tallest)
            {
                height = Mathf.Max(0, tallest);
                width = height * spots.Aspect;
            }

            // Portrait stands the felt on the band; landscape fills the screen to its bottom edge.
            float y = landscape ? 0 : band;
            float rail = y + height * (1 - spots.RailY);
            if (rail > railHigh) y -= rail - railHigh;
            if (spots.HeadTop is float hair)
            {
                float headAt = y + height * (1 - hair);
                if (headAt > top) y -= headAt - top;
            }
            // Never so low that the betting circle goes under the controls.
            y = Mathf.Max(y, band - height * (1 - betEdge));

            float centre = landscape ? 0.5f : (spots.ColumnLeft + spots.ColumnRight) / 2;
            float x = screen.x / 2 - width * centre;
            return new Rect(x, y, width, height);
        }

        /// <summary>
        /// Landscape: the picture fills the screen's width and runs down behind the bar of
        /// controls (Mike, 2026-12-01), never so low that your cards go under the bar. A dealer
        /// painted in shows whole, hair to hands: a picture wider than the screen (Rosa's, 2.25:1)
        /// is drawn big enough for that and loses its sides; only on a screen wider than the
        /// picture allows does the top of her hair go. No chips are drawn on the felt, so the
        /// betting circle may go under the bar.
        /// </summary>
        static Rect Wide(Vector2 screen, float band, float top, TableSpots spots)
        {
            float width = screen.x, height = width / spots.Aspect;
            float cardsBottom = Mathf.Min(1f, spots.PlayerCards.y + spots.PlayerCardHeight / 2);
            if (spots.HeadTop is float head)
            {
                float whole = (top - band) / Mathf.Max(0.01f, cardsBottom - head);
                if (whole > height)
                {
                    height = whole;
                    width = height * spots.Aspect;
                }
            }
            float lowest = band - height * (1 - cardsBottom);
            float y = Mathf.Max(lowest, Mathf.Min(top - height, 0));
            return new Rect((screen.x - width) / 2, y, width, height);
        }

        /// <summary>
        /// How tall a table's picture stands over the felt's 16:9, as a multiple of its height: a
        /// 3:2 picture (ChatGPT's) keeps its extra room above, shown on tall screens. Never less
        /// than the felt.
        /// </summary>
        public static float PictureTop(Vector2 pictureSize, TableSpots spots) =>
            pictureSize.x <= 0 ? 1 : Mathf.Max(1, pictureSize.y / pictureSize.x * spots.Aspect);

        /// <summary>
        /// A dealer drawn for the table: standing on the far rail with their hands just past it,
        /// at the felt's scale; shorter if their head would reach past <paramref name="top"/>.
        /// </summary>
        public static Rect DealerAtTable(Rect felt, float poseAspect, float top, TableSpots spots)
        {
            float bottom = Rail(felt, spots) - spots.TableDealerReach * felt.height;
            float height = Mathf.Min(spots.TableDealerHeight * felt.height, Mathf.Max(0, top - HeadRoom - bottom));
            float width = height * poseAspect;
            return new Rect(felt.x + felt.width * spots.DealerCards.x - width / 2, bottom, width, height);
        }

        /// <summary>The far rail's height on screen.</summary>
        public static float Rail(Rect felt, TableSpots spots) => felt.y + felt.height * (1 - spots.RailY);

        /// <summary>
        /// The dealer's pose, standing behind the far rail at the felt's scale. With room, the rail
        /// cuts them just above the waist; with less, they keep their size and the rail cuts them
        /// higher, their head just under <paramref name="top"/>, down to mid-chest; only then do
        /// they shrink. A dealer shrunk to fit looked too small for the table (Mike, 2026-11-30).
        /// </summary>
        /// <param name="poseAspect">The pose picture's width over its height.</param>
        public static Rect Dealer(Rect felt, float poseAspect, float top, TableSpots spots)
        {
            float rail = Rail(felt, spots);
            float height = spots.DealerHeight * felt.height;
            float above = Mathf.Max(0, top - HeadRoom - rail);

            // How far down the pose the rail cuts: the waist if they fit, else higher, to mid-chest.
            float cut = spots.DealerRailCut;
            if (cut * height > above)
            {
                cut = Mathf.Max(spots.DealerHighestCut, above / height);
                if (cut * height > above) height = above / cut;
            }

            float width = height * poseAspect;
            float x = felt.x + felt.width * spots.DealerCards.x - width / 2;
            float y = rail - (1 - cut) * height;
            return new Rect(x, y, width, height);
        }
    }
}
