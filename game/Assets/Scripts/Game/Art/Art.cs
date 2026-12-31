using System.Collections.Generic;
using Starflare.State;
using UnityEngine;

namespace Starflare.Game
{
    /// <summary>
    /// Finds art by its scene tag: a plate, pose or insert tag is also the image's file name
    /// under Resources/Plates, Poses or Inserts, or the chosen art style's copy of them
    /// (<see cref="ArtStyles"/>). Missing art is logged once and skipped, so a scene can be
    /// written before its art exists.
    /// </summary>
    public static class Art
    {
        /// <summary>
        /// Where a portrait screen centres on a wide plate, as a fraction of its width, by view:
        /// a view's day, night, rain and winter plates share a framing. Only the 16:9 plates need
        /// one; a 9:16 plate under the same tag fills the screen as it is. Kasia's front and the
        /// Lanes front were redrawn with the door and the sign left of centre (the alt style,
        /// Mike, 2026-11-29 and 2026-12-02), which is now the base (Mike, 2026-12-02). The motel
        /// lot opens on Dot's office, at the far left of the redrawn lot (Mike, 2026-12-03); the
        /// river view on the same plates keeps its own framing. Kasia's bar was redrawn by how busy
        /// it is, with the bar and its machines down the left (Mike, 2026-12-12). After close it's
        /// framed on the chairs up on the tables instead, by its whole tag; so is the Flare's front
        /// with Bennett's banner up (A3.1), on the banner and the doors under it.
        /// </summary>
        static readonly Dictionary<string, float> PlateFocus = new Dictionary<string, float>
        {
            ["bridgehead_backroom"] = 0.38f,
            ["bridgehead_forecourt"] = 0.3f,
            ["bridgehead_store"] = 0.48f,
            ["flare_bar"] = 0.5f,
            ["flare_floor"] = 0.5f,
            ["flare_front"] = 0.33f,
            ["flare_front_night_banner"] = 0.57f,
            ["flare_lounge"] = 0.87f,
            ["flare_office"] = 0.72f,
            ["kasia_backroom"] = 0.58f,
            ["kasia_bar"] = 0.3f,
            ["kasia_bar_night_closed"] = 0.62f,
            ["kasia_front"] = 0.45f,
            ["lanes_backlot"] = 0.38f,
            ["lanes_counter"] = 0.55f,
            ["lanes_front"] = 0.42f,
            ["motel_lot"] = 0.15f,
            ["motel_office"] = 0.4f,
            ["motel_river"] = 0.4f,
            ["motel_room"] = 0.45f,
        };

        /// <summary>
        /// An art style's own framing for a plate it has redrawn with the building somewhere else,
        /// by style and then by whole plate tag or by view; the base framing for everything else.
        /// Empty since the alt style became the base (Mike, 2026-12-02); its framings moved into
        /// <see cref="PlateFocus"/>.
        /// </summary>
        static readonly Dictionary<string, Dictionary<string, float>> StyleFocus = new Dictionary<string, Dictionary<string, float>>();

        /// <summary>
        /// Views drawn on another view's plates, framed differently on a portrait screen: the
        /// motel lot looking across the river at the rocket sign (the arrival).
        /// </summary>
        static readonly Dictionary<string, string> SharedPlates = new Dictionary<string, string>
        {
            ["motel_river"] = "motel_lot",
        };

        /// <summary>
        /// Where you've looked round each view to, which frames its plates, in scenes too,
        /// until you next arrive somewhere (City).
        /// </summary>
        static readonly Dictionary<string, float> Looked = new Dictionary<string, float>();

        static readonly HashSet<string> Reported = new HashSet<string>();

        /// <summary>The stand-ins made so far for the plates of places in layers, by plate.</summary>
        static readonly Dictionary<string, Sprite> StandIns = new Dictionary<string, Sprite>();

        /// <summary>
        /// A plate by its tag. A place in layers (<see cref="RoomSkin"/>) has no whole picture, so
        /// its plate is a stand-in with the plate's name and size, which <see cref="RoomView"/> covers.
        /// </summary>
        public static Sprite Plate(string tag)
        {
            string file = FileFor(tag);
            return RoomSkin.Has(file) ? StandIn(file) : Load("Plates", file);
        }

