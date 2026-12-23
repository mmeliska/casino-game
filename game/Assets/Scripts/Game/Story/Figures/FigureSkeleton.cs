using UnityEngine;

namespace Starflare.Game
{
    /// <summary>One arm: where its joints are on the page, and the hand's own angle and size.</summary>
    public struct Limb
    {
        public bool Left;
        public Vector2 Shoulder, Elbow, Wrist, Hand;
        public float HandAngle, HandSize;
    }

    /// <summary>
    /// Where a <see cref="FigurePose"/> puts each part of her, on a page of the painted poses'
    /// pixels with y down: how the body bends, where the head sits and where the arms go. The
    /// drawing and the 3D model both hang on it, so they stand and move alike.
    /// </summary>
    public sealed class FigureSkeleton
    {
        readonly FigureBuild _build;
        FigurePose _p;
        Vector2 _headCos;
        float _leanSin, _leanCos;

        public FigureSkeleton(FigureBuild build) => _build = build;

        /// <summary>The base of the neck as they're standing.</summary>
        public Vector2 Neck { get; private set; }

        public void Take(FigurePose pose)
        {
            _p = pose;
            _leanSin = Mathf.Sin(pose[Part.Lean] * Mathf.Deg2Rad);
            _leanCos = Mathf.Cos(pose[Part.Lean] * Mathf.Deg2Rad);
            Neck = Body(_build.NeckBase) + new Vector2(pose[Part.HeadX], pose[Part.HeadY]);
            _headCos = InkMesh.Unit(HeadAngle(pose));
        }

        /// <summary>How far the head leans over on the page, the back's lean included.</summary>
        public static float HeadAngle(FigurePose pose) => pose[Part.Lean] * 0.6f + pose[Part.Tilt];

        /// <summary>
        /// The body from her boots up: the feet stay put, the hips shift over them, and above the
        /// waist the back leans and the chest fills as she breathes.
        /// </summary>
        public Vector2 Body(Vector2 p)
        {
            float overFeet = _build.OverFeet(p.y);
            float chest = _build.OfChest(p.y);
            var at = p;
            if (chest > 0)
            {
                float breath = _p[Part.Breath];
                at.x += (at.x - _build.Middle) * 0.012f * breath * chest;
                at.y -= 2.2f * breath * chest;
                var from = at - _build.Waist;
                var leaned = _build.Waist + new Vector2(from.x * _leanCos - from.y * _leanSin, from.x * _leanSin + from.y * _leanCos);
                at = Vector2.Lerp(at, leaned, chest);
                // A shrug lifts that shoulder and leaves the neck where it is.
                float shoulder = p.x < _build.NeckBase.x
                    ? _p[Part.ShrugL] * Mathf.InverseLerp(_build.NeckL, _build.ShrugsL, p.x)
                    : _p[Part.ShrugR] * Mathf.InverseLerp(_build.NeckR, _build.ShrugsR, p.x);
                at.y -= shoulder * (1 - Mathf.InverseLerp(_build.ShoulderTop, _build.ShoulderEnd, p.y));
            }
            at.x += _p[Part.Sway] * overFeet;
            at.y += _p[Part.Drop] * overFeet;
            return at;
        }

        /// <summary>The head turns on the base of her neck.</summary>
        public Vector2 Head(Vector2 p)
        {
            var from = p - _build.NeckBase;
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
            var rest = left ? _build.ShoulderL : _build.ShoulderR;
            var elbow = rest + V(1) * InkMesh.Unit(V(0));
            var wrist = elbow + V(3) * InkMesh.Unit(V(2));
            var limb = new Limb { Left = left, Shoulder = Body(rest), HandAngle = V(4), HandSize = V(7) };
            var (elbowMoves, wristMoves) = Carried(rest, V(8));
            limb.Elbow = elbow + elbowMoves;
            limb.Wrist = wrist + wristMoves;
            limb.Hand = limb.Wrist + new Vector2(V(5), V(6));
            return limb;
        }

        /// <summary>
        /// The other way round: gives a pose the arm that puts its elbow and wrist here, the rest of
        /// the pose being set already. For poses read off a painting.
        /// </summary>
        public void Reach(FigurePose pose, bool left, Vector2 elbow, Vector2 wrist, float plant)
        {
            Take(pose);
            var rest = left ? _build.ShoulderL : _build.ShoulderR;
            var (elbowMoves, wristMoves) = Carried(rest, plant);
            Vector2 upper = elbow - elbowMoves - rest, fore = wrist - wristMoves - (elbow - elbowMoves);
            // Angles are blended, so they're counted such that a forearm always swings in front.
            float way = Mathf.Atan2(fore.y, fore.x) * Mathf.Rad2Deg;
            if (!left && way < 0) way += 360;
            pose.Arm(left, Mathf.Atan2(upper.y, upper.x) * Mathf.Rad2Deg, upper.magnitude, way, fore.magnitude, way, plant);
        }

        /// <summary>How far the pose carries an elbow and a wrist from where its angles put them.</summary>
        (Vector2 elbow, Vector2 wrist) Carried(Vector2 shoulder, float plant)
        {
            var carried = Body(shoulder) - shoulder;
            var wrist = Vector2.Lerp(carried, new Vector2(_p[Part.Sway], _p[Part.Drop]), plant);
            return ((carried + wrist) / 2, wrist);
        }
    }
}
