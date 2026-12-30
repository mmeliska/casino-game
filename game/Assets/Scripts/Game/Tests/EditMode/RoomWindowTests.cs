using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using Starflare.Game;
using Starflare.State;
using UnityEngine;

namespace Starflare.Tests
{
    /// <summary>
    /// A room in layers: one painting of the room, see-through at the glass, looks like each of the
    /// plates it stands in for, and only what's outside the glass moves. Bridgehead's forecourt is
    /// outdoors: its weather falls in front of the plate, and less of it under the canopy. So is every
    /// other place outdoors (Mike, 2026-12-25), each cut from its outlines in tools/outdoors.
    /// </summary>
    public class RoomWindowTests
    {
        static readonly string[] Plates =
        {
            "motel_office_day", "motel_office_day_rain", "motel_office_day_winter",
            "motel_office_night", "motel_office_night_rain", "motel_office_night_winter",
        };

        static readonly string[] Store =
        {
            "bridgehead_store_day", "bridgehead_store_day_rain", "bridgehead_store_day_winter",
            "bridgehead_store_night", "bridgehead_store_night_rain", "bridgehead_store_night_winter",
        };

        static readonly string[] MotelRoom =
        {
            "motel_room_day", "motel_room_day_rain", "motel_room_day_winter",
            "motel_room_night", "motel_room_night_rain", "motel_room_night_winter",
        };

        static readonly string[] Forecourt =
        {
            "bridgehead_forecourt_day_rain", "bridgehead_forecourt_day_winter", "bridgehead_forecourt_night_rain", "bridgehead_forecourt_night_winter",
        };

        /// <summary>A place outdoors, and where to look on its plates: x, then y down, in its paintings' pixels.</summary>
        public sealed class Outside
        {
            public string View, Painted;

            /// <summary>Open sky; a wall or an underside that a roof keeps dry; wet paving in the open; and what's on the ground but isn't open paving.</summary>
            public RectInt Sky, UnderCover, OpenGround, NoSplash;

            public string Plate(string when) => $"{View}_{when}";

            public override string ToString() => View;
        }

        static readonly Outside[] Outdoors =
        {
            // The sky left of the tree, the office's window under its porch, the middle of the lot, and the planter by the door.
            new Outside
            {
                View = "motel_lot", Painted = "slackwater_motel/outside_",
                Sky = new RectInt(250, 10, 300, 60), UnderCover = new RectInt(120, 460, 180, 120), OpenGround = new RectInt(300, 780, 500, 130), NoSplash = new RectInt(130, 700, 100, 24),
            },
            // The sky under the hanging sign, the wall below the window under the awning, the sidewalk by the bike hoops, and the paving at the wall's foot.
            new Outside
            {
                View = "kasia_front", Painted = "kasias_tap/outside_",
                Sky = new RectInt(457, 324, 100, 56), UnderCover = new RectInt(1050, 720, 400, 90), OpenGround = new RectInt(286, 853, 305, 88), NoSplash = new RectInt(1230, 890, 100, 12),
            },
            // The sky right of the sign, the brick under the overhang, the lot, and the walk in front of the doors.
            new Outside
            {
                View = "lanes_front", Painted = "millstone_lanes/outside_",
                Sky = new RectInt(700, 80, 220, 110), UnderCover = new RectInt(120, 420, 280, 100), OpenGround = new RectInt(450, 800, 600, 120), NoSplash = new RectInt(620, 632, 80, 12),
            },
            // The sky over the alley's roof, the wall under the awning, the open paving, and the ground under the awning by the chalk circle.
            new Outside
            {
                View = "lanes_backlot", Painted = "millstone_lanes/outside_rear_lot_",
                Sky = new RectInt(700, 20, 300, 60), UnderCover = new RectInt(480, 430, 250, 150), OpenGround = new RectInt(600, 790, 450, 120), NoSplash = new RectInt(700, 672, 180, 20),
            },
            // The sky between the starburst and the rocket, under the canopy, the open paving, and the foot of the doors.
            new Outside
            {
                View = "flare_front", Painted = "starflare/outside_",
                Sky = new RectInt(520, 20, 280, 120), UnderCover = new RectInt(700, 495, 300, 40), OpenGround = new RectInt(200, 850, 1250, 90), NoSplash = new RectInt(700, 725, 400, 14),
            },
            // The sky right of her stack, her lower gallery, the dock's planks, and the foot of the lamp by the booth.
            new Outside
            {
                View = "pq_landing", Painted = "prairie-queen/outside_",
                Sky = new RectInt(1000, 90, 220, 80), UnderCover = new RectInt(520, 375, 140, 60), OpenGround = new RectInt(820, 720, 460, 150), NoSplash = new RectInt(1566, 648, 74, 30),
            },
        };