        /// <summary>The same sprite each time, so a screen can tell its plate hasn't changed.</summary>
        static Sprite StandIn(string plate)
        {
            var picture = RoomSkin.Nearest(plate);
            if (picture == null) return null;
            if (StandIns.TryGetValue(plate, out var made) && made != null && made.texture == picture) return made;
            var sprite = Sprite.Create(picture, new Rect(0, 0, picture.width, picture.height), new Vector2(0.5f, 0.5f), 100, 0, SpriteMeshType.FullRect);
            sprite.name = plate;
            sprite.hideFlags = HideFlags.HideAndDontSave;
            return StandIns[plate] = sprite;
        }

        public static Sprite Pose(string tag) => Load("Poses", tag);

        public static Sprite Insert(string tag) => Load("Inserts", tag);

        /// <summary>
        /// A piece of a moving figure's skin (<c>kasia_joke_body</c>), and its shape
        /// (<c>kasia_joke_shape</c>), under Resources/Figures: made from the painted pose by
        /// tools/make_figure_3d.py.
        /// </summary>
        public static Texture2D Figure(string tag) => Load<Texture2D>("Figures", tag);
        public static TextAsset FigureShape(string pose) => Load<TextAsset>("Figures", pose + "_shape");

        /// <summary>
        /// A layer of a place (<c>kasia_bar_room</c>, <c>motel_office_view_day</c>), and the list
        /// of where the bar's crowd goes (<c>kasia_bar_crowd</c>), under Resources/Rooms: made from
        /// the paintings by tools/make_window_views.py and tools/make_crowd.py.
        /// </summary>
        public static Texture2D Room(string tag) => Load<Texture2D>("Rooms", tag);
        public static TextAsset RoomList(string tag) => Load<TextAsset>("Rooms", tag);

        /// <summary>
        /// A slot symbol's picture, <c>{machine}_{symbol}</c> under Resources/Symbols, or null.
        /// Quiet when it's missing: a machine draws its own symbols until the art exists.
        /// </summary>
        public static Sprite Symbol(string tag) => Find($"Symbols/{tag}");

        /// <summary>
        /// A phone app's icon, <c>app_{id}</c> under Resources/PhoneApps, or null. Quiet when it's
        /// missing: the home screen shows the app's initial until the icon is drawn.
        /// </summary>
        public static Sprite PhoneApp(string id) => Find($"PhoneApps/app_{id}");

        /// <summary>
        /// Something you carry, by its id under Resources/Items, or null. Quiet when it's missing:
        /// the phone's Items shows its initial until the picture is drawn.
        /// </summary>
        public static Sprite Item(string id) => Find($"Items/{id}");

        /// <summary>
        /// A game's icon for its tile on the Games menu, by name under Resources/GameIcons
        /// (tools/import_icons.py), or null. Quiet when it's missing: the tile keeps the icon's
        /// room empty until the art exists.
        /// </summary>
        public static Sprite GameIcon(string name) => Find($"GameIcons/{name}");

        /// <summary>
        /// A slot machine's look with its pictures, where they've been drawn: each symbol's
        /// (<c>triplebar_seven</c>) and the cabinet's (<see cref="Cabinet"/>). The machine
        /// draws whatever isn't.
        /// </summary>
        public static Slots.SlotLook WithArt(Slots.SlotRules rules, Slots.SlotLook look)
        {
            foreach (string symbol in rules.Symbols)
            {
                var art = Symbol($"{rules.Id}_{symbol}");
                if (art != null) look.For(symbol).Art = art;
            }
            look.Art = Cabinet("Slots", $"{rules.Id}_cabinet") ?? look.Art;
            look.WideArt = Cabinet("Slots", $"{rules.Id}_cabinet_wide") ?? look.WideArt;
            return look;
        }

        /// <summary>
        /// A video poker machine's look with its cabinet pictures, where they've been drawn:
        /// Resources/VideoPoker/{machine}_cabinet (<c>bridgehead_cabinet</c>) and its landscape copy
        /// {machine}_cabinet_wide, each with its screen measured beside it (tools/import_slots.py).
        /// The machine paints a plain cabinet round its screen until then.
        /// </summary>
        public static VideoPoker.VideoPokerLook WithArt(string machine, VideoPoker.VideoPokerLook look)
        {
            look.Art = Cabinet("VideoPoker", $"{machine}_cabinet") ?? look.Art;
            look.WideArt = Cabinet("VideoPoker", $"{machine}_cabinet_wide") ?? look.WideArt;
            return look;
        }

