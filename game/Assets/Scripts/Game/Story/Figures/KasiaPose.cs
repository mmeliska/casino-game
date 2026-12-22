using System;
using UnityEngine;

namespace Starflare.Game
{
    /// <summary>
    /// One number in a pose. Left and right are the viewer's. Angles are degrees on a page with y
    /// down (0 points right, 90 down); lengths and shifts are the portrait's pixels. The order
    /// matters: the body, then the head, then the face, then the cloth and hair, so a change of
    /// pose can start with the face and let the rest follow (<see cref="KasiaPose.Blend"/>).
    /// </summary>
    public enum Part
    {
        /// <summary>Hips across, hips down, and the back's lean, all with the feet planted.</summary>
        Sway, Drop, Lean,

        /// <summary>Her body turned on its feet, in degrees, toward the viewer's right. Only the 3D model shows it.</summary>
        Yaw,
        Breath, ShrugL, ShrugR,

        // Each arm: which way the upper arm and forearm point and how long each looks from here,
        // the hand's own angle, shift and size, and how firmly it's planted on her hips (1) or
        // carried by the shoulder (0).
        UpperL, UpperLengthL, ForeL, ForeLengthL, HandL, HandXL, HandYL, HandSizeL, PlantL,
        UpperR, UpperLengthR, ForeR, ForeLengthR, HandR, HandXR, HandYR, HandSizeR, PlantR,

        HeadX, HeadY, Tilt, Turn, Nod,

        // The face. Brows in pixels up; eyes 1 open, 0 shut; squint is the lower lid coming up.
        BrowInL, BrowOutL, BrowInR, BrowOutR, EyeL, EyeR, SquintL, SquintR, LookX, LookY,
        MouthWide, Smile, MouthOpen, MouthSkew, Teeth, Crease, Blush,

        // What hangs: how far each is swung from still.
        BraidSwing, BraidTip, TowelSwing, HairSwing, EarringSwing,

        Count,
    }

    /// <summary>
    /// How Kasia is standing: every joint and feature as a number, and the shape of each hand.
    /// The four named poses are the four painted ones, under the same tags, so an Ink scene's
    /// "# pose: kasia_joke" moves her there instead of changing a picture.
    /// </summary>
    public sealed class KasiaPose
    {
        readonly float[] _values = new float[(int)Part.Count];

        /// <summary>The hands: a palm of eight points, then four fingers and a thumb of three each, from the wrist.</summary>
        public readonly Vector2[] LeftHand = new Vector2[HandPoints], RightHand = new Vector2[HandPoints];

        public const int PalmPoints = 8, HandPoints = PalmPoints + 15;

        /// <summary>The left hand goes behind her head, so that arm is drawn before it.</summary>
        public bool LeftArmBehindHead;

        /// <summary>Folded arms: the sleeves come round in front of the vest.</summary>
        public bool SleevesInFront;

        public float this[Part part]
        {
            get => _values[(int)part];
            set => _values[(int)part] = value;
        }

        public void CopyFrom(KasiaPose other)
        {
            Array.Copy(other._values, _values, _values.Length);
            Array.Copy(other.LeftHand, LeftHand, HandPoints);
            Array.Copy(other.RightHand, RightHand, HandPoints);
            LeftArmBehindHead = other.LeftArmBehindHead;
            SleevesInFront = other.SleevesInFront;
        }

        /// <summary>
        /// Part way from one pose to another, each part of her at its own point: a change of mood
        /// shows in the face first, then the head, then the body. Arms swing round their joints,
        /// since what's blended is angles.
        /// </summary>
        public void Blend(KasiaPose from, KasiaPose to, float body, float head, float face)
        {
            for (int i = 0; i < _values.Length; i++)
            {
                float t = i < (int)Part.HeadX ? body : i < (int)Part.BrowInL ? head : i < (int)Part.BraidSwing ? face : body;
                _values[i] = Mathf.LerpUnclamped(from._values[i], to._values[i], t);
            }
            Tuck(from, to, body, Part.HandXL);
            Tuck(from, to, body, Part.HandXR);
            for (int i = 0; i < HandPoints; i++)
            {
                LeftHand[i] = Vector2.LerpUnclamped(from.LeftHand[i], to.LeftHand[i], body);
                RightHand[i] = Vector2.LerpUnclamped(from.RightHand[i], to.RightHand[i], body);
            }
            var order = body < 0.5f ? from : to;
            LeftArmBehindHead = order.LeftArmBehindHead;
            SleevesInFront = order.SleevesInFront;
        }

