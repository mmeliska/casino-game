using System.Collections.Generic;
using Starflare.Ui;
using UnityEngine;

namespace Starflare.Slots
{
    /// <summary>
    /// A machine's cabinet and symbols, kept apart from its layout so each venue's theme is
    /// only data: the rules say what's on the reels, the look says how it's drawn. A venue
    /// hands its own look to <see cref="SlotMachine.Init"/>. The controls aren't the machine's:
    /// they're the kit's glass bar, the same at every machine, as at the tables.
    /// </summary>
    public sealed class SlotLook
    {
        /// <summary>
        /// The cabinet's picture with its reel window (<see cref="CabinetArt"/>), set by the venue
        /// once it's drawn. Until then the machine paints a plain cabinet in these colours.
        /// </summary>
        public CabinetArt Art { get; set; }

        /// <summary>
        /// The same picture made wide, for a phone on its side, where a full scene drawn tall
        /// would have to be cut down to fill the screen; null to use <see cref="Art"/> both ways.
        /// </summary>
        public CabinetArt WideArt { get; set; }

        /// <summary>The painted cabinet's body, while there's no picture.</summary>
        public Color Cabinet { get; set; } = new Color(0.13f, 0.09f, 0.17f);

        /// <summary>The payline across the window.</summary>
        public Color Accent { get; set; } = new Color(0.86f, 0.16f, 0.16f);

        /// <summary>The reels' own colour behind the symbols: cream on most machines, dark on Bridgehead's.</summary>
        public Color ReelFace { get; set; } = new Color(0.96f, 0.95f, 0.91f);

        /// <summary>The painted cabinet's chrome: its edge and the frame round the window.</summary>
        public Color Trim { get; set; } = new Color(0.72f, 0.72f, 0.76f);

        /// <summary>A lit bulb, and the machine's name on the painted cabinet, in the same warm light.</summary>
        public Color BulbOn { get; set; } = new Color(1f, 0.9f, 0.62f);
        public Color BulbOff { get; set; } = new Color(0.28f, 0.22f, 0.2f);

        /// <summary>
        /// The paytable a row a symbol, with a column for each count in a row at your bet, for a
        /// machine whose symbols pay three, four and five of a kind; otherwise a row a pay, with a
        /// column for each bet, as on Bridgehead's glass.
        /// </summary>
        public bool PaytableByCount { get; set; }

        public Dictionary<string, SymbolLook> Symbols { get; } = new Dictionary<string, SymbolLook>();

        /// <summary>
        /// A symbol's look; one the look doesn't name shows its id in capitals, so a new reel set
        /// plays before it's drawn. That stand-in is kept, so a picture set on it sticks.
        /// </summary>
        public SymbolLook For(string symbol)
        {
            if (Symbols.TryGetValue(symbol, out var look)) return look;
            look = symbol == SlotRules.Blank ? SymbolLook.Blank() : SymbolLook.Lettered(symbol.ToUpperInvariant(), Color.black);
            Symbols[symbol] = look;
            return look;
        }

        /// <summary>
        /// Bridgehead's cheap three-reel, as the store's pictures have it (Mike, 2026-12-08: the
        /// machine matches the store's pictures, not the other way round). Since the store was
        /// redrawn (Mike, 2026-12-20) that's a dark worn red cabinet with brass trim, and four dark
        /// reels with a red 7, brass bars and a gold bell on them. Four reels pay three or four in a
        /// row, so the glass reads a row a symbol, as at Lucky Lanes.
        /// </summary>
        public static SlotLook TripleBar()
        {
            var look = new SlotLook
            {
                Cabinet = new Color(0.36f, 0.08f, 0.08f),
                Trim = new Color(0.72f, 0.56f, 0.28f),
                ReelFace = new Color(0.08f, 0.07f, 0.07f),
                PaytableByCount = true,
            };
            var bar = new Color(0.55f, 0.4f, 0.16f);
            look.Symbols["seven"] = SymbolLook.Lettered("7", new Color(0.82f, 0.1f, 0.1f));
            look.Symbols["bar3"] = SymbolLook.BarStack(3, bar);
            look.Symbols["bar2"] = SymbolLook.BarStack(2, bar);
            look.Symbols["bar1"] = SymbolLook.BarStack(1, bar);
            look.Symbols["bell"] = SymbolLook.Lettered("BELL", new Color(0.9f, 0.68f, 0.2f));
            look.Symbols["cherry"] = SymbolLook.Cherries();
            look.Symbols[SlotRules.Blank] = SymbolLook.Blank();
            return look;
        }

        /// <summary>
        /// The Lanes' Lucky Lanes, painted while its pictures aren't in: a red cabinet with brass
        /// trim and the alley's navy on the payline, like Mike's mock-ups (2026-12-08). The paytable
        /// reads a row a symbol, by how many in a row, since five reels make three pays each.
        /// </summary>
        public static SlotLook LuckyLanes()
        {
            var navy = new Color(0.12f, 0.18f, 0.36f);
            var red = new Color(0.72f, 0.14f, 0.12f);
            var look = new SlotLook
            {
                Cabinet = new Color(0.5f, 0.1f, 0.09f),
                Trim = new Color(0.78f, 0.6f, 0.32f),
                Accent = navy,
                PaytableByCount = true,
            };
            look.Symbols["seven"] = SymbolLook.Lettered("7", red);
            look.Symbols["strike"] = SymbolLook.Lettered("X", red);
            look.Symbols["spare"] = SymbolLook.Lettered("/", navy);
            look.Symbols["lane"] = SymbolLook.Lettered("LANE", new Color(0.55f, 0.35f, 0.12f));
            look.Symbols["pins"] = SymbolLook.Lettered("PINS", new Color(0.1f, 0.1f, 0.12f));
            look.Symbols["shoes"] = SymbolLook.Lettered("SHOES", red);
            look.Symbols["redball"] = SymbolLook.Lettered("BALL", red);
            look.Symbols["blueball"] = SymbolLook.Lettered("BALL", navy);
            return look;
        }
    }
}