        /// <summary>
        /// A machine's cabinet picture, Resources/{folder}/{tag} (<c>Slots/luckylanes_cabinet</c>,
        /// or its landscape copy <c>luckylanes_cabinet_wide</c>; <c>VideoPoker/bridgehead_cabinet</c>),
        /// with its window measured beside it in {tag}_window (tools/import_slots.py), or null.
        /// Quiet when it's missing: the machine paints a plain cabinet until the art exists. A
        /// picture without its window is reported, since the game wouldn't know where to draw.
        /// </summary>
        public static Ui.CabinetArt Cabinet(string folder, string tag)
        {
            var picture = Find($"{folder}/{tag}");
            if (picture == null) return null;
            var measured = Find<TextAsset>($"{folder}/{tag}_window");
            if (!Ui.CabinetArt.TryParse(measured != null ? measured.text : null, out var window, out bool full))
            {
                if (Reported.Add($"{folder}/{tag}_window"))
                    Debug.LogWarning($"{folder}/{tag} has no window measured; run tools/import_slots.py. The machine is painted instead.");
                return null;
            }
            return new Ui.CabinetArt(picture, window, full);
        }

        /// <summary>
        /// A blackjack table's picture, Resources/Tables/{tag} (<c>table_flare</c>, or a painted-in
        /// dealer's expression, <c>table_rosa_nod</c>; tools/import_tables.py), or null. Quiet when it's missing: the table draws a plain
        /// felt until the picture exists.
        /// </summary>
        public static Sprite Table(string tag) => Find($"Tables/{tag}");

        /// <summary>
        /// The deck of playing cards every card table deals from, Resources/Cards/deck: one atlas
        /// of the faces, the back and the pieces a card's edge and shadow are drawn with
        /// (tools/make_deck.py; CardDeck reads its layout), or null.
        /// </summary>
        public static Texture2D Deck() => Find<Texture2D>("Cards/deck");

        /// <summary>
        /// A scratcher's card, Resources/Scratchers/{ticket id} (or {ticket id}_wide, the landscape
        /// card), or null. Quiet when it's missing: the counter prints the ticket in its own
        /// colours until the art exists.
        /// </summary>
        public static Sprite Scratcher(string id) => Find($"Scratchers/{id}");

        /// <summary>
        /// A pull tab picture, Resources/PullTabs/{tag}, or null: the ticket's face ({game id},
        /// <c>lastcall</c>), a tab's cover (<c>lastcall_tab</c>), the prize card behind the bar
        /// (<c>lastcall_card</c>) and the symbols (<c>Symbols/lastcall_bell</c>). Quiet when it's
        /// missing: the counter prints the ticket and the card itself until the art exists.
        /// </summary>
        public static Sprite PullTab(string tag) => Find($"PullTabs/{tag}");

        /// <summary>A pull tab's look with whatever pictures of it have been drawn (<see cref="PullTab"/>).</summary>
        public static PullTabs.PullTabLook WithArt(PullTabs.PullTabGame game, PullTabs.PullTabLook look)
        {
            look.Front = PullTab(game.Id) ?? look.Front;
            look.Tab = PullTab($"{game.Id}_tab") ?? look.Tab;
            look.Card = PullTab($"{game.Id}_card") ?? look.Card;
            foreach (string symbol in game.Symbols)
                if (PullTab($"Symbols/{game.Id}_{symbol.ToLowerInvariant()}") is Sprite drawn) look.Symbols[symbol] = drawn;
            return look;
        }

        /// <summary>
        /// A texture the bowling lane is drawn with, Resources/Bowling/{tag} (<c>lane_boards</c>
        /// and so on; tools/import_bowling.py), or null. Quiet when it's missing: the lane
        /// makes a plain one until the picture exists.
        /// </summary>
        public static Texture2D Texture(string tag) => Find<Texture2D>($"Bowling/{tag}");

        /// <summary>
        /// A picture the bowling game draws, Resources/Bowling/{tag} (the deck, the balls, the
        /// pins; tools/import_bowling.py), or null. Quiet when it's missing: the game draws that
        /// thing in shapes until the picture exists.
        /// </summary>
        public static Sprite BowlingSprite(string tag) => Find($"Bowling/{tag}");

        /// <summary>A crowd face by its id in the roster, Resources/Faces/faces.json (tools/import_faces.py).</summary>
        public static Sprite Face(string id) => Load("Faces", id);