        static readonly string[] Weather = { "day_rain", "day_winter", "night_rain", "night_winter" };

        static IEnumerable<string> OutdoorPlates => Outdoors.SelectMany(place => Weather.Select(place.Plate));

        const int Wide = 1670, High = 942;

        // On the plate, y down: the middle of the window's left pane, and the desk.
        static readonly RectInt Glass = new RectInt(1215, 290, 200, 210), Desk = new RectInt(60, 560, 600, 200);

        // The store's big pane above the canopy, its counter, the wet floor sign, and the sun on the floor by the mat.
        static readonly RectInt BigPane = new RectInt(1550, 140, 90, 90), Counter = new RectInt(480, 300, 440, 320), Sign = new RectInt(1015, 660, 45, 100), Sun = new RectInt(1130, 660, 60, 60);

        // The motel room's left pane, the rail at the foot of its blind, the lamp by the bed, its television and the sun on its carpet.
        static readonly RectInt Pane = new RectInt(760, 240, 220, 45), BlindRail = new RectInt(760, 224, 220, 6), BedLamp = new RectInt(1395, 330, 55, 45), Set = new RectInt(195, 370, 40, 90), Carpet = new RectInt(490, 710, 130, 40);

        // The forecourt's sky, and the canopy's underside.
        static readonly RectInt Sky = new RectInt(850, 0, 400, 50), Underside = new RectInt(620, 240, 220, 60), Lot = new RectInt(1000, 770, 500, 160), UnderTheCanopy = new RectInt(660, 668, 50, 12);

        [Test]
        public void EveryPlate_HasItsView_TheSizeItsPlacedAt([ValueSource(nameof(Plates)), ValueSource(nameof(MotelRoom)), ValueSource(nameof(Store))] string plate)
        {
            var window = RoomWindow.For(plate);
            Assert.That(window, Is.Not.Null, "run tools/make_window_views.py");
            Assert.That(new Vector2(window.View.width, window.View.height), Is.EqualTo(window.Where.size));
            if (window.Wet != null) Assert.That(new Vector2(window.Wet.width, window.Wet.height), Is.EqualTo(window.WetWhere.size));
            Assert.That(new Vector2(window.Room.width, window.Room.height), Is.EqualTo(Art.Plate(plate).rect.size));
            Assert.That(window.Dark, Is.EqualTo(plate.Contains("night")));
            Assert.That(window.Falling, Is.EqualTo(plate.EndsWith("rain") ? Falling.Rain : plate.EndsWith("winter") ? Falling.Snow : Falling.Nothing));
        }

        [Test]
        public void APlateThatHasntBeenSplit_HasNoWindow()
        {
            Assert.That(RoomWindow.For("lanes_counter_night"), Is.Null);
            Assert.That(RoomWindow.For("kasia_bar_night"), Is.Null, "in layers, but it has no windows (RoomCrowd)");
        }

        [Test]
        public void APlateInLayers_HasNoPictureOfItsOwn_AndAStandInOfItsNameAndSize([ValueSource(nameof(Plates)), ValueSource(nameof(MotelRoom)), ValueSource(nameof(Store)), ValueSource(nameof(Forecourt)), ValueSource(nameof(OutdoorPlates))] string plate)
        {
            Assert.That(Resources.Load<Sprite>("Plates/" + plate), Is.Null, "it would only make the game bigger");
            var standIn = Art.Plate(plate);
            Assert.That(standIn.name, Is.EqualTo(plate), "RoomView goes by it");
            Assert.That(standIn.rect.width / standIn.rect.height, Is.EqualTo(Wide / (float)High).Within(0.01f));
            Assert.That(Art.Plate(plate), Is.SameAs(standIn), "or every screen would think its plate had changed");
        }

