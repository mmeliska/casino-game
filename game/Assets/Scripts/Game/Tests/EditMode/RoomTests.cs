using NUnit.Framework;
using Starflare.Game;
using UnityEngine;

namespace Starflare.Tests
{
    /// <summary>
    /// A plate as a 3D room: from where it was painted it's the painting, a step aside moves what's
    /// near more than what's far, and the view never strays further than the paintings can stand.
    /// </summary>
    public class RoomTests
    {
        static readonly string[] Plates =
        {
            "kasia_bar_day", "kasia_bar_day_2", "kasia_bar_night", "kasia_bar_night_2", "kasia_bar_night_3",
            "kasia_bar_night_weekend", "kasia_bar_night_weekend_2", "kasia_bar_night_closed",
        };

        [Test]
        public void ItsShaderIsFound() => Assert.That(Shader.Find(RoomPicture.ShaderName), Is.Not.Null);

        [Test]
        public void APlateWithoutOne_StaysPainted() => Assert.That(RoomSkin.Has("motel_lot_night"), Is.False);

        [Test]
        public void EveryPlateOfTheBar_HasARoom_ThatFits([ValueSource(nameof(Plates))] string plate)
        {
            var room = RoomSkin.Load(plate);
            Assert.That(room, Is.Not.Null, "run tools/make_room_3d.py");
            try
            {
                var painting = Art.Plate(plate).rect.size;
                Assert.That(room.Size.x / room.Size.y, Is.EqualTo(painting.x / painting.y).Within(0.01f));
                Assert.That(new Vector2(room.Layers.width, room.Layers.height), Is.EqualTo(room.Size), "resized on the way in: see ArtImporter");
                foreach (var mesh in room.Meshes) Assert.That(mesh.triangles, Is.Not.Empty, mesh.name);
                Assert.That(room.Lights, Is.Not.Empty);
            }
            finally
            {
                room.Dispose();
            }
        }

        [Test]
        public void FromWhereItWasPainted_ItsThePainting([ValueSource(nameof(Plates))] string plate)
        {
            var room = RoomSkin.Load(plate);
            var picture = new RoomPicture(room.Size);
            try
            {
                var painting = Pixels(Art.Plate(plate).texture);
                picture.Draw(room, Art.Plate(plate).texture, Vector3.zero, _ => 0);
                var drawn = Pixels(picture.Texture);
                float off = 0;
                for (int i = 0; i < drawn.Length; i++) off += Mathf.Abs(drawn[i].g - painting[i].g);
                Assert.That(off / drawn.Length, Is.LessThan(6), "of 255");
            }
            finally
            {
                picture.Dispose();
                room.Dispose();
            }
        }

        [Test]
        public void AStepAside_MovesWhatsNear_TheOtherWay_AndFurtherThanWhatsFar()
        {
            var room = RoomSkin.Load("kasia_bar_night");
            var picture = new RoomPicture(room.Size);
            try
            {
                var plate = Art.Plate("kasia_bar_night").texture;
                picture.Draw(room, plate, Vector3.zero, _ => 0);
                var before = Pixels(picture.Texture);
                picture.Draw(room, plate, new Vector3(4, 0, 0), _ => 0);
                var after = Pixels(picture.Texture);
                int stool = Moved(before, after, 425, 880), backWall = Moved(before, after, 985, 265);
                Assert.That(stool, Is.LessThan(-10), "the near stool goes left as you go right");
                Assert.That(backWall, Is.InRange(0, 4), "the back wall hardly moves");
            }
            finally
            {
                picture.Dispose();
                room.Dispose();
            }
        }

        [Test]
        public void TheView_Moves_ButNeverFar()
        {
            var motion = new RoomMotion();
            float least = float.MaxValue, most = float.MinValue;
            for (float s = 0; s < 120; s += 0.1f)
            {
                float x = motion.At(s, 0.5f, 0, 1).x;
                least = Mathf.Min(least, x);
                most = Mathf.Max(most, x);
                foreach (float edge in new[] { 0f, 1f }) Assert.That(Mathf.Abs(motion.At(s, edge, 1, 1).x), Is.LessThan(9));
            }
            Assert.That(most - least, Is.GreaterThan(5));
            Assert.That(motion.At(5, 0, 1, 0), Is.EqualTo(Vector3.zero), "for less motion it's the painting");
        }

