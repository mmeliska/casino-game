using System;
using Starflare.Ui;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static Starflare.Ui.UiKit;

namespace Starflare.Bowling
{
    /// <summary>How a meter shows its sweep.</summary>
    public enum MeterStyle
    {
        /// <summary>No track of its own: the aim's sweep is the gold arrow swinging on the lane.</summary>
        OnTheLane,

        /// <summary>A flat bar from a big hook left, through straight, to a big hook right, coloured by how big: the hook (<see cref="HookGauge"/>; Mike, 2026-12-07, it was a dial).</summary>
        Hook,

        /// <summary>A wide, low bar, cool to hot, lit up to where it stands: the speed (<see cref="PowerBar"/>).</summary>
        Power,
    }

    /// <summary>
    /// A sweep you stop with a tap: shared by aim, hook and speed. It runs out and back at a set
    /// rate; where you stop it is the input. Its value is 0 to 1; the lane turns that into boards,
    /// a hook or a speed. Each shows it its own way (<see cref="MeterStyle"/>), like the meters of
    /// a 90s console bowling game (Mike, 2026-11-24).
    /// </summary>
    public sealed class Meter : MonoBehaviour
    {
        /// <summary>
        /// The title line along the top of a part of landscape's bar: its name (and, once the
        /// glyphs are drawn, its icon), as blackjack's bar titles its bet (the look pass, phase
        /// 7b). Inside the part's thumb height, over its meter, since the hook went flat (Mike,
        /// 2026-12-07).
        /// </summary>
        public const float TitleHeight = 40;

        /// <summary>How far a landscape meter's bar sits in from its part's sides.</summary>
        public const float TrackInset = 24;

        PowerBar _bar;
        HookGauge _dial;
        TMP_Text _label, _value;
        bool _landscape;
        Func<double, string> _describe;
        MeterStyle _style;
        double _phase, _rate;

        public Button Button { get; private set; }
        public bool Running { get; private set; }
        public double Value { get; private set; }

        /// <summary>A meter row: its label, its track (by style) and its reading; the whole row is the button.</summary>
        public static Meter Make(Transform parent, string label, MeterStyle style, Func<double, string> describe, float height = 92)
        {
            var button = MakeButton(parent, label, () => { });
            button.GetComponent<LayoutElement>().preferredHeight = height;
            var text = button.GetComponentInChildren<TMP_Text>();
            text.name = "Title";
            NoWrap(text);

            var meter = button.gameObject.AddComponent<Meter>();
            meter._label = text;
            meter.Button = button;
            meter._describe = describe;
            meter._style = style;

            if (style == MeterStyle.Hook)
            {
                var dialGo = new GameObject("Hook Bar", typeof(RectTransform), typeof(CanvasRenderer), typeof(HookGauge));
                dialGo.transform.SetParent(button.transform, false);
                meter._dial = dialGo.GetComponent<HookGauge>();
                meter._dial.raycastTarget = false;
            }
            else if (style == MeterStyle.Power)
            {
                var barGo = new GameObject("Speed Bar", typeof(RectTransform), typeof(CanvasRenderer), typeof(PowerBar));
                barGo.transform.SetParent(button.transform, false);
                meter._bar = barGo.GetComponent<PowerBar>();
                meter._bar.raycastTarget = false;
            }

            var value = MakeText(button.transform, "", 34, TextAnchor.MiddleRight, 0);
            value.name = "Reading";
            NoWrap(value);
            meter._value = value;
            meter.Layout(false);
            return meter;
        }