        [Test]
        public void ThePlaces_StillPickTheirPlate_ByTheTimeAndTheSky()
        {
            foreach (var view in new[] { "motel_office", "motel_room", "bridgehead_store", "bridgehead_forecourt" }.Concat(Outdoors.Select(place => place.View)))
            {
                Assert.That(Art.PlateAt(view, new GameClock()), Does.StartWith(view + "_"));
                Assert.That(RoomWindow.Has(view), Is.False);
                Assert.That(RoomWindow.Has(view + "_night_rain"), Is.True);
                Assert.That(RoomWindow.Has(view + "_night_rain_2"), Is.False, "there's one picture of each");
                Assert.That(RoomWindow.Has(view + "_night_weekend"), Is.False);
            }
        }

        [Test]
        public void InLayers_ItLooksLikeThePlate([ValueSource(nameof(Plates))] string plate)
        {
            var drawn = Draw(plate, default);
            var painting = Painting(plate);
            float off = 0;
            for (int i = 0; i < drawn.Length; i++) off += Mathf.Abs(drawn[i].g - painting[i].g);
            // The room's the night's, and the day's was painted a touch lighter.
            Assert.That(off / drawn.Length, Is.LessThan(14), "of 255");
            Assert.That(Mathf.Abs(Average(drawn, Glass) - Average(painting, Glass)), Is.LessThan(12), "the right view's in the window");
        }

        [Test]
        public void TheWeather_Moves_AndOnlyOutside([Values("motel_office_day_rain", "motel_office_night_rain", "motel_office_day_winter", "motel_office_night_winter")] string plate)
        {
            var (now, next) = AMomentApart(plate);
            Assert.That(Changed(now, next, Glass), Is.GreaterThan(0.02f));
            Assert.That(Changed(now, next, Desk), Is.Zero);
        }

        [Test]
        public void TheStore_LooksLikeThePlate_TheSunAndTheSignIncluded([ValueSource(nameof(Store))] string plate)
        {
            Color32[] drawn = Draw(plate, default), painting = Painting(plate);
            float off = 0;
            for (int i = 0; i < drawn.Length; i++) off += Mathf.Abs(drawn[i].g - painting[i].g);
            Assert.That(off / drawn.Length, Is.LessThan(10), "of 255");
            foreach (var part in new[] { BigPane, Counter, Sign, Sun })
                Assert.That(Average(drawn, part), Is.EqualTo(Average(painting, part)).Within(6), part.ToString());
        }

        [Test]
        public void TheMotelRoom_LooksLikeThePlate_ItsLampsOutByDay([ValueSource(nameof(MotelRoom))] string plate)
        {
            Color32[] drawn = Draw(plate, default), painting = Painting(plate);
            float off = 0;
            for (int i = 0; i < drawn.Length; i++) off += Mathf.Abs(drawn[i].g - painting[i].g);
            Assert.That(off / drawn.Length, Is.LessThan(11), "of 255");
            foreach (var part in new[] { Pane, BlindRail, BedLamp, Set, Carpet })
                Assert.That(Average(drawn, part), Is.EqualTo(Average(painting, part)).Within(8), part.ToString());
        }

        [Test]
        public void TheMotelRoomsWeather_Moves_BehindTheBlind([Values("motel_room_day_rain", "motel_room_night_rain", "motel_room_day_winter", "motel_room_night_winter")] string plate)
        {
            var (now, next) = AMomentApart(plate);
            Assert.That(Changed(now, next, Pane), Is.GreaterThan(0.02f));
            foreach (var part in new[] { BlindRail, BedLamp, Carpet }) Assert.That(Changed(now, next, part), Is.Zero, part.ToString());
        }

        [Test]
        public void TheStoresSign_IsOnlyOutInTheWet([ValueSource(nameof(Store))] string plate)
        {
            Assert.That(RoomWindow.For(plate).Wet != null, Is.EqualTo(plate.EndsWith("rain") || plate.EndsWith("winter")));
        }

        [Test]
        public void TheStoresWeather_Moves_AndOnlyOutside([Values("bridgehead_store_day_rain", "bridgehead_store_night_winter")] string plate)
        {
            var (now, next) = AMomentApart(plate);
            Assert.That(Changed(now, next, BigPane), Is.GreaterThan(0.02f));
            Assert.That(Changed(now, next, Counter), Is.Zero);
        }

