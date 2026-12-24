using System;
using UnityEngine;

namespace Starflare.Game
{
    /// <summary>
    /// One number in a pose. Left and right are the viewer's. Angles are degrees on a page with y
    /// down (0 points right, 90 down); lengths and shifts are the portrait's pixels. The order
    /// matters: the body, then the head, then the face, then the cloth and hair, so a change of
    /// pose can start with the face and let the rest follow (<see cref="FigurePose.Blend"/>).
    /// </summary>
    public enum Part
    {
        /// <summary>Hips across, hips down, and the back's lean, all with the feet planted.</summary>
        Sway, Drop, Lean,

        /// <summary>The body turned on its feet, in degrees, toward the viewer's right. Only the 3D model shows it.</summary>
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

    /// <summary>What a pose goes on doing once it's taken.</summary>
    public enum Gesture
    {
        None,

        /// <summary>A laugh shakes them, and any hand that isn't on a hip waves along.</summary>
        Laugh,

        /// <summary>The left hand rubs the back of the neck.</summary>
        Rub,

        /// <summary>The raised left hand pats the air: hold on, or you there, or so I said to him.</summary>
        Halt,
    }

    /// <summary>
    /// How someone is standing: every joint and feature as a number, and the shape of each hand.
    /// Each character's named poses are their painted ones, under the same tags (<see cref="KasiaFigure"/>,
    /// <see cref="DotFigure"/> and the rest), so an Ink scene's "# pose: kasia_joke" moves her there instead of
    /// changing a picture.
    /// </summary>
    public sealed class FigurePose
    {
        readonly float[] _values = new float[(int)Part.Count];

        /// <summary>The hands: a palm of eight points, then four fingers and a thumb of three each, from the wrist.</summary>
        public readonly Vector2[] LeftHand = new Vector2[HandPoints], RightHand = new Vector2[HandPoints];

        public const int PalmPoints = 8, HandPoints = PalmPoints + 15;

        /// <summary>The left hand goes behind her head, so that arm is drawn before it.</summary>
        public bool LeftArmBehindHead;

        /// <summary>The left hand is on their head, at the chin or the back of it, and goes wherever the head does. Only the 3D model minds.</summary>
        public bool LeftHandOnHead;

        /// <summary>Folded arms: the sleeves come round in front of the vest.</summary>
        public bool SleevesInFront;

        /// <summary>What they go on doing once they're in it.</summary>
        public Gesture Does;

        public float this[Part part]
        {
            get => _values[(int)part];
            set => _values[(int)part] = value;
        }

        public void CopyFrom(FigurePose other)
        {
            Array.Copy(other._values, _values, _values.Length);
            Array.Copy(other.LeftHand, LeftHand, HandPoints);
            Array.Copy(other.RightHand, RightHand, HandPoints);
            LeftArmBehindHead = other.LeftArmBehindHead;
            LeftHandOnHead = other.LeftHandOnHead;
            SleevesInFront = other.SleevesInFront;
        }

        /// <summary>
        /// Part way from one pose to another, each part of her at its own point: a change of mood
        /// shows in the face first, then the head, then the body. Arms swing round their joints,
        /// since what's blended is angles.
        /// </summary>
        public void Blend(FigurePose from, FigurePose to, float body, float head, float face)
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
            LeftHandOnHead = order.LeftHandOnHead;
            SleevesInFront = order.SleevesInFront;
        }

        /// <summary>
        /// A hand hidden or slid along in folded arms is a cheat, so it only happens under the
        /// other arm: at the very end of folding them, and at the very start of unfolding.
        /// </summary>
        void Tuck(FigurePose from, FigurePose to, float t, Part handX)
        {
            Part handY = handX + 1, size = handX + 2;
            bool tucking = to[size] < from[size];
            t = Mathf.Clamp01(t);
            float late = tucking ? Mathf.Pow(t, 7) : 1 - Mathf.Pow(1 - t, 7);
            this[handX] = Mathf.Lerp(from[handX], to[handX], late);
            this[handY] = Mathf.Lerp(from[handY], to[handY], late);
            this[size] = Mathf.Lerp(from[size], to[size], late);
        }

        /// <summary>An arm by its angles and lengths, with the shape of its hand.</summary>
        public void Arm(bool left, float upper, float upperLength, float fore, float foreLength, float hand, float plant, string shape = null)
        {
            int at = (int)(left ? Part.UpperL : Part.UpperR);
            foreach (float value in new[] { upper, upperLength, fore, foreLength, hand, 0, 0, 1, plant }) _values[at++] = value;
            if (shape == null) return;
            var into = left ? LeftHand : RightHand;
            var points = shape.Split(' ');
            for (int i = 0; i < HandPoints; i++)
            {
                var xy = points[i].Split(',');
                // The right hand is the left's mirror.
                into[i] = new Vector2(int.Parse(xy[0]), int.Parse(xy[1]) * (left ? 1 : -1));
            }
        }

        public void Face((float inL, float outL, float inR, float outR) brows, float eyes, float squint, Vector2 look)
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

        public void Mouth(float wide, float smile, float open)
        {
            this[Part.MouthWide] = wide;
            this[Part.Smile] = smile;
            this[Part.MouthOpen] = open;
        }
    }
}
