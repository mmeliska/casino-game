using NUnit.Framework;
using Starflare.Game;
using UnityEngine;

namespace Starflare.Tests
{
    /// <summary>
    /// A room in layers: one painting of the room, see-through at the glass, looks like each of the
    /// plates it stands in for, and only what's outside the glass moves.
    /// </summary>
    public class RoomWindowTests
    {
        static readonly string[] Plates =
        {
            "motel_office_day", "motel_office_day_rain", "motel_office_day_winter",
            "motel_office_night", "motel_office_night_rain", "motel_office_night_winter",
        };

        const int Wide = 1670, High = 942;

        // On the plate, y down: the middle of the window's left pane, and the desk.
        static readonly RectInt Glass = new RectInt(1215, 290, 200, 210), Desk = new RectInt(60, 560, 600, 200);

        [Test]
        public void EveryPlateOfTheOffice_HasItsView_TheSizeItsPlacedAt([ValueSource(nameof(Plates))] string plate)
        {
            var window = RoomWindow.For(plate);
            Assert.That(window, Is.Not.Null, "run tools/make_window_views.py");
            Assert.That(new Vector2(window.View.width, window.View.height), Is.EqualTo(window.Where.size));
            Assert.That(new Vector2(window.Room.width, window.Room.height), Is.EqualTo(Art.Plate(plate).rect.size));
            Assert.That(window.Dark, Is.EqualTo(plate.Contains("night")));
            Assert.That(window.Falling, Is.EqualTo(plate.EndsWith("rain") ? Falling.Rain : plate.EndsWith("winter") ? Falling.Snow : Falling.Nothing));
        }

        [Test]
        public void APlateThatHasntBeenSplit_HasNoWindow()
        {
            Assert.That(RoomWindow.For("motel_lot_night"), Is.Null);
            Assert.That(RoomWindow.For("kasia_bar_night"), Is.Null);
        }

        [Test]
        public void InLayers_ItLooksLikeThePlate([ValueSource(nameof(Plates))] string plate)
        {
            var drawn = Draw(plate, default);
            var painting = Pixels(Art.Plate(plate).texture);
            float off = 0;
            for (int i = 0; i < drawn.Length; i++) off += Mathf.Abs(drawn[i].g - painting[i].g);
            // The room's the night's, and the day's was painted a touch lighter.
            Assert.That(off / drawn.Length, Is.LessThan(14), "of 255");
            Assert.That(Mathf.Abs(Average(drawn, Glass) - Average(painting, Glass)), Is.LessThan(12), "the right view's in the window");
        }

        [Test]
        public void TheWeather_Moves_AndOnlyOutside([Values("motel_office_day_rain", "motel_office_night_rain", "motel_office_day_winter", "motel_office_night_winter")] string plate)
        {
            var window = RoomWindow.For(plate);
            var motion = new RoomMotion();
            Color32[] now = Draw(plate, motion.FallAt(5, window.Falling, window.Dark)), next = Draw(plate, motion.FallAt(5.2f, window.Falling, window.Dark));
            Assert.That(Changed(now, next, Glass), Is.GreaterThan(0.02f));
            Assert.That(Changed(now, next, Desk), Is.Zero);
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

        static Color32[] Draw(string plate, Fall fall)
        {
            var sprite = Art.Plate(plate);
            var room = RoomSkin.For(sprite);
            var picture = new RoomPicture(room.Size);
            try
            {
                picture.Draw(room, sprite.texture, Vector3.zero, _ => 0, fall);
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
