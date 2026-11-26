using Starflare.State;
using UnityEngine;
using static Starflare.Ui.UiKit;

namespace Starflare.Ui
{
    /// <summary>
    /// The weather icon by the clock, drawn white like the bar's other glyphs and tinted to the
    /// date's colour: the sun or moon, either behind a cloud, a cloud, and a cloud with rain, a
    /// lightning bolt or snowflakes under it. Cached for the run, like <see cref="UiKit"/>'s.
    /// </summary>
    public static class WeatherGlyphs
    {
        const int Size = 128;

        static Sprite _sun, _moon, _sunCloud, _moonCloud, _cloud, _rain, _storm, _snow;

        /// <summary>The icon for this sky; after dark the sun's places go to the moon.</summary>
        public static Sprite For(Sky sky, bool dark) => sky switch
        {
            Sky.Clear => dark ? Moon : Sun,
            Sky.PartlyCloudy => dark ? MoonCloud : SunCloud,
            Sky.Cloudy => Cloud,
            Sky.Rain => Rain,
            Sky.Storm => Storm,
            _ => Snow,
        };

        static Sprite Sun => Kept(ref _sun, () => Draw(Size, (x, y) => Rayed(x, y, 64, 64, 20, 30, 46, 8)));

        static Sprite Moon => Kept(ref _moon, () => Draw(Size, (x, y) => Fill(Crescent(x, y, 64, 64, 36))));

        static Sprite SunCloud => Kept(ref _sunCloud, () => Draw(Size, (x, y) =>
            Behind(Rayed(x, y, 46, 84, 15, 23, 34, 7), Puff(x, y, 72, 48, 0.85f))));

        static Sprite MoonCloud => Kept(ref _moonCloud, () => Draw(Size, (x, y) =>
            Behind(Fill(Crescent(x, y, 48, 82, 26)), Puff(x, y, 72, 48, 0.85f))));

        static Sprite Cloud => Kept(ref _cloud, () => Draw(Size, (x, y) => Fill(Puff(x, y, 64, 56, 1.1f))));

        static Sprite Rain => Kept(ref _rain, () => Draw(Size, (x, y) =>
        {
            float drops = Mathf.Min(Line(x, y, 46, 44, 38, 24), Mathf.Min(Line(x, y, 68, 44, 60, 24), Line(x, y, 90, 44, 82, 24)));
            return Mathf.Max(Fill(Puff(x, y, 64, 80, 0.95f)), Fill(drops - 4));
        }));

        static Sprite Storm => Kept(ref _storm, () => Draw(Size, (x, y) =>
        {
            float bolt = Mathf.Min(Line(x, y, 70, 52, 56, 32), Mathf.Min(Line(x, y, 56, 32, 74, 32), Line(x, y, 74, 32, 58, 8)));
            return Mathf.Max(Fill(Puff(x, y, 64, 80, 0.95f)), Fill(bolt - 4));
        }));

        static Sprite Snow => Kept(ref _snow, () => Draw(Size, (x, y) =>
            Mathf.Max(Fill(Puff(x, y, 64, 80, 0.95f)),
                Mathf.Max(Flake(x, y, 42, 36), Mathf.Max(Flake(x, y, 64, 22), Flake(x, y, 86, 36))))));

        /// <summary>
        /// A drawn sprite, kept for the run but drawn again if Unity has destroyed it (leaving
        /// Play Mode in the editor does), which <c>??=</c> can't see.
        /// </summary>
        static Sprite Kept(ref Sprite slot, System.Func<Sprite> draw)
        {
            if (slot == null) slot = draw();
            return slot;
        }

        /// <summary>A cloud: three round tops on a flat base, centred on its middle, as a signed distance.</summary>
        static float Puff(float x, float y, float centreX, float centreY, float scale)
        {
            float u = (x - centreX) / scale, v = (y - centreY) / scale;
            float left = Disc(u, v, -22, 2, 16), top = Disc(u, v, 2, 12, 22), right = Disc(u, v, 24, 0, 14);
            float baseline = Box(u, v, 0, -6, 38, 10, 10);
            return Mathf.Min(Mathf.Min(left, top), Mathf.Min(right, baseline)) * scale;
        }

        /// <summary>A disc with rays round it, as coverage.</summary>
        static float Rayed(float x, float y, float centreX, float centreY, float radius, float raysFrom, float raysTo, float rayWidth)
        {
            float rays = float.MaxValue;
            for (int i = 0; i < 8; i++)
            {
                float angle = i * Mathf.PI / 4, dx = Mathf.Cos(angle), dy = Mathf.Sin(angle);
                rays = Mathf.Min(rays, Line(x, y, centreX + dx * raysFrom, centreY + dy * raysFrom, centreX + dx * raysTo, centreY + dy * raysTo));
            }
            return Mathf.Max(Fill(Disc(x, y, centreX, centreY, radius)), Fill(rays - rayWidth / 2));
        }

        /// <summary>A crescent moon opening to the upper right, as a signed distance.</summary>
        static float Crescent(float x, float y, float centreX, float centreY, float radius) =>
            Mathf.Max(Disc(x, y, centreX, centreY, radius), -Disc(x, y, centreX + radius * 0.45f, centreY + radius * 0.35f, radius * 0.82f));

        /// <summary>A six-armed snowflake.</summary>
        static float Flake(float x, float y, float centreX, float centreY)
        {
            const float arm = 9;
            float distance = float.MaxValue;
            for (int i = 0; i < 3; i++)
            {
                float angle = Mathf.PI / 2 + i * Mathf.PI / 3, dx = Mathf.Cos(angle) * arm, dy = Mathf.Sin(angle) * arm;
                distance = Mathf.Min(distance, Line(x, y, centreX - dx, centreY - dy, centreX + dx, centreY + dy));
            }
            return Fill(distance - 2.5f);
        }

        /// <summary>Something behind a cloud: the cloud whole, and the thing only where it clears the cloud by a gap.</summary>
        static float Behind(float coverage, float cloud) => Mathf.Max(Fill(cloud), coverage * Mathf.Clamp01(cloud - 5.5f));

        static float Disc(float x, float y, float centreX, float centreY, float radius) =>
            Mathf.Sqrt((x - centreX) * (x - centreX) + (y - centreY) * (y - centreY)) - radius;

        /// <summary>Distance from a point to the segment from (ax, ay) to (bx, by).</summary>
        static float Line(float x, float y, float ax, float ay, float bx, float by)
        {
            float px = x - ax, py = y - ay, ex = bx - ax, ey = by - ay;
            float t = Mathf.Clamp01((px * ex + py * ey) / (ex * ex + ey * ey));
            float dx = px - ex * t, dy = py - ey * t;
            return Mathf.Sqrt(dx * dx + dy * dy);
        }
    }
}
