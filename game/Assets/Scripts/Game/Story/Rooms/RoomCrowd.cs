using System;
using System.Collections.Generic;
using UnityEngine;

namespace Starflare.Game
{
    /// <summary>
    /// Who's in at Kasia's (Mike, 2026-12-24). The bar's painted once with nobody in it, and each
    /// group of customers is a piece of its own, cut out of the paintings where they sit by
    /// tools/make_crowd.py. A plate of the bar is the room with some of them in it: groups from any of
    /// the paintings, as many as that plate's time is busy, different every visit (Mike, 2026-12-25).
    /// </summary>
    public sealed class RoomCrowd : IDisposable
    {
        const string Place = "kasia_bar";

        /// <summary>
        /// The bar's plates: which painting's crowd each was (Images/Locations/kasias_tap/inside_*.png),
        /// and how busy it is then. After close it's no one's: the chairs are up, always the same.
        /// </summary>
        static readonly Dictionary<string, (string painting, Busy? busy)> Plates = new Dictionary<string, (string, Busy?)>
        {
            ["kasia_bar_day"] = ("1", Busy.ByDay),
            ["kasia_bar_day_2"] = ("2", Busy.ByDay),
            ["kasia_bar_night"] = ("2", Busy.SlowNight),
            ["kasia_bar_night_2"] = ("3", Busy.Weeknight),
            ["kasia_bar_night_3"] = ("4", Busy.Weeknight),
            ["kasia_bar_night_weekend"] = ("5", Busy.WeekendNight),
            ["kasia_bar_night_weekend_2"] = ("6", Busy.WeekendNight),
            ["kasia_bar_night_closed"] = ("closed", null),
        };

        /// <summary>One group where they sit, or after close a table with its chairs up.</summary>
        public sealed class Group
        {
            public readonly string Name;
            public readonly Texture2D Picture;

            /// <summary>Where on the plate it goes, in its pixels, y down.</summary>
            public readonly Rect Where;

            public readonly Mesh Sheet;

            internal Group(string name, Texture2D picture, Vector2 corner)
            {
                Name = name;
                Picture = picture;
                Where = new Rect(corner, new Vector2(picture.width, picture.height));
                Sheet = RoomSkin.SheetOver(Where, name);
            }
        }

        /// <summary>Everyone in, back to front.</summary>
        public readonly IReadOnlyList<Group> Groups;

        RoomCrowd(IReadOnlyList<Group> groups) => Groups = groups;

        /// <summary>
        /// The crowd on a plate, or null for a plate that isn't the bar's or if the list is missing (reported by <see cref="Art"/>).
        /// With no <paramref name="visit"/>, it's whoever's in the plate's painting.
        /// </summary>
        public static RoomCrowd For(string plate, RoomVisit visit = null)
        {
            if (!Plates.TryGetValue(plate, out var its)) return null;
            var file = Art.RoomList(Place + "_crowd");
            if (file == null || Room() == null) return null;
            var list = JsonUtility.FromJson<List>(file.text);
            var who = new HashSet<string>(visit != null && its.busy is Busy busy
                ? Mix(list, busy, new System.Random(unchecked(visit.Seed + 7919 * (int)busy)))
                : Array.Find(list.crowds, c => c.name == its.painting).who);
            var groups = new List<Group>();
            foreach (var piece in list.pieces)
            {
                if (!who.Contains(piece.name)) continue;
                var picture = Art.Room($"{Place}_{piece.name}");
                if (picture != null) groups.Add(new Group(piece.name, picture, new Vector2(piece.x, piece.y)));
            }
            return new RoomCrowd(groups);
        }

        /// <summary>
        /// Groups for a visit, one to a spot. Some were painted partly behind others, so they come
        /// with one of those they need or not at all.
        /// </summary>
        static IEnumerable<string> Mix(List list, Busy busy, System.Random random)
        {
            int wanted = random.Next(CrowdSizes.Fewest(busy), CrowdSizes.Most(busy) + 1);
            var pieces = new Dictionary<string, Piece>();
            foreach (var piece in list.pieces)
                if (!piece.name.EndsWith("_closed")) pieces.Add(piece.name, piece);
            var seated = new Dictionary<string, string>();
            foreach (string name in Shuffled(pieces.Keys, random))
            {
                var with = new Dictionary<string, string>(seated);
                if (Seat(name, with, pieces, random) && with.Count <= wanted) seated = with;
                if (seated.Count == wanted) break;
            }
            return seated.Values;
        }

        /// <summary>Sits a group down, and whoever they need with them. False if one of them has no spot.</summary>
        static bool Seat(string name, Dictionary<string, string> seated, Dictionary<string, Piece> pieces, System.Random random)
        {
            string spot = name.Substring(0, name.LastIndexOf('_'));
            if (seated.TryGetValue(spot, out string there)) return there == name;
            seated.Add(spot, name);
            string[] needs = pieces[name].needs;
            if (needs.Length == 0 || Array.Exists(needs, seated.ContainsValue)) return true;
            foreach (string other in Shuffled(needs, random))
            {
                var with = new Dictionary<string, string>(seated);
                if (!Seat(other, with, pieces, random)) continue;
                foreach (var one in with) seated[one.Key] = one.Value;
                return true;
            }
            return false;
        }

        static List<string> Shuffled(IEnumerable<string> names, System.Random random)
        {
            var all = new List<string>(names);
            for (int i = all.Count - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                (all[i], all[j]) = (all[j], all[i]);
            }
            return all;
        }

        public static bool Has(string plate) => Plates.ContainsKey(plate);

        /// <summary>The bar with nobody in it.</summary>
        public static Texture2D Room() => Art.Room(Place + "_room");

        public void Dispose()
        {
            foreach (var group in Groups) RoomSkin.Drop(group.Sheet);
        }

        /// <summary>kasia_bar_crowd.json, as the tool writes it: every piece, back to front, and which are in each painting.</summary>
        [Serializable]
        sealed class List
        {
            public Piece[] pieces;
            public Painting[] crowds;
        }

        [Serializable]
        sealed class Piece
        {
            public string name;
            public float x, y;

            /// <summary>They only go with one of these; empty if they go with anyone.</summary>
            public string[] needs;
        }

        [Serializable]
        sealed class Painting
        {
            public string name;
            public string[] who;
        }
    }
}
