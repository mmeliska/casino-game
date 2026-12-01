using System.Collections.Generic;
using NUnit.Framework;
using Starflare.Cards;
using Starflare.Cards.View;
using UnityEngine;

namespace Starflare.Tests
{
    public sealed class DealPlanTests
    {
        const float Stagger = 0.2f;
        const float Gap = 0.15f;

        static CardSlot Slot(string key, string card, bool faceUp = true) => new CardSlot(key, Card.Parse(card), faceUp, Vector2.zero);

        static DealPlan.Held Held(string key, string card, bool faceUp = true) => new DealPlan.Held(key, Card.Parse(card), faceUp);

        [Test]
        public void ANewRoundSweepsTheFeltAndDealsEachCardInTurn()
        {
            var discards = new List<int>();
            var held = new[] { Held("h0.0", "AS"), Held("d0", "5H") };
            var slots = new[] { Slot("h0.0", "AS"), Slot("d0", "9C"), Slot("h0.1", "2D"), Slot("d1", "KD", false) };
            var steps = DealPlan.Plan(held, slots, true, Stagger, Gap, discards);
            Assert.That(discards, Is.EqualTo(new[] { 0, 1 }), "even a card that's the same goes: it's a fresh deal");
            for (int i = 0; i < steps.Length; i++)
            {
                Assert.That(steps[i].Dealt, Is.True);
                Assert.That(steps[i].Delay, Is.EqualTo(i * Stagger).Within(1e-5f));
            }
        }

        [Test]
        public void AHitDealsOnlyTheNewCardAndAtOnce()
        {
            var discards = new List<int>();
            var held = new[] { Held("h0.0", "4S"), Held("d0", "9C"), Held("h0.1", "5D"), Held("d1", "KD", false) };
            var slots = new[] { Slot("h0.0", "4S"), Slot("d0", "9C"), Slot("h0.1", "5D"), Slot("d1", "KD", false), Slot("h0.2", "7H") };
            var steps = DealPlan.Plan(held, slots, false, Stagger, Gap, discards);
            Assert.That(discards, Is.Empty);
            for (int i = 0; i < 4; i++) Assert.That(steps[i].From, Is.EqualTo(i));
            Assert.That(steps[4].Dealt, Is.True);
            Assert.That(steps[4].Delay, Is.Zero);
        }

        [Test]
        public void TheDealerTurnsTheHoleCardThenDraws()
        {
            var discards = new List<int>();
            var held = new[] { Held("h0.0", "10S"), Held("d0", "6C"), Held("h0.1", "8D"), Held("d1", "5D", false) };
            var slots = new[] { Slot("h0.0", "10S"), Slot("d0", "6C"), Slot("h0.1", "8D"), Slot("d1", "5D"), Slot("d2", "3H"), Slot("d3", "9S") };
            var steps = DealPlan.Plan(held, slots, false, Stagger, Gap, discards);
            Assert.That(steps[3].Turns, Is.True);
            Assert.That(steps[3].Delay, Is.Zero);
            Assert.That(steps[4].Delay, Is.EqualTo(Gap).Within(1e-5f), "the first draw waits for the turn");
            Assert.That(steps[5].Delay, Is.EqualTo(Gap + Stagger).Within(1e-5f));
        }

        [Test]
        public void ASplitSlidesTheSecondCardToItsOwnHand()
        {
            var discards = new List<int>();
            var held = new[] { Held("h0.0", "8S"), Held("d0", "6C"), Held("h0.1", "8H"), Held("d1", "5D", false) };
            var slots = new[]
            {
                Slot("h0.0", "8S"), Slot("d0", "6C"), Slot("h0.1", "2C"), Slot("d1", "5D", false),
                Slot("h1.0", "8H"), Slot("h1.1", "JD"),
            };
            var steps = DealPlan.Plan(held, slots, false, Stagger, Gap, discards);
            Assert.That(steps[4].From, Is.EqualTo(2), "the eight of hearts moves, not dealt again");
            Assert.That(steps[2].Dealt && steps[5].Dealt, Is.True);
            Assert.That(steps[5].Delay, Is.EqualTo(Stagger).Within(1e-5f));
            Assert.That(discards, Is.Empty);
        }

        [Test]
        public void NoRoundSweepsEverything()
        {
            var discards = new List<int>();
            var steps = DealPlan.Plan(new[] { Held("d0", "2C"), Held("h0.0", "3C") }, new CardSlot[0], true, Stagger, Gap, discards);
            Assert.That(steps, Is.Empty);
            Assert.That(discards, Is.EqualTo(new[] { 0, 1 }));
        }
    }
}
