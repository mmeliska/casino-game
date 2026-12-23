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

        float Glow(float t, int light) => LampGlow * (Mathf.PerlinNoise(t * 0.45f, light * 6.7f) - 0.5f);
    }
}
