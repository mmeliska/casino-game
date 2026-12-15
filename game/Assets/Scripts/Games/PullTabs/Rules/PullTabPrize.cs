using System;

namespace Starflare.PullTabs
{
    /// <summary>
    /// One line of a deal's prize list, as the front of the ticket and the flare print it: three
    /// of this symbol in a row pays this much, and the box holds this many of them.
    /// </summary>
    public sealed class PullTabPrize
    {
        public PullTabPrize(int amount, int count, string symbol)
        {
            if (amount < 1) throw new ArgumentOutOfRangeException(nameof(amount));
            if (count < 1) throw new ArgumentOutOfRangeException(nameof(count));
            if (string.IsNullOrEmpty(symbol)) throw new ArgumentException("A prize line needs its symbol.", nameof(symbol));
            Amount = amount;
            Count = count;
            Symbol = symbol;
        }

        public int Amount { get; }

        /// <summary>How many winners of this amount are printed into each box.</summary>
        public int Count { get; }

        /// <summary>The symbol that wins it, three in a row.</summary>
        public string Symbol { get; }
    }
}
