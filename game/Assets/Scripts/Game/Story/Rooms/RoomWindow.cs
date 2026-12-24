using System;
using UnityEngine;

namespace Starflare.Game
{
    /// <summary>What's coming down outside (<see cref="RoomMotion.FallAt"/>).</summary>
    public enum Falling { Nothing, Rain, Snow }

    /// <summary>
    /// A place in layers (Mike, 2026-12-24). A room is painted once, see-through where
    /// there's glass, with the view for the time and weather behind it and the rain or snow falling
    /// between them. Outdoors there's no room: the weather falls in front of the plate.
    /// tools/make_window_views.py makes the pictures from the paintings, and the game has nothing else
    /// of these places: <see cref="Art.Plate"/> hands out a stand-in, and <see cref="RoomView"/> draws the layers over it.
    /// </summary>
    public sealed class RoomWindow
    {
        /// <summary>A place that's been split, and which pictures it has.</summary>
        sealed class Place
        {
            public readonly string Name;

            /// <summary>Where on the plate its views go, in its pixels (the tool's VIEW and STORE_VIEW).</summary>
            public readonly Rect View;

            /// <summary>Where what's only there in the wet goes (the tool's WET).</summary>
            public Rect Wet;

            /// <summary>No room round it: the view's the whole plate, and a clear day stays painted.</summary>
            public bool Outdoors;

            /// <summary>The light in the room changes too, from the plate it was taken from.</summary>
            public bool Lit;

            /// <summary>Some of what's outside keeps the rain and snow off, or stands in front of it.</summary>
            public bool Sheltered;

            /// <summary>The row the ground runs out to, for the rain to splash on it, or 0 for none.</summary>
            public float Horizon;

            /// <summary>How large the rain and snow look: 1 through a window.</summary>
            public float FallSize = 1;

            public Place(string name, Rect view)
            {
                Name = name;
                View = view;
            }
        }

        /// <summary>The time every room was taken from: it needs no light of its own.</summary>
        const string RoomFrom = "night";

        static readonly Place[] Places =
        {
            new Place("motel_office", new Rect(852, 186, 818, 372)),
            new Place("bridgehead_store", new Rect(1172, 52, 488, 684)) { Wet = new Rect(976, 612, 144, 300), Lit = true, Sheltered = true },
            new Place("bridgehead_forecourt", new Rect(0, 0, 1668, 943)) { Outdoors = true, Sheltered = true, FallSize = 1.5f, Horizon = 490 },
        };

        static readonly string[] Whens = { "day", "day_rain", "day_winter", "night", "night_rain", "night_winter" };

        /// <summary>The room and what's outside it. Outdoors the room is all see-through.</summary>
        public readonly Texture2D Room, View;

        /// <summary>How the light differs from the room's own, what's only there in the wet, and where each depth of the weather shows; null for a place that doesn't need it.</summary>
        public readonly Texture2D Light, Wet, Open;

        /// <summary>Where on the plate the view and the wet's picture go.</summary>
        public readonly Rect Where, WetWhere;

        public readonly Falling Falling;
        public readonly bool Dark;
        public readonly float FallSize, Horizon;

        RoomWindow(Place place, string when)
        {
            Falling = FallingWhen(when);
            Dark = when.StartsWith("night");
            Where = place.View;
            FallSize = place.FallSize;
            Horizon = place.Horizon;
            Room = place.Outdoors ? Texture2D.blackTexture : Art.Room(place.Name + "_room");
            View = Art.Room($"{place.Name}_view_{when}");
            if (place.Lit && when != RoomFrom) Light = Art.Room($"{place.Name}_light_{when}");
            if (place.Sheltered) Open = Art.Room(place.Name + "_open");
            if (place.Wet.width > 0 && Falling != Falling.Nothing)
            {
                Wet = Art.Room(place.Name + "_wet");
                WetWhere = place.Wet;
            }
        }

        /// <summary>The window on a plate, or null for a plate that hasn't been split or a file that's missing (reported by <see cref="Art"/>).</summary>
        public static RoomWindow For(string plate)
        {
            var (place, when) = Split(plate);
            if (place == null) return null;
            var window = new RoomWindow(place, when);
            return window.Room == null || window.View == null ? null : window;
        }

        /// <summary>Whether a plate's in layers, so there's no picture of it whole.</summary>
        public static bool Has(string plate) => Split(plate).place != null;

        /// <summary>
        /// The picture nearest to a plate in layers, the plate's size, for its image to hold while the
        /// layers are drawn over it: the room, or outdoors the view. Null if the file's missing.
        /// </summary>
        public static Texture2D Nearest(string plate)
        {
            var (place, when) = Split(plate);
            return place == null ? null : Art.Room(place.Outdoors ? $"{place.Name}_view_{when}" : place.Name + "_room");
        }

        /// <summary>The place a plate shows and when, or no place if it isn't in layers.</summary>
        static (Place place, string when) Split(string plate)
        {
            foreach (var place in Places)
            {
                if (!plate.StartsWith(place.Name + "_")) continue;
                string when = plate.Substring(place.Name.Length + 1);
                bool split = Array.IndexOf(Whens, when) >= 0 && !(place.Outdoors && FallingWhen(when) == Falling.Nothing);
                return split ? (place, when) : default;
            }
            return default;
        }

        static Falling FallingWhen(string when) => when.EndsWith("_rain") ? Falling.Rain : when.EndsWith("_winter") ? Falling.Snow : Falling.Nothing;
    }
}