        /// <summary>
        /// A hand hidden or slid along in folded arms is a cheat, so it only happens under the
        /// other arm: at the very end of folding them, and at the very start of unfolding.
        /// </summary>
        void Tuck(KasiaPose from, KasiaPose to, float t, Part handX)
        {
            Part handY = handX + 1, size = handX + 2;
            bool tucking = to[size] < from[size];
            t = Mathf.Clamp01(t);
            float late = tucking ? Mathf.Pow(t, 7) : 1 - Mathf.Pow(1 - t, 7);
            this[handX] = Mathf.Lerp(from[handX], to[handX], late);
            this[handY] = Mathf.Lerp(from[handY], to[handY], late);
            this[size] = Mathf.Lerp(from[size], to[size], late);
        }

        /// <summary>The pose a scene's tag asks for; any tag she has no pose for is neutral.</summary>
        public static KasiaPose For(string tag)
        {
            switch (tag)
            {
                case "kasia_joke": return Joke();
                case "kasia_stern": return Stern();
                case "kasia_asks": return Asks();
                default: return Neutral();
            }
        }

        /// <summary>Hands on her hips, a brisk knowing smile.</summary>
        public static KasiaPose Neutral()
        {
            var p = new KasiaPose();
            p.Arm(true, 133, 106, 59, 108, 2, 1, OnHip);
            p.Arm(false, 51, 104, 122, 108, 178, 1, OnHip);
            p.Face(brows: (0.6f, 0.6f, 0.6f, 1.6f), eyes: 0.8f, squint: 0.3f, look: Vector2.zero);
            p.Mouth(1, 0.85f, 0);
            p[Part.Blush] = 0.7f;
            return p;
        }

        /// <summary>Laughing at her own joke, one hand waving it off.</summary>
        public static KasiaPose Joke()
        {
            var p = new KasiaPose();
            p.Arm(true, 112, 122, -78, 92, -98, 0, Open);
            p.Arm(false, 51, 104, 122, 108, 178, 1, OnHip);
            p[Part.Sway] = 5;
            p[Part.Lean] = -4;
            p[Part.HeadX] = -8;
            p[Part.HeadY] = 1;
            p[Part.Tilt] = -9;
            p[Part.Turn] = 0.35f;
            p[Part.Nod] = -0.5f;
            p.Face(brows: (2, 3, 2, 3), eyes: 0.1f, squint: 1, look: Vector2.zero);
            p.Mouth(1.12f, 1.25f, 0.85f);
            p[Part.Teeth] = 1;
            p[Part.Blush] = 1;
            return p;
        }

        /// <summary>Arms folded, unsmiling, one eyebrow up.</summary>
        public static KasiaPose Stern()
        {
            var p = new KasiaPose { SleevesInFront = true };
            p.Arm(true, 82, 88, -7, 190, -7, 0, Flat);
            p[Part.HandSizeL] = 0;
            p.Arm(false, 76, 88, 176, 140, 206, 0, Flat);
            p[Part.HandXR] = 2;
            p[Part.HandYR] = -36;
            p[Part.HandSizeR] = 0.86f;
            p[Part.Sway] = -3;
            p[Part.Lean] = 1;
            p[Part.HeadX] = 3;
            p[Part.HeadY] = -2;
            p[Part.Tilt] = 2;
            p[Part.Turn] = 0.65f;
            p[Part.Nod] = -0.35f;
            p.Face(brows: (0.5f, 5.5f, -2.2f, -0.5f), eyes: 0.74f, squint: 0.35f, look: new Vector2(-0.1f, 0));
            p.Mouth(0.88f, -0.4f, 0);
            p[Part.Crease] = 0.5f;
            p[Part.Blush] = 0.25f;
            return p;
        }

