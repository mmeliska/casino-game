using System;
using System.Collections.Generic;
using System.Linq;

namespace Starflare.PullTabs
{
    /// <summary>
    /// One kind of pull tab: its price, how many tabs a ticket has, and the deal every box of it
    /// is printed to: so many tickets, with a fixed set of winners among them. Unlike a
    /// scratcher's roll, a box is drawn without replacement, so the odds move as it empties and
    /// the flare behind the bar shows what's left. Design data, not state; every number here is
    /// a starting value to tune in playtests.
    /// </summary>
    public sealed class PullTabGame
    {
        /// <summary>Symbols in a row behind each tab.</summary>
        public const int RowLength = 3;

        readonly PullTabPrize[] _prizes;
        readonly string[] _decoys;

        /// <param name="prizes">The prize list, any order; it's kept biggest first, as the flare reads.</param>
        /// <param name="decoys">Symbols that never win, printed among the prize symbols on losing rows.</param>
        public PullTabGame(string id, string name, int price, int tabs, int boxSize, PullTabPrize[] prizes, string[] decoys = null)
        {
            if (string.IsNullOrEmpty(id)) throw new ArgumentException("A game needs an id.", nameof(id));
            if (price < 1) throw new ArgumentOutOfRangeException(nameof(price));
            if (tabs < 1) throw new ArgumentOutOfRangeException(nameof(tabs));
            if (prizes == null || prizes.Length == 0) throw new ArgumentException("A deal needs a prize list.", nameof(prizes));
            if (prizes.Select(p => p.Amount).Distinct().Count() != prizes.Length)
                throw new ArgumentException("Each amount is one line of the prize list.", nameof(prizes));
            decoys ??= new string[0];
            var symbols = prizes.Select(p => p.Symbol).Concat(decoys).ToArray();
            if (symbols.Distinct().Count() != symbols.Length)
                throw new ArgumentException("Every prize line and decoy needs a symbol of its own.", nameof(decoys));
            if (symbols.Length < 2) throw new ArgumentException("A losing row needs at least two symbols to mix.", nameof(decoys));
            if (boxSize < prizes.Sum(p => p.Count)) throw new ArgumentOutOfRangeException(nameof(boxSize), "A box can't hold more winners than tickets.");

            Id = id;
            Name = name ?? "";
            Price = price;
            Tabs = tabs;
            BoxSize = boxSize;
            _prizes = prizes.OrderByDescending(p => p.Amount).ToArray();
            _decoys = decoys.ToArray();
            Symbols = symbols;
        }

        /// <summary>For art tags: the ticket's pictures are <c>PullTabs/{id}</c> and the like.</summary>
        public string Id { get; }

        /// <summary>What the ticket says across the top.</summary>
        public string Name { get; }
        public int Price { get; }

        /// <summary>Tabs on each ticket, each over one row of symbols.</summary>
        public int Tabs { get; }

        /// <summary>Tickets in a fresh box.</summary>
        public int BoxSize { get; }

        /// <summary>The prize list, biggest first. A deal's counts follow this order.</summary>
        public IReadOnlyList<PullTabPrize> Prizes => _prizes;

        public IReadOnlyList<string> Decoys => _decoys;

        /// <summary>Every symbol a row can show: the prize symbols, then the decoys.</summary>
        public IReadOnlyList<string> Symbols { get; }

        public int TopPrize => _prizes[0].Amount;

        public int Winners => _prizes.Sum(p => p.Count);

        /// <summary>What a whole box pays out.</summary>
        public int PaidPerBox => _prizes.Sum(p => p.Amount * p.Count);

        /// <summary>What comes back per dollar over a whole box: the real thing runs about 65 to 80 cents.</summary>
        public double ReturnToPlayer => PaidPerBox / ((double)Price * BoxSize);

        /// <summary>The odds the ticket prints: 1 in this many wins something, over a whole box.</summary>
        public double OddsOneIn => BoxSize / (double)Winners;

        public string HowToPlay => $"Pull every tab. {RowLength} alike in a row wins that prize.";

        static PullTabPrize P(int amount, int count, string symbol) => new PullTabPrize(amount, count, symbol);

        /// <summary>
        /// Kasia's pull tabs, from under the counter (proposed 2026-12-14, to tune in playtests): a
        /// dollar a ticket, three tabs, 300 tickets to a box. One $100, two $20s, eight $5s and
        /// forty $1s: $220 back on $300, 73 cents on the dollar, and about one ticket in six wins.
        /// </summary>
        public static PullTabGame LastCall() => new PullTabGame("lastcall", "LAST CALL", 1, 3, 300, new[]
        {
            P(100, 1, "BELL"),
            P(20, 2, "MUG"),
            P(5, 8, "DART"),
            P(1, 40, "CAP"),
        }, new[] { "LIME" });
    }
}
