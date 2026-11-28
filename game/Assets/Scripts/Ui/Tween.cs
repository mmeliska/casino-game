using UnityEngine;

namespace Starflare.Ui
{
    /// <summary>
    /// One number easing towards a target over a set time, with an ease-out curve: quick to
    /// start, settling gently, no overshoot or bounce. A screen steps it from its own Update.
    /// </summary>
    public struct Tween
    {
        float _from, _to, _seconds, _time;

        public Tween(float value)
        {
            _from = _to = Value = value;
            _seconds = _time = 0;
        }

        public float Value { get; private set; }
        public float Target => _to;
        public bool Moving => _time < _seconds;

        /// <summary>Jumps straight to a value.</summary>
        public void Set(float value)
        {
            _from = _to = Value = value;
            _seconds = _time = 0;
        }

        /// <summary>Eases from where it is now to <paramref name="target"/>; no time jumps there.</summary>
        public void To(float target, float seconds)
        {
            if (seconds <= 0)
            {
                Set(target);
                return;
            }
            if (Mathf.Approximately(target, _to) && (Moving || Mathf.Approximately(Value, target))) return;
            _from = Value;
            _to = target;
            _seconds = seconds;
            _time = 0;
        }

        /// <summary>Moves on by <paramref name="seconds"/>; true if it moved.</summary>
        public bool Step(float seconds)
        {
            if (!Moving) return false;
            _time = Mathf.Min(_seconds, _time + seconds);
            Value = Mathf.LerpUnclamped(_from, _to, EaseOut(_time / _seconds));
            return true;
        }

        /// <summary>A cubic ease-out: 0 at 0, 1 at 1, never past it.</summary>
        public static float EaseOut(float t)
        {
            t = Mathf.Clamp01(t);
            float rest = 1 - t;
            return 1 - rest * rest * rest;
        }
    }
}