        [Test]
        public void TheForecourt_LooksLikeThePlate_WithTheWeatherMoving_LessUnderTheCanopy([ValueSource(nameof(Forecourt))] string plate)
        {
            Color32[] drawn = Draw(plate, default), painting = Painting(plate);
            float off = 0;
            for (int i = 0; i < drawn.Length; i++) off += Mathf.Abs(drawn[i].g - painting[i].g);
            Assert.That(off / drawn.Length, Is.LessThan(5), "of 255");
            var (now, next) = AMomentApart(plate);
            Assert.That(Changed(now, next, Sky), Is.GreaterThan(0.02f));
            Assert.That(Changed(now, next, Underside), Is.LessThan(Changed(now, next, Sky) * 0.7f));
        }

        [Test]
        public void TheRain_SplashesOnTheOpenLot_AndNowhereElse([Values("bridgehead_forecourt_day_rain", "bridgehead_forecourt_night_rain")] string plate)
        {
            // The same rain in the air, a little later on the ground.
            Fall Rain(float landed) => new Fall(Falling.Rain, 0.55f, 0.5f, 0.22f, Vector3.zero, landed);
            Color32[] now = Draw(plate, Rain(3)), next = Draw(plate, Rain(3.3f));
            Assert.That(Changed(now, next, Lot), Is.GreaterThan(0.01f));
            foreach (var part in new[] { Sky, Underside, UnderTheCanopy }) Assert.That(Changed(now, next, part), Is.Zero, part.ToString());
        }

        [Test]
        public void TheForecourt_StaysPainted_OnAClearDay([Values("bridgehead_forecourt_day", "bridgehead_forecourt_night")] string plate)
        {
            Assert.That(RoomWindow.For(plate), Is.Null);
            Assert.That(Resources.Load<Sprite>("Plates/" + plate), Is.Not.Null);
        }

        [Test]
        public void APlaceOutdoors_HasItsWeatherAcrossTheWholePlate([ValueSource(nameof(OutdoorPlates))] string plate)
        {
            var window = RoomWindow.For(plate);
            Assert.That(window, Is.Not.Null, "run tools/make_window_views.py");
            Assert.That(window.Where, Is.EqualTo(new Rect(0, 0, window.View.width, window.View.height)));
            Assert.That(window.Where.size, Is.EqualTo(Art.Plate(plate).rect.size));
            Assert.That(window.Open, Is.Not.Null, "where the weather shows, for this painting");
            Assert.That(window.Horizon, Is.GreaterThan(0), "its ground, for the rain to land on");
            Assert.That(window.Falling, Is.EqualTo(plate.EndsWith("rain") ? Falling.Rain : Falling.Snow));
        }

        [Test]
        public void APlaceOutdoors_LooksLikeThePlate_WithTheWeatherMoving_LessUnderCover([ValueSource(nameof(Outdoors))] Outside place, [ValueSource(nameof(Weather))] string when)
        {
            string plate = place.Plate(when);
            Color32[] drawn = Draw(plate, default), painting = Painting(plate);
            float off = 0;
            for (int i = 0; i < drawn.Length; i++) off += Mathf.Abs(drawn[i].g - painting[i].g);
            // Nearly all of it is brick and lying snow drawn a touch softer: the wrong view would be several times this.
            Assert.That(off / drawn.Length, Is.LessThan(8), "of 255");
            var (now, next) = AMomentApart(plate);
            Assert.That(Changed(now, next, place.Sky), Is.GreaterThan(0.02f));
            Assert.That(Changed(now, next, place.UnderCover), Is.LessThan(Changed(now, next, place.Sky) * 0.7f));
        }

        [Test]
        public void OutdoorsTheRain_SplashesOnOpenGround_AndNowhereElse([ValueSource(nameof(Outdoors))] Outside place, [Values("day_rain", "night_rain")] string when)
        {
            // The same rain in the air, a little later on the ground.
            Fall Rain(float landed) => new Fall(Falling.Rain, 0.55f, 0.5f, 0.22f, Vector3.zero, landed);
            string plate = place.Plate(when);
            Color32[] now = Draw(plate, Rain(3)), next = Draw(plate, Rain(3.3f));
            Assert.That(Changed(now, next, place.OpenGround), Is.GreaterThan(0.01f));
            foreach (var part in new[] { place.Sky, place.UnderCover, place.NoSplash }) Assert.That(Changed(now, next, part), Is.Zero, part.ToString());
        }

