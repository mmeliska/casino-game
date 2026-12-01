using NUnit.Framework;
using Starflare.Blackjack;
using UnityEngine;

namespace Starflare.Tests
{
    /// <summary>
    /// The felt and the dealer on screens of every shape: a 9:16 and a tall 19.5:9 phone, an
    /// iPad, each turned both ways. The canvas is 1080 wide in portrait and 1920 in landscape.
    /// Portrait's felt sits at the top over a band of controls and the hands' windows; landscape's lies under a bar.
    /// </summary>
    public sealed class TableLayoutTests
    {
        const float Header = 128;
        /// <summary>Portrait's stacked bar (412 with its margin) and the hands' windows over it.</summary>
        const float Band = 540;
        const float Bar = 138;
        static readonly TableSpots Spots = TableSpots.Template;

        static readonly Vector2[] Portraits = { new Vector2(1080, 1920), new Vector2(1080, 2340), new Vector2(1080, 1440) };
        static readonly Vector2[] Landscapes = { new Vector2(1920, 1080), new Vector2(1920, 886), new Vector2(1920, 1440) };

        static Rect Portrait(Vector2 screen) => TableLayout.Felt(screen, false, Band, screen.y - Header, Spots);
        static Rect Landscape(Vector2 screen) => TableLayout.Felt(screen, true, Bar, screen.y, Spots);

        /// <summary>Screen height of a point on the felt picture, y measured down from its top.</summary>
        static float At(Rect felt, float y) => felt.y + felt.height * (1 - y);

        [Test]
        public void PortraitShowsTheFeltsCentreColumnAcrossTheScreen()
        {
            var felt = Portrait(new Vector2(1080, 2340));
            Assert.That(felt.width * (Spots.ColumnRight - Spots.ColumnLeft), Is.EqualTo(1080).Within(0.5f));
            Assert.That(felt.x + felt.width * Spots.ColumnLeft, Is.EqualTo(0).Within(0.5f));
            Assert.That(felt.yMax, Is.EqualTo(2340 - Header).Within(0.5f), "the felt's top just under the header");
            Assert.That(At(felt, CardsBottom(Spots)), Is.GreaterThanOrEqualTo(Band - 0.5f), "your cards above the windows");
        }

        [Test]
        public void InPortraitAThreeByTwoPictureStandsUnderTheHeaderWhenThereIsRoom()
        {
            float pictureTop = TableLayout.PictureTop(new Vector2(1536, 1024), Spots);
            var screen = new Vector2(1080, 2340);
            var felt = TableLayout.Felt(screen, false, Band, screen.y - Header, Spots, pictureTop);
            Assert.That(felt.y + felt.height * pictureTop, Is.EqualTo(screen.y - Header).Within(0.5f), "its top at the header");
            foreach (var s in Portraits)
                Assert.That(At(TableLayout.Felt(s, false, Band, s.y - Header, Spots, pictureTop), CardsBottom(Spots)),
                    Is.GreaterThanOrEqualTo(Band - 0.5f), $"{s}: your cards above the windows");
        }

        [Test]
        public void LandscapeShowsTheFeltsWholeWidth()
        {
            var felt = Landscape(new Vector2(1920, 1080));
            Assert.That(felt.x, Is.EqualTo(0).Within(0.5f));
            Assert.That(felt.width, Is.EqualTo(1920).Within(0.5f));
            Assert.That(felt.y, Is.LessThanOrEqualTo(0.5f), "down behind the bar to the screen's bottom");
            Assert.That(felt.yMax, Is.GreaterThanOrEqualTo(1080 - 0.5f), "up to the screen's top");
            Assert.That(At(felt, CardsBottom(Spots)), Is.GreaterThanOrEqualTo(Bar - 0.5f), "your cards above the bar");
        }

        [Test]
        public void TheFeltNeverLeavesAGapAtTheSidesOrHidesYourCards()
        {
            foreach (var screen in Portraits)
            {
                var felt = Portrait(screen);
                Assert.That(felt.x, Is.LessThanOrEqualTo(0.5f), $"{screen}: left edge");
                Assert.That(felt.xMax, Is.GreaterThanOrEqualTo(screen.x - 0.5f), $"{screen}: right edge");
                Assert.That(At(felt, CardsBottom(Spots)), Is.GreaterThanOrEqualTo(Band - 0.5f), $"{screen}: cards above the band");
            }
            foreach (var screen in Landscapes)
            {
                var felt = Landscape(screen);
                Assert.That(felt.width, Is.GreaterThanOrEqualTo(screen.x - 0.5f), $"{screen}: full width");
                Assert.That(At(felt, CardsBottom(Spots)), Is.GreaterThanOrEqualTo(Bar - 0.5f), $"{screen}: your cards above the bar");
            }
        }

