using NUnit.Framework;
using Starflare.Blackjack;
using UnityEngine;

namespace Starflare.Tests
{
    /// <summary>
    /// The felt and the dealer on screens of every shape: a 9:16 and a tall 19.5:9 phone, an
    /// iPad, each turned both ways. The canvas is 1080 wide in portrait and 1920 in landscape.
    /// </summary>
    public sealed class TableLayoutTests
    {
        const float Header = 128;
        const float Band = 560;
        static readonly TableSpots Spots = TableSpots.Template;

        static readonly Vector2[] Portraits = { new Vector2(1080, 1920), new Vector2(1080, 2340), new Vector2(1080, 1440) };
        static readonly Vector2[] Landscapes = { new Vector2(1920, 1080), new Vector2(1920, 886), new Vector2(1920, 1440) };

        static Rect Portrait(Vector2 screen) => TableLayout.Felt(screen, false, Band, screen.y - Header, Spots);
        static Rect Landscape(Vector2 screen) => TableLayout.Felt(screen, true, 0, screen.y, Spots);

        /// <summary>Screen height of a point on the felt picture, y measured down from its top.</summary>
        static float At(Rect felt, float y) => felt.y + felt.height * (1 - y);

        [Test]
        public void PortraitShowsTheFeltsCentreColumnAcrossTheScreen()
        {
            var felt = Portrait(new Vector2(1080, 1920));
            Assert.That(felt.width * (Spots.ColumnRight - Spots.ColumnLeft), Is.EqualTo(1080).Within(0.5f));
            Assert.That(felt.x + felt.width * Spots.ColumnLeft, Is.EqualTo(0).Within(0.5f));
            Assert.That(felt.y, Is.EqualTo(Band), "the felt stands on the controls band");
        }

        [Test]
        public void LandscapeShowsTheFeltsWholeWidth()
        {
            var felt = Landscape(new Vector2(1920, 1080));
            Assert.That(felt.x, Is.EqualTo(0).Within(0.5f));
            Assert.That(felt.width, Is.EqualTo(1920).Within(0.5f));
            Assert.That(felt.y, Is.EqualTo(0).Within(0.5f));
        }

        [Test]
        public void TheFeltNeverLeavesAGapAtTheSidesOrHidesTheBettingCircle()
        {
            foreach (var screen in Portraits)
            {
                var felt = Portrait(screen);
                Assert.That(felt.x, Is.LessThanOrEqualTo(0.5f), $"{screen}: left edge");
                Assert.That(felt.xMax, Is.GreaterThanOrEqualTo(screen.x - 0.5f), $"{screen}: right edge");
                Assert.That(At(felt, Spots.Bet.y + Spots.BetRadius), Is.GreaterThanOrEqualTo(Band - 0.5f), $"{screen}: circle above the band");
            }
            foreach (var screen in Landscapes)
            {
                var felt = Landscape(screen);
                Assert.That(felt.width, Is.GreaterThanOrEqualTo(screen.x - 0.5f), $"{screen}: full width");
                Assert.That(At(felt, Spots.Bet.y + Spots.BetRadius), Is.GreaterThanOrEqualTo(-0.5f), $"{screen}: circle on screen");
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
            foreach (var screen in Landscapes)
                Assert.That(screen.y - TableLayout.Rail(Landscape(screen), Spots),
                    Is.GreaterThanOrEqualTo(TableLayout.MinDealerShare * screen.y - 0.5f), $"{screen}");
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
            RailY = 0.585f, DealerCards = new Vector2(0.5f, 0.68f), PlayerCards = new Vector2(0.5f, 0.8f),
            Bet = new Vector2(0.5f, 0.92f), HeadTop = 0.02f,
        };

        [Test]
        public void ADealerPaintedInNeverHasTheirHeadCutAndTheBetStaysInView()
        {
            var spots = Painted();
            foreach (var screen in Portraits)
                Check(screen, TableLayout.Felt(screen, false, Band, screen.y - Header, spots), Band, screen.y - Header);
            foreach (var screen in Landscapes)
                Check(screen, TableLayout.Felt(screen, true, 0, screen.y, spots), 0, screen.y);
            var wide = new Vector2(2338, 1080);
            Check(wide, TableLayout.Felt(wide, true, 0, wide.y, spots), 0, wide.y);

            void Check(Vector2 screen, Rect felt, float band, float top)
            {
                Assert.That(At(felt, spots.HeadTop.Value), Is.LessThanOrEqualTo(top + 0.5f), $"{screen}: hair");
                Assert.That(At(felt, spots.Bet.y + spots.BetRadius), Is.GreaterThanOrEqualTo(band - 0.5f), $"{screen}: bet");
                Assert.That(felt.center.x, Is.EqualTo(screen.x / 2).Within(0.5f), $"{screen}: centred");
            }
        }

        [Test]
        public void APaintedInTableStillFillsAScreenItsOwnShapeAndOnlyAWidePhoneShowsDarkSides()
        {
            var spots = Painted();
            Assert.That(TableLayout.Felt(new Vector2(1920, 1080), true, 0, 1080, spots).width, Is.EqualTo(1920).Within(0.5f));
            foreach (var screen in Portraits)
                Assert.That(TableLayout.Felt(screen, false, Band, screen.y - Header, spots).width, Is.GreaterThanOrEqualTo(screen.x - 0.5f), $"{screen}");
            var wide = TableLayout.Felt(new Vector2(2338, 1080), true, 0, 1080, spots);
            Assert.That(wide.width, Is.LessThan(2338), "shrunk to keep her head");
            Assert.That(wide.width, Is.GreaterThan(0.8f * 2338), "but not by much");
        }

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
