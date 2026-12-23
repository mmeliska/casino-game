using System.Collections.Generic;
using UnityEngine;

namespace Starflare.Game
{
    /// <summary>What a light in a room is, which is how it flickers (<see cref="RoomMotion.LightAt"/>).</summary>
    public enum LightKind
    {
        /// <summary>A flame: it gutters.</summary>
        Candle,

        /// <summary>It cuts from shot to shot.</summary>
        Television,

        /// <summary>A bulb in a shade: it warms and dims a little, slowly.</summary>
        Lamp,

        /// <summary>A fitting past its best: a lamp that drops out for a moment now and then.</summary>
        TiredLamp,

        /// <summary>A light across the water: it twinkles.</summary>
        FarLight,
    }

    /// <summary>
    /// The lights in the plates that haven't been made into 3D rooms: with the view held still
    /// (Mike, 2026-12-22) they're all a room needs. Each is where it is on the plate, in the painting's
    /// pixels, its reach, and its kind. A new place is a few lines here. A plate gets every row
    /// its tag starts with and contains, so the weather's variants share.
    /// </summary>
    public static class RoomLights
    {
        static readonly (string place, string when, Vector4[] lights)[] Rows =
        {
            ("motel_office", "", new[]
            {
                Light(622, 57, 330, LightKind.TiredLamp),
                Light(115, 222, 110, LightKind.Lamp),
                Light(640, 395, 150, LightKind.Lamp),
                Light(1598, 533, 280, LightKind.Lamp),
            }),
            // The path along the river, then the far bank.
            ("motel_office", "_night", new[]
            {
                Light(1259, 425, 34, LightKind.Lamp), Light(1482, 430, 34, LightKind.Lamp),
                Light(1222, 392, 24, LightKind.FarLight), Light(1268, 390, 24, LightKind.FarLight), Light(1322, 391, 24, LightKind.FarLight),
                Light(1376, 392, 24, LightKind.FarLight), Light(1418, 391, 24, LightKind.FarLight), Light(1470, 392, 24, LightKind.FarLight),
                Light(1602, 391, 26, LightKind.FarLight),
            }),
        };

        /// <summary>The lights on a plate; none for a plate nobody's marked.</summary>
        public static Vector4[] For(string plate)
        {
            var lights = new List<Vector4>();
            foreach (var (place, when, row) in Rows)
                if (plate.StartsWith(place + "_") && plate.Contains(when)) lights.AddRange(row);
            return lights.ToArray();
        }

        static Vector4 Light(float x, float y, float reach, LightKind kind) => new Vector4(x, y, reach, (float)kind);
    }
}
