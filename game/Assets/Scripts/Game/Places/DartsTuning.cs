using System;
using Starflare.Darts;
using UnityEngine;

namespace Starflare.Game
{
    /// <summary>
    /// The darts numbers the debug panel changes while the throw is tuned on a phone, each kept on
    /// this device like the lane's look (<see cref="LaneCamera"/>). Once they're picked they go
    /// into <see cref="DartsRules"/> and this can go.
    /// </summary>
    public static class DartsTuning
    {
        const string Key = "debug.darts.";

        /// <summary>Each knob: the panel's row label, its steps, and the number it sets.</summary>
        public static readonly (string name, float[] steps, Func<DartsRules, float> get, Action<DartsRules, float> set)[] Knobs =
        {
            ("Sway at its steadiest, mm", new[] { 3f, 5, 8, 11, 15 }, r => (float)r.SteadySway, (r, v) => r.SteadySway = v),
            ("Sway as you pick up, mm", new[] { 15f, 20, 26, 34, 45 }, r => (float)r.LooseSway, (r, v) => r.LooseSway = v),
            ("Seconds to steady", new[] { 0.5f, 0.75f, 1, 1.5f, 2 }, r => (float)r.SettleSeconds, (r, v) => r.SettleSeconds = v),
            ("Seconds till your arm tires", new[] { 1.8f, 2.4f, 3, 4, 6 }, r => (float)r.TiresAfter, (r, v) => r.TiresAfter = v),
            ("Ring pulse, seconds", new[] { 1f, 1.25f, 1.5f, 1.8f, 2.2f }, r => (float)r.PulseSeconds, (r, v) => r.PulseSeconds = v),
            ("Hardest throw lands high by, mm", new[] { 20f, 30, 42, 55, 70 }, r => (float)r.PowerLift, (r, v) => r.PowerLift = v),
            ("A bet comes one game in", new[] { 2f, 3, 4, 6 }, r => r.ChallengeOdds, (r, v) => r.ChallengeOdds = (int)v),
        };

        /// <summary>Sets a board's rules to this device's numbers, or the rules' own where it has none.</summary>
        public static void Apply(DartsRules rules)
        {
            var own = new DartsRules();
            foreach (var (name, _, get, set) in Knobs) set(rules, PlayerPrefs.GetFloat(Key + name, get(own)));
        }

        public static void Set(string name, float value)
        {
            PlayerPrefs.SetFloat(Key + name, value);
            PlayerPrefs.Save();
        }
    }
}
