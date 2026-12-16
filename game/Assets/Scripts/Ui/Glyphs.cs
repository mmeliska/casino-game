using UnityEngine;
using static Starflare.Ui.UiKit;

namespace Starflare.Ui
{
    /// <summary>
    /// The tables' glyphs, drawn in white like the phone and cash glyphs and tinted where
    /// they're used: the action buttons' icons, the bet's chip stack and the popup's slash on
    /// the blackjack bar (Mike, 2026-11-30, from the reference), and the chevrons on bowling's.
    /// </summary>
    public static class Glyphs
    {
        static Sprite _card, _hand, _cards, _chipStack, _slash, _back, _on;

        /// <summary>A playing card's outline, tipped a little: Hit.</summary>
        public static Sprite Card => _card ??= Draw(128, (x, y) =>
        {
            var (u, v) = Turn(x, y, 64, 64, -12);
            return Stroke(Box(u, v, 64, 64, 30, 42, 8), 8);
        });

        /// <summary>An open hand, palm out: Stand.</summary>
        public static Sprite Hand => _hand ??= Draw(128, (x, y) =>
        {
            float palm = Box(x, y, 66, 46, 26, 26, 14);
            float shape = palm;
            float[] fingerX = { 47, 60, 73, 86 }, fingerTop = { 102, 112, 108, 96 };
            for (int i = 0; i < 4; i++)
                shape = Mathf.Min(shape, Segment(x, y, fingerX[i], 58, fingerX[i], fingerTop[i]) - 6.5f);
            shape = Mathf.Min(shape, Segment(x, y, 42, 40, 24, 66) - 7f);
            return Stroke(shape, 7);
        });

        /// <summary>Two cards, one behind the other: Split.</summary>
        public static Sprite Cards => _cards ??= Draw(128, (x, y) =>
        {
            var (bu, bv) = Turn(x, y, 50, 64, 14);
            float back = Box(bu, bv, 50, 64, 24, 36, 7);
            var (fu, fv) = Turn(x, y, 76, 62, -8);
            float front = Box(fu, fv, 76, 62, 24, 36, 7);
            // The back card shows only where the front one doesn't cover it.
            return Mathf.Max(Stroke(front, 7), Stroke(back, 7) * Fill(-front + 3.5f));
        });

        /// <summary>A short stack of chips, for your bet.</summary>
        public static Sprite ChipStack => _chipStack ??= Draw(128, (x, y) =>
        {
            float top = Ellipse(x, y, 64, 84, 44, 18);
            float coverage = Stroke(top, 7);
            float below = top;
            foreach (float cy in new[] { 62f, 42f })
            {
                float side = Box(x, y, 64, cy + 6, 44, 10, 10);
                coverage = Mathf.Max(coverage, Stroke(side, 7) * Fill(-below + 3.5f));
                below = Mathf.Min(below, side);
            }
            return coverage;
        });

        /// <summary>A slanted bar, the message line's mark.</summary>
        public static Sprite Slash => _slash ??= Draw(64, (x, y) => Fill(Segment(x, y, 22, 6, 42, 58) - 4.5f));

        /// <summary>A small chevron pointing left: a nudge back (bowling's stand).</summary>
        public static Sprite ChevronLeft => _back ??= Draw(64, (x, y) => Fill(Chevron(x, y) - 5f));

        /// <summary>A small chevron pointing right: a nudge on.</summary>
        public static Sprite ChevronRight => _on ??= Draw(64, (x, y) => Fill(Chevron(64 - x, y) - 5f));

        static Sprite _tick;

        /// <summary>A tick, short stroke then long: the box you ticked on Dot's register.</summary>
        public static Sprite Tick => _tick ??= Draw(64, (x, y) =>
            Fill(Mathf.Min(Segment(x, y, 12, 32, 26, 18), Segment(x, y, 26, 18, 52, 46)) - 4.5f));

        static Sprite _signal, _wifi, _battery;

        /// <summary>Four bars rising left to right: the phone's signal, full.</summary>
        public static Sprite Signal => _signal ??= Draw(128, (x, y) =>
        {
            float coverage = 0;
            for (int i = 0; i < 4; i++)
            {
                float height = 26 + 22 * i;
                coverage = Mathf.Max(coverage, Fill(Box(x, y, 22 + 28 * i, 16 + height / 2, 9, height / 2, 3)));
            }
            return coverage;
        });

        /// <summary>Three arcs over a dot, fanning up: the phone's wifi, full.</summary>
        public static Sprite Wifi => _wifi ??= Draw(128, (x, y) =>
        {
            float dx = x - 64, dy = y - 22, r = Mathf.Sqrt(dx * dx + dy * dy);
            // Only the wedge within 45 degrees of straight up.
            float wedge = Fill(Mathf.Abs(dx) - dy);
            float arcs = 0;
            foreach (float radius in new[] { 40f, 68f, 96f })
                arcs = Mathf.Max(arcs, Stroke(r - radius, 12));
            return Mathf.Max(arcs * wedge, Fill(r - 11));
        });

        /// <summary>A battery on its side, full, its cap on the right.</summary>
        public static Sprite Battery => _battery ??= Draw(128, (x, y) =>
        {
            float body = Box(x, y, 58, 64, 50, 28, 8);
            float cap = Fill(Box(x, y, 116, 64, 6, 12, 3));
            float charge = 0;
            for (int i = 0; i < 4; i++) charge = Mathf.Max(charge, Fill(Box(x, y, 24 + 23 * i, 64, 8, 18, 2)));
            return Mathf.Max(Mathf.Max(Stroke(body, 7), cap), charge);
        });

        static float Chevron(float x, float y) => Mathf.Min(Segment(x, y, 40, 12, 22, 32), Segment(x, y, 22, 32, 40, 52));

        /// <summary>A point turned about a centre by some degrees, to draw a shape tipped.</summary>
        static (float, float) Turn(float x, float y, float cx, float cy, float degrees)
        {
            float a = degrees * Mathf.Deg2Rad, c = Mathf.Cos(a), s = Mathf.Sin(a);
            float dx = x - cx, dy = y - cy;
            return (cx + dx * c + dy * s, cy - dx * s + dy * c);
        }

        /// <summary>Distance from a point to a line segment.</summary>
        static float Segment(float x, float y, float ax, float ay, float bx, float by)
        {
            var p = new Vector2(x - ax, y - ay);
            var d = new Vector2(bx - ax, by - ay);
            float t = Mathf.Clamp01(Vector2.Dot(p, d) / d.sqrMagnitude);
            return (p - d * t).magnitude;
        }

        /// <summary>An approximate signed distance to an ellipse.</summary>
        static float Ellipse(float x, float y, float cx, float cy, float rx, float ry)
        {
            float u = (x - cx) / rx, v = (y - cy) / ry;
            return (Mathf.Sqrt(u * u + v * v) - 1) * Mathf.Min(rx, ry);
        }
    }
}