        [Test]
        public void TheDealerAlwaysHasRoomAboveTheRail()
        {
            foreach (var screen in Portraits)
            {
                float top = screen.y - Header;
                Assert.That(top - TableLayout.Rail(Portrait(screen), Spots),
                    Is.GreaterThanOrEqualTo(TableLayout.MinDealerShare * screen.y - 0.5f), $"{screen}");
            }
        }

        [Test]
        public void TheDealersHeadStaysUnderTheTopAndTheRailCutsThemBetweenChestAndWaist()
        {
            const float poseAspect = 336f / 1086f; // Rosa's poses
            foreach (var screen in Portraits)
                Check(screen, Portrait(screen), screen.y - Header);
            foreach (var screen in Landscapes)
                Check(screen, Landscape(screen), screen.y);

            void Check(Vector2 screen, Rect felt, float top)
            {
                var dealer = TableLayout.Dealer(felt, poseAspect, top, Spots);
                float rail = TableLayout.Rail(felt, Spots);
                float cut = (dealer.yMax - rail) / dealer.height;
                Assert.That(dealer.yMax, Is.LessThanOrEqualTo(top - TableLayout.HeadRoom + 0.5f), $"{screen}: head");
                Assert.That(cut, Is.InRange(Spots.DealerHighestCut - 0.001f, Spots.DealerRailCut + 0.001f), $"{screen}: cut");
                Assert.That(dealer.center.x, Is.EqualTo(screen.x / 2).Within(0.5f), $"{screen}: centred");
            }
        }

        [Test]
        public void ShortOfRoomTheDealerKeepsTheirSizeAndTheRailCutsHigher()
        {
            // A wide phone turned: little room above the rail.
            var screen = new Vector2(2338, 1080);
            var felt = Landscape(screen);
            var dealer = TableLayout.Dealer(felt, 0.3f, screen.y, Spots);
            float shown = screen.y - TableLayout.HeadRoom - TableLayout.Rail(felt, Spots);
            Assert.That(dealer.height, Is.EqualTo(shown / Spots.DealerHighestCut).Within(0.5f).Or.EqualTo(Spots.DealerHeight * felt.height).Within(0.5f));
            Assert.That(dealer.height, Is.GreaterThan(shown / Spots.DealerRailCut), "bigger than cutting them at the waist would allow");
        }

        [Test]
        public void ADealerDrawnForTheTableStandsOnTheRailWithTheirHeadUnderTheTop()
        {
            foreach (var screen in Portraits)
                Check(screen, Portrait(screen), screen.y - Header);
            foreach (var screen in Landscapes)
                Check(screen, Landscape(screen), screen.y);

            void Check(Vector2 screen, Rect felt, float top)
            {
                var dealer = TableLayout.DealerAtTable(felt, 1f, top, Spots);
                float rail = TableLayout.Rail(felt, Spots);
                Assert.That(dealer.y, Is.EqualTo(rail - Spots.TableDealerReach * felt.height).Within(0.5f), $"{screen}: hands just past the rail");
                Assert.That(dealer.yMax, Is.LessThanOrEqualTo(top - TableLayout.HeadRoom + 0.5f), $"{screen}: head");
                Assert.That(dealer.height, Is.LessThanOrEqualTo(Spots.TableDealerHeight * felt.height + 0.5f), $"{screen}: never past the felt's scale");
                Assert.That(dealer.center.x, Is.EqualTo(screen.x / 2).Within(0.5f), $"{screen}: centred");
            }
        }

        [Test]
        public void AThreeByTwoPictureKeepsItsExtraRoomAboveTheFelt()
        {
            Assert.That(TableLayout.PictureTop(new Vector2(1536, 1024), Spots), Is.EqualTo(1024f / 864f).Within(0.001f));
            Assert.That(TableLayout.PictureTop(new Vector2(1920, 1080), Spots), Is.EqualTo(1).Within(0.001f));
            Assert.That(TableLayout.PictureTop(new Vector2(2400, 1000), Spots), Is.EqualTo(1), "a picture wider than the felt still fills it");
        }

