using Starflare.Ui;
using UnityEngine;

namespace Starflare.VideoPoker
{
    /// <summary>
    /// A machine's cabinet and glass, kept apart from its layout so each venue's machine is only
    /// data. The screen is the same blue glass everywhere, an amber paytable over the cards; the
    /// cabinet round it is the venue's picture (<see cref="Art"/>), or painted in its colours
    /// until that's drawn. A venue hands its own look to <see cref="VideoPokerMachine.Init"/>.
    /// The controls aren't the machine's: they're the kit's glass bar, as at the slots.
    /// </summary>
    public sealed class VideoPokerLook
    {
        /// <summary>
        /// The cabinet's picture with its screen cut clear (<see cref="CabinetArt"/>), set by the
        /// venue once it's drawn. Until then the machine paints a plain cabinet in these colours.
        /// </summary>
        public CabinetArt Art { get; set; }

        /// <summary>
        /// The same picture made wide, for a phone on its side, where a full scene drawn tall
        /// would have to be cut down to fill the screen; null to use <see cref="Art"/> both ways.
        /// </summary>
        public CabinetArt WideArt { get; set; }

        /// <summary>The painted cabinet's body and trim, while there's no picture.</summary>
        public Color Cabinet { get; set; } = new Color(0.36f, 0.07f, 0.12f);
        public Color Trim { get; set; } = new Color(0.78f, 0.6f, 0.32f);

        /// <summary>The painted cabinet's marquee.</summary>
        public string Title { get; set; } = "JACKS OR BETTER";

        /// <summary>The machine's glass, behind the paytable and the cards.</summary>
        public Color Screen { get; set; } = new Color(0.04f, 0.07f, 0.3f);

        /// <summary>The stripe behind the paytable column for the current bet.</summary>
        public Color LitColumn { get; set; } = new Color(0.12f, 0.2f, 0.6f);

        /// <summary>The paytable, and the painted marquee in the same amber.</summary>
        public Color PaytableText { get; set; } = new Color(1f, 0.78f, 0.35f);

        public Color CardBack { get; set; } = new Color(0.45f, 0.08f, 0.1f);

        /// <summary>Kasia's bar-top machines, as the Tap's pictures have them: burgundy with brass trim.</summary>
        public static VideoPokerLook Classic => new VideoPokerLook();

        /// <summary>
        /// Bridgehead's upright beside the Triple Bar, as the store's pictures have it: red with
        /// cream trim, "VIDEO POKER" on its topper.
        /// </summary>
        public static VideoPokerLook Bridgehead() => new VideoPokerLook
        {
            Cabinet = new Color(0.58f, 0.09f, 0.08f),
            Trim = new Color(0.93f, 0.88f, 0.76f),
            Title = "VIDEO POKER",
        };

        /// <summary>
        /// The Lanes' upright by the counter, as the counter picture has it: a dark cabinet with
        /// brass trim and a navy "VIDEO POKER" topper.
        /// </summary>
        public static VideoPokerLook Lanes() => new VideoPokerLook
        {
            Cabinet = new Color(0.13f, 0.1f, 0.1f),
            Trim = new Color(0.78f, 0.6f, 0.32f),
            Title = "VIDEO POKER",
        };
    }
}
