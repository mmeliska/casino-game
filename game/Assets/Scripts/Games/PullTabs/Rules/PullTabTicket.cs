using System;
using System.Collections.Generic;
using System.Linq;

namespace Starflare.PullTabs
{
    /// <summary>
    /// A ticket out of the box, printed to the prize it was drawn with: behind one tab, the
    /// winning line's symbol three times; behind every other tab, a row with no three alike, so
    /// it can't be read as a win. Pulling the tabs only shows it.
    /// </summary>
    public sealed class PullTabTicket
    {
        readonly string[][] _rows;

        PullTabTicket(PullTabGame game, int prize, string[][] rows, int winningTab)
        {
            Game = game;
            Prize = prize;
            _rows = rows;
            WinningTab = winningTab;
        }

        public PullTabGame Game { get; }

        /// <summary>What the ticket pays, 0 for a loser.</summary>
        public int Prize { get; }

        public int Net => Prize - Game.Price;
        public bool IsWinner => Prize > 0;

        /// <summary>The tab whose row wins, or -1.</summary>
        public int WinningTab { get; }

        /// <summary>Each tab's row of symbols, top tab first.</summary>
        public IReadOnlyList<IReadOnlyList<string>> Rows => _rows;

        /// <summary>Prints a ticket for a prize already drawn: 0, or one of the prize list's amounts.</summary>
        public static PullTabTicket Print(PullTabGame game, int prize, Random random)
        {
            if (game == null) throw new ArgumentNullException(nameof(game));
            if (random == null) throw new ArgumentNullException(nameof(random));
            var line = game.Prizes.FirstOrDefault(p => p.Amount == prize);
            if (prize != 0 && line == null) throw new ArgumentException("A ticket only pays what's on its prize list.", nameof(prize));

            var rows = new string[game.Tabs][];
            for (int i = 0; i < rows.Length; i++) rows[i] = LosingRow(game, random);
            int winningTab = -1;
            if (line != null)
            {
                winningTab = random.Next(rows.Length);
                rows[winningTab] = Enumerable.Repeat(line.Symbol, PullTabGame.RowLength).ToArray();
            }
            return new PullTabTicket(game, prize, rows, winningTab);
        }

        /// <summary>Symbols drawn at random, drawn again while all alike: two alike is a near miss, never a win.</summary>
        static string[] LosingRow(PullTabGame game, Random random)
        {
            var row = new string[PullTabGame.RowLength];
            do
            {
                for (int i = 0; i < row.Length; i++) row[i] = game.Symbols[random.Next(game.Symbols.Count)];
            }
            while (row.All(s => s == row[0]));
            return row;
        }
    }
}
