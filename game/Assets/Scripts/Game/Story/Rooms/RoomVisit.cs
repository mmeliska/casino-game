using System;
using UnityEngine;

namespace Starflare.Game
{
    /// <summary>
    /// One visit to a place, for whoever's in when you get there (<see cref="RoomCrowd"/>): they stay
    /// through every scene and game till you next arrive somewhere, and then it's other people
    /// (Mike, 2026-12-25). The city owns it and hands it to whatever shows a plate.
    /// </summary>
    public sealed class RoomVisit
    {
        readonly System.Random _random;

        /// <summary>What the crowd's drawn from: a new one each visit.</summary>
        public int Seed { get; private set; }

        /// <param name="seed">Fixes every visit's crowd, for tests.</param>
        public RoomVisit(int? seed = null)
        {
            _random = seed.HasValue ? new System.Random(seed.Value) : new System.Random();
            Begin();
        }

        /// <summary>You've arrived somewhere: someone else is in.</summary>
        public void Begin()
        {
            int was = Seed;
            while (Seed == was) Seed = _random.Next(1, int.MaxValue);
        }
    }

    /// <summary>How busy Kasia's is when you walk in.</summary>
    public enum Busy
    {
        ByDay,

        /// <summary>One weeknight in three, night one among them: "nearly empty".</summary>
        SlowNight,

        Weeknight,
        WeekendNight,
    }

    /// <summary>
    /// The most groups in at Kasia's for how busy it is, of the eight places they sit; a visit has
    /// that many or up to two fewer. To tune in play: the debug panel sets them, and this device keeps it.
    /// </summary>
    public static class CrowdSizes
    {
        public const int Spots = 8;

        const string Key = "debug.crowd.";
        const int Fewer = 2;

        static int Default(Busy busy) => busy switch
        {
            Busy.ByDay => 3,
            Busy.SlowNight => 2,
            Busy.Weeknight => 5,
            _ => 8,
        };

        public static int Most(Busy busy) => Mathf.Clamp(PlayerPrefs.GetInt(Key + busy, Default(busy)), 1, Spots);

        public static int Fewest(Busy busy) => Math.Max(1, Most(busy) - Fewer);

        public static void SetMost(Busy busy, int groups)
        {
            PlayerPrefs.SetInt(Key + busy, groups);
            PlayerPrefs.Save();
        }
    }
}
