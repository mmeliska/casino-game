using System;
using UnityEngine;

namespace Starflare.Game
{
    /// <summary>
    /// A character, alive: she breathes and
    /// shifts her weight, blinks, moves her mouth to the line she's saying, and whatever hangs (a
    /// braid, a towel, a shirt's tails) follows late. Her look (<see cref="IFigureLook"/>: a drawing or a 3D model) shows
    /// whatever pose this works out. A drawing moves from one pose to the next; the 3D model, which wears
    /// a painting for each, cuts to it and settles.
    /// For anyone who's asked for less motion she holds each pose still.
    /// </summary>
    public sealed class LiveFigure : IDisposable
    {
        readonly FigureMotion _motion;
        readonly IFigureLook _look;
        readonly System.Random _chance;
        readonly FigurePose _from = new FigurePose(), _held = new FigurePose(), _shown = new FigurePose();

        FigurePose _to;
        string _tag;
        bool _still;
        float _time, _poseTime, _settling, _blinkIn, _blink;
        string _line = "";
        float _said;
        float _mouthOpen, _mouthWide, _talk;
        Spring _braid, _braidTip, _towel, _hair, _earring;

        public LiveFigure(FigureBuild build, FigureStyle style, FigureMotion motion = null, int seed = 0)
        {
            _motion = motion ?? new FigureMotion();
            _chance = new System.Random(seed);
            Build = build;
            Style = style;
            _look = style == FigureStyle.Model ? new ModelFigure(build) : new DrawnKasia();
            Enter(build.Tags[0], false);
        }

        public FigureBuild Build { get; }
        public FigureStyle Style { get; }

        public Texture Texture => _look.Texture;

        /// <summary>The pose as last worked out, movement included.</summary>
        public FigurePose Shown => _shown;

        public bool Talking => _said < _line.Length;

        /// <summary>She walks on, already in this pose. <paramref name="still"/> is for less motion.</summary>
        public void Enter(string tag, bool still)
        {
            _still = still;
            _tag = tag;
            _to = Build.PoseFor(tag);
            _from.CopyFrom(_to);
            _held.CopyFrom(_to);
            _poseTime = still ? float.MaxValue : _motion.BodySeconds;
            _line = "";
            _said = _talk = _mouthOpen = _blink = _settling = 0;
            _mouthWide = 1;
            _blinkIn = NextBlink();
            _braid = _braidTip = _towel = _hair = _earring = default;
            Work(0);
            Draw();
        }

        /// <summary>
        /// Takes another pose: a drawing moves there from however it's standing now, part way through
        /// another move or not, and the 3D model is there at once.
        /// </summary>
        public void MoveTo(string tag)
        {
            if (tag == _tag) return;
            _tag = tag;
            _from.CopyFrom(_held);
            _to = Build.PoseFor(tag);
            _poseTime = _still ? float.MaxValue : 0;
            if (Style != FigureStyle.Model) return;
            _from.CopyFrom(_to);
            if (_still) return;
            _poseTime = _motion.BodySeconds * GestureFrom;
            _settling = _motion.SettleSeconds;
            // A blink on the cut would look like a flicker.
            _blink = 0;
            _blinkIn = Mathf.Max(_blinkIn, _motion.SettleSeconds * 2);
        }

        /// <summary>She starts saying this; an empty line, or somebody else's, closes her mouth.</summary>
        public void Say(string line)
        {
            _line = line ?? "";
            _said = 0;
        }

        /// <summary>Moves her on and redraws her.</summary>
        public void Step(float seconds)
        {
            Work(seconds);
            Draw();
        }

        void Draw() => _look.Draw(_shown, _tag);

        public void Dispose() => _look.Dispose();

        /// <summary>Works out this frame's pose without drawing it.</summary>
        public void Work(float seconds)
        {
            _time += seconds;
            if (_poseTime < float.MaxValue) _poseTime += seconds;
            _held.Blend(_from, _to, Ease(_poseTime / _motion.BodySeconds), Ease(_poseTime / _motion.HeadSeconds), Ease(_poseTime / _motion.FaceSeconds));
            // What hangs swings from her moving, not from a cut.
            bool cut = Style == FigureStyle.Model && _settling >= _motion.SettleSeconds;
            Vector2 headWas = HeadAt(_shown);
            float hipsWere = _shown[Part.Sway] + _shown[Part.Lean];
            _shown.CopyFrom(_held);
            if (_still) return;

            Idle();
            Settle(seconds);
            Act();
            Talk(seconds);
            Blink(seconds);
            if (seconds > 0 && !cut) Swing(seconds, HeadAt(_shown) - headWas, _shown[Part.Sway] + _shown[Part.Lean] - hipsWere);
            Hang();
        }

