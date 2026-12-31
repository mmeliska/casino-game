using Starflare.Ui;
using UnityEngine;
using UnityEngine.UI;

namespace Starflare.Bowling
{
    /// <summary>
    /// The hook as a flat bar, low like the speed's (Mike, 2026-12-07; it was a half-circle dial,
    /// Mike, 2026-11-24): a big hook to the left at its left end, through straight in the
    /// middle, to a big hook to the right at its right end, its colours the intensity, gold at
    /// the ends, teal toward the middle. The middle is grey: a hook that small rolls straight
    /// (<see cref="BallSim.StraightBelow"/>). A white marker runs across it while the hook runs.
    /// </summary>
    public sealed class HookGauge : MaskableGraphic
    {
        static readonly Color Ink = new Color(0.04f, 0.03f, 0.03f, 0.95f);
        static readonly Color Straight = new Color(0.55f, 0.55f, 0.58f);
        static readonly Color Mild = new Color(0.36f, 0.79f, 0.82f);
        static readonly Color Big = new Color(0.95f, 0.76f, 0.25f);
        static readonly Color Marker = new Color(0.97f, 0.96f, 0.92f);

        /// <summary>Where the marker stands: 0 the biggest hook left, a half straight, 1 the biggest hook right; null hides it.</summary>
        public double? Value;

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            var r = rectTransform.rect;
            if (r.width <= 0 || r.height <= 0) return;
            Shapes.Box(vh, new Rect(r.xMin - 3, r.yMin - 3, r.width + 6, r.height + 6), Ink);
            float half = (float)BallSim.StraightBelow / 2;
            Band(vh, r, 0, 0.5f - half, Big, Mild);
            Band(vh, r, 0.5f - half, 0.5f + half, Straight, Straight);
            Band(vh, r, 0.5f + half, 1, Mild, Big);

            if (!Value.HasValue) return;
            float x = r.xMin + Mathf.Clamp01((float)Value.Value) * r.width, w = Mathf.Max(3, r.height * 0.08f);
            Shapes.Box(vh, new Rect(x - w - 2, r.yMin - r.height * 0.3f - 2, 2 * w + 4, r.height * 1.6f + 4), Ink);
            Shapes.Box(vh, new Rect(x - w, r.yMin - r.height * 0.3f, 2 * w, r.height * 1.6f), Marker);
        }

        /// <summary>A stretch of the bar from one share of its width to another, shaded from one colour to another.</summary>
        static void Band(VertexHelper vh, Rect r, float from, float to, Color fromColour, Color toColour)
        {
            float x0 = r.xMin + from * r.width, x1 = r.xMin + to * r.width;
            int i = vh.currentVertCount;
            vh.AddVert(new Vector2(x0, r.yMin), fromColour, Vector2.zero);
            vh.AddVert(new Vector2(x0, r.yMax), fromColour, Vector2.zero);
            vh.AddVert(new Vector2(x1, r.yMax), toColour, Vector2.zero);
            vh.AddVert(new Vector2(x1, r.yMin), toColour, Vector2.zero);
            vh.AddTriangle(i, i + 1, i + 2);
            vh.AddTriangle(i, i + 2, i + 3);
        }

        public void Redraw() => SetVerticesDirty();
    }
}