        /// <summary>The crowd roster, Resources/Faces/faces.json; empty (and logged once) if it's missing.</summary>
        public static CrowdFace[] Faces()
        {
            var roster = Resources.Load<TextAsset>("Faces/faces");
            if (roster == null && Reported.Add("Faces/faces"))
                Debug.LogWarning("No crowd roster at Faces/faces; the crowds stand empty.");
            return roster == null ? new CrowdFace[0] : FaceRoster.Parse(roster.text);
        }

        public static float Focus(string plateTag)
        {
            if (Looked.TryGetValue(ViewOf(plateTag), out float looked)) return looked;
            return Focus(plateTag, ArtStyles.Current, StyleHasPlate);
        }

        /// <summary>
        /// A plate's own framing in this style: the style's, if it drew this plate itself and
        /// frames it differently, else the base one; with the style's plates given, for tests.
        /// </summary>
        public static float Focus(string plateTag, string style, System.Func<string, string, bool> styleHasPlate)
        {
            if (style != null && StyleFocus.TryGetValue(style, out var own) && styleHasPlate(style, plateTag))
            {
                if (own.TryGetValue(plateTag, out float whole)) return whole;
                if (own.TryGetValue(ViewOf(plateTag), out float byView)) return byView;
            }
            if (PlateFocus.TryGetValue(plateTag, out float itsOwn)) return itsOwn;
            foreach (var view in PlateFocus)
                if (plateTag.StartsWith(view.Key + "_")) return view.Value;
            return 0.5f;
        }

        /// <summary>Frames a view's plates where you left it after looking round.</summary>
        public static void KeepLook(string view, float focus) => Looked[view] = focus;

        /// <summary>Back to each view's own framing, as you arrive somewhere.</summary>
        public static void ForgetLooks() => Looked.Clear();

        /// <summary>
        /// The view a plate tag shows: the tag without its weather or season (<c>_rain</c>,
        /// <c>_winter</c>) and then its time of day (<c>_day</c>, <c>_night</c>), so
        /// <c>kasia_front_night_winter</c> and <c>kasia_bar_winter</c> are both their view's. A
        /// picture number and the weekend crowd (<c>kasia_bar_night_weekend_2</c>) come off first.
        /// </summary>
        public static string ViewOf(string plateTag)
        {
            string tag = StripSuffix(StripPictureNumber(plateTag), Weekend);
            tag = StripSuffix(StripSuffix(tag, "_winter"), "_rain");
            return StripSuffix(StripSuffix(tag, "_day"), "_night");
        }

        static string StripSuffix(string tag, string suffix) =>
            tag.EndsWith(suffix) ? tag.Substring(0, tag.Length - suffix.Length) : tag;

        /// <summary>
        /// The plate tag for a view at this time and weather: <c>view_day</c> (morning and
        /// afternoon) or <c>view_night</c> (night and before dawn). While it rains it's the rain
        /// plate when the view has one, first <c>view_day_rain</c> or <c>view_night_rain</c>, else
        /// <c>view_rain</c>, one for any time of day; while it snows, the snow plate the same way
        /// (<c>view_night_winter</c>, else <c>view_winter</c>). The plates show it coming down, so
        /// they follow the sky, not the season (Mike, 2026-11-25). A view drawn only at night shows
        /// its night plate all day. A view that is itself a whole plate, such as a decline stage
        /// (<c>flare_floor_night_decline</c>), shows as it is.
        ///
        /// A room with no windows is drawn by how busy it is instead of by the weather: on Friday
        /// and Saturday nights it's <c>view_night_weekend</c> when there is one. Any of a view's
        /// plates can have more pictures, <c>_2</c>, <c>_3</c> and so on, taken in turn day by day
        /// (by night, night by night), so the room isn't the same every visit. Kasia's bar is quiet
        /// by day, has a few in on weeknights and is full on weekend nights (Mike, 2026-12-12).
        /// </summary>
        public static string PlateAt(string view, GameClock clock) => PlateAt(view, clock, HasPlate);

        /// <summary><see cref="PlateAt(string, GameClock)"/> with the plates that exist given, for tests.</summary>
        public static string PlateAt(string view, GameClock clock, System.Func<string, bool> hasPlate) =>
            PlateAt(view, clock.AfterDark, clock.Weather.Sky, hasPlate, clock.AfterDark ? clock.Night : clock.Day, clock.WeekendNight);

