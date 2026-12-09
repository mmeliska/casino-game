using NUnit.Framework;
using Starflare.Ui;
using Rect = UnityEngine.Rect;
using Vector2 = UnityEngine.Vector2;

namespace Starflare.Tests
{
    /// <summary>A machine's picture with its window (the slots' reels, video poker's screen), placed on a screen.</summary>
    public class CabinetArtTests
    {
        [Test]
        public void ACabinetsWindow_ReadsFromTheImportersMeasurement()
        {
            Assert.That(CabinetArt.TryParse("{\"x\":0.21,\"y\":0.18,\"width\":0.58,\"height\":0.42}", out var window, out bool full), Is.True);
            Assert.That(window.x, Is.EqualTo(0.21f).Within(1e-5));
            Assert.That(window.y, Is.EqualTo(0.18f).Within(1e-5));
            Assert.That(window.width, Is.EqualTo(0.58f).Within(1e-5));
            Assert.That(window.height, Is.EqualTo(0.42f).Within(1e-5));
            Assert.That(full, Is.False, "a cutout unless the tool says otherwise");

            Assert.That(CabinetArt.TryParse("{\"x\":0.3,\"y\":0.4,\"width\":0.4,\"height\":0.15,\"full\":true}", out _, out full), Is.True);
            Assert.That(full, Is.True);
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("not json")]
        [TestCase("{\"x\":0.2,\"y\":0.2,\"width\":0,\"height\":0.4}")]
        [TestCase("{\"x\":0.6,\"y\":0.2,\"width\":0.5,\"height\":0.4}")]
        public void AWindowThatIsntOne_IsNone_SoTheMachineIsPainted(string json)
        {
            Assert.That(CabinetArt.TryParse(json, out _, out _), Is.False);
        }

        // A full scene drawn tall (2:3), its window in the middle, as the prompts ask.
        static readonly Rect MiddleWindow = new Rect(0.3f, 0.42f, 0.4f, 0.16f);

        [Test]
        public void AFullScene_CoversATallScreen_WithItsWindowInTheMachinesSpace()
        {
            var screen = new Vector2(1080, 2338);
            var space = Rect.MinMaxRect(16, 380, 1064, 2178);
            var placed = CabinetArt.Place(screen, space, 2f / 3, MiddleWindow, cover: true);

            Assert.That(placed.xMin, Is.LessThanOrEqualTo(0.01f));
            Assert.That(placed.yMin, Is.LessThanOrEqualTo(0.01f));
            Assert.That(placed.xMax, Is.GreaterThanOrEqualTo(screen.x - 0.01f));
            Assert.That(placed.yMax, Is.GreaterThanOrEqualTo(screen.y - 0.01f));
            AssertWindowIn(placed, space);
        }

        [Test]
        public void OnAWideScreen_ATallScene_ShrinksToKeepItsWindowWhole_RatherThanCover()
        {
            var screen = new Vector2(2338, 1080);
            var space = Rect.MinMaxRect(16, 238, 2322, 920);
            // A big window, as the Ten Pin's: covering the wide screen would blow it past the space.
            var big = new Rect(0.15f, 0.4f, 0.7f, 0.25f);
            var placed = CabinetArt.Place(screen, space, 2f / 3, big, cover: true);

            Assert.That(placed.width, Is.LessThan(screen.x), "covering would cut the window off; the plate shows at the sides");
            AssertWindowIn(placed, space, big);
        }

        [Test]
        public void OnAWideScreen_ATallScene_KeepsMostOfItselfOnScreen_EvenWithASmallWindow()
        {
            var screen = new Vector2(2338, 1080);
            var placed = CabinetArt.Place(screen, Rect.MinMaxRect(16, 238, 2322, 920), 2f / 3, MiddleWindow, cover: true);
            Assert.That(screen.y / placed.height, Is.GreaterThanOrEqualTo(CabinetArt.LeastShown - 1e-4f), "the topper stays in view");
        }

        [Test]
        public void AWideScene_OnAWideScreen_Covers()
        {
            var screen = new Vector2(2338, 1080);
            var space = Rect.MinMaxRect(16, 238, 2322, 920);
            var placed = CabinetArt.Place(screen, space, 1.5f, new Rect(0.38f, 0.38f, 0.24f, 0.22f), cover: true);

            Assert.That(placed.width, Is.GreaterThanOrEqualTo(screen.x - 0.01f));
            Assert.That(placed.height, Is.GreaterThanOrEqualTo(screen.y - 0.01f));
            AssertWindowIn(placed, space, new Rect(0.38f, 0.38f, 0.24f, 0.22f));
        }

        [Test]
        public void ACutout_IsAsBigAsTheScreenAllows_ItsWindowStillBetweenTheBars()
        {
            // The Ten Pin cutout as drawn: 860 x 1192, its window 72% wide and a quarter tall.
            var cutout = new Rect(0.14f, 0.245f, 0.72f, 0.248f);
            var screen = new Vector2(1080, 2338);
            var space = Rect.MinMaxRect(16, 380, 1064, 2178);
            var placed = CabinetArt.Place(screen, space, 860f / 1192, cutout, cover: false);

            Assert.That(placed.width, Is.EqualTo(screen.x).Within(0.5f), "as wide as the phone");
            Assert.That(placed.xMin, Is.GreaterThanOrEqualTo(-0.5f));
            Assert.That(placed.yMin, Is.GreaterThanOrEqualTo(-0.5f));
            Assert.That(placed.yMax, Is.LessThanOrEqualTo(screen.y + 0.5f), "the whole cutout on screen");
            AssertWindowIn(placed, space, cutout);
        }

        static void AssertWindowIn(Rect placed, Rect space, Rect? window = null)
        {
            var w = window ?? MiddleWindow;
            float xMin = placed.x + w.xMin * placed.width, xMax = placed.x + w.xMax * placed.width;
            float yMin = placed.y + w.yMin * placed.height, yMax = placed.y + w.yMax * placed.height;
            Assert.That(xMin, Is.GreaterThanOrEqualTo(space.xMin - 0.5f));
            Assert.That(xMax, Is.LessThanOrEqualTo(space.xMax + 0.5f));
            Assert.That(yMin, Is.GreaterThanOrEqualTo(space.yMin - 0.5f));
            Assert.That(yMax, Is.LessThanOrEqualTo(space.yMax + 0.5f));
        }
    }
}
