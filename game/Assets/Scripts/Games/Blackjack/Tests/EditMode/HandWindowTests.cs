using NUnit.Framework;
using Starflare.Blackjack;
using Starflare.Cards;

namespace Starflare.Tests
{
    public sealed class HandWindowTests
    {
        static Card[] Cards(params string[] codes) => System.Array.ConvertAll(codes, Card.Parse);

        [Test]
        public void WhileTheHoleCardIsDownItShowsTheUpcardsCount()
        {
            Assert.That(HandWindow.Showing(Cards("AH", "6C"), new[] { true, false }, false, out bool bust), Is.EqualTo("11"));
            Assert.That(bust, Is.False);
        }

        [Test]
        public void TurnedOverItShowsTheWholeHand()
        {
            Assert.That(HandWindow.Showing(Cards("AH", "6C"), new[] { true, true }, false, out _), Is.EqualTo("17"));
        }

        [Test]
        public void ABustShowsAsOne()
        {
            Assert.That(HandWindow.Showing(Cards("10S", "6H", "9D"), new[] { true, true, true }, false, out bool bust), Is.EqualTo("25"));
            Assert.That(bust, Is.True);
        }

        [Test]
        public void YoursSayWhenTheyreSoft()
        {
            Assert.That(HandWindow.Showing(Cards("AS", "6D"), new[] { true, true }, true, out _), Is.EqualTo("soft 17"));
            Assert.That(HandWindow.Showing(Cards("AS", "6D"), new[] { true, true }, false, out _), Is.EqualTo("17"), "the dealer's don't");
            Assert.That(HandWindow.Showing(Cards("AS", "10D"), new[] { true, true }, true, out _), Is.EqualTo("21"));
        }

        [Test]
        public void NothingDealtShowsNothing()
        {
            Assert.That(HandWindow.Showing(new Card[0], new bool[0], false, out _), Is.Empty);
        }
    }
}
