using NUnit.Framework;
using Starflare.Cards.View;

namespace Starflare.Tests
{
    public sealed class HandFanTests
    {
        const float Width = 0.05f;

        [Test]
        public void AHandStaysCentredOnItsSpot()
        {
            for (int count = 1; count <= 8; count++)
            {
                var xs = HandFan.Lay(count, 0.5f, Width, float.MaxValue, out float right);
                Assert.That((xs[0] + xs[count - 1]) / 2, Is.EqualTo(0.5f).Within(1e-5f), $"{count} cards");
                Assert.That(right, Is.EqualTo(xs[count - 1] + Width / 2).Within(1e-5f));
            }
        }

        [Test]
        public void UpToThreeLieSideBySideThenTheyOverlap()
        {
            var three = HandFan.Lay(3, 0.5f, Width, float.MaxValue, out _);
            Assert.That(three[1] - three[0], Is.GreaterThan(Width), "a gap between");
            var six = HandFan.Lay(6, 0.5f, Width, float.MaxValue, out _);
            Assert.That(six[1] - six[0], Is.LessThan(Width), "overlapping");
            Assert.That(six[5] - six[0], Is.EqualTo(Width * HandFan.Fanned).Within(1e-5f), "the row stays about three cards wide");
        }

        [Test]
        public void ARowSqueezesToLeaveRoomForTheNextHand()
        {
            float widest = Width * 2.5f;
            var xs = HandFan.Lay(4, 0.5f, Width, widest, out float right);
            Assert.That(xs[3] - xs[0] + Width, Is.EqualTo(widest).Within(1e-5f));
            Assert.That(right, Is.EqualTo(0.5f + widest / 2).Within(1e-5f));
            var many = HandFan.Lay(12, 0.5f, Width, widest, out _);
            Assert.That(many[1] - many[0], Is.GreaterThanOrEqualTo(Width * HandFan.Corner - 1e-6f), "every corner still shows");
        }
    }
}
