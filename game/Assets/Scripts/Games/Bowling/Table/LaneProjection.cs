using System;
using UnityEngine;

namespace Starflare.Bowling
{
    /// <summary>
    /// The view from behind and above the foul line, like a 90s console game. The lanes fill the
    /// whole screen (the bounds) and are placed by a frame inside it, the space the layout leaves
    /// between the scores and the meters: the foul line near the frame's foot, the pins near its
    /// top; the approach runs on down under the meters, the lanes out to the screen's sides, and
    /// behind the pins the dark pit, and above it the masking panel, up behind the scores. The
    /// lane, the room either side and everything on them are drawn through it, so the boards,
    /// the arrows and the ball always agree with the sim.
    /// </summary>
    public readonly struct LaneProjection
    {
        /// <summary>
        /// How far behind the foul line the eye is by default, in feet, for both how the lane
        /// narrows and how its length is spread up the screen. One distance for both is a true
        /// perspective, so the lane's lines are straight (two, as this first had, bent every
        /// line). Far back is a long lens, like TV bowling: the lane narrows gently and the far
        /// end, where the hook happens, keeps room on the screen (60 ft; Mike, 2026-11-24). The
        /// look pass made it a setting and moved in to 20 ft, a low eye close behind the approach
        /// like the mock-up's (Mike, 2026-12-06); the debug panel still tries others.
        /// </summary>
        public const double DefaultEye = 20;

        /// <summary>The shortest eye the lanes are drawn with: any closer and the far end vanishes to a point.</summary>
        public const double MinEye = 15;

        public const double NearFt = -2.5, FarFt = LaneGeometry.PitFt + 0.6;

        /// <summary>Half the lane's width at the foul line, as a share of the view's width.</summary>
        const float FoulHalf = 0.3f;

        /// <summary>
        /// The most half the lane's width at the foul line may be, as a share of the frame's
        /// height: close in, so in landscape the foul line spans about a third of the screen, as
        /// in the mock-up (Mike, 2026-12-06; it was 0.22).
        /// </summary>
        const float FoulHalfOfHeight = 0.36f;

        /// <summary>
        /// The top share of the frame, past the deck: the dark pit behind the pins, then the
        /// masking panel. A shorter eye lowers the far end, so the mural, the wall and the lamps
        /// have the space above: 0.12 at 60 ft, 0.4 at 30 ft, and as much as 0.54 at the
        /// default 20 ft, which, with landscape's frame starting just under the ball, over the bar, puts the pins
        /// about 42% down a landscape phone's screen, as in the mock-up (phase 7a; it was 0.45, then 0.47 to 0.49 as the bar changed, and 0.54 once the ball sat clear of the bar, Mike, 2026-12-07).
        /// </summary>
        public float Headroom => HeadroomFor(_eye);

        /// <summary>The gap left between the mural's top and the top of the frame (the scores' foot) in portrait.</summary>
        public const float PortraitMuralGap = 14;

        /// <summary>
        /// Portrait sees the lane at landscape's angle (Mike, 2026-12-07): its length on the screen
        /// is the same share of its width at the foul line as landscape's, not stretched to the
        /// tall frame. It's drawn wider (zoomed in, the lanes either side cropped) so it still fills
        /// the screen well, and its far end is placed so the mural sits just under the message;
        /// the approach floor fills in under the ball.
        /// </summary>
        bool Portrait => _bounds.height > _bounds.width;

        /// <summary>Half the lane's width at the foul line in portrait, as a share of the frame's width.</summary>
        public const float PortraitFoulHalf = 0.44f;

        /// <summary>Half the lane's width at the foul line, in screen units.</summary>
        float FoulHalfPx => Portrait ? _r.width * PortraitFoulHalf : Math.Min(_r.width * FoulHalf, _r.height * FoulHalfOfHeight);

        /// <summary>
        /// How far up the screen the lane runs, from the near end to the far end: landscape's share
        /// of its frame, and in portrait the same length for the lane's width, so the angle matches.
        /// </summary>
        float Span => Portrait ? (1 - HeadroomFor(_eye)) / FoulHalfOfHeight * FoulHalfPx : (1 - HeadroomFor(_eye)) * _r.height;

        /// <summary>
        /// Where the near end is drawn: the frame's foot, or in portrait placed so the foul line
        /// sits about a third of the way up the screen (Mike, 2026-12-07), but never so high that
        /// the mural goes above the frame's top, nor so low the near end is under the frame.
        /// </summary>
        float Foot
        {
            get
            {
                if (!Portrait) return _r.yMin;
                float highest = _r.yMax - PortraitMuralGap - MuralHeight - Px(PitMetres, FarFt) - Span;
                float third = _bounds.yMin + PortraitFoulUp * _bounds.height - FoulV * Span;
                return Mathf.Max(_r.yMin, Mathf.Min(highest, third));
            }
        }

        /// <summary>How far up the screen portrait's foul line sits, as a share of its height.</summary>
        public const float PortraitFoulUp = 1 / 3f;

        /// <summary>How far along the near-to-far span the foul line is.</summary>
        float FoulV => (float)((Scale(NearFt) - Scale(0)) / (Scale(NearFt) - Scale(FarFt)));

        /// <summary>The mural's height on the screen: about three feet of it at the far end, never less than its share of the short side.</summary>
        float MuralHeight => Mathf.Max(Px(3 * LaneGeometry.MetresPerFoot, FarFt), MuralShare * Mathf.Min(_bounds.width, _bounds.height));

        public static float HeadroomFor(double eye) => eye >= 30
            ? Mathf.Clamp(0.12f + (float)((LongLensEye - eye) / 30) * 0.28f, 0.12f, 0.4f)
            : Mathf.Min(MostHeadroom, 0.4f + (float)(30 - eye) * 0.014f);

        /// <summary>The most headroom, at the 20 ft eye and closer.</summary>
        const float MostHeadroom = 0.54f;

        /// <summary>The old long lens (Mike, 2026-11-24), where the headroom is least.</summary>
        const double LongLensEye = 60;

        /// <summary>How much of the dark pit shows over the pins: a pin and a half, so they stand against the pit, not the panel.</summary>
        public const double PitMetres = 15 * LaneGeometry.MetresPerInch * 1.5;

        /// <summary>
        /// The capping between one lane's gutter and the next one's: 4 in, so lanes sit about
        /// 63 in apart, centre to centre.
        /// </summary>
        public const double Capping = 4 * LaneGeometry.MetresPerInch;

        public const double Pitch = 2 * LaneGeometry.KickbackX + Capping;

        /// <summary>The lanes drawn either side of yours, dimmer the further out: enough to reach a landscape screen's sides.</summary>
        public const int Neighbours = 4;

        readonly Rect _bounds, _r;
        readonly double _eye;

        /// <summary>The lanes over these bounds, placed by this frame (both in the same space), seen from this far behind the foul line.</summary>
        public LaneProjection(Rect bounds, Rect frame, double eye = DefaultEye)
        {
            _bounds = bounds;
            _r = frame;
            _eye = Math.Max(MinEye, eye);
        }

        /// <summary>How far behind the foul line the eye is, in feet.</summary>
        public double Eye => _eye;

        /// <summary>What's drawn: the whole screen.</summary>
        public Rect Rect => _bounds;

        /// <summary>The far end of the lanes, the top of the pit.</summary>
        public float FarY => Foot + Span;

        /// <summary>The foot of the masking panel, above the dark pit behind the pins.</summary>
        public float MaskingY => FarY + Px(PitMetres, FarFt);

        /// <summary>
        /// The top of the masking panel: about three feet of it as it hangs at the far end, but
        /// never less than this share of the screen's short side, so the skyline and the bridge
        /// read big, as in the mock-up (phase 7a; it was a band about 8% of a landscape screen).
        /// The dark ceiling's above.
        /// </summary>
        public float MaskingTopY => MaskingY + MuralHeight;

        /// <summary>The mural's least height, as a share of the screen's short side: about 15% of a landscape screen.</summary>
        public const float MuralShare = 0.15f;

        /// <summary>
        /// How far up the frame the foul line is, as a share of its height, from this far back:
        /// landscape's layout runs the frame on behind the bar by just enough that the foul line
        /// sits on the bar's top edge (phase 7a).
        /// </summary>
        public static float FoulShare(double eye)
        {
            eye = Math.Max(MinEye, eye);
            double near = eye / (eye + NearFt), far = eye / (eye + FarFt);
            return (float)((near - 1) / (near - far)) * (1 - HeadroomFor(eye));
        }

        /// <summary>The depth (feet; behind the foul line, so negative) at the foot of the screen, where the approach is cut off.</summary>
        public double BottomFt
        {
            get
            {
                double v = (_bounds.yMin - Foot) / Span;
                double scale = Scale(NearFt) - v * (Scale(NearFt) - Scale(FarFt));
                return Math.Min(NearFt, Math.Max(-_eye * 0.8, _eye / scale - _eye));
            }
        }

        double Scale(double ft) => _eye / (_eye + ft);

        /// <summary>Where a lane point (metres, the lane's frame) falls in the rect.</summary>
        public Vector2 Project(Vec2 at) => Project(at.X, LaneGeometry.Feet(at.Y));

        /// <summary>Where a point this many metres across and feet down falls in the rect.</summary>
        public Vector2 Project(double x, double ft)
        {
            double v = (Scale(NearFt) - Scale(ft)) / (Scale(NearFt) - Scale(FarFt));
            return new Vector2(_r.center.x + (float)(x * PxPerMetre(ft)), Foot + (float)v * Span);
        }

        /// <summary>Screen units per metre across, at a depth.</summary>
        public double PxPerMetre(double ft)
        {
            return Scale(ft) / Scale(0) * FoulHalfPx / LaneGeometry.HalfWidth;
        }

        public float Px(double metres, double ft) => (float)(metres * PxPerMetre(ft));

        /// <summary>The lane's x (metres) under a point of the rect at a depth.</summary>
        public double LaneXAt(float localX, double ft) => (localX - _r.center.x) / PxPerMetre(ft);

        /// <summary>The light in the middle of the lane, between the approach lights and the hood over the deck.</summary>
        public const float MidLaneLight = 0.75f;

        /// <summary>
        /// The light down the lane at night: the approach under the house lights, the middle of
        /// the lane dimmer, the deck bright under its hood. The middle is kept fairly high so the
        /// darker boards of the look pass don't go muddy ("The look pass", phase 1).
        /// </summary>
        public static float Light(double ft)
        {
            if (ft < 0) return 0.82f;
            if (ft < 30) return Mathf.Lerp(0.86f, MidLaneLight, (float)(ft / 30));
            if (ft < 52) return MidLaneLight;
            return Mathf.Lerp(MidLaneLight, 1f, Mathf.Clamp01((float)((ft - 52) / (LaneGeometry.HeadPinFt - 52))));
        }

        /// <summary>How lit the lanes either side are, one step out at a time; the last holds for any further out.</summary>
        static readonly float[] NeighbourLight = { 1f, 0.85f, 0.7f, 0.55f, 0.45f };

        /// <summary>
        /// The lanes either side are dimmer the further out, but still lit: a room of lanes on a
        /// weeknight, not yours alone in the dark ("The look pass", phase 1).
        /// </summary>
        public static float Dim(int lane) => NeighbourLight[Math.Min(Math.Abs(lane), NeighbourLight.Length - 1)];

        /// <summary>Depths to cut a strip into, so a texture keeps its perspective down the lane.</summary>
        public static double[] Rows(double fromFt, double toFt, double stepFt = 1.5)
        {
            int n = Math.Max(1, (int)Math.Ceiling((toFt - fromFt) / stepFt));
            var rows = new double[n + 1];
            for (int i = 0; i <= n; i++) rows[i] = fromFt + (toFt - fromFt) * i / n;
            return rows;
        }
    }
}
