using Starflare.Bowling;
using UnityEngine;

namespace Starflare.Game
{
    /// <summary>
    /// How far behind the foul line the bowling lane's camera sits, in feet: a device setting,
    /// kept like the bowling hand, while the distance is picked on a phone (the look pass,
    /// phase 5; Mike, 2026-12-06). The debug panel sets it; once it's picked, the number goes
    /// into <see cref="LaneProjection.DefaultEye"/> and this can go.
    /// </summary>
    public static class LaneCamera
    {
        const string Key = "debug.bowling.eye";

        /// <summary>The distances the panel offers, in feet: the plan starts at 30; 60 is the old long lens.</summary>
        public static readonly int[] Choices = { 20, 25, 30, 35, 40, 50, 60 };

        public static double EyeFt
        {
            get => PlayerPrefs.GetFloat(Key, (float)LaneProjection.DefaultEye);
            set
            {
                PlayerPrefs.SetFloat(Key, (float)value);
                PlayerPrefs.Save();
            }
        }
    }
}
