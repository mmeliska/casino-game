using System;
using System.Collections.Generic;
using System.Linq;

namespace Starflare.PullTabs
{
    /// <summary>
    /// The box in play behind the bar: which box it is, the tickets left in it and the winners
    /// left among them. Every ticket left is as likely as any other to be the next one sold, so
    /// a ticket is a winner as often as winners are left among the tickets: the odds are true,
    /// and they change as the box empties. When the last ticket goes, the next box is opened.
    /// Game state: the venue's table keeps it in the player state after every sale.
    /// </summary>
    public sealed class PullTabDeal
    {
        int[] _winnersLeft;

        PullTabDeal(PullTabGame game, int number, int ticketsLeft, int[] winnersLeft)
        {
            Game = game;
            Number = number;
            TicketsLeft = ticketsLeft;
            _winnersLeft = winnersLeft;
        }

        public PullTabGame Game { get; }

        /// <summary>Which box this is: 1 for the first one opened, and so on.</summary>
        public int Number { get; private set; }

        public int TicketsLeft { get; private set; }

        /// <summary>Winners still in the box, one count per prize line, biggest prize first (<see cref="PullTabGame.Prizes"/>).</summary>
        public IReadOnlyList<int> WinnersLeft => _winnersLeft;

        public int TicketsSold => Game.BoxSize - TicketsLeft;

        public bool SoldOut => TicketsLeft == 0;

        /// <summary>A fresh box, sealed, with every winner in it.</summary>
        public static PullTabDeal Open(PullTabGame game, int number = 1)
        {
            if (game == null) throw new ArgumentNullException(nameof(game));
            if (number < 1) throw new ArgumentOutOfRangeException(nameof(number));
            return new PullTabDeal(game, number, game.BoxSize, game.Prizes.Select(p => p.Count).ToArray());
        }

        /// <summary>
        /// A box part sold, as it was saved, or null if the counts can't be this game's (it's been
        /// retuned since): then the venue opens the next box instead.
        /// </summary>
        public static PullTabDeal Resume(PullTabGame game, int number, int ticketsLeft, IReadOnlyList<int> winnersLeft)
        {
            if (game == null) throw new ArgumentNullException(nameof(game));
            if (number < 1 || winnersLeft == null || winnersLeft.Count != game.Prizes.Count) return null;
            if (ticketsLeft < 1 || ticketsLeft > game.BoxSize) return null;
            for (int i = 0; i < winnersLeft.Count; i++)
                if (winnersLeft[i] < 0 || winnersLeft[i] > game.Prizes[i].Count) return null;
            if (winnersLeft.Sum() > ticketsLeft) return null;
            return new PullTabDeal(game, number, ticketsLeft, winnersLeft.ToArray());
        }

        /// <summary>Sells the next ticket: its prize, 0 for a loser. Takes it, and its prize, out of the box.</summary>
        public int Draw(Random random)
        {
            if (random == null) throw new ArgumentNullException(nameof(random));
            if (SoldOut) throw new InvalidOperationException("The box is empty; open the next one.");
            int ticket = random.Next(TicketsLeft);
            TicketsLeft--;
            for (int i = 0; i < _winnersLeft.Length; i++)
            {
                if (ticket < _winnersLeft[i])
                {
                    _winnersLeft[i]--;
                    return Game.Prizes[i].Amount;
                }
                ticket -= _winnersLeft[i];
            }
            return 0;
        }

        /// <summary>The box is empty: the next one, sealed.</summary>
        public void OpenNext()
        {
            Number++;
            TicketsLeft = Game.BoxSize;
            _winnersLeft = Game.Prizes.Select(p => p.Count).ToArray();
        }

        /// <summary>
        /// Sells <paramref name="count"/> tickets, each printed to its prize. When the box sells
        /// out, Kasia opens the next one at once, so the flare always shows a box in play.
        /// </summary>
        public PullTabSale Sell(int count, Random random)
        {
            if (count < 1) throw new ArgumentOutOfRangeException(nameof(count));
            if (random == null) throw new ArgumentNullException(nameof(random));
            var tickets = new List<PullTabTicket>();
            int opened = 0, firstFromThisBox = 0;
            for (int i = 0; i < count; i++)
            {
                tickets.Add(PullTabTicket.Print(Game, Draw(random), random));
                if (SoldOut)
                {
                    OpenNext();
                    opened++;
                    firstFromThisBox = i + 1;
                }
            }
            return new PullTabSale(tickets, opened, count - firstFromThisBox);
        }

        /// <summary>What's left to win in the box, in dollars.</summary>
        public int PrizesLeft
        {
            get
            {
                int total = 0;
                for (int i = 0; i < _winnersLeft.Length; i++) total += _winnersLeft[i] * Game.Prizes[i].Amount;
                return total;
            }
        }

        /// <summary>
        /// What the next ticket gives back per dollar, from what's left: a box near its end with
        /// the top prize still in it can pay more than it costs.
        /// </summary>
        public double ReturnNow => SoldOut ? 0 : PrizesLeft / ((double)Game.Price * TicketsLeft);

        /// <summary>
        /// The top prizes cashed at this bar, every box together: each box before this one sold
        /// out, so every winner in it was found.
        /// </summary>
        public int TopPrizesCashed => (Number - 1) * Game.Prizes[0].Count + Game.Prizes[0].Count - _winnersLeft[0];
    }
}