        /// <summary><see cref="PlateAt(string, GameClock)"/> for a given time of day and sky, for tests.</summary>
        public static string PlateAt(string view, bool dark, Sky sky, System.Func<string, bool> hasPlate, int day = 1, bool weekendNight = false)
        {
            if (hasPlate(view)) return view;
            string tag = dark ? $"{view}_night" : $"{view}_day";
            string weather = sky == Sky.Snow ? "_winter" : sky == Sky.Rain || sky == Sky.Storm ? "_rain" : null;
            if (weather != null)
            {
                if (hasPlate(tag + weather)) return PictureFor(tag + weather, day, hasPlate);
                if (hasPlate(view + weather)) return PictureFor(view + weather, day, hasPlate);
            }
            if (!hasPlate(tag)) tag = $"{view}_night";
            if (weekendNight && hasPlate(tag + Weekend)) tag += Weekend;
            return PictureFor(tag, day, hasPlate);
        }

        const string Weekend = "_weekend";
        /// <summary>The plate or one of its other pictures (<c>_2</c>, <c>_3</c>), in turn by day: day 1 the plate itself.</summary>
        static string PictureFor(string tag, int day, System.Func<string, bool> hasPlate)
        {
            int count = 1;
            while (hasPlate($"{tag}_{count + 1}")) count++;
            int turn = ((day - 1) % count + count) % count;
            return turn == 0 ? tag : $"{tag}_{turn + 1}";
        }

        /// <summary>A plate tag without its picture number, if it has one: <c>kasia_bar_night_3</c> to <c>kasia_bar_night</c>.</summary>
        static string StripPictureNumber(string tag)
        {
            int cut = tag.LastIndexOf('_');
            return cut > 0 && int.TryParse(tag.Substring(cut + 1), out int n) && n > 1 ? tag.Substring(0, cut) : tag;
        }

        /// <summary>
        /// A view not every style has drawn yet, such as the lanes full on league night: the view
        /// if there's a plate for it now, else the view it stands in for.
        /// </summary>
        public static string ViewOr(string view, string standIn, GameClock clock) => ViewOr(view, standIn, clock, HasPlate);

        /// <summary><see cref="ViewOr(string, string, GameClock)"/> with the plates that exist given, for tests.</summary>
        public static string ViewOr(string view, string standIn, GameClock clock, System.Func<string, bool> hasPlate) =>
            hasPlate(PlateAt(view, clock, hasPlate)) ? view : standIn;

        /// <summary>
        /// A scene's "# plate:" tag: a whole plate (<c>kasia_bar_night</c>) shows as it is; a bare
        /// view (<c>bridgehead_store</c>) shows its plate for this time and weather, as the place
        /// screen does, for scenes that play by day and by night.
        /// </summary>
        public static string ScenePlate(string tag, GameClock clock) => ScenePlate(tag, clock, HasPlate);

        /// <summary><see cref="ScenePlate(string, GameClock)"/> with the plates that exist given, for tests.</summary>
        public static string ScenePlate(string tag, GameClock clock, System.Func<string, bool> hasPlate) =>
            ViewOf(tag) == tag ? PlateAt(tag, clock, hasPlate) : tag;

        static bool HasPlate(string tag) => RoomSkin.Has(FileFor(tag)) || Find($"Plates/{FileFor(tag)}") != null;

        /// <summary>Whether a style drew this plate itself, rather than showing the base art.</summary>
        static bool StyleHasPlate(string style, string tag) =>
            style != ArtStyles.Base && Resources.Load<Sprite>(ArtStyles.PathsFor(style, $"Plates/{FileFor(tag)}")[0]) != null;

        static string FileFor(string plateTag)
        {
            foreach (var view in SharedPlates)
                if (plateTag.StartsWith(view.Key + "_")) return view.Value + plateTag.Substring(view.Key.Length);
            return plateTag;
        }

        static Sprite Load(string folder, string tag) => Load<Sprite>(folder, tag);

        static T Load<T>(string folder, string tag) where T : Object
        {
            var found = Find<T>($"{folder}/{tag}");
            if (found == null && Reported.Add($"{folder}/{tag}"))
                Debug.LogWarning($"No art yet for {folder}/{tag}; skipping it.");
            return found;
        }

        /// <summary>The picture in the chosen art style, else the base art (<see cref="ArtStyles"/>).</summary>
        static Sprite Find(string path) => Find<Sprite>(path);

        static T Find<T>(string path) where T : Object
        {
            foreach (string candidate in ArtStyles.PathsFor(ArtStyles.Current, path))
            {
                var found = Resources.Load<T>(candidate);
                if (found != null) return found;
            }
            return null;
        }
    }
}