        /// <summary>The end of a cut: up into the pose, quickly and then gently.</summary>
        void Settle(float seconds)
        {
            if (_settling <= 0) return;
            float left = _settling / _motion.SettleSeconds;
            _shown[Part.Drop] += _motion.SettleBy * left * left * _motion.Liveliness;
            _settling -= seconds;
        }

        /// <summary>Breath, and a slow shift of weight that never quite repeats.</summary>
        void Idle()
        {
            float live = _motion.Liveliness, t = _time;
            // In a little quicker than out.
            float breath = _motion.BreathDepth * Mathf.Sin(t * 2 * Mathf.PI / _motion.BreathSeconds + 0.4f * Mathf.Sin(t * 2 * Mathf.PI / _motion.BreathSeconds));
            _shown[Part.Breath] += breath * live;
            _shown[Part.ShrugL] += breath * 0.9f * live;
            _shown[Part.ShrugR] += breath * 0.9f * live;
            _shown[Part.Sway] += (2.4f * Mathf.Sin(t * 0.61f) + 0.9f * Mathf.Sin(t * 1.13f + 1)) * live;
            _shown[Part.Lean] += 0.5f * Mathf.Sin(t * 0.61f + 2.4f) * live;
            _shown[Part.Yaw] += (_motion.TurnsBy * Mathf.Sin(t * 0.52f) + _motion.TurnsBy * 0.35f * Mathf.Sin(t * 1.21f + 1)) * live;
            _shown[Part.Tilt] += (0.9f * Mathf.Sin(t * 0.83f + 0.7f) + 0.4f * Mathf.Sin(t * 1.9f)) * live;
            _shown[Part.Turn] += 0.07f * Mathf.Sin(t * 0.47f + 2) * live;
            _shown[Part.Nod] += (0.1f * Mathf.Sin(t * 0.71f) - 0.06f * breath) * live;
            // Fingers and elbows are never quite still either.
            _shown[Part.HandL] += 0.8f * Mathf.Sin(t * 0.9f) * live;
            _shown[Part.HandR] += 0.8f * Mathf.Sin(t * 0.8f + 1.5f) * live;
        }

        /// <summary>How far into a move the pose's gesture starts.</summary>
        const float GestureFrom = 0.4f;

        /// <summary>What a pose does once she's in it (<see cref="FigurePose.Does"/>).</summary>
        void Act()
        {
            float live = _motion.Liveliness;
            float since = _poseTime - _motion.BodySeconds * GestureFrom;
            float fade = Mathf.Clamp01(since * 4) * Mathf.Clamp01(1 - since / _motion.GestureSeconds);
            if (_to.Does == Gesture.Laugh)
            {
                float shake = Mathf.Sin(since * 2 * Mathf.PI * 4.3f) * fade * live;
                _shown[Part.Breath] += shake * 0.9f;
                _shown[Part.ShrugL] += shake * 2;
                _shown[Part.ShrugR] += shake * 2;
                _shown[Part.HeadY] += shake * 1.1f;
                _shown[Part.MouthOpen] = Mathf.Max(0.25f, _shown[Part.MouthOpen] * (0.6f + 0.4f * Mathf.Clamp01(fade * 2)) + shake * 0.1f);
                float wave = Mathf.Sin(since * 2 * Mathf.PI * 1.7f) * fade * live;
                float left = 1 - _to[Part.PlantL], right = 1 - _to[Part.PlantR];
                _shown[Part.HandL] += wave * 15 * left;
                _shown[Part.ForeL] += wave * 6 * left;
                _shown[Part.HandR] -= wave * 15 * right;
                _shown[Part.ForeR] -= wave * 6 * right;
            }
            else if (_to.Does == Gesture.Halt)
            {
                float pat = Mathf.Sin(since * 2 * Mathf.PI * 1.5f) * fade * live;
                _shown[Part.ForeL] += pat * 4;
                _shown[Part.HandL] += pat * 6;
            }
            else if (_to.Does == Gesture.Rub)
            {
                float rub = Mathf.Sin(_time * 2.3f) * (0.6f + 0.4f * Mathf.Sin(_time * 0.7f)) * live;
                _shown[Part.ForeL] += rub * 1.6f;
                _shown[Part.ForeLengthL] += rub * 2.5f;
                _shown[Part.Tilt] -= rub * 0.6f;
            }
        }

