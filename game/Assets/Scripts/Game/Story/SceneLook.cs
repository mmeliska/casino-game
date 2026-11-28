using Starflare.Ui;
using UnityEngine;

namespace Starflare.Game
{
    /// <summary>
    /// How a scene presents a conversation: where the figures stand and how big, how the plate
    /// steps back behind them, the room's light on them, the dialogue box and the top bar, and
    /// how long each change takes. Design data: <see cref="SceneLooks"/> holds the defaults and
    /// the place overrides, so no scene sets any of it. Sizes are canvas units (1920x1080 in
    /// landscape, 1080x1920 in portrait); positions are fractions of the safe area.
    /// </summary>
    public struct SceneLook
    {
        public Framing Landscape;
        public Framing Portrait;

        /// <summary>
        /// The plate while anyone's on stage. Its vignette centre is set as it's drawn, on the
        /// speaker's face; the rest of it (strength, radius, feather) is here.
        /// </summary>
        public Grade Background;

        /// <summary>The speaker's brightness: 1 as drawn, up to 1.05 if a dark room needs it.</summary>
        public float SpeakerBrightness;

        /// <summary>A figure on stage who isn't speaking, in a two-shot.</summary>
        public float ListenerBrightness;

        /// <summary>The soft shadow behind each figure, just enough to lift it off the plate.</summary>
        public float ShadowOpacity;
        public float ShadowBlur;
        public Vector2 ShadowOffset;

        /// <summary>The room's light on the figures (warm lamps, a cold night), multiplied in at this strength.</summary>
        public Color Light;
        public float LightStrength;

        /// <summary>The dialogue box's dark glass, 0 clear to 1 solid.</summary>
        public float PanelOpacity;

        /// <summary>The top bar's place name and date while someone's on stage; the cash stays full.</summary>
        public float HudOpacity;

        public Timings Timing;

        /// <summary>Where things stand in one orientation.</summary>
        public struct Framing
        {
            /// <summary>The speaker's full height, head to feet; the bottom of the screen cuts it.</summary>
            public float FigureHeight;

            /// <summary>
            /// The speaker's centre, across the safe area from the edge they stand at (the left, or
            /// the right with <see cref="OnRight"/>).
            /// </summary>
            public float FigureX;

            /// <summary>
            /// The figures stand at the right edge and the dialogue goes left of them: every
            /// position here is measured from the right instead. For a plate whose left side
            /// shouldn't be covered.
            /// </summary>
            public bool OnRight;

            /// <summary>From the top of the safe area to the top of the speaker's head: clear of the top bar.</summary>
            public float HeadRoom;

            /// <summary>A second figure in a two-shot: where it stands, and its size beside the speaker's.</summary>
            public float ListenerX;
            public float ListenerScale;

            /// <summary>The dialogue column's near and far edges, across the safe area from the figures' edge.</summary>
            public float PanelLeft;
            public float PanelRight;

            /// <summary>
            /// Where the dialogue box's top sits, up the safe area (0.56 is a little above the middle,
            /// level with the speaker's chest); it rises further only when the text and choices need
            /// the room. 0 stacks the box and choices up from the bottom.
            /// </summary>
            public float PanelTop;

            /// <summary>The vignette's clear middle, down from the top of the speaker's head, as a share of their height.</summary>
            public float FocusDown;
        }

        /// <summary>Seconds, except the entrance's rise (canvas units) and scale (where it starts).</summary>
        public struct Timings
        {
            public float Background;
            public float Entrance;
            public float EntranceRise;
            public float EntranceScale;
            public float Exit;
            public float Expression;
            public float Emphasis;
            public float Panel;
            public float Hud;
        }
    }
}
