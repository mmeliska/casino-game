using System.Collections.Generic;

namespace Starflare.Cards.View
{
    /// <summary>
    /// What happens on the felt when a game shows its cards again: which cards stay where they
    /// are, which slide to a new spot (a split's second card to its own hand), which turn over
    /// (the dealer's hole card), which are dealt from the shoe and which go to the discard tray.
    /// A new round clears the felt and deals every card fresh. Cards are dealt one after another
    /// in the slots' order, and a card turned over goes first, before any dealt after it, as a
    /// dealer reveals the hole card and then draws. Plain lists, so it's tested without a screen.
    /// </summary>
    public static class DealPlan
    {
        /// <summary>A card on the felt now: its slot's key, the card, and whether it's face up.</summary>
        public readonly struct Held
        {
            public readonly string Key;
            public readonly Card Card;
            public readonly bool FaceUp;

            public Held(string key, Card card, bool faceUp)
            {
                Key = key;
                Card = card;
                FaceUp = faceUp;
            }
        }

        /// <summary>What a slot gets: the card already on the felt that fills it (-1 for one dealt from the shoe), and when it starts moving.</summary>
        public readonly struct Step
        {
            public readonly int From;
            public readonly float Delay;
            public readonly bool Turns;

            public Step(int from, float delay, bool turns)
            {
                From = from;
                Delay = delay;
                Turns = turns;
            }

            public bool Dealt => From < 0;
        }

        /// <param name="held">The cards on the felt now.</param>
        /// <param name="slots">The cards wanted, in the order they're dealt.</param>
        /// <param name="stagger">The time between one card dealt and the next.</param>
        /// <param name="turnGap">The time a card turned over holds back those dealt after it.</param>
        /// <param name="discards">Filled with the held cards that go to the tray.</param>
        /// <returns>A step for each slot.</returns>
        public static Step[] Plan(IReadOnlyList<Held> held, IReadOnlyList<CardSlot> slots, bool newRound,
            float stagger, float turnGap, List<int> discards)
        {
            discards.Clear();
            var from = new int[slots.Count];
            var used = new bool[held.Count];
            for (int s = 0; s < slots.Count; s++) from[s] = -1;

            if (!newRound)
            {
                // The same card in the same slot stays; then a card that's left its slot is found by the card.
                for (int s = 0; s < slots.Count; s++)
                    for (int h = 0; h < held.Count; h++)
                        if (!used[h] && held[h].Key == slots[s].Key && held[h].Card.Equals(slots[s].Card))
                        {
                            from[s] = h;
                            used[h] = true;
                            break;
                        }
                for (int s = 0; s < slots.Count; s++)
                {
                    if (from[s] >= 0) continue;
                    for (int h = 0; h < held.Count; h++)
                        if (!used[h] && held[h].Card.Equals(slots[s].Card))
                        {
                            from[s] = h;
                            used[h] = true;
                            break;
                        }
                }
            }
            for (int h = 0; h < held.Count; h++)
                if (!used[h]) discards.Add(h);

            var steps = new Step[slots.Count];
            float queue = 0;
            for (int s = 0; s < slots.Count; s++)
            {
                if (from[s] < 0)
                {
                    steps[s] = new Step(-1, queue, false);
                    queue += stagger;
                }
                else if (held[from[s]].FaceUp != slots[s].FaceUp)
                {
                    steps[s] = new Step(from[s], queue, true);
                    queue += turnGap;
                }
                else
                {
                    steps[s] = new Step(from[s], 0, false);
                }
            }
            return steps;
        }
    }
}
