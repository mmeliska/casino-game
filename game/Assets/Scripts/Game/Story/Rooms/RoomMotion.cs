using UnityEngine;

namespace Starflare.Game
{
    /// <summary>
    /// How a place in layers moves, all of it to tune by eye: its lights flicker, and the rain or
    /// snow falls outside. The view itself holds still (Mike, 2026-12-22).
    /// </summary>
    public sealed class RoomMotion
    {
        /// <summary>How much every light flickers: 1 is as designed.</summary>
        public float Flicker = 1;

        /// <summary>How far a lamp's light rises and falls, and the seconds between a tired one's drops.</summary>
        public float LampGlow = 0.34f, TiredSeconds = 13;

        /// <summary>
        /// A television: about how long it holds a shot, the closest a shot goes in on the picture,
        /// how much darker and brighter than painted one can be (much brighter and the ice goes
        /// white), and how far one leans to blue or to amber.
        /// </summary>
        public float ShotSeconds = 3.4f, ShotClose = 1.8f, ShotDim = 0.45f, ShotBright = 0.12f, ShotColour = 0.14f;

        /// <summary>How much of a change on the screens shows on the room round them.</summary>
        public float ScreenGlow = 0.2f;

        /// <summary>
        /// How the rain and the snow outside a window fall: the plate's pixels a second for the far,
        /// the middle and the near of it, how far it leans for each pixel down, how much of it there
        /// is (0 to 1), and how strongly it shows by day and after dark.
        /// </summary>
        public Vector3 RainSpeed = new Vector3(420, 620, 860), SnowSpeed = new Vector3(16, 27, 44);
        public float RainSlant = 0.22f, SnowSlant = 0.1f, RainAmount = 0.55f, SnowAmount = 0.6f;
        public Vector2 RainStrength = new Vector2(0.6f, 0.34f), SnowStrength = new Vector2(0.95f, 0.7f);

        /// <summary>The seconds between drops landing on one spot of wet ground, rings and all.</summary>
        public float SplashSeconds = 1.1f;

        /// <summary>The height of a drop's and a flake's cell, far, middle and near, and how many the pattern runs before it repeats: both as in the shader.</summary>
        static readonly Vector3 RainCell = new Vector3(44, 72, 120), SnowCell = new Vector3(9, 16, 27);
        const float Repeats = 256;

        /// <summary>How much brighter or dimmer a light is than painted: by its <see cref="LightKind"/>.</summary>
        public float LightAt(float seconds, int light, LightKind kind)
        {
            float t = seconds + light * 7.31f;
            switch (kind)
            {
                case LightKind.Television:
                    float shot = Mathf.Floor(ShotTime(seconds, light));
                    return Flicker * ScreenGlow * (Chance(shot, light) * 2 - 1 + 0.15f * Mathf.Sin(t * 5));
                case LightKind.Lamp:
                    return Flicker * Glow(t, light);
                case LightKind.TiredLamp:
                    // Every so often, two quick drops.
                    float into = Mathf.Repeat(t, TiredSeconds);
                    bool dropped = into < 0.07f || into > 0.16f && into < 0.21f;
                    return Flicker * (Glow(t, light) - (dropped ? 0.22f : 0));
                case LightKind.FarLight:
                    return Flicker * 0.9f * (Mathf.PerlinNoise(t * 1.6f, light * 4.1f) - 0.5f);
            }
            float gutter = Mathf.PerlinNoise(t * 3.1f, light * 3.7f) - 0.5f, slow = Mathf.PerlinNoise(t * 0.7f, light * 5.3f + 40) - 0.5f;
            return Flicker * (gutter * 0.4f + slow * 0.3f);
        }

