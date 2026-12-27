using System.Collections.Generic;
using UnityEngine;

namespace Starflare.Game
{
    /// <summary>What a light in a room is, which is how it flickers (<see cref="RoomMotion.LightAt"/>).</summary>
    public enum LightKind
    {
        /// <summary>A flame: it gutters.</summary>
        Candle,

        /// <summary>What televisions throw on the room round them, cutting from shot to shot. Their screens are <see cref="RoomLights.Screens"/>.</summary>
        Television,

        /// <summary>A bulb in a shade: it warms and dims a little, slowly.</summary>
        Lamp,

        /// <summary>A fitting past its best: a lamp that drops out for a moment now and then.</summary>
        TiredLamp,

        /// <summary>A light across the water: it twinkles.</summary>
        FarLight,
    }

    /// <summary>
    /// The lights in the places in layers (<see cref="RoomSkin"/>). Each is where it is on the plate, in the painting's
    /// pixels, its reach, and its kind. A new place is a few lines here. A plate gets every row
    /// its tag starts with and contains, so the weather's variants share. A full stop is the end of
    /// the tag: "_night." is only a clear night.
    /// </summary>
    public static class RoomLights
    {
        static readonly (string place, string when, Vector4[] lights)[] Rows =
        {
            // The candles along the bar and on the tables, then the television. They're lit when nobody's in, so they're the room's.
            ("kasia_bar", "", new[]
            {
                Light(135, 595, 95, LightKind.Candle), Light(512, 445, 60, LightKind.Candle), Light(985, 466, 70, LightKind.Candle), Light(1070, 588, 105, LightKind.Candle),
                Light(693, 371, 60, LightKind.Candle), Light(959, 372, 60, LightKind.Candle), Light(1183, 372, 60, LightKind.Candle), Light(1328, 447, 60, LightKind.Candle),
                Light(1602, 515, 95, LightKind.Candle),
                Light(235, 215, 190, LightKind.Television),
            }),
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
            // The lamps on the dresser and by the bed: they're out by day.
            ("motel_room", "_night", new[] { Light(50, 355, 230, LightKind.Lamp), Light(1422, 355, 200, LightKind.Lamp) }),
            // The lamps along the far bank, which aren't in the same places in the rain. In the snow there are none.
            ("motel_room", "_night.", new[]
            {
                Light(816, 358, 24, LightKind.FarLight), Light(845, 348, 24, LightKind.FarLight), Light(891, 357, 24, LightKind.FarLight), Light(985, 357, 24, LightKind.FarLight),
                Light(1067, 359, 24, LightKind.FarLight), Light(1205, 345, 24, LightKind.FarLight), Light(1253, 359, 24, LightKind.FarLight),
            }),
            ("motel_room", "_night_rain", new[]
            {
                Light(774, 361, 24, LightKind.FarLight), Light(804, 362, 24, LightKind.FarLight), Light(849, 361, 24, LightKind.FarLight), Light(959, 361, 24, LightKind.FarLight),
                Light(1079, 361, 24, LightKind.FarLight), Light(1173, 361, 24, LightKind.FarLight), Light(1230, 361, 24, LightKind.FarLight), Light(1247, 361, 24, LightKind.FarLight),
            }),
        };

        /// <summary>
        /// The televisions' screens, each by its corners on the plate: top left, top right, bottom
        /// right, bottom left. What's on them changes (<see cref="RoomMotion.ShotAt"/>).
        /// </summary>
        static readonly (string place, Vector2[] corners)[] Televisions =
        {
            // Over the bottles at Kasia's: the hockey, the two men at the desk, the ball game.
            ("kasia_bar", new[] { new Vector2(119, 125), new Vector2(215.5f, 162.5f), new Vector2(204.5f, 286), new Vector2(107, 269) }),
            ("kasia_bar", new[] { new Vector2(225, 167), new Vector2(296, 195), new Vector2(288, 299.5f), new Vector2(214.5f, 288) }),
            ("kasia_bar", new[] { new Vector2(305, 198.5f), new Vector2(360, 220), new Vector2(351.5f, 308.5f), new Vector2(296.5f, 299) }),
        };

        /// <summary>The televisions on a plate, each by its four corners.</summary>
        public static Vector2[][] Screens(string plate)
        {
            var screens = new List<Vector2[]>();
            foreach (var (place, corners) in Televisions)
                if (plate.StartsWith(place + "_")) screens.Add(corners);
            return screens.ToArray();
        }

        /// <summary>The lights on a plate; none for a plate nobody's marked.</summary>
        public static Vector4[] For(string plate)
        {
            var lights = new List<Vector4>();
            foreach (var (place, when, row) in Rows)
                if (plate.StartsWith(place + "_") && (plate + ".").Contains(when)) lights.AddRange(row);
            return lights.ToArray();
        }

        static Vector4 Light(float x, float y, float reach, LightKind kind) => new Vector4(x, y, reach, (float)kind);
    }
}
