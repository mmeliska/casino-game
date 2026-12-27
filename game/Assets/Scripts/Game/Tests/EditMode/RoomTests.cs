using System.Linq;
using NUnit.Framework;
using Starflare.Game;
using UnityEngine;

namespace Starflare.Tests
{
    /// <summary>
    /// A place in layers and its lights: they flicker, never far from as painted and never a strobe,
    /// and light only what's near them.
    /// </summary>
    public class RoomTests
    {
        [Test]
        public void ItsShaderIsFound() => Assert.That(Shader.Find(RoomPicture.ShaderName), Is.Not.Null);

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
                Assert.That(room.Lights.Length, time == "night" ? Is.GreaterThan(4) : Is.EqualTo(4), "the river's lights are only on at night");
                Assert.That(room.Lights.Length, Is.LessThanOrEqualTo(RoomSkin.MaxLights));
                foreach (var light in room.Lights)
                    Assert.That(new Rect(Vector2.zero, room.Size).Contains((Vector2)light), Is.True, "off the plate");

                picture.Draw(room, plate.texture, _ => 0);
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
                picture.Draw(room, plate.texture, i => i == 3 ? 0.2f : 0);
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
        public void TheMotelRoomsLamps_AreOnlyLitAtNight([Values("", "_rain", "_winter")] string weather)
        {
            Assert.That(RoomLights.For("motel_room_day" + weather), Is.Empty);
            var night = RoomLights.For("motel_room_night" + weather);
            Assert.That(night.Count(light => light.w == (float)LightKind.Lamp), Is.EqualTo(2));
            Assert.That(night.Length, Is.LessThanOrEqualTo(RoomSkin.MaxLights));
            Assert.That(night.Any(light => light.w == (float)LightKind.FarLight), Is.EqualTo(weather != "_winter"), "the far bank's lamps");
        }

        [Test]
        public void APlateNobodysMarked_StaysPainted() => Assert.That(RoomSkin.For(Art.Plate("motel_lot_night")), Is.Null);

        [Test]
        public void ATelevision_ChangesEnoughToSee_ButCutsNoFasterThanABroadcast()
        {
            var motion = new RoomMotion();
            for (int screen = 0; screen < 3; screen++)
            {
                float least = float.MaxValue, most = float.MinValue, lastCut = 0, zoom = 0;
                var middle = Vector2.zero;
                for (float s = 0; s < 60; s += 0.05f)
                {
                    var shot = motion.ShotAt(s, screen);
                    least = Mathf.Min(least, shot.Light.g);
                    most = Mathf.Max(most, shot.Light.g);
                    float edge = 0.5f / shot.Zoom - 0.001f;
                    Assert.That(shot.Middle.x >= edge && shot.Middle.x <= 1 - edge && shot.Middle.y >= edge && shot.Middle.y <= 1 - edge, Is.True, "past the edge of its picture");
                    if (s > 0 && (Mathf.Abs(shot.Zoom - zoom) > 0.02f || (shot.Middle - middle).magnitude > 0.05f))
                    {
                        Assert.That(s - lastCut, lastCut > 0 ? Is.GreaterThan(1.2f) : Is.Positive);
                        lastCut = s;
                    }
                    (zoom, middle) = (shot.Zoom, shot.Middle);
                }
                Assert.That(lastCut, Is.GreaterThan(30));
                Assert.That(most - least, Is.GreaterThan(0.4f));
                Assert.That(most, Is.LessThan(1.2f), "the ice would go white");
            }
        }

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