        /// <summary>Rosa's table: her hair at the picture's top, her bet in the worn ring.</summary>
        static TableSpots Painted() => new TableSpots
        {
            RailY = 0.585f, DealerCards = new Vector2(0.5f, 0.68f), PlayerCards = new Vector2(0.5f, 0.79f),
            Bet = new Vector2(0.5f, 0.86f), HeadTop = 0.02f,
        };

        [Test]
        public void InPortraitADealerPaintedInNeverHasTheirHeadCutAndYourCardsStayInView()
        {
            var spots = Painted();
            foreach (var screen in Portraits)
                Check(screen, TableLayout.Felt(screen, false, Band, screen.y - Header, spots), Band, screen.y - Header);

            void Check(Vector2 screen, Rect felt, float band, float top)
            {
                Assert.That(At(felt, spots.HeadTop.Value), Is.LessThanOrEqualTo(top + 0.5f), $"{screen}: hair");
                Assert.That(At(felt, CardsBottom(spots)), Is.GreaterThanOrEqualTo(band - 0.5f), $"{screen}: cards");
                Assert.That(felt.center.x, Is.EqualTo(screen.x / 2).Within(0.5f), $"{screen}: centred");
            }
        }

        [Test]
        public void APaintedInTableFillsAPortraitScreenAndShrinksOnlyAsFarAsHerHeadNeeds()
        {
            var spots = Painted();
            foreach (var screen in Portraits)
                Assert.That(TableLayout.Felt(screen, false, Band, screen.y - Header, spots).width, Is.GreaterThanOrEqualTo(screen.x - 0.5f), $"{screen}");
        }

        [Test]
        public void InLandscapeAWidePaintedInTableShowsAllOfHerAcrossTheScreenLosingOnlyItsSides()
        {
            var spots = Painted();
            spots.Aspect = 2.25f;
            spots.DealerCards = new Vector2(0.5f, 0.72f);
            spots.PlayerCards = new Vector2(0.5f, 0.84f);
            foreach (var screen in new[] { new Vector2(1920, 1080), new Vector2(2338, 1080), new Vector2(2400, 1080) })
            {
                var felt = TableLayout.Felt(screen, true, Bar, screen.y, spots);
                Assert.That(felt.width, Is.GreaterThanOrEqualTo(screen.x - 0.5f), $"{screen}: full width");
                Assert.That(felt.center.x, Is.EqualTo(screen.x / 2).Within(0.5f), $"{screen}: centred");
                Assert.That(At(felt, spots.HeadTop.Value), Is.LessThanOrEqualTo(screen.y + 0.5f), $"{screen}: all her hair");
                Assert.That(At(felt, CardsBottom(spots)), Is.GreaterThanOrEqualTo(Bar - 0.5f), $"{screen}: your cards above the bar");
            }
        }

        [Test]
        public void InLandscapeANarrowPaintedInTableLosesTheTopOfHerHairOnAWidePhoneRatherThanNarrow()
        {
            var spots = Painted();
            var wide = TableLayout.Felt(new Vector2(2338, 1080), true, Bar, 1080, spots);
            Assert.That(wide.width, Is.EqualTo(2338).Within(0.5f), "full width");
            Assert.That(At(wide, CardsBottom(spots)), Is.EqualTo(Bar).Within(0.5f), "your cards just above the bar");
            Assert.That(At(wide, 0.2f), Is.LessThan(1080), "her face shows");
        }

        /// <summary>The bottom edge of your cards, as a fraction of the picture down from its top.</summary>
        static float CardsBottom(TableSpots spots) => TableLayout.CardsBottom(spots);

        [Test]
        public void EverythingYouPlayWithFitsInThePortraitColumn()
        {
            float left = Spots.ColumnLeft, right = Spots.ColumnRight;
            foreach (float x in new[] { Spots.DealerCards.x, Spots.Bet.x,
                         Spots.PlayerCards.x - Spots.SplitOffset, Spots.PlayerCards.x + Spots.SplitOffset })
                Assert.That(x, Is.InRange(left + 0.05f, right - 0.05f));
            Assert.That(Spots.Bet.x - Spots.BetRadius / Spots.Aspect, Is.GreaterThan(left));
            Assert.That(Spots.DealerCards.y, Is.GreaterThan(Spots.RailY), "the dealer's cards are on the felt");
        }
    }
}
