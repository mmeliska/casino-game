using UnityEngine;

namespace Starflare.Game
{
    /// <summary>One of her arms: where its joints are on the page, and the hand's own angle and size.</summary>
    public struct Limb
    {
        public bool Left;
        public Vector2 Shoulder, Elbow, Wrist, Hand;
        public float HandAngle, HandSize;
    }

    /// <summary>
    /// Where a <see cref="KasiaPose"/> puts each part of her, on a page of the painted poses'
    /// pixels with y down: how the body bends, where the head sits and where the arms go. The
    /// drawing and the 3D model both hang on it, so they stand and move alike.
    /// </summary>
    public sealed class KasiaSkeleton
    {
        /// <summary>The base of the neck, where the head turns, and the waist, where the back leans, both at rest.</summary>
        public static readonly Vector2 NeckBase = new Vector2(212, 158), Waist = new Vector2(216, 385);

        static readonly Vector2 ShoulderL = new Vector2(126, 206), ShoulderR = new Vector2(312, 204);

        KasiaPose _p;
        Vector2 _headCos;
        float _leanSin, _leanCos;

        /// <summary>The base of her neck as she's standing.</summary>
        public Vector2 Neck { get; private set; }

        public void Take(KasiaPose pose)
        {
            _p = pose;
            _leanSin = Mathf.Sin(pose[Part.Lean] * Mathf.Deg2Rad);
            _leanCos = Mathf.Cos(pose[Part.Lean] * Mathf.Deg2Rad);
            Neck = Body(NeckBase) + new Vector2(pose[Part.HeadX], pose[Part.HeadY]);
            _headCos = InkMesh.Unit(HeadAngle(pose));
        }

        /// <summary>How far the head leans over on the page, the back's lean included.</summary>
        public static float HeadAngle(KasiaPose pose) => pose[Part.Lean] * 0.6f + pose[Part.Tilt];

        /// <summary>
        /// The body from her boots up: the feet stay put, the hips shift over them, and above the
        /// waist the back leans and the chest fills as she breathes.
        /// </summary>
        public Vector2 Body(Vector2 p)
        {
            float overFeet = OverFeet(p.y);
            float chest = Chest(p.y);
            var at = p;
            if (chest > 0)
            {
                float breath = _p[Part.Breath];
                at.x += (at.x - 218) * 0.012f * breath * chest;
                at.y -= 2.2f * breath * chest;
                var from = at - Waist;
                var leaned = Waist + new Vector2(from.x * _leanCos - from.y * _leanSin, from.x * _leanSin + from.y * _leanCos);
                at = Vector2.Lerp(at, leaned, chest);
                // A shrug lifts that shoulder and leaves the neck where it is.
                float shoulder = p.x < 212 ? _p[Part.ShrugL] * Mathf.InverseLerp(190, 130, p.x) : _p[Part.ShrugR] * Mathf.InverseLerp(240, 300, p.x);
                at.y -= shoulder * (1 - Mathf.InverseLerp(180, 290, p.y));
            }
            at.x += _p[Part.Sway] * overFeet;
            at.y += _p[Part.Drop] * overFeet;
            return at;
        }

        /// <summary>How much a height moves with the hips: none at the feet, all of it from the hips up.</summary>
        public static float OverFeet(float y) => 1 - Mathf.SmoothStep(0, 1, Mathf.InverseLerp(430, 790, y));

        /// <summary>How much a height leans with the back: none below the waist, all of it at the chest.</summary>
        public static float Chest(float y) => 1 - Mathf.SmoothStep(0, 1, Mathf.InverseLerp(210, 400, y));

        /// <summary>The head turns on the base of her neck.</summary>
        public Vector2 Head(Vector2 p)
        {
            var from = p - NeckBase;
            return Neck + new Vector2(from.x * _headCos.x - from.y * _headCos.y, from.x * _headCos.y + from.y * _headCos.x);
        }

        /// <summary>
        /// Puts an arm where the pose says. A hand planted on a hip stays there while the
        /// shoulder rises and falls with her breath, and the elbow takes up the difference.
        /// </summary>
        public Limb Arm(bool left)
        {
            Part at = left ? Part.UpperL : Part.UpperR;
            float V(int i) => _p[at + i];
            var rest = left ? ShoulderL : ShoulderR;
            var elbow = rest + V(1) * InkMesh.Unit(V(0));
            var wrist = elbow + V(3) * InkMesh.Unit(V(2));
            var limb = new Limb { Left = left, Shoulder = Body(rest), HandAngle = V(4), HandSize = V(7) };
            var carried = limb.Shoulder - rest;
            var hips = new Vector2(_p[Part.Sway], _p[Part.Drop]);
            var wristMoves = Vector2.Lerp(carried, hips, V(8));
            limb.Elbow = elbow + (carried + wristMoves) / 2;
            limb.Wrist = wrist + wristMoves;
            limb.Hand = limb.Wrist + new Vector2(V(5), V(6));
            return limb;
        }
    }
}
