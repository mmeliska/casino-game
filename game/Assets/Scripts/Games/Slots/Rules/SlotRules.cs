using System;
using System.Collections.Generic;
using System.Linq;

namespace Starflare.Slots
{
    /// <summary>
    /// A machine: its reel strips, how many rows of them show in the window, its paylines and
    /// its paytable. One engine plays every venue's machine (the GDD's "one engine with
    /// per-venue reel sets"); the theme is only this data and the look the venue hands the
    /// table. Every stop on a strip is equally likely, and the strip you see is the strip that
    /// spins, so the odds are what the strips say: a short machine is honest, the way a short
    /// poker table is printed on the glass.
    /// </summary>
    public sealed class SlotRules
    {
        /// <summary>The empty stop between symbols on a classic reel. No pay names it.</summary>
        public const string Blank = "blank";

        readonly string[][] _reels;
        readonly int[][] _lines;
        readonly SlotPay[] _pays;

        /// <param name="id">For art tags: a symbol's picture is <c>{id}_{symbol}</c>.</param>
        /// <param name="name">What the glass says.</param>
        /// <param name="rows">Rows showing in the window, the same on every reel.</param>
        /// <param name="reels">Each reel's strip, top to bottom, left reel first.</param>
        /// <param name="lines">Each payline's row on every reel, 0 at the top.</param>
        /// <param name="pays">The paytable, top award first, as it reads on the glass.</param>
        public SlotRules(string id, string name, int rows, string[][] reels, int[][] lines, SlotPay[] pays)
        {
            if (string.IsNullOrEmpty(id)) throw new ArgumentException("A machine needs an id.", nameof(id));
            if (rows < 1) throw new ArgumentOutOfRangeException(nameof(rows));
            if (reels == null || reels.Length == 0) throw new ArgumentException("A machine needs a reel.", nameof(reels));
            foreach (var reel in reels)
                if (reel == null || reel.Length < rows)
                    throw new ArgumentException("Every strip needs at least as many stops as the window shows.", nameof(reels));
            if (lines == null || lines.Length == 0) throw new ArgumentException("A machine needs a payline.", nameof(lines));
            foreach (var line in lines)
                if (line == null || line.Length != reels.Length || line.Any(row => row < 0 || row >= rows))
                    throw new ArgumentException("A payline names one row on every reel.", nameof(lines));
            if (pays == null || pays.Length == 0) throw new ArgumentException("A machine needs a paytable.", nameof(pays));
            if (pays.Any(p => p.Count > reels.Length))
                throw new ArgumentException("A pay can't count more reels than the machine has.", nameof(pays));

            Id = id;
            Name = name ?? "";
            Rows = rows;
            _reels = reels.Select(r => r.ToArray()).ToArray();
            _lines = lines.Select(l => l.ToArray()).ToArray();
            _pays = pays.ToArray();
        }

        public string Id { get; }
        public string Name { get; }
        public int Rows { get; }
        public int Columns => _reels.Length;
        public IReadOnlyList<IReadOnlyList<string>> Reels => _reels;
        public IReadOnlyList<IReadOnlyList<int>> Lines => _lines;
        public IReadOnlyList<SlotPay> Pays => _pays;

        public int CreditValue { get; set; } = 1;

        /// <summary>Credits per line; the bet is this many on every line.</summary>
        public int MaxCredits { get; set; } = 3;

        public int BetFor(int credits) => BetFor(credits, _lines.Length);

        /// <summary>
        /// The bet on the first <paramref name="lines"/> lines: you pick how many you play, and
        /// they switch on in the machine's order (Mike, 2026-12-08). Each line pays back the
        /// same, so playing fewer is cheaper at the same odds.
        /// </summary>
        public int BetFor(int credits, int lines)
        {
            if (lines < 1 || lines > _lines.Length) throw new ArgumentOutOfRangeException(nameof(lines));
            return credits * lines * CreditValue;
        }

        /// <summary>Every symbol on the strips, blanks included, in the order first seen.</summary>
        public IEnumerable<string> Symbols => _reels.SelectMany(r => r).Distinct();

        /// <summary>The best pay a line of symbols wins at this bet, or null.</summary>
        public SlotPay BestPay(IReadOnlyList<string> line, int credits)
        {
            SlotPay best = null;
            foreach (var pay in _pays)
                if (pay.Matches(line) && (best == null || pay.PayoutCredits(credits, MaxCredits) > best.PayoutCredits(credits, MaxCredits)))
                    best = pay;
            return best;
        }