        /// <summary>One hand rubbing the back of her neck, worried, looking off to the side.</summary>
        public static KasiaPose Asks()
        {
            var p = new KasiaPose { LeftArmBehindHead = true };
            p.Arm(true, 160, 52, -33, 102, -30, 0, Flat);
            p.Arm(false, 80, 120, 94, 116, 94, 0, Relaxed);
            p[Part.ShrugL] = 5;
            p[Part.Sway] = 2;
            p[Part.HeadX] = 7;
            p[Part.HeadY] = 5;
            p[Part.Tilt] = 6;
            p[Part.Turn] = 0.95f;
            p[Part.Nod] = 0.5f;
            p.Face(brows: (3.5f, -1.5f, 3, -2), eyes: 0.95f, squint: 0.05f, look: new Vector2(0.75f, 0.1f));
            p.Mouth(0.74f, -0.75f, 0);
            p[Part.MouthSkew] = 0.6f;
            p[Part.Crease] = 1;
            p[Part.Blush] = 0.3f;
            return p;
        }

        void Arm(bool left, float upper, float upperLength, float fore, float foreLength, float hand, float plant, string shape)
        {
            int at = (int)(left ? Part.UpperL : Part.UpperR);
            foreach (float value in new[] { upper, upperLength, fore, foreLength, hand, 0, 0, 1, plant }) _values[at++] = value;
            var into = left ? LeftHand : RightHand;
            var points = shape.Split(' ');
            for (int i = 0; i < HandPoints; i++)
            {
                var xy = points[i].Split(',');
                // The right hand is the left's mirror.
                into[i] = new Vector2(int.Parse(xy[0]), int.Parse(xy[1]) * (left ? 1 : -1));
            }
        }

        void Face((float inL, float outL, float inR, float outR) brows, float eyes, float squint, Vector2 look)
        {
            this[Part.BrowInL] = brows.inL;
            this[Part.BrowOutL] = brows.outL;
            this[Part.BrowInR] = brows.inR;
            this[Part.BrowOutR] = brows.outR;
            this[Part.EyeL] = this[Part.EyeR] = eyes;
            this[Part.SquintL] = this[Part.SquintR] = squint;
            this[Part.LookX] = look.x;
            this[Part.LookY] = look.y;
        }

        void Mouth(float wide, float smile, float open)
        {
            this[Part.MouthWide] = wide;
            this[Part.Smile] = smile;
            this[Part.MouthOpen] = open;
        }

        // The left hand's shapes, the wrist at 0,0 and the hand reaching along x: the palm round
        // from the wrist, then the index, middle, ring and little fingers and the thumb.
        const string OnHip = "0,-13 14,-19 30,-25 40,-22 43,-10 39,4 26,14 0,13 " +
                             "36,-20 53,-29 69,-25 40,-12 57,-13 71,-1 39,-3 53,1 65,10 31,5 41,12 50,22 " +
                             "10,-8 18,-12 26,-14";
        const string Open = "0,-12 16,-21 36,-28 50,-19 54,-2 52,13 28,19 0,12 " +
                            "50,7 72,3 92,-3 52,-4 74,-12 95,-20 48,-15 68,-23 85,-32 37,-22 50,-31 62,-40 " +
                            "18,12 37,27 54,41";
        const string Flat = "0,-12 14,-17 32,-21 40,-17 42,-6 40,6 30,14 0,12 " +
                            "35,-15 54,-18 71,-17 38,-6 58,-7 76,-5 37,3 55,3 72,5 33,11 48,12 61,14 " +
                            "8,-8 14,-10 20,-12";
        const string Relaxed = "0,-12 14,-17 30,-19 39,-15 42,-5 39,6 28,13 0,12 " +
                               "34,-13 51,-16 65,-11 38,-5 56,-6 71,-2 36,3 53,3 66,6 31,10 46,11 56,13 " +
                               "10,-12 27,-23 42,-24";
    }
}
