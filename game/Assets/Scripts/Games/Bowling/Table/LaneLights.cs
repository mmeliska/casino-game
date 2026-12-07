using System.Collections.Generic;
using UnityEngine;

namespace Starflare.Bowling
{
    /// <summary>Which kind of light: the strip under a lane's hood, or the lamp hung over it.</summary>
    public enum LaneLightKind { Deck, Lamp }

    /// <summary>
    /// One light over the lanes: where it is (metres across from the middle of your lane, feet
    /// down, metres up off the lane), its colour and how strong it is.
    /// </summary>
    public readonly struct LaneLight
    {
        public readonly LaneLightKind Kind;

        /// <summary>The lane it's over: 0 is yours, negative to the left.</summary>
        public readonly int Lane;

        public readonly double X, Ft, Up;
        public readonly Color Colour;

        /// <summary>How bright, the lanes either side dimmer (<see cref="LaneProjection.Dim"/>).</summary>
        public readonly float Strength;

        public LaneLight(LaneLightKind kind, int lane, double x, double ft, double up, Color colour, float strength)
        {
            Kind = kind;
            Lane = lane;
            X = x;
            Ft = ft;
            Up = up;
            Colour = colour;
            Strength = strength;
        }

        /// <summary>
        /// Where it hangs on the screen. A lamp never hangs lower than a third of the way up the
        /// mural, so it shows in front of it rather than over the pins whatever the screen's
        /// shape (portrait's far end sits higher: Mike, 2026-12-07).
        /// </summary>
        public Vector2 On(LaneProjection view)
        {
            var at = view.Project(X, Ft) + new Vector2(0, view.Px(Up, Ft));
            if (Kind == LaneLightKind.Lamp) at.y = Mathf.Max(at.y, view.MaskingY + LampFloor * (view.MaskingTopY - view.MaskingY));
            return at;
        }

        /// <summary>The lowest a lamp's bulb hangs, as a share of the way up the mural.</summary>
        public const float LampFloor = 0.35f;

        /// <summary>Its foot: the point on the lane straight under it, where its reflection starts.</summary>
        public Vector2 Foot(LaneProjection view) => view.Project(X, Ft);
    }

    /// <summary>
    /// Every light over the lanes, listed once ("The look pass", phase 2): a warm strip under
    /// each lane's hood, at the foot of the mural, lighting the pins; and a pendant lamp over
    /// each lane at about 25 ft. The hoods, the glow and (from phase 3) the lamps all read this,
    /// so a light and its reflection always agree. The Backwater's warm light, no neon.
    /// </summary>
    public static class LaneLights
    {
        /// <summary>The deck lights' warm white.</summary>
        public static readonly Color Warm = new Color(1f, 0.82f, 0.56f);

        /// <summary>The lamps', a little more amber than the deck's.</summary>
        public static readonly Color Amber = new Color(1f, 0.72f, 0.42f);

        /// <summary>How far the hood hangs below the mural's foot.</summary>
        public const double HoodDrop = 0.1;

        /// <summary>
        /// Where each lane's lamp hangs: 25 ft down and 1 m up, so at the 20 ft eye their bulbs
        /// hang about 30% down a landscape screen, in front of the mural's top edge and below the
        /// HUD's panels, the nearest biggest (phase 7a; at 40 ft and 3 m they were above the mural,
        /// under the header or off the screen). The view's low and close, so "up" is drawn short.
        /// </summary>
        public const double LampFt = 25, LampUp = 1;

        static readonly LaneLight[] _all = Make();

        /// <summary>Every light, the deck lights first, each kind from the far left lane across.</summary>
        public static IReadOnlyList<LaneLight> All => _all;

        public static LaneLight Deck(int lane) => _all[lane + LaneProjection.Neighbours];

        public static LaneLight Lamp(int lane) => _all[2 * LaneProjection.Neighbours + 1 + lane + LaneProjection.Neighbours];

        static LaneLight[] Make()
        {
            int n = LaneProjection.Neighbours;
            var lights = new List<LaneLight>();
            for (int lane = -n; lane <= n; lane++)
                lights.Add(new LaneLight(LaneLightKind.Deck, lane, lane * LaneProjection.Pitch, LaneProjection.FarFt,
                    LaneProjection.PitMetres - HoodDrop, Warm, LaneProjection.Dim(lane)));
            for (int lane = -n; lane <= n; lane++)
                lights.Add(new LaneLight(LaneLightKind.Lamp, lane, lane * LaneProjection.Pitch, LampFt, LampUp, Amber, LaneProjection.Dim(lane)));
            return lights.ToArray();
        }
    }
}
