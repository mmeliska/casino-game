using System.Collections.Generic;
using UnityEngine;

namespace Starflare.PullTabs
{
    /// <summary>
    /// A pull tab's colours and pictures, apart from its rules: the game says what's printed, the
    /// look says how. Every picture is optional; without them the counter prints the ticket and
    /// the prize card in these colours, the way a cheap break-open is printed in two inks.
    /// </summary>
    public sealed class PullTabLook
    {
        /// <summary>The ticket's card stock, and what's printed on it.</summary>
        public Color Paper { get; set; } = new Color(0.97f, 0.93f, 0.82f);
        public Color Ink { get; set; } = new Color(0.16f, 0.1f, 0.08f);

        /// <summary>The band across the top with the name in it.</summary>
        public Color Band { get; set; } = new Color(0.62f, 0.12f, 0.1f);
        public Color BandInk { get; set; } = new Color(0.99f, 0.95f, 0.84f);

        /// <summary>The perforated tab over each row, before it's pulled.</summary>
        public Color Cover { get; set; } = new Color(0.85f, 0.42f, 0.16f);
        public Color CoverInk { get; set; } = new Color(1, 0.97f, 0.9f);

        /// <summary>The tab's bare back, seen as it curls up off the row.</summary>
        public Color TabBack { get; set; } = new Color(0.9f, 0.82f, 0.66f);

        /// <summary>The window behind a row of symbols, once its tab is pulled.</summary>
        public Color Window { get; set; } = Color.white;

        /// <summary>The prize card behind the bar: its board, its ink, and the marker crossing prizes off.</summary>
        public Color CardBoard { get; set; } = new Color(0.98f, 0.96f, 0.9f);
        public Color CardInk { get; set; } = new Color(0.12f, 0.1f, 0.1f);
        public Color Marker { get; set; } = new Color(0.8f, 0.08f, 0.08f);

        /// <summary>The whole ticket's face (Resources/PullTabs/{id}), printed over: the band, windows and tabs keep their places on it.</summary>
        public Sprite Front { get; set; }

        /// <summary>One tab's cover (Resources/PullTabs/{id}_tab), stretched over each row.</summary>
        public Sprite Tab { get; set; }

        /// <summary>The prize card's board (Resources/PullTabs/{id}_card), the lines printed over it.</summary>
        public Sprite Card { get; set; }

        /// <summary>Pictures for the symbols, by symbol as the game prints it (BELL, MUG); one without is printed as its word.</summary>
        public Dictionary<string, Sprite> Symbols { get; } = new Dictionary<string, Sprite>();

        /// <summary>Kasia's LAST CALL: tavern red and orange on cream.</summary>
        public static PullTabLook LastCall() => new PullTabLook();
    }
}
