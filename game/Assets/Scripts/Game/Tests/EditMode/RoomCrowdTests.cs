using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using Starflare.Game;
using UnityEngine;

namespace Starflare.Tests
{
    /// <summary>
    /// Kasia's bar in layers: one painting of it with nobody in, and the customers in pieces, put
    /// back together as each of the paintings they were cut from.
    /// </summary>
    public class RoomCrowdTests
    {
        static readonly string[] Plates =
        {
            "kasia_bar_day", "kasia_bar_day_2", "kasia_bar_night", "kasia_bar_night_2", "kasia_bar_night_3",
            "kasia_bar_night_weekend", "kasia_bar_night_weekend_2", "kasia_bar_night_closed",
        };

        const int Wide = 1672, High = 941;

        // On the plate, y down: the near table, and the candle on it.
        static readonly RectInt FrontTable = new RectInt(840, 500, 460, 400);
        static readonly Vector2Int Candle = new Vector2Int(1070, 588), Ceiling = new Vector2Int(1500, 30);

        [Test]
        public void ItsPlates_AreInLayers_WithNoPictureOfTheirOwn([ValueSource(nameof(Plates))] string plate)
        {
            Assert.That(RoomSkin.Has(plate), Is.True);
            Assert.That(Resources.Load<Sprite>("Plates/" + plate), Is.Null, "it would only make the game bigger");
            Assert.That(Art.Plate(plate).name, Is.EqualTo(plate), "RoomView goes by it");
            Assert.That(Art.Plate(plate).rect.size, Is.EqualTo(new Vector2(Wide, High)));
        }

        [Test]
        public void NoOtherPlate_HasACrowd([Values("kasia_bar", "kasia_bar_night_4", "kasia_backroom_night", "motel_office_night")] string plate)
        {
            Assert.That(RoomCrowd.Has(plate), Is.False);
            Assert.That(RoomCrowd.For(plate), Is.Null);
        }

        [Test]
        public void EveryoneInTheList_HasAPicture_ThatFitsOnThePlate([ValueSource(nameof(Plates))] string plate)
        {
            using var crowd = RoomCrowd.For(plate);
            Assert.That(crowd, Is.Not.Null, "run tools/make_crowd.py");
            Assert.That(crowd.Groups, Is.Not.Empty);
            foreach (var group in crowd.Groups)
            {
                Assert.That(group.Where.xMin >= 0 && group.Where.yMin >= 0 && group.Where.xMax <= Wide && group.Where.yMax <= High, Is.True, group.Name);
                Assert.That(group.Picture.width, Is.LessThan(Wide), group.Name);
            }
        }

        [Test]
        public void ItGetsBusier_FromTheDayToTheWeekend()
        {
            int In(string plate)
            {
                using var crowd = RoomCrowd.For(plate);
                return crowd.Groups.Count;
            }
            Assert.That(In("kasia_bar_night"), Is.LessThan(In("kasia_bar_night_2")));
            Assert.That(In("kasia_bar_night_2"), Is.LessThan(In("kasia_bar_night_weekend")));
        }

        [Test]
        public void WhoeversNearer_IsInFront()
        {
            using var crowd = RoomCrowd.For("kasia_bar_night_weekend");
            var names = crowd.Groups.Select(g => g.Name).ToList();
            Assert.That(names.IndexOf("middle_booth_5"), Is.LessThan(names.IndexOf("middle_5")));
            Assert.That(names.IndexOf("middle_5"), Is.LessThan(names.IndexOf("front_5")));
        }

        [Test]
        public void PutBackTogether_ItsThePainting([ValueSource(nameof(Plates))] string plate)
        {
            Color32[] drawn = Draw(plate, _ => 0), painting = Painting(plate), room = Pixels(RoomCrowd.Room());
            Assert.That(Off(drawn, painting), Is.LessThan(12), "of 255");
            Assert.That(Off(drawn, painting, FrontTable), Is.LessThan(14), "whoever's at the near table");
            if (plate != "kasia_bar_night" && plate != "kasia_bar_day_2")
                Assert.That(Off(drawn, painting, FrontTable), Is.LessThan(Off(room, painting, FrontTable)), "nearer than with nobody there");
        }

        [Test]
        public void EveryVisit_IsAsBusyAsTheTime_OneGroupToASpot_AndNoneWithoutWhoTheyNeed([ValueSource(nameof(Plates))] string plate)
        {
            var needs = JsonUtility.FromJson<List>(Art.RoomList("kasia_bar_crowd").text).pieces.ToDictionary(p => p.name, p => p.needs);
            var busy = plate.Contains("weekend") ? Busy.WeekendNight : plate.Contains("day") ? Busy.ByDay : plate == "kasia_bar_night" ? Busy.SlowNight : Busy.Weeknight;
            var visit = new RoomVisit(1);
            var crowds = new HashSet<string>();
            for (int i = 0; i < 40; i++, visit.Begin())
            {
                var who = Who(plate, visit);
                crowds.Add(string.Join(" ", who));
                Assert.That(Who(plate, visit), Is.EqualTo(who), "they stay for the whole visit");
                foreach (string name in who)
                    Assert.That(needs[name].Length == 0 || needs[name].Any(who.Contains), Is.True, $"{name} in {string.Join(" ", who)}");
                if (plate.EndsWith("closed")) continue;
                Assert.That(who.Count, Is.InRange(CrowdSizes.Fewest(busy), CrowdSizes.Most(busy)));
                Assert.That(who.Select(n => n.Substring(0, n.LastIndexOf('_'))), Is.Unique);
                Assert.That(who, Has.None.EndsWith("_closed"));
            }
            Assert.That(crowds.Count, plate.EndsWith("closed") ? Is.EqualTo(1) : Is.GreaterThan(10));
        }

