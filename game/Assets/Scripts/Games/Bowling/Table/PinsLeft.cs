using Starflare.Ui;
using UnityEngine;
using UnityEngine.UI;
using static Starflare.Ui.UiKit;

namespace Starflare.Bowling
{
    /// <summary>
    /// The pins left, at a glance (the look pass, phase 7c; Mike, 2026-12-07): the ten spots in
    /// their triangle as the bowler sees them, the head pin nearest, the ones still standing lit,
    /// the ones down a faint ring. It says what "4-7 left" says, beside the total, like the box
    /// beside the mock-up's total.
    /// </summary>
    public sealed class PinsLeft : MaskableGraphic
    {
        static readonly Color Down = new Color(Paper.r, Paper.g, Paper.b, 0.22f);
        static readonly Color Ink = new Color(0.04f, 0.03f, 0.03f, 0.95f);

        readonly bool[] _standing = new bool[PinDeck.Pins];

        /// <summary>Which pins stand, pin 1 first; a full rack while there's no deck.</summary>
        public void Show(PinDeck deck)
        {
            for (int i = 0; i < PinDeck.Pins; i++) _standing[i] = deck == null || deck.IsStanding(i);
            SetVerticesDirty();
        }

        public bool IsLit(int pin) => _standing[pin];

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            var r = rectTransform.rect;
            if (r.width <= 0 || r.height <= 0) return;
            // Four rows, the back row's four across the box: spots a pin apart, rows a little closer.
            float step = Mathf.Min(r.width / 4.2f, r.height / 3.6f), rowStep = step * 0.86f;
            float radius = step * 0.34f;
            var foot = new Vector2(r.center.x, r.center.y - 1.5f * rowStep);
            for (int pin = 0; pin < PinDeck.Pins; pin++)
            {
                var spot = PinDeck.Spots[pin];
                float across = (float)(spot.X / (12 * LaneGeometry.MetresPerInch));
                float row = (float)((spot.Y - LaneGeometry.Y(LaneGeometry.HeadPinFt)) / (10.39 * LaneGeometry.MetresPerInch));
                var at = foot + new Vector2(across * step, Mathf.Round(row) * rowStep);
                if (_standing[pin])
                {
                    Shapes.Circle(vh, at, radius + 2, Ink, 1, 16);
                    Shapes.Circle(vh, at, radius, Paper, 1, 16);
                }
                else
                {
                    Shapes.Circle(vh, at, radius, Down, 1, 16);
                    Shapes.Circle(vh, at, radius - 3, Ink, 1, 16);
                }
            }
        }
    }
}
