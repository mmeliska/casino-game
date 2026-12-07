using Starflare.Bowling;
using UnityEngine;

namespace Starflare.Game
{
    /// <summary>
    /// How far behind the foul line the bowling lane's camera sits, in feet: a device setting,
    /// kept like the bowling hand, while the distance is picked on a phone (the look pass,
    /// phase 5; Mike, 2026-12-06). The debug panel sets it; once it's picked, the number goes
    /// into <see cref="LaneProjection.DefaultEye"/> and this can go. The lane's look (phase 7d)
    /// is kept here the same way while it's tuned: each knob a device setting, its default the
    /// one in <see cref="LaneLook"/>.
    /// </summary>
    public static class LaneCamera
    {
        const string Key = "debug.bowling.eye", LookKey = "debug.bowling.look.";

        /// <summary>The lane's look knobs, by name: the panel's row label, its steps, and the field it sets.</summary>
        public static readonly (string name, float[] steps, System.Func<LaneLook, float> get, System.Action<LaneLook, float> set)[] Knobs =
        {
            ("Cool (less orange)", LaneLook.CoolSteps, l => l.Cool, (l, v) => l.Cool = v),
            ("Gloss (streaks)", LaneLook.GlossSteps, l => l.Gloss, (l, v) => l.Gloss = v),
            ("Pale (sheen)", LaneLook.PaleSteps, l => l.Pale, (l, v) => l.Pale = v),
            ("Mirror (pins in the lane)", LaneLook.MirrorSteps, l => l.Mirror, (l, v) => l.Mirror = v),
            ("Mural fade", LaneLook.MuralFadeSteps, l => l.MuralFade, (l, v) => l.MuralFade = v),
        };

        /// <summary>The look this device keeps: each knob's setting, or the default where it has none.</summary>
        public static LaneLook Look()
        {
            var look = new LaneLook();
            foreach (var (name, _, get, set) in Knobs) set(look, PlayerPrefs.GetFloat(LookKey + name, get(look)));
            return look;
        }

        /// <summary>Keeps one knob's setting on this device.</summary>
        public static void SetLook(string name, float value)
        {
            PlayerPrefs.SetFloat(LookKey + name, value);
            PlayerPrefs.Save();
        }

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
