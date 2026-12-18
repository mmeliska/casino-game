using System;
using Starflare.Ui;
using UnityEngine.Events;

namespace Starflare.Game
{
    /// <summary>
    /// A place's games are always one item, "Games", and the games themselves are the menu it
    /// opens (Mike, 2026-12-17): at Kasia's Tap, Video Poker and Pull Tabs; the bar's own
    /// menu keeps to what you do there.
    /// </summary>
    public static class GamesMenu
    {
        public static readonly string Label = UiKit.OpensMenu("Games");

        /// <summary>The place's own menu item, opening <see cref="Show"/>.</summary>
        public static (string, UnityAction) Item(Action open) => (Label, () => open());

        /// <summary>The games, on the place's own view, with "Never mind" back to <paramref name="back"/>.</summary>
        public static void Show(IPlaceHost host, string view, Action back, params (string label, UnityAction play)[] games)
        {
            var actions = new (string, UnityAction)[games.Length + 1];
            for (int i = 0; i < games.Length; i++) actions[i] = games[i];
            actions[games.Length] = (UiKit.WayOut("Never mind"), () => back());
            host.ShowPlace(view, actions);
        }
    }
}