        [Test]
        public void TheCandles_Flicker_ButStayNearAsPainted()
        {
            var motion = new RoomMotion();
            float least = float.MaxValue, most = float.MinValue;
            for (float s = 0; s < 30; s += 0.1f)
            {
                float light = motion.LightAt(s, 0, LightKind.Candle);
                least = Mathf.Min(least, light);
                most = Mathf.Max(most, light);
            }
            Assert.That(most - least, Is.GreaterThan(0.1f));
            Assert.That(Mathf.Max(most, -least), Is.LessThan(0.4f));
        }

        [Test]
        public void TheOffice_IsLit_InAllWeathers([Values("", "_rain", "_winter")] string weather, [Values("day", "night")] string time)
        {
            string tag = $"motel_office_{time}{weather}";
            var plate = Art.Plate(tag);
            var room = RoomSkin.For(plate);
            Assert.That(room, Is.Not.Null);
            var picture = new RoomPicture(room.Size);
            try
            {
                Assert.That(room.IsFlat, Is.True);
                Assert.That(room.Lights.Length, time == "night" ? Is.GreaterThan(4) : Is.EqualTo(4), "the river's lights are only on at night");
                Assert.That(room.Lights.Length, Is.LessThanOrEqualTo(RoomSkin.MaxLights));
                foreach (var light in room.Lights)
                    Assert.That(new Rect(Vector2.zero, room.Size).Contains((Vector2)light), Is.True, "off the plate");

                picture.Draw(room, plate.texture, Vector3.zero, _ => 0);
                // It's in layers: one painting of the room for every weather (RoomWindowTests has what's outside the glass).
                Color32[] asPainted = Pixels(picture.Texture), painting = Pixels(room.Window.Room);
                float off = 0;
                int solid = 0;
                for (int i = 0; i < painting.Length; i++)
                {
                    if (painting[i].a < 255) continue;
                    solid++;
                    off += Mathf.Abs(asPainted[i].g - painting[i].g);
                }
                Assert.That(solid, Is.GreaterThan(painting.Length / 2));
                Assert.That(off / solid, Is.LessThan(6), "of 255");

                // The table lamp up a little: its wall brightens, the far end of the counter doesn't.
                picture.Draw(room, plate.texture, Vector3.zero, i => i == 3 ? 0.2f : 0);
                var brighter = Pixels(picture.Texture);
                Assert.That(brighter[At(1590, 640)].r, Is.GreaterThan(asPainted[At(1590, 640)].r));
                Assert.That(brighter[At(200, 640)].r, Is.EqualTo(asPainted[At(200, 640)].r).Within(1));
            }
            finally
            {
                picture.Dispose();
                room.Dispose();
            }
        }

        [Test]
        public void APlateNobodysMarked_StaysPainted() => Assert.That(RoomSkin.For(Art.Plate("motel_lot_night")), Is.Null);

        [Test]
        public void ALamp_NeverStrobes()
        {
            var motion = new RoomMotion();
            foreach (LightKind kind in System.Enum.GetValues(typeof(LightKind)))
                for (float s = 0; s < 60; s += 0.05f)
                    Assert.That(Mathf.Abs(motion.LightAt(s, 1, kind)), Is.LessThan(0.6f), kind.ToString());
            // A tired one's drops are far enough apart to be a quirk.
            int dark = 0;
            for (float s = 0; s < 130; s += 0.01f) if (motion.LightAt(s, 0, LightKind.TiredLamp) < -0.17f) dark++;
            Assert.That(dark, Is.InRange(1, 200), "hundredths of a second in two minutes");
        }

        /// <summary>How far a patch of the picture went across, in the painting's pixels: wherever it matches best.</summary>
        static int Moved(Color32[] before, Color32[] after, int x, int y)
        {
            int best = 0;
            long least = long.MaxValue;
            for (int shift = -40; shift <= 40; shift++)
            {
                long off = 0;
                for (int dy = -20; dy <= 20; dy++)
                    for (int dx = -40; dx <= 40; dx++)
                        off += Mathf.Abs(before[At(x + dx, y + dy)].r - after[At(x + dx + shift, y + dy)].r);
                if (off >= least) continue;
                least = off;
                best = shift;
            }
            return best;
        }

        const int Wide = 1672, High = 941;

        static int At(int x, int y) => (High - 1 - y) * Wide + x;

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
