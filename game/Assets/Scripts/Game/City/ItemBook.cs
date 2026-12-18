using System.Collections.Generic;
using Starflare.Phone;

namespace Starflare.Game
{
    /// <summary>
    /// What the phone's Items shows (Mike, 2026-12-18): everything you're carrying, with its
    /// picture, where it came from, what it is and why you have it (items.ink), and what you can
    /// do with it from here.
    /// </summary>
    public static class ItemBook
    {
        /// <param name="view">The view of the place you're looking at, for what only works in one ("motel_room").</param>
        public static List<PhoneItems.Item> Build(StoryBridge story, string view)
        {
            var items = new List<PhoneItems.Item>();
            foreach (string id in story.Carried())
            {
                var entry = ItemCatalog.Of(id);
                var (from, about) = story.AboutItem(id);
                var action = entry.Action;
                bool offered = action != null && action.When(story);
                bool here = offered && (action.View == null || action.View == view);
                if (offered && !here) about = $"{about} {action.Elsewhere}";
                items.Add(new PhoneItems.Item(id, entry.Name, from, about, entry.Picture, here ? action.Label : null));
            }
            return items;
        }
    }
}
