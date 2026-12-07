using UnityEngine;

namespace Starflare.Bowling
{
    /// <summary>
    /// How the lanes are lit and coloured: the knobs of the look pass's light tuning (phase 7d),
    /// tried on a phone with Mike against the mock-up's targets: a paler, glossier lane, the
    /// lights and the racks mirrored in it, a faded mural, less orange. The debug panel's "Lane
    /// look" rows set them on the lane you're at; once they're picked, the numbers become these
    /// defaults. The lane holds its own (no static state).
    /// </summary>
    public sealed class LaneLook
    {
        /// <summary>How far the wood is cooled from the texture's orange: 0 as painted, 1 the coolest.</summary>
        public float Cool = 0.5f;

        /// <summary>How strong the deck lights' and lamps' streaks down the oiled lane are, times the phase 2 glow's.</summary>
        public float Gloss = 2f;

        /// <summary>A pale sheen over the maple, so it reads light amber, not dark orange: 0 none, 1 the most.</summary>
        public float Pale = 0.5f;

        /// <summary>How strongly the racks are mirrored in the lane, at the pins' feet: 0 not at all.</summary>
        public float Mirror = 0.45f;

        /// <summary>How far the mural is faded back, so it sits behind the pins: 0 as painted.</summary>
        public float MuralFade = 0.35f;

        /// <summary>The steps the debug panel offers for each knob.</summary>
        public static readonly float[] CoolSteps = { 0, 0.25f, 0.5f, 0.75f, 1 },
            GlossSteps = { 1, 1.5f, 2, 2.5f, 3 },
            PaleSteps = { 0, 0.25f, 0.5f, 0.75f, 1 },
            MirrorSteps = { 0, 0.15f, 0.3f, 0.45f, 0.6f },
            MuralFadeSteps = { 0, 0.2f, 0.35f, 0.5f, 0.65f };

        /// <summary>The wood's coolest tint: less red, so the texture's orange goes toward amber.</summary>
        static readonly Color CoolestWood = new Color(0.84f, 0.92f, 1f);

        /// <summary>What the boards, approach and room are multiplied by.</summary>
        public Color WoodTint => Color.Lerp(Color.white, CoolestWood, Mathf.Clamp01(Cool));

        public LaneLook Copy() => (LaneLook)MemberwiseClone();
    }
}
