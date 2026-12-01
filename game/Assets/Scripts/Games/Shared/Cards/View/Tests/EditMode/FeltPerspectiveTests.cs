using NUnit.Framework;
using Starflare.Cards.View;
using UnityEngine;

namespace Starflare.Tests
{
    /// <summary>
    /// The felt's perspective, fitted the way a table's spots fit it: the dealer's row at 0.575
    /// with cards 0.1 tall, yours at 0.765 with cards 0.12 tall, a ring at 0.87 half as tall as
    /// it's wide (the template's numbers).
    /// </summary>
    public sealed class FeltPerspectiveTests
    {
        const float Aspect = 16f / 9f;

        static FeltPerspective Felt(float horizontal = 1, float vertical = 1, float minSquash = 0) =>
            FeltPerspective.Fit(Aspect, 0.575f, 0.1f, 0.765f, 0.12f, 0.87f, 0.5f, horizontal, vertical, minSquash);

        [Test]
        public void APictureSpotGoesToTheFeltAndBack()
        {
            var felt = Felt();
            foreach (var spot in new[] { new Vector2(0.5f, 0.6f), new Vector2(0.2f, 0.9f), new Vector2(0.8f, 0.7f) })
            {
                var back = felt.ToPicture(felt.ToFelt(spot));
                Assert.That(back.x, Is.EqualTo(spot.x).Within(1e-4f));
                Assert.That(back.y, Is.EqualTo(spot.y).Within(1e-4f));
            }
        }

        [Test]
        public void TheDealersCardsAreSmallerAsTheirRowsHeightsSay()
        {
            var felt = Felt();
            float near = felt.CardWidthAt(0.765f), far = felt.CardWidthAt(0.575f);
            Assert.That(near * Aspect, Is.EqualTo(0.12f * CardDeck.Aspect).Within(1e-4f), "your card is as wide as its height says");
            Assert.That(far / near, Is.EqualTo(0.1f / 0.12f).Within(1e-4f));
        }

        [Test]
        public void TheRingIsAsSquashedAsMeasured()
        {
            Assert.That(Felt().FeltSquash(new Vector2(0.5f, 0.87f)), Is.EqualTo(0.5f).Within(1e-4f));
        }

        [Test]
        public void FurtherOffIsFlatter()
        {
            var felt = Felt();
            Assert.That(felt.FeltSquash(new Vector2(0.5f, 0.575f)), Is.LessThan(felt.FeltSquash(new Vector2(0.5f, 0.765f))));
        }

        [Test]
        public void NoCardIsDrawnFlatterThanTheLeast()
        {
            var felt = Felt(minSquash: 0.7f);
            var spot = new Vector2(0.5f, 0.575f);
            Assert.That(felt.FeltSquash(spot), Is.LessThan(0.7f), "the felt itself is flatter than that here");
            Assert.That(felt.Squash(spot), Is.EqualTo(0.7f).Within(1e-4f));
            Assert.That(Height(felt, spot) / FacingHeight(felt, spot), Is.EqualTo(0.7f).Within(0.01f));
        }

        [Test]
        public void WithNoPerspectiveACardFacesYouSizedForItsDistance()
        {
            var felt = Felt(0, 0);
            var spot = new Vector2(0.4f, 0.7f);
            var (nearLeft, nearRight, farLeft, farRight) = Corners(felt, spot);
            Assert.That(farRight.x - farLeft.x, Is.EqualTo(nearRight.x - nearLeft.x).Within(1e-5f), "no narrowing");
            Assert.That(Height(felt, spot), Is.EqualTo(FacingHeight(felt, spot)).Within(1e-4f), "no squash");
        }

        [Test]
        public void InFullPerspectiveTheFarEdgeIsNarrowerAndTheCardSquashed()
        {
            var felt = Felt();
            var spot = new Vector2(0.5f, 0.765f);
            var (nearLeft, nearRight, farLeft, farRight) = Corners(felt, spot);
            Assert.That(farRight.x - farLeft.x, Is.LessThan(nearRight.x - nearLeft.x));
            Assert.That(farLeft.y, Is.LessThan(nearLeft.y), "the far edge is higher up the picture");
            Assert.That(Height(felt, spot) / FacingHeight(felt, spot), Is.EqualTo(felt.FeltSquash(spot)).Within(0.02f));
        }

        [Test]
        public void HalfwayAcrossTheFeltIsHalfwayInDepthNotInThePicture()
        {
            var felt = Felt();
            var near = new Vector2(0.5f, 0.95f);
            var far = new Vector2(0.5f, 0.55f);
            var mid = felt.Lerp(near, far, 0.5f);
            Assert.That(felt.ToFelt(mid).z, Is.EqualTo((felt.ToFelt(near).z + felt.ToFelt(far).z) / 2).Within(1e-4f));
            Assert.That(mid.y, Is.LessThan((near.y + far.y) / 2), "the half nearer you takes more of the picture");
        }

        /// <summary>A card's four corners at a spot, as drawn, in picture fractions.</summary>
        static (Vector2, Vector2, Vector2, Vector2) Corners(FeltPerspective felt, Vector2 spot)
        {
            var c = felt.ToFelt(spot);
            float w = felt.CardWidth / 2, d = felt.CardWidth / CardDeck.Aspect / 2;
            float v = felt.VerticalAt(c);
            Vector2 At(float x, float z) => felt.Place(c + new Vector3(x, 0, z), c, v);
            return (At(-w, -d), At(w, -d), At(-w, d), At(w, d));
        }

        static float Height(FeltPerspective felt, Vector2 spot)
        {
            var (nearLeft, _, farLeft, _) = Corners(felt, spot);
            return nearLeft.y - farLeft.y;
        }

        static float FacingHeight(FeltPerspective felt, Vector2 spot) => felt.CardWidthAt(spot.y) * Aspect / CardDeck.Aspect;
    }
}