        [Test]
        public void EveryGroup_TurnsUp_SomeWeekend()
        {
            var all = JsonUtility.FromJson<List>(Art.RoomList("kasia_bar_crowd").text).pieces.Select(p => p.name).Where(n => !n.EndsWith("_closed"));
            var seen = new HashSet<string>();
            var visit = new RoomVisit(1);
            for (int i = 0; i < 150; i++, visit.Begin()) seen.UnionWith(Who("kasia_bar_night_weekend", visit));
            Assert.That(all.Except(seen), Is.Empty);
        }

        [Test]
        public void TheTelevisions_CutFromShotToShot_AndOnlyTheirScreensDo()
        {
            const string plate = "kasia_bar_night_closed";
            var motion = new RoomMotion();
            Color32[] painted = Draw(plate, _ => 0), asPainted = Draw(plate, _ => 0, null, _ => Shot.Painted);
            Assert.That(Off(painted, asPainted), Is.LessThan(0.5f));
            var screens = new[] { new RectInt(125, 170, 75, 90), new RectInt(230, 205, 55, 75), new RectInt(308, 230, 42, 65) };
            Color32[] at = Draw(plate, _ => 0, null, i => motion.ShotAt(2, i)), later = Draw(plate, _ => 0, null, i => motion.ShotAt(12, i));
            foreach (var screen in screens) Assert.That(Off(at, later, screen), Is.GreaterThan(8), screen.ToString());
            Assert.That(Off(at, later, new RectInt(400, 0, 1200, 900)), Is.Zero);
        }

        static List<string> Who(string plate, RoomVisit visit)
        {
            using var crowd = RoomCrowd.For(plate, visit);
            return crowd.Groups.Select(g => g.Name).ToList();
        }

        [System.Serializable]
        sealed class List
        {
            public Piece[] pieces;
        }

        [System.Serializable]
        sealed class Piece
        {
            public string name;
            public string[] needs;
        }

        [Test]
        public void ACandle_LightsWhoeversNearIt()
        {
            const string plate = "kasia_bar_night_weekend";
            int candle = System.Array.FindIndex(RoomLights.For(plate), l => (Vector2)l == Candle);
            Assert.That(candle, Is.Not.Negative);
            Color32[] asPainted = Draw(plate, _ => 0), brighter = Draw(plate, i => i == candle ? 0.3f : 0);
            // Her sweater, beside the candle.
            float Red(Color32[] pixels) => Average(pixels, new RectInt(900, 560, 40, 30));
            Assert.That(Red(brighter), Is.GreaterThan(Red(asPainted)));
            Assert.That(brighter[At(Ceiling)].r, Is.EqualTo(asPainted[At(Ceiling)].r).Within(1));
        }

        static Color32[] Draw(string plate, System.Func<int, float> brighter, RoomVisit visit = null, System.Func<int, Shot> shot = null)
        {
            var sprite = Art.Plate(plate);
            using var room = RoomSkin.For(sprite, visit);
            using var picture = new RoomPicture(room.Size);
            picture.Draw(room, sprite.texture, brighter, shot: shot);
            return Pixels(picture.Texture);
        }

        static float Average(Color32[] pixels, RectInt part)
        {
            float sum = 0;
            foreach (var at in part.allPositionsWithin) sum += pixels[At(at)].r;
            return sum / (part.width * part.height);
        }

        static float Off(Color32[] a, Color32[] b) => Off(a, b, new RectInt(0, 0, Wide, High));

        static float Off(Color32[] a, Color32[] b, RectInt part)
        {
            float off = 0;
            foreach (var at in part.allPositionsWithin) off += Mathf.Abs(a[At(at)].g - b[At(at)].g);
            return off / (part.width * part.height);
        }

        static int At(Vector2Int at) => (High - 1 - at.y) * Wide + at.x;

        /// <summary>The painting a plate's crowd was cut out of (tools/import_plates.py has which is which).</summary>
        static Color32[] Painting(string plate)
        {
            var file = new Dictionary<string, string>
            {
                ["kasia_bar_day"] = "1", ["kasia_bar_day_2"] = "2", ["kasia_bar_night"] = "2", ["kasia_bar_night_2"] = "3", ["kasia_bar_night_3"] = "4",
                ["kasia_bar_night_weekend"] = "5", ["kasia_bar_night_weekend_2"] = "6", ["kasia_bar_night_closed"] = "closed",
            }[plate];
            var picture = new Texture2D(2, 2);
            try
            {
                Assert.That(picture.LoadImage(File.ReadAllBytes(Path.Combine(Application.dataPath, $"../../Images/Locations/kasias_tap/inside_{file}.png"))), Is.True, file);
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