        /// <summary>
        /// Lays the meter out for a way up. Portrait: a row, its name at the left, its track in
        /// the middle, its reading at the right. Landscape's bar (phase 7b): its name on a title
        /// line over the meter, never wrapping; the hook and the speed wide, low bars, their
        /// readings at the right of the title line.
        /// </summary>
        public void Layout(bool landscape)
        {
            _landscape = landscape;
            var label = _label.rectTransform;
            if (!landscape)
            {
                _label.alignment = TextAlignmentOptions.MidlineLeft;
                _label.fontSize = 34;
                _label.color = Paper;
                Pin(label, Vector2.zero, new Vector2(0.24f, 1), new Vector2(24, 0), Vector2.zero);
                if (Track != null) Pin(Track, new Vector2(0.27f, 0.32f), new Vector2(0.76f, 0.68f), Vector2.zero, Vector2.zero);
                Pin(_value.rectTransform, new Vector2(_style == MeterStyle.OnTheLane ? 0.3f : 0.74f, 0), Vector2.one, Vector2.zero, new Vector2(-20, 0));
                _value.alignment = TextAlignmentOptions.MidlineRight;
            }
            else
            {
                // The title line along the top; the meter in the rest of the part under it.
                _label.alignment = TextAlignmentOptions.MidlineLeft;
                _label.fontSize = 28;
                _label.color = GlassBar.Label;
                Pin(label, new Vector2(0, 1), Vector2.one, new Vector2(20, -TitleHeight - 4), new Vector2(-20, -4));
                if (Track != null)
                {
                    Pin(Track, Vector2.zero, new Vector2(1, 0), new Vector2(TrackInset, 26), new Vector2(-TrackInset, 54));
                    Pin(_value.rectTransform, new Vector2(0, 1), Vector2.one, new Vector2(20, -TitleHeight - 4), new Vector2(-20, -4));
                    _value.alignment = TextAlignmentOptions.MidlineRight;
                }
                else
                {
                    Pin(_value.rectTransform, Vector2.zero, Vector2.one, new Vector2(20, 0), new Vector2(-20, -TitleHeight));
                    _value.alignment = TextAlignmentOptions.MidlineLeft;
                }
            }
            Show(blank: _blank);
        }

        bool _blank;

        /// <summary>The hook's or the speed's bar; null for the aim, which sweeps on the lane.</summary>
        RectTransform Track => _dial != null ? _dial.rectTransform : _bar != null ? _bar.rectTransform : null;

        /// <summary>
        /// Starts the sweep at this many sweeps (empty to full) a second, from <paramref name="from"/>
        /// (0 empty, 1 full), heading up or down.
        /// </summary>
        public void Begin(double rate, double from = 0, bool rising = true)
        {
            _rate = rate;
            from = Math.Max(0, Math.Min(1, from));
            _phase = rising ? from : 2 - from;
            Value = from;
            Running = true;
            Show();
        }

        /// <summary>Stops the sweep where it is; that's the reading.</summary>
        public double Stop()
        {
            Running = false;
            Show();
            return Value;
        }

        /// <summary>Shows a fixed reading, stopped: a coached frame's number, or the last throw's.</summary>
        public void Set(double value)
        {
            Running = false;
            Value = Math.Max(0, Math.Min(1, value));
            Show();
        }

        /// <summary>Clears the reading for the next throw.</summary>
        public void Clear()
        {
            Running = false;
            Value = 0;
            Show(blank: true);
        }

        void Update()
        {
            if (!Running) return;
            _phase = (_phase + Math.Min(Time.unscaledDeltaTime, 0.1f) * _rate) % 2;
            Value = _phase < 1 ? _phase : 2 - _phase;
            Show();
        }

        void Show(bool blank = false)
        {
            _blank = blank;
            if (_bar != null)
            {
                _bar.Value = blank ? (double?)null : Value;
                _bar.Redraw();
            }
            if (_dial != null)
            {
                _dial.Value = blank ? (double?)null : Value;
                _dial.Redraw();
            }
            _value.text = !blank ? _describe(Value)
                : _style != MeterStyle.OnTheLane ? ""
                : _landscape ? "Tap to swing" : "Tap: the arrow swings, tap again to stop";
            _value.alpha = blank ? 0.6f : 1f;
            _value.fontSize = blank ? 26 : 34;
        }
    }
}
