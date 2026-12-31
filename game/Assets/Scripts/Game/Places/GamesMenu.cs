using System;
using Starflare.Ui;
using UnityEngine.Events;

namespace Starflare.Game
{
    /// <summary>
    /// A place's games are always one item, "Games", and the games themselves are the menu it
    /// opens (Mike, 2026-12-17): at Kasia's Tap, Video Poker, Pull Tabs and Darts; at the Lanes' desk,
    /// Bowling, Video Poker and Slots. Each game is a tile, its icon (Images/Icons, by
    /// tools/import_icons.py) beside its name and a line about it: a grid in landscape, a list
    /// in portrait.
    /// </summary>
    public static class GamesMenu
    {
        public static readonly string Label = UiKit.OpensMenu("Games");

        /// <summary>The place's own menu item, opening its games.</summary>
        public static (string, UnityAction) Item(Action open) => (Label, () => open());

        /// <summary>A game's tile: <paramref name="icon"/> is its picture's name under Resources/GameIcons.</summary>
        public static GameTile Tile(string icon, string name, string description, Action play) =>
            new GameTile(Art.GameIcon(icon), name, description, () => play());

        /// <summary>The games on the place's own view, with the back button to <paramref name="back"/>.</summary>
        public static void Show(IPlaceHost host, string view, Action back, params GameTile[] games) =>
            host.ShowGames(view, back, games);

        // The lines on the tiles, drafts (Claude, 2026-12-17), from each game's own rules.
        public const string VideoPokerLine = "Jacks or Better. A dollar a credit.";
        public const string PullTabsLine = "Kasia's LAST CALL box. A dollar a ticket.";
        public const string DartsLine = "301 or Cricket. The board's free.";
        public const string BlackjackLine = "Six decks, $5 to $100 a hand.";
        public const string ScratchersLine = "Ten tickets on the roll, $1 to $5.";
        public const string TripleBarLine = "Triple Bar. Four reels, old school.";
        public const string LuckyLanesLine = "Lucky Lanes, by the counter.";
        public const string BowlingLine = "Ten frames on a lane of your own.";
    }
}
