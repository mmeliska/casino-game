using System;
using System.Collections.Generic;
using Starflare.Ui;
using UnityEngine;

namespace Starflare.Game
{
    /// <summary>
    /// The conversation look for every scene: one set of defaults, then overrides by place and
    /// time of day (the light in the room) and by character (a figure drawn at odd proportions).
    /// A place with no entry takes the defaults. Starting values from the presentation brief
    /// (Mike, 2026-11-28), to tune by eye.
    /// </summary>
    public static class SceneLooks
    {
        public static readonly SceneLook Default = new SceneLook
        {
            // A quarter bigger than the figures were (1320 and 1500 high), cut at the hips in
            // landscape and the knees in portrait, the head clear of the top bar. In landscape the
            // speaker stands at the side of the screen, so the dialogue gets most of its width
            // (Mike, 2026-11-28); a listener stands further out, half off the edge.
            Landscape = new SceneLook.Framing
            {
                FigureHeight = 1650, FigureX = 0.17f, HeadRoom = 190,
                ListenerX = 0.04f, ListenerScale = 0.92f,
                PanelLeft = 0.37f, PanelRight = 0.96f, PanelTop = 0.56f,
                FocusDown = 0.16f,
            },
            Portrait = new SceneLook.Framing
            {
                FigureHeight = 1875, FigureX = 0.5f, HeadRoom = 250,
                ListenerX = 0.84f, ListenerScale = 0.9f,
                PanelLeft = 0, PanelRight = 1, PanelTop = 0,
                FocusDown = 0.14f,
            },
            Background = new Grade
            {
                Brightness = 0.75f, Saturation = 0.85f, Contrast = 0.95f, Blur = 1.5f,
                Vignette = 0.25f, VignetteRadius = 1.15f, VignetteFeather = 0.85f,
                VignetteCentre = new Vector2(0.5f, 0.5f), Light = Color.white,
            },
            SpeakerBrightness = 1f,
            ListenerBrightness = 0.7f,
            ShadowOpacity = 0.35f,
            ShadowBlur = 7f,
            ShadowOffset = new Vector2(8, -4),
            Light = Color.white,
            LightStrength = 0,
            PanelOpacity = 0.85f,
            HudOpacity = 0.8f,
            Timing = new SceneLook.Timings
            {
                Background = 0.25f,
                Entrance = 0.25f, EntranceRise = 10, EntranceScale = 0.95f,
                Exit = 0.22f,
                Expression = 0.1f,
                Emphasis = 0.2f,
                Panel = 0.18f,
                Hud = 0.2f,
            },
        };

        /// <summary>Lamplight in a bar or a back room at night.</summary>
        static readonly Color Lamplight = new Color(1f, 0.84f, 0.64f);

        /// <summary>Streetlight and sky outdoors after dark.</summary>
        static readonly Color NightAir = new Color(0.78f, 0.86f, 1f);

        static SceneLook Lamplit(SceneLook look)
        {
            look.Light = Lamplight;
            look.LightStrength = 0.14f;
            return look;
        }

        static SceneLook Outdoors(SceneLook look)
        {
            look.Light = NightAir;
            look.LightStrength = 0.16f;
            // Out in the dark, a touch more lift off the plate.
            look.SpeakerBrightness = 1.03f;
            return look;
        }

        /// <summary>
        /// By view (a plate tag's start, <see cref="Art.ViewOf"/>) and, if given, a part of the
        /// tag such as "_night". The first match wins.
        /// </summary>
        static readonly (string view, string when, Func<SceneLook, SceneLook> adjust)[] Places =
        {
            // No windows since the crowd pictures (Mike, 2026-12-12): lamplit by day too.
            ("kasia_bar", null, Lamplit),
            ("kasia_backroom", null, Lamplit),
            ("kasia_wedding", null, Lamplit),
            ("pq_bar", null, Lamplit),
            ("lanes_counter", "_night", Lamplit),
            ("bridgehead_backroom", null, Lamplit),
            ("flare_bar", "_night", Lamplit),
            ("flare_lounge", "_night", Lamplit),
            ("kasia_front", "_night", Outdoors),
            ("lanes_front", "_night", Outdoors),
            ("lanes_backlot", "_night", Outdoors),
            ("motel_lot", "_night", Outdoors),
            ("motel_river", "_night", Outdoors),
            ("bridgehead_forecourt", "_night", Outdoors),
            ("flare_front", "_night", Outdoors),
        };

        /// <summary>
        /// A character whose figure needs its own framing: a different height beside the others
        /// (<see cref="CharacterFraming.Scale"/>), or a nudge up or across. None needs one yet;
        /// every pose is cut head to feet, so they all stand the same height.
        /// </summary>
        static readonly Dictionary<string, CharacterFraming> Characters = new Dictionary<string, CharacterFraming>();

        /// <summary>Character ids with an underscore in them; any other id runs to the pose tag's first underscore.</summary>
        static readonly string[] LongIds = { "maid_of_honor", "brides_brother" };

        /// <summary>The look for a scene shown on this plate (a whole plate tag, as shown).</summary>
        public static SceneLook For(string plateTag)
        {
            if (string.IsNullOrEmpty(plateTag)) return Default;
            foreach (var (view, when, adjust) in Places)
            {
                bool here = plateTag == view || plateTag.StartsWith(view + "_", StringComparison.Ordinal);
                if (here && (when == null || plateTag.Contains(when))) return adjust(Default);
            }
            return Default;
        }

        /// <summary>A character's framing; plain unless listed.</summary>
        public static CharacterFraming Character(string id) =>
            id != null && Characters.TryGetValue(id, out var framing) ? framing : CharacterFraming.Plain;

        /// <summary>
        /// Whose pose a tag is: <c>kasia_joke</c> is Kasia's, <c>maid_of_honor_hand_out</c> the
        /// maid of honor's. Two tags with the same character are the same figure changing
        /// expression, not a new one walking on.
        /// </summary>
        public static string CharacterOf(string poseTag)
        {
            foreach (string id in LongIds)
                if (poseTag == id || poseTag.StartsWith(id + "_", StringComparison.Ordinal)) return id;
            int underscore = poseTag.IndexOf('_');
            return underscore < 0 ? poseTag : poseTag.Substring(0, underscore);
        }
    }
}