        /// <summary>
        /// What a television's showing: its painted picture, cut like a broadcast. Each shot is the
        /// whole of it or closer in on some part, drifting slowly, in light of its own.
        /// </summary>
        public Shot ShotAt(float seconds, int screen)
        {
            float time = ShotTime(seconds, screen), shot = Mathf.Floor(time), into = time - shot;
            // One in three shows the lot.
            float closer = Mathf.Max(0, Chance(shot, screen + 10) * 1.5f - 0.5f);
            float zoom = 1 + closer * (ShotClose - 1) + 0.03f * into, edge = 0.5f / zoom;
            Vector2 from = new Vector2(Chance(shot, screen + 20), Chance(shot, screen + 30)), to = new Vector2(Chance(shot, screen + 40), Chance(shot, screen + 50));
            var middle = Vector2.Lerp(from, to, 0.25f + 0.3f * into);
            middle = new Vector2(Mathf.Lerp(edge, 1 - edge, middle.x), Mathf.Lerp(edge, 1 - edge, middle.y));
            float bright = 1 + Flicker * (Mathf.Lerp(-ShotDim, ShotBright, Chance(shot, screen + 60)) + 0.04f * Mathf.Sin(seconds * 9 + screen * 2));
            float cool = Flicker * ShotColour * (Chance(shot, screen + 70) * 2 - 1);
            return new Shot(middle, zoom, new Color(bright * (1 - cool), bright, bright * (1 + cool)));
        }

        /// <summary>Counted in shots: some are held longer than others, and no two screens cut together.</summary>
        float ShotTime(float seconds, int screen)
        {
            float t = seconds / ShotSeconds * (1 + 0.13f * (screen % 3)) + screen * 7.31f;
            return t + 0.25f * Mathf.Sin(t * 2.3f);
        }

        /// <summary>A number from 0 to 1 that's this shot's own.</summary>
        static float Chance(float shot, int which) => Mathf.Repeat(Mathf.Sin(shot % 1000 * 12.9898f + which * 78.233f) * 437.585f, 1);

        /// <summary>The rain or snow outside a window at a moment.</summary>
        public Fall FallAt(float seconds, Falling kind, bool dark)
        {
            if (kind == Falling.Nothing) return default;
            bool rain = kind == Falling.Rain;
            Vector3 speed = rain ? RainSpeed : SnowSpeed, cell = rain ? RainCell : SnowCell;
            var strength = rain ? RainStrength : SnowStrength;
            // Counted in cells, starting over with the pattern, so it stays exact however long you sit there.
            float Cells(int depth) => (float)((double)seconds * speed[depth] / cell[depth] % Repeats);
            return new Fall(kind, rain ? RainAmount : SnowAmount, dark ? strength.y : strength.x, rain ? RainSlant : SnowSlant,
                new Vector3(Cells(0), Cells(1), Cells(2)),
                rain ? (float)((double)seconds / SplashSeconds % Repeats) : Mathf.Repeat(seconds * 0.9f, 2 * Mathf.PI));
        }

        float Glow(float t, int light) => LampGlow * (Mathf.PerlinNoise(t * 0.45f, light * 6.7f) - 0.5f);
    }

    /// <summary>What's on a television at one moment (<see cref="RoomMotion.ShotAt"/>).</summary>
    public readonly struct Shot
    {
        /// <summary>The painted picture, as it is.</summary>
        public static readonly Shot Painted = new Shot(new Vector2(0.5f, 0.5f), 1, Color.white);

        /// <summary>The middle of what it shows, across and down its painted picture from 0 to 1.</summary>
        public readonly Vector2 Middle;

        /// <summary>How far in: 2 shows half the picture's width.</summary>
        public readonly float Zoom;

        public readonly Color Light;

        public Shot(Vector2 middle, float zoom, Color light)
        {
            Middle = middle;
            Zoom = zoom;
            Light = light;
        }
    }

    /// <summary>The rain or snow outside a window at one moment, for the shader (<see cref="RoomMotion.FallAt"/>).</summary>
    public readonly struct Fall
    {
        public readonly Falling Kind;

        /// <summary>How much there is, how strongly it shows, and how far it leans for each pixel down.</summary>
        public readonly float Amount, Strength, Slant;

        /// <summary>How many cells the far, the middle and the near have come down.</summary>
        public readonly Vector3 Fallen;

        /// <summary>Where a flake's sway is in its round, 0 to 2 pi. In rain, how many drops have landed on each spot of wet ground.</summary>
        public readonly float Drift;

        public Fall(Falling kind, float amount, float strength, float slant, Vector3 fallen, float drift)
        {
            Kind = kind;
            Amount = amount;
            Strength = strength;
            Slant = slant;
            Fallen = fallen;
            Drift = drift;
        }
    }
}
