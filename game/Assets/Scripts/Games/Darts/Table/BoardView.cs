using System;
using Starflare.Ui;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Starflare.Darts
{
    /// <summary>
    /// The board, drawn from the same measurements that score it (<see cref="DartBoard"/>), so what
    /// a dart looks stuck in is what it counts for: that's why it's drawn here and not a picture.
    /// Flat colours, inked wires and light from the lamp above, to sit in the bar's art.
    /// </summary>
    public sealed class BoardView : MaskableGraphic
    {
        static readonly Color Black = new Color(0.13f, 0.11f, 0.11f), Cream = new Color(0.87f, 0.79f, 0.62f);
        static readonly Color Red = new Color(0.74f, 0.16f, 0.13f), Green = new Color(0.13f, 0.43f, 0.27f);
        static readonly Color Surround = new Color(0.07f, 0.06f, 0.06f), Wood = new Color(0.36f, 0.2f, 0.11f);
        static readonly Color Wire = new Color(0.62f, 0.6f, 0.56f), Ink = new Color(0.03f, 0.02f, 0.02f);

        /// <summary>Steps along each wedge's arc, and how much darker the board's foot is than its top.</summary>
        const int Steps = 5;
        const float FootShade = 0.72f;

        const double NumberRing = 193, Rim = 9;

        readonly TMP_Text[] _numbers = new TMP_Text[DartBoard.Numbers.Length];
        Bed? _lit;

        /// <summary>The bed a dart's just landed in, lit; null for none.</summary>
        public Bed? Lit
        {
            get => _lit;
            set
            {
                if (Nullable.Equals(_lit, value)) return;
                _lit = value;
                SetVerticesDirty();
            }
        }

        /// <summary>Canvas units to a millimetre of board, before any zoom.</summary>
        public float Scale
        {
            get
            {
                var size = rectTransform.rect.size;
                return Mathf.Max(0.01f, Mathf.Min(size.x, size.y) / (float)(2 * (DartBoard.Edge + Rim)));
            }
        }

        public Vector2 At(Spot spot) => new Vector2((float)spot.X, (float)spot.Y) * Scale;

        public static BoardView Make(Transform parent)
        {
            var go = new GameObject("Board", typeof(RectTransform), typeof(CanvasRenderer), typeof(BoardView));
            go.transform.SetParent(parent, false);
            var board = go.GetComponent<BoardView>();
            board.raycastTarget = false;
            for (int i = 0; i < board._numbers.Length; i++)
            {
                var text = UiKit.MakeText(go.transform, DartBoard.Numbers[i].ToString(), 40, TextAnchor.MiddleCenter, 0);
                text.name = $"Number {DartBoard.Numbers[i]}";
                text.fontStyle = FontStyles.Bold;
                text.color = new Color(0.9f, 0.87f, 0.8f);
                UiKit.NoWrap(text);
                text.rectTransform.anchorMin = text.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
                text.rectTransform.sizeDelta = Vector2.zero;
                board._numbers[i] = text;
            }
            board.PlaceNumbers();
            return board;
        }

        protected override void OnRectTransformDimensionsChange()
        {
            base.OnRectTransformDimensionsChange();
            PlaceNumbers();
        }

        void PlaceNumbers()
        {
            for (int i = 0; i < _numbers.Length; i++)
            {
                if (_numbers[i] == null) continue;
                float a = i * (float)DartBoard.WedgeDegrees * Mathf.Deg2Rad;
                _numbers[i].rectTransform.anchoredPosition = new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * (float)NumberRing * Scale;
                _numbers[i].fontSize = 27 * Scale;
            }
        }

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            Disc(vh, DartBoard.Edge + Rim, Ink);
            Disc(vh, DartBoard.Edge + Rim - 2, Wood);
            Disc(vh, DartBoard.Edge + 2, Ink);
            Disc(vh, DartBoard.Edge, Surround);
            for (int i = 0; i < DartBoard.Numbers.Length; i++)
            {
                int number = DartBoard.Numbers[i];
                var plain = i % 2 == 0 ? Black : Cream;
                var ring = i % 2 == 0 ? Red : Green;
                Wedge(vh, i, DartBoard.Bull, DartBoard.TripleInner, plain, Bed.Single(number));
                Wedge(vh, i, DartBoard.TripleInner, DartBoard.TripleOuter, ring, Bed.Triple(number));
                Wedge(vh, i, DartBoard.TripleOuter, DartBoard.DoubleInner, plain, Bed.Single(number));
                Wedge(vh, i, DartBoard.DoubleInner, DartBoard.DoubleOuter, ring, Bed.Double(number));
            }
            Disc(vh, DartBoard.Bull, Tone(Green, Bed.Single(Bed.Bull)));
            Disc(vh, DartBoard.DoubleBull, Tone(Red, Bed.Double(Bed.Bull)));
            for (int i = 0; i < DartBoard.Numbers.Length; i++)
            {
                double a = (i + 0.5) * DartBoard.WedgeDegrees;
                Shapes.Line(vh, Polar(DartBoard.Bull, a), Polar(DartBoard.DoubleOuter + 3, a), 1.3f * Scale, Wire);
            }
            foreach (double r in new[] { DartBoard.DoubleBull, DartBoard.Bull, DartBoard.TripleInner, DartBoard.TripleOuter, DartBoard.DoubleInner, DartBoard.DoubleOuter })
                Hoop(vh, r, 1.3, Wire);
        }

        void Wedge(VertexHelper vh, int index, double inner, double outer, Color colour, Bed bed)
        {
            colour = Tone(colour, bed);
            double from = (index - 0.5) * DartBoard.WedgeDegrees;
            for (int s = 0; s < Steps; s++)
                Patch(vh, inner, outer, from + s * DartBoard.WedgeDegrees / Steps, from + (s + 1) * DartBoard.WedgeDegrees / Steps, colour);
        }

        Color Tone(Color colour, Bed bed) => _lit.HasValue && _lit.Value.Equals(bed) ? Color.Lerp(colour, UiKit.Gold, 0.75f) : colour;

        void Hoop(VertexHelper vh, double radius, double width, Color colour)
        {
            const int around = 80;
            for (int s = 0; s < around; s++)
                Patch(vh, radius - width / 2, radius + width / 2, s * 360.0 / around, (s + 1) * 360.0 / around, colour);
        }

        void Patch(VertexHelper vh, double inner, double outer, double from, double to, Color colour) =>
            Shapes.Quad(vh, Polar(inner, from), Polar(outer, from), Polar(outer, to), Polar(inner, to), Shaded(colour, (from + to) / 2));

        /// <summary>The lamp's above it: the top's lit, the foot in shade.</summary>
        static Color Shaded(Color colour, double degrees)
        {
            float top = (Mathf.Cos((float)degrees * Mathf.Deg2Rad) + 1) / 2, k = Mathf.Lerp(FootShade, 1, top);
            return new Color(colour.r * k, colour.g * k, colour.b * k, colour.a);
        }

        void Disc(VertexHelper vh, double radius, Color colour) => Shapes.Circle(vh, Vector2.zero, (float)radius * Scale, colour, 1, 80);

        /// <summary>Clockwise from the top, as the numbers go.</summary>
        Vector2 Polar(double radius, double degrees)
        {
            float a = (float)degrees * Mathf.Deg2Rad;
            return new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * (float)radius * Scale;
        }
    }
}
