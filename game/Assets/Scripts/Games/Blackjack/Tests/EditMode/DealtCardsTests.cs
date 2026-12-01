using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Starflare.Blackjack;
using Starflare.Cards;
using Starflare.Cards.View;

namespace Starflare.Tests
{
    public sealed class DealtCardsTests
    {
        static readonly TableSpots Spots = TableSpots.Template;
        static readonly FeltPerspective Felt = Spots.Perspective();

        static BlackjackRound Round(params string[] cards) =>
            new BlackjackRound(new BlackjackRules(), Shoe.Stacked(cards.Select(Card.Parse).ToArray()), 10, 1000);

        static List<CardSlot> Lay(BlackjackRound round, List<float> rights, out float dealerRight) =>
            DealtCards.Lay(round, Spots, Felt.CardWidthAt, rights, out dealerRight);

        [Test]
        public void TheOpeningIsDealtYoursTheirsYoursTheirsTheHoleCardDown()
        {
            var slots = Lay(Round("10S", "9H", "8D", "6C"), new List<float>(), out _);
            Assert.That(slots.Select(s => s.Key), Is.EqualTo(new[] { "h0.0", "d0", "h0.1", "d1" }));
            Assert.That(slots.Select(s => s.FaceUp), Is.EqualTo(new[] { true, true, true, false }));
            Assert.That(slots[1].Spot.y, Is.EqualTo(Spots.DealerCards.y));
            Assert.That(slots[0].Spot.y, Is.EqualTo(Spots.PlayerCards.y));
        }

        [Test]
        public void AHandIsCentredOnItsSpotAndItsTotalBesideIt()
        {
            var round = Round("10S", "9H", "2D", "6C", "3H");
            round.Hit();
            var rights = new List<float>();
            var slots = Lay(round, rights, out float dealerRight);
            var yours = slots.Where(s => s.Key.StartsWith("h0.")).Select(s => s.Spot.x).ToArray();
            Assert.That((yours.First() + yours.Last()) / 2, Is.EqualTo(Spots.PlayerCards.x).Within(1e-5f));
            Assert.That(rights[0], Is.GreaterThan(yours.Last()));
            Assert.That(dealerRight, Is.GreaterThan(Spots.DealerCards.x));
            Assert.That(slots.Last().Key, Is.EqualTo("h0.2"), "the hit comes after the opening");
        }

        [Test]
        public void TheRevealedHoleCardAndTheDealersDrawsComeLast()
        {
            var round = Round("10S", "6H", "8D", "5C", "4H", "9S");
            round.Stand();
            var slots = Lay(round, new List<float>(), out _);
            Assert.That(slots.Single(s => s.Key == "d1").FaceUp, Is.True);
            Assert.That(slots.Skip(4).All(s => s.Key.StartsWith("d")), Is.True);
        }

        [Test]
        public void SplitHandsSitEitherSideAndKeepClearOfEachOther()
        {
            var round = Round("8S", "6H", "8D", "5C", "2C", "3D", "2H", "4S", "3C", "2S", "4H", "3S", "2D");
            round.Split();
            for (int i = 0; i < 4; i++) round.Hit();
            var rights = new List<float>();
            var slots = Lay(round, rights, out _);
            float width = Felt.CardWidthAt(Spots.PlayerCards.y);
            var second = slots.Where(s => s.Key.StartsWith("h1.")).Min(s => s.Spot.x) - width / 2;
            Assert.That(rights.Count, Is.EqualTo(2));
            Assert.That(rights[0] + DealtCards.TotalRoom, Is.LessThanOrEqualTo(second + 1e-4f), "the first hand and its total end before the second begins");
        }
    }
}
