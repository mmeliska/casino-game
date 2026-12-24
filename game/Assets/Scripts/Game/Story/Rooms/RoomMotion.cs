using UnityEngine;

namespace Starflare.Game
{
    /// <summary>
    /// How the view of a 3D room moves, all of it to tune by eye. Where you're standing is measured
    /// in the painting's pixels: a step of 1 moves the back wall by 1 and something half as far off by 2.
    /// </summary>
    public sealed class RoomMotion
    {
        /// <summary>You're never quite still: how far you sway each way, across and up, and the seconds it takes.</summary>
        public Vector2 Sway = new Vector2(3.6f, 0.9f);
        public Vector2 SwaySeconds = new Vector2(13, 8.5f);

        /// <summary>How far you step in when someone starts talking, as a share of the way to something of nearness 1.</summary>
        public float StepIn = 0.014f;

        /// <summary>How far you step across, looking from one edge of the plate to the other on a portrait screen.</summary>
        public float LookSteps = 8;

        /// <summary>How much every light flickers: 1 is as designed.</summary>
        public float Flicker = 1;

        /// <summary>How far a lamp's light rises and falls, and the seconds between a tired one's drops.</summary>
        public float LampGlow = 0.34f, TiredSeconds = 13;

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

        /// <summary>
        /// Where you're standing at a moment: across, up and in. It goes by the clock alone, so two
        /// screens showing the same room (the place, then a scene there) agree.
        /// </summary>
        /// <param name="column">The column of the plate in the middle of the screen, 0 to 1.</param>
        /// <param name="talk">How far into a conversation, 0 to 1.</param>
        public Vector3 At(float seconds, float column, float talk, float movement)
        {
            float across = Mathf.Sin(seconds * 2 * Mathf.PI / SwaySeconds.x) + 0.3f * Mathf.Sin(seconds * 2 * Mathf.PI / (SwaySeconds.x * 0.43f) + 1);
            float up = Mathf.Sin(seconds * 2 * Mathf.PI / SwaySeconds.y + 2);
            return new Vector3(across * Sway.x + (column - 0.5f) * LookSteps, up * Sway.y, StepIn * talk) * movement;
        }

        /// <summary>How much brighter or dimmer a light is than painted: by its <see cref="LightKind"/>.</summary>
        public float LightAt(float seconds, int light, LightKind kind)
        {
            float t = seconds + light * 7.31f;
            switch (kind)
            {
                case LightKind.Television:
                    float shot = Mathf.Floor(t / 1.7f);
                    return Flicker * (0.09f * Mathf.Sin(shot * 12.9f) + 0.03f * Mathf.Sin(t * 5));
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
