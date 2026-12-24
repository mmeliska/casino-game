using UnityEngine;

namespace Starflare.Game
{
    /// <summary>
    /// An experiment (Mike, 2026-12-22), to go with the 3D Kasia (<see cref="LiveFigures"/>): a plate
    /// shown as a 3D room wearing its own painting, where one's been made. Only Kasia's bar has so
    /// far. Off until the debug panel turns it on; this device remembers the pick. The motel office
    /// and Bridgehead are in layers, which isn't an experiment any more: they always show that way,
    /// whatever's picked here (<see cref="RoomWindow"/>; Mike, 2026-12-24).
    /// </summary>
    public static class LiveRooms
    {
        const string OnKey = "debug.art.rooms", MovementKey = "debug.art.rooms.movement";

        public static bool On
        {
            get => PlayerPrefs.GetInt(OnKey, 0) != 0;
            set
            {
                PlayerPrefs.SetInt(OnKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        /// <summary>How much the view moves: still (0) unless the debug panel says otherwise, only the lights flickering (Mike, 2026-12-22). 1 is all of <see cref="RoomMotion"/>.</summary>
        public static float Movement
        {
            get => PlayerPrefs.GetFloat(MovementKey, 0);
            set
            {
                PlayerPrefs.SetFloat(MovementKey, value);
                PlayerPrefs.Save();
            }
        }
    }
}