        /// <summary>
        /// Bridgehead's cheap reel machine (the Bridges; Mike, 2026-11-22), plain and old with no
        /// theme. Four reels and a bell since the store was redrawn with them (Mike, 2026-12-20):
        /// 7s, triple, double and single BAR, bells and cherries, no blanks, three rows with one
        /// payline across the middle, paying three or four in a row from the left (cherries two).
        /// 86% back at one credit and 88% at three, the worst machine in town (its 6/5 poker is
        /// about 95%); a win about one pull in five; four 7s once in 10,000 pulls, $200 a credit or
        /// $400 at max (strips and pays proposed, Claude, 2026-12-20).
        /// </summary>
        public static SlotRules TripleBar()
        {
            const string seven = "seven", bar3 = "bar3", bar2 = "bar2", bar1 = "bar1", bell = "bell", cherry = "cherry";
            string[] Strip(string strip) => strip.Split(' ');
            var pays = new System.Collections.Generic.List<SlotPay>();
            void Pays(string name, int three, int four, params string[] symbols)
            {
                pays.Add(new SlotPay($"{name} x4", 4, four, symbols));
                pays.Add(new SlotPay($"{name} x3", 3, three, symbols));
            }
            Pays("7", 40, 200, seven);
            pays[0].PaysAtMaxBet = 400;
            Pays("TRIPLE BAR", 20, 100, bar3);
            Pays("DOUBLE BAR", 10, 50, bar2);
            Pays("BELL", 8, 30, bell);
            Pays("SINGLE BAR", 5, 20, bar1);
            Pays("CHERRY", 5, 20, cherry);
            pays.Add(new SlotPay("CHERRY x2", 2, 2, cherry));
            Pays("ANY BAR", 2, 5, bar1, bar2, bar3);
            return new SlotRules("triplebar", "TRIPLE BAR", 3,
                new[]
                {
                    Strip("seven cherry bar1 cherry bell cherry bar2 cherry bar3 cherry bell bar1 cherry seven cherry bar2 bell cherry bar1 cherry"),
                    Strip("seven bar1 cherry bar2 bell bar1 bar3 cherry bar1 bell bar2 seven bar1 cherry bar3 bell cherry bar2 bar1 cherry"),
                    Strip("seven cherry bar1 bell bar2 bar1 cherry bar3 bell bar1 seven bar2 cherry bar1 bell bar3 cherry bar2 bar1 cherry"),
                    Strip("seven bell bar1 cherry bar3 bar1 bar2 cherry bell bar1 seven cherry bar2 bar1 bell bar3 cherry bar1 bar2 cherry"),
                },
                new[] { new[] { 1, 1, 1, 1 } },
                pays.ToArray())
            {
                CreditValue = 1,
                MaxCredits = 3,
            };
        }

        /// <summary>
        /// Millstone Lanes' licensed bowling machine, Lucky Lanes (Mike, 2026-12-08, from his
        /// mock-ups; it replaced the three-reel Ten Pin): five reels, three rows, five lines (the
        /// three rows, a V and an upside-down V), $1 a credit, 1 to 3 credits a line. Pays left to
        /// right for three, four or five of a kind; any mix of the red and blue balls counts as
        /// one. No blanks. 89.6% back, about the Ten Pin's 90% (Mike, 2026-12-02); some line pays
        /// about one spin in three; five 7s on a line once in 3.2 million (strips and pays
        /// proposed, Claude, 2026-12-08).
        /// </summary>
        public static SlotRules LuckyLanes()
        {
            const string seven = "seven", strike = "strike", spare = "spare", lane = "lane", pins = "pins",
                shoes = "shoes", red = "redball", blue = "blueball";
            string[] Strip(string strip) => strip.Split(' ');
            var pays = new System.Collections.Generic.List<SlotPay>();
            void Pays(string name, int three, int four, int five, params string[] symbols)
            {
                pays.Add(new SlotPay($"{name} x5", 5, five, symbols));
                pays.Add(new SlotPay($"{name} x4", 4, four, symbols));
                pays.Add(new SlotPay($"{name} x3", 3, three, symbols));
            }
            Pays("7", 50, 200, 1000, seven);
            pays[0].PaysAtMaxBet = 2000;
            Pays("STRIKE", 30, 120, 400, strike);
            Pays("SPARE", 20, 60, 200, spare);
            Pays("LANE", 15, 50, 150, lane);
            Pays("PINS", 12, 30, 80, pins);
            Pays("SHOES", 8, 25, 60, shoes);
            Pays("ANY BALL", 4, 12, 40, red, blue);
            return new SlotRules("luckylanes", "LUCKY LANES", 3,
                new[]
                {
                    Strip("redball shoes blueball pins redball spare blueball lane shoes redball seven blueball pins redball shoes blueball strike pins lane spare"),
                    Strip("blueball pins redball shoes blueball lane redball spare pins blueball strike redball shoes blueball pins redball seven shoes spare lane"),
                    Strip("shoes redball blueball spare pins redball lane blueball shoes seven redball pins blueball spare shoes redball strike blueball lane pins"),
                    Strip("pins blueball redball shoes lane blueball spare redball pins strike blueball shoes redball seven pins blueball lane redball shoes spare"),
                    Strip("redball lane blueball pins shoes redball spare blueball strike pins redball shoes blueball seven lane redball pins blueball spare shoes"),
                },
                new[]
                {
                    new[] { 1, 1, 1, 1, 1 },
                    new[] { 0, 0, 0, 0, 0 },
                    new[] { 2, 2, 2, 2, 2 },
                    new[] { 0, 1, 2, 1, 0 },
                    new[] { 2, 1, 0, 1, 2 },
                },
                pays.ToArray())
            {
                CreditValue = 1,
                MaxCredits = 3,
            };
        }

        /// <summary>A classic strip: each symbol followed by a blank stop.</summary>
        public static string[] WithBlanks(params string[] symbols) =>
            symbols.SelectMany(s => new[] { s, Blank }).ToArray();
    }
}
