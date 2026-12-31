using System.Collections.Generic;
using Starflare.Regulars;

namespace Starflare.Darts
{
    /// <summary>
    /// What a regular says over a bet at Kasia's board, under their face: the ask, their answer
    /// when you take it or wave them off, and their word when it's settled. You pick the game, they
    /// name the stake. Drafts (Claude, 2026-12-31), under the writing rules. Which line is picked
    /// by a number the board passes in, so a night reads the same on a reload.
    /// </summary>
    public static class DartsTalk
    {
        static readonly string[] Asks = { "Throw a game for {0}? You pick which.", "You've warmed up. Say {0}, your game.", "Got {0} says I'm closer. Your pick." };
        static readonly string[] Takes = { "Good. You're up first.", "Alright. Mind the guy by the restroom.", "You throw first. I'll finish my beer." };
        static readonly string[] WaveOffs = { "Suit yourself.", "Board's not going anywhere.", "Fair enough. Nice throwing." };
        static readonly string[] YouWon = { "Well, that's that. Here.", "Good darts. Here's your money.", "I'd blame the beer, but no." };
        static readonly string[] YouLost = { "I'll take that. Good game.", "It got close there, for a second.", "Buy yourself some practice." };
        static readonly string[] Level = { "Nobody won that one. Keep your money.", "Call it even. I'm thirsty." };

        public static string Ask(int stake, int pick) => string.Format(Of(Asks, pick), Words(stake));
        public static string Taken(int pick) => Of(Takes, pick);
        public static string WavedOff(int pick) => Of(WaveOffs, pick);

        /// <summary>Their word when it's settled, by your result; on a third straight loss they're done for the night.</summary>
        public static string Settled(Outcome yours, bool done, int pick) =>
            done ? "That's three. I'm done for the night."
            : yours == Outcome.Won ? Of(YouWon, pick)
            : yours == Outcome.Lost ? Of(YouLost, pick)
            : Of(Level, pick);

        /// <summary>Every line, for the writing rules' checks.</summary>
        public static IEnumerable<string> All()
        {
            foreach (int stake in new[] { 5, 10, 20 })
                for (int i = 0; i < Asks.Length; i++) yield return Ask(stake, i);
            foreach (var lines in new[] { Takes, WaveOffs, YouWon, YouLost, Level })
                foreach (string line in lines) yield return line;
            yield return Settled(Outcome.Won, true, 0);
        }

        static string Of(string[] lines, int pick) => lines[(pick % lines.Length + lines.Length) % lines.Length];

        static string Words(int stake) => stake switch { 5 => "five", 10 => "ten", 20 => "twenty", _ => stake.ToString() };
    }
}
