using Starflare.Ui;
using UnityEngine;
using UnityEngine.UI;

namespace Starflare.Bowling
{
    /// <summary>
    /// The speed as a wide, low bar, teal at the cool end to coral at the hot end (the look
    /// pass, phase 7b, from the mock-up). It's always drawn, dim at rest, so it reads as a meter
    /// before it runs, not as empty boxes; while it runs, or once stopped, it's lit up to where it
    /// stands, with a white marker there.
    /// </summary>
    public sealed class PowerBar : MaskableGraphic
    {
        public static readonly Color Cool = new Color(0.36f, 0.79f, 0.82f);
        public static readonly Color Hot = GlassBar.Coral;
        static readonly Color Ink = new Color(0.04f, 0.03f, 0.03f, 0.95f);
        static readonly Color Marker = new Color(0.97f, 0.96f, 0.92f);

        /// <summary>How lit the bar is at rest.</summary>
        const float RestAlpha = 0.3f;

        /// <summary>Where it stands, 0 to 1; null at rest, before a throw.</summary>
        public double? Value;

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            var r = rectTransform.rect;
            if (r.width <= 0 || r.height <= 0) return;
            Shapes.Box(vh, new Rect(r.xMin - 3, r.yMin - 3, r.width + 6, r.height + 6), Ink);
            Gradient(vh, r, 1, RestAlpha);
            if (!Value.HasValue) return;
            float v = Mathf.Clamp01((float)Value.Value);
            Gradient(vh, r, v, 1);
            float x = r.xMin + v * r.width, half = Mathf.Max(3, r.height * 0.08f);
            Shapes.Box(vh, new Rect(x - half - 2, r.yMin - r.height * 0.3f - 2, 2 * half + 4, r.height * 1.6f + 4), Ink);
            Shapes.Box(vh, new Rect(x - half, r.yMin - r.height * 0.3f, 2 * half, r.height * 1.6f), Marker);
        }

        /// <summary>The bar from its cool end to this share of the way, shaded cool to hot along the whole length.</summary>
        static void Gradient(VertexHelper vh, Rect r, float to, float alpha)
        {
            if (to <= 0) return;
            Color a = Cool, b = Color.Lerp(Cool, Hot, to);
            a.a = b.a = alpha;
            int i = vh.currentVertCount;
            float x = r.xMin + to * r.width;
            vh.AddVert(new Vector2(r.xMin, r.yMin), a, Vector2.zero);
            vh.AddVert(new Vector2(r.xMin, r.yMax), a, Vector2.zero);
            vh.AddVert(new Vector2(x, r.yMax), b, Vector2.zero);
            vh.AddVert(new Vector2(x, r.yMin), b, Vector2.zero);
            vh.AddTriangle(i, i + 1, i + 2);
            vh.AddTriangle(i, i + 2, i + 3);
        }

        public void Redraw() => SetVerticesDirty();
    }
}