        /// <summary>
        /// Her mouth follows the letters of the line: wide open on an A or an O, narrow on a W,
        /// shut on an M, a B or a P and at a stop. Her head and brows lift a little with it.
        /// </summary>
        void Talk(float seconds)
        {
            float open = 0, wide = 1;
            bool talking = Talking;
            if (talking)
            {
                (open, wide) = MouthFor(_line[(int)_said]);
                _said += seconds * _motion.LettersPerSecond;
            }
            float quick = 1 - Mathf.Exp(-seconds * 22);
            _mouthOpen = Mathf.Lerp(_mouthOpen, open * _motion.TalkOpen, quick);
            _mouthWide = Mathf.Lerp(_mouthWide, wide, quick);
            _talk = Mathf.Lerp(_talk, talking ? 1 : 0, 1 - Mathf.Exp(-seconds * 6));

            // Over a smile the mouth talks from the smile, a little smaller.
            _shown[Part.MouthOpen] = Mathf.Max(_shown[Part.MouthOpen] * (1 - 0.45f * _talk), _mouthOpen);
            _shown[Part.MouthWide] *= Mathf.Lerp(1, _mouthWide, _talk);
            float beat = _talk * _motion.Liveliness;
            _shown[Part.Nod] += (0.22f * Mathf.Sin(_time * 5.1f) + 0.12f * Mathf.Sin(_time * 8.3f)) * beat;
            _shown[Part.Tilt] += 0.9f * Mathf.Sin(_time * 2.7f + 1) * beat;
            float brow = 1.1f * Mathf.Max(0, Mathf.Sin(_time * 3.1f)) * beat;
            _shown[Part.BrowOutL] += brow;
            _shown[Part.BrowOutR] += brow;
        }

        /// <summary>How open and how wide the mouth is on a letter, 1 being widest open and as wide as at rest.</summary>
        public static (float open, float wide) MouthFor(char letter)
        {
            switch (char.ToLowerInvariant(letter))
            {
                case 'a': return (1, 1);
                case 'o': return (0.85f, 0.78f);
                case 'e': return (0.6f, 1.08f);
                case 'i': case 'y': return (0.45f, 1.12f);
                case 'u': case 'w': case 'q': return (0.4f, 0.68f);
                case 'm': case 'b': case 'p': return (0, 0.96f);
                case 'f': case 'v': return (0.12f, 1);
                default: return char.IsLetterOrDigit(letter) ? (0.28f, 1) : (0, 1);
            }
        }

        void Blink(float seconds)
        {
            _blinkIn -= seconds;
            if (_blinkIn <= 0)
            {
                _blink = _motion.BlinkSeconds;
                // Now and then, two in a row.
                _blinkIn = _chance.NextDouble() < 0.15 ? _motion.BlinkSeconds * 1.6f : NextBlink();
            }
            if (_blink <= 0) return;
            _blink = Mathf.Max(0, _blink - seconds);
            float shut = Mathf.Sin(Mathf.PI * (_blink / _motion.BlinkSeconds));
            float left = 1 - Mathf.Clamp01(shut * 1.5f);
            _shown[Part.EyeL] *= left;
            _shown[Part.EyeR] *= left;
            _shown[Part.SquintL] *= left;
            _shown[Part.SquintR] *= left;
        }

        float NextBlink() => Mathf.Lerp(_motion.BlinkFrom, _motion.BlinkTo, (float)_chance.NextDouble());

        /// <summary>What hangs is left behind by a move and swings back.</summary>
        void Swing(float seconds, Vector2 head, float hips)
        {
            float k = _motion.Stiffness, d = _motion.Damping;
            _braid.Step(seconds, -(head.x * 0.35f + hips * 0.5f), k, d);
            _braidTip.Step(seconds, -(head.x * 0.5f + hips * 0.9f), k * 0.6f, d * 0.7f);
            _towel.Step(seconds, -hips * 0.9f, k, d);
            _hair.Step(seconds, -head.x * 0.7f, k * 1.6f, d);
            _earring.Step(seconds, -(head.x * 1.6f + head.y), k * 2.2f, d * 0.6f);
        }

        void Hang()
        {
            _shown[Part.BraidSwing] += Mathf.Clamp(_braid.At, -14, 14);
            _shown[Part.BraidTip] += Mathf.Clamp(_braidTip.At, -24, 24);
            _shown[Part.TowelSwing] += Mathf.Clamp(_towel.At, -14, 14);
            _shown[Part.HairSwing] += Mathf.Clamp(_hair.At, -9, 9);
            _shown[Part.EarringSwing] += Mathf.Clamp(_earring.At, -28, 28);
        }

        /// <summary>Roughly where the top of her head is, for how fast it's moving.</summary>
        static Vector2 HeadAt(FigurePose p) =>
            new Vector2(p[Part.HeadX] + p[Part.Sway] + p[Part.Lean] * 4 + p[Part.Tilt] * 1.2f + p[Part.Turn] * 4, p[Part.HeadY]);

        /// <summary>Away gently and in gently.</summary>
        static float Ease(float t) => Mathf.SmoothStep(0, 1, t);

        /// <summary>One thing hanging: pushed by a move, pulled back to still.</summary>
        struct Spring
        {
            public float At;
            float _speed;

            public void Step(float seconds, float push, float stiffness, float damping)
            {
                At += push;
                _speed += (-stiffness * At - damping * _speed) * seconds;
                At += _speed * seconds;
            }
        }
    }
}
