using UnityEngine;

namespace Starflare.Game
{
    /// <summary>What's coming down outside a window (<see cref="RoomMotion.FallAt"/>).</summary>
    public enum Falling { Nothing, Rain, Snow }

    /// <summary>
    /// A room in layers (an experiment, Mike, 2026-12-24): painted once, see-through where there's
    /// glass, with the view for the time and weather behind it and the rain or snow falling between
    /// them. tools/make_window_views.py makes the room and its views from the plates.
    /// </summary>
    public sealed class RoomWindow
    {
        /// <summary>The rooms that have been split, and where on the plate their views go, in its pixels (the tool's VIEW).</summary>
        static readonly (string place, Rect view)[] Rows =
        {
            ("motel_office", new Rect(852, 186, 818, 372)),
        };

        public readonly Texture2D Room, View;
        public readonly Rect Where;
        public readonly Falling Falling;
        public readonly bool Dark;

        RoomWindow(Texture2D room, Texture2D view, Rect where, string when)
        {
            Room = room;
            View = view;
            Where = where;
            Falling = when.EndsWith("_rain") ? Falling.Rain : when.EndsWith("_winter") ? Falling.Snow : Falling.Nothing;
            Dark = when.StartsWith("night");
        }

        /// <summary>The window on a plate, or null for a plate that hasn't been split or a file that's missing (reported by <see cref="Art"/>).</summary>
        public static RoomWindow For(string plate)
        {
            foreach (var (place, where) in Rows)
            {
                if (!plate.StartsWith(place + "_")) continue;
                string when = plate.Substring(place.Length + 1);
                Texture2D room = Art.Room(place + "_room"), view = Art.Room($"{place}_view_{when}");
                return room == null || view == null ? null : new RoomWindow(room, view, where, when);
            }
            return null;
        }
    }
}