        [Test]
        public void APlaceOutdoors_StaysPainted_OnAClearDay([ValueSource(nameof(Outdoors))] Outside place, [Values("day", "night")] string when)
        {
            Assert.That(RoomWindow.For(place.Plate(when)), Is.Null);
            Assert.That(Resources.Load<Sprite>("Plates/" + place.Plate(when)), Is.Not.Null);
        }

        [Test]
        public void NothingFalls_WhenItsClear()
        {
            Assert.That(new RoomMotion().FallAt(5, Falling.Nothing, true).Kind, Is.EqualTo(Falling.Nothing));
        }

        [Test]
        public void TheWeather_StaysInItsPattern_HoweverLongYouSit([Values(Falling.Rain, Falling.Snow)] Falling kind)
        {
            var fallen = new RoomMotion().FallAt(500000, kind, false).Fallen;
            for (int depth = 0; depth < 3; depth++) Assert.That(fallen[depth], Is.InRange(0, 256));
        }

        static (Color32[] now, Color32[] next) AMomentApart(string plate)
        {
            var window = RoomWindow.For(plate);
            var motion = new RoomMotion();
            return (Draw(plate, motion.FallAt(5, window.Falling, window.Dark)), Draw(plate, motion.FallAt(5.2f, window.Falling, window.Dark)));
        }

        static Color32[] Draw(string plate, Fall fall)
        {
            var sprite = Art.Plate(plate);
            var room = RoomSkin.For(sprite);
            var picture = new RoomPicture(room.Size);
            try
            {
                picture.Draw(room, sprite.texture, _ => 0, fall);
                return Pixels(picture.Texture);
            }
            finally
            {
                picture.Dispose();
                room.Dispose();
            }
        }

        static float Average(Color32[] pixels, RectInt part)
        {
            float sum = 0;
            foreach (var at in part.allPositionsWithin) sum += pixels[At(at)].g;
            return sum / (part.width * part.height);
        }

        static float Changed(Color32[] a, Color32[] b, RectInt part)
        {
            int changed = 0;
            foreach (var at in part.allPositionsWithin)
                if (Mathf.Abs(a[At(at)].g - b[At(at)].g) > 6) changed++;
            return changed / (float)(part.width * part.height);
        }

        static int At(Vector2Int at) => (High - 1 - at.y) * Wide + at.x;

        /// <summary>The painting the layers were cut from (tools/import_plates.py has which is which).</summary>
        static Color32[] Painting(string plate)
        {
            string file = plate.Replace("_winter", "_snow")
                .Replace("motel_office_", "slackwater_motel/inside_office_")
                .Replace("motel_room_", "slackwater_motel/room_")
                .Replace("bridgehead_store_", "bridge_head_fuel/inside_")
                .Replace("bridgehead_forecourt_", "bridge_head_fuel/outside_");
            foreach (var place in Outdoors) file = file.Replace(place.View + "_", place.Painted);
            // The Prairie Queen's nights were saved by their weather alone.
            file = file.Replace("prairie-queen/outside_night_", "prairie-queen/outside_");
            var picture = new Texture2D(2, 2);
            try
            {
                Assert.That(picture.LoadImage(File.ReadAllBytes(Path.Combine(Application.dataPath, "../../Images/Locations", file + ".png"))), Is.True, file);
                return Pixels(picture);
            }
            finally
            {
                Object.DestroyImmediate(picture);
            }
        }

        static Color32[] Pixels(Texture texture)
        {
            var page = RenderTexture.GetTemporary(Wide, High, 0, RenderTextureFormat.ARGB32);
            var was = RenderTexture.active;
            Graphics.Blit(texture, page);
            RenderTexture.active = page;
            var copy = new Texture2D(Wide, High, TextureFormat.RGBA32, false);
            copy.ReadPixels(new Rect(0, 0, Wide, High), 0, 0);
            RenderTexture.active = was;
            RenderTexture.ReleaseTemporary(page);
            var pixels = copy.GetPixels32();
            Object.DestroyImmediate(copy);
            return pixels;
        }
    }
}
