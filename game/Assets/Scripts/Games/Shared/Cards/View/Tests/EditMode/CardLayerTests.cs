using System.Linq;
using NUnit.Framework;
using Starflare.Cards;
using Starflare.Cards.View;
using UnityEngine;

namespace Starflare.Tests
{
    /// <summary>The cards on a felt, stepped by the layer's own clock: dealt, turned, swept away.</summary>
    public sealed class CardLayerTests
    {
        static readonly Vector2 Shoe = new Vector2(0.8f, 0.53f);
        static readonly Vector2 Tray = new Vector2(0.2f, 0.53f);

        GameObject _root;
        CardLayer _layer;

        [SetUp]
        public void SetUp()
        {
            _root = new GameObject("Felt", typeof(RectTransform));
            ((RectTransform)_root.transform).sizeDelta = new Vector2(1600, 900);
            _layer = _root.AddComponent<CardLayer>();
            var felt = FeltPerspective.Fit(16f / 9f, 0.575f, 0.1f, 0.765f, 0.12f, 0.87f, 0.5f, 1, 0.6f, 0.6f);
            _layer.Init(new CardDeck(null), felt, CardLighting.Neutral, Shoe, -24, Tray, 12);
        }

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(_root);

        static CardSlot[] Round(params (string key, string card, bool up, float x, float y)[] cards) =>
            cards.Select(c => new CardSlot(c.key, Card.Parse(c.card), c.up, new Vector2(c.x, c.y))).ToArray();

        static readonly CardSlot[] Opening = Round(
            ("h0.0", "10S", true, 0.47f, 0.765f), ("d0", "AH", true, 0.48f, 0.575f),
            ("h0.1", "8D", true, 0.53f, 0.765f), ("d1", "6C", false, 0.52f, 0.575f));

        [Test]
        public void CardsAreDealtOneAfterAnotherAndSettleOnTheirSpots()
        {
            var round = new object();
            _layer.Show(round, Opening);
            var cards = _layer.Cards.ToArray();
            Assert.That(cards.Length, Is.EqualTo(4));
            Assert.That(cards.Count(c => c.enabled), Is.EqualTo(1), "only the first is out of the shoe yet");
            Assert.That(_layer.Busy, Is.True);

            _layer.Tick(CardLayer.Stagger * 4 + CardLayer.DealSeconds);
            Assert.That(_layer.Busy, Is.False);
            foreach (var slot in Opening)
            {
                var card = _layer.Cards.Single(c => c.Card.Equals(slot.Card));
                Assert.That(card.enabled, Is.True);
                Assert.That(Vector2.Distance(card.Pose.Spot, slot.Spot), Is.LessThan(0.01f), $"{slot.Card} lies near its spot");
                Assert.That(card.Pose.Face, Is.EqualTo(slot.FaceUp ? 1 : 0), $"{slot.Card} the right side up");
                Assert.That(card.Pose.Lift, Is.Zero, "flat on the felt");
            }
        }

        [Test]
        public void YourCardsLieOverTheDealersAndLaterOnesOverEarlier()
        {
            _layer.Show(new object(), Opening);
            _layer.Tick(5);
            var order = _layer.Cards.Select(c => c.Card.ToString()).ToArray();
            Assert.That(order, Is.EqualTo(new[] { "A♥", "6♣", "10♠", "8♦" }));
        }

        [Test]
        public void TheHoleCardTurnsOverWhereItLies()
        {
            var round = new object();
            _layer.Show(round, Opening);
            _layer.Tick(5);
            var hole = _layer.Cards.Single(c => c.Card.Equals(Card.Parse("6C")));
            var before = hole.Pose.Spot;

            var revealed = Opening.Select(s => s.Key == "d1" ? new CardSlot(s.Key, s.Card, true, s.Spot) : s).ToArray();
            _layer.Show(round, revealed);
            _layer.Tick(CardLayer.TurnSeconds / 2);
            Assert.That(hole.Pose.Face, Is.InRange(0.01f, 0.99f), "turning");
            Assert.That(hole.Pose.Lift, Is.GreaterThan(0), "lifted along an edge as it turns");
            _layer.Tick(5);
            Assert.That(hole.Pose.Face, Is.EqualTo(1));
            Assert.That(Vector2.Distance(hole.Pose.Spot, before), Is.LessThan(1e-4f), "in the same place");
            Assert.That(_layer.Cards.Count(), Is.EqualTo(4), "nothing dealt or swept");
        }

        [Test]
        public void TheNextRoundSweepsTheLastToTheTray()
        {
            _layer.Show(new object(), Opening);
            _layer.Tick(5);
            var old = _layer.Cards.ToArray();

            _layer.Show(new object(), Round(("h0.0", "2C", true, 0.5f, 0.765f)));
            Assert.That(_layer.Cards.Count(), Is.EqualTo(1), "the last round's cards are on their way out");
            _layer.Tick(CardLayer.DiscardSeconds / 2 + 0.2f);
            Assert.That(old.All(c => c != null && Vector2.Distance(c.Pose.Spot, Tray) < Vector2.Distance(c.Pose.Spot, Shoe)), Is.True, "towards the tray");
            _layer.Tick(5);
            Assert.That(old.All(c => c == null), Is.True, "gone once in the tray");
            Assert.That(_root.transform.childCount, Is.EqualTo(1));
        }

        [Test]
        public void WithLessMotionCardsAreSimplyThere()
        {
            _layer.Instant = true;
            _layer.Show(new object(), Opening);
            Assert.That(_layer.Busy, Is.False);
            Assert.That(_layer.Cards.All(c => c.enabled && c.Pose.Lift == 0), Is.True);
        }

        [Test]
        public void ShowingTheSameAgainMovesNothing()
        {
            var round = new object();
            _layer.Show(round, Opening);
            _layer.Tick(5);
            var spots = _layer.Cards.Select(c => c.Pose.Spot).ToArray();
            _layer.Show(round, Opening);
            Assert.That(_layer.Busy, Is.False);
            Assert.That(_layer.Cards.Select(c => c.Pose.Spot).ToArray(), Is.EqualTo(spots));
        }
    }
}
