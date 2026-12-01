using System.Collections.Generic;
using NUnit.Framework;
using Starflare.Cards;
using Starflare.Cards.View;
using UnityEngine;

namespace Starflare.Tests
{
    /// <summary>The atlas layout tools/make_deck.py draws to: every card its own cell, inside the texture.</summary>
    public sealed class CardDeckTests
    {
        static IEnumerable<Card> Deck()
        {
            foreach (Suit suit in System.Enum.GetValues(typeof(Suit)))
                foreach (Rank rank in System.Enum.GetValues(typeof(Rank)))
                    yield return new Card(rank, suit);
        }

        [Test]
        public void EachFaceHasItsOwnCellBeforeTheBack()
        {
            var seen = new HashSet<int>();
            foreach (var card in Deck())
            {
                int n = CardDeck.Index(card);
                Assert.That(n, Is.InRange(0, 51), card.ToString());
                Assert.That(seen.Add(n), Is.True, $"{card} shares a cell");
            }
            Assert.That(CardDeck.Index(Card.Parse("2C")), Is.Zero, "clubs first, from the two");
            Assert.That(CardDeck.Index(Card.Parse("AS")), Is.EqualTo(51));
        }

        [Test]
        public void EveryCellIsACardInsideTheTexture()
        {
            for (int n = 0; n <= CardDeck.SolidCell; n++)
            {
                var r = CardDeck.Cell(n);
                Assert.That(r.xMin, Is.GreaterThanOrEqualTo(0f));
                Assert.That(r.yMin, Is.GreaterThanOrEqualTo(0f));
                Assert.That(r.xMax, Is.LessThanOrEqualTo(1f));
                Assert.That(r.yMax, Is.LessThanOrEqualTo(1f));
                Assert.That(r.width / r.height, Is.EqualTo(2.5f / 3.5f).Within(0.005f));
            }
        }

        [Test]
        public void TheFirstCellIsAtTheTopLeft()
        {
            var r = CardDeck.Cell(0);
            Assert.That(r.yMax, Is.GreaterThan(0.85f), "texture coordinates count up from the bottom");
            Assert.That(r.xMin, Is.LessThan(0.1f));
            Assert.That(CardDeck.Cell(8).yMax, Is.LessThan(r.yMin), "the ninth starts the next row down");
        }
    }
}
