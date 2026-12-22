using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace Starflare.Game
{
    /// <summary>
    /// A shape or a line in a drawn figure, written as the points it runs through:
    /// <c>"182,168! 210,225 240,284!"</c>. The curve is smooth through every point except one
    /// marked "!", which is a corner. Points are in the portrait's own pixels (413 by 887, y
    /// down), so a drawing can be traced straight off a painted pose. It's flattened and cut into
    /// triangles once, as it's made; a figure bends the flattened points each frame.
    /// </summary>
    public sealed class InkPath
    {
        public readonly Vector2[] Points;
        public readonly bool Closed;
        int[] _triangles;

        InkPath(Vector2[] points, bool closed)
        {
            Points = points;
            Closed = closed;
        }

        /// <summary>The triangles that fill it, as indices into <see cref="Points"/>.</summary>
        public int[] Triangles => _triangles ??= Triangulate(Points);

        public static InkPath Shape(string points, float step = 4) => new InkPath(Flatten(points, true, step), true);
        public static InkPath Line(string points, float step = 4) => new InkPath(Flatten(points, false, step), false);

        static Vector2[] Flatten(string text, bool closed, float step)
        {
            var words = text.Split(new[] { ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            int n = words.Length;
            if (n < (closed ? 3 : 2)) throw new ArgumentException($"Too few points in \"{text}\"");
            var at = new Vector2[n];
            var corner = new bool[n];
            for (int i = 0; i < n; i++)
            {
                string word = words[i];
                corner[i] = word.EndsWith("!", StringComparison.Ordinal);
                if (corner[i]) word = word.Substring(0, word.Length - 1);
                int comma = word.IndexOf(',');
                at[i] = new Vector2(float.Parse(word.Substring(0, comma), CultureInfo.InvariantCulture),
                    float.Parse(word.Substring(comma + 1), CultureInfo.InvariantCulture));
            }

            var flat = new List<Vector2>();
            int segments = closed ? n : n - 1;
            for (int i = 0; i < segments; i++)
            {
                int next = (i + 1) % n;
                Vector2 a = at[i], b = at[next];
                float length = Vector2.Distance(a, b);
                Vector2 outward = Heading(at, corner, closed, i, b - a) * (length / 3);
                Vector2 inward = Heading(at, corner, closed, next, b - a) * (length / 3);
                int steps = Mathf.Clamp(Mathf.CeilToInt(length / step), 1, 12);
                for (int s = 0; s < steps; s++) flat.Add(Cubic(a, a + outward, b - inward, b, (float)s / steps));
            }
            if (!closed) flat.Add(at[n - 1]);
            return flat.ToArray();
        }

        static Vector2 Heading(Vector2[] at, bool[] corner, bool closed, int i, Vector2 straight)
        {
            int n = at.Length;
            bool end = !closed && (i == 0 || i == n - 1);
            return (corner[i] || end ? straight : at[(i + 1) % n] - at[(i + n - 1) % n]).normalized;
        }

        static Vector2 Cubic(Vector2 a, Vector2 b, Vector2 c, Vector2 d, float t)
        {
            float u = 1 - t;
            return a * (u * u * u) + b * (3 * u * u * t) + c * (3 * u * t * t) + d * (t * t * t);
        }

        /// <summary>Cuts a simple outline into triangles by clipping its ears.</summary>
        public static int[] Triangulate(Vector2[] points)
        {
            var left = new List<int>(points.Length);
            for (int i = 0; i < points.Length; i++) left.Add(i);
            if (Area(points) < 0) left.Reverse();
            var triangles = new List<int>(points.Length * 3);
            int stuck = 0;
            for (int i = 0; left.Count > 3 && stuck < left.Count;)
            {
                int n = left.Count;
                int a = left[(i + n - 1) % n], b = left[i % n], c = left[(i + 1) % n];
                if (IsEar(points, left, a, b, c))
                {
                    triangles.Add(a);
                    triangles.Add(b);
                    triangles.Add(c);
                    left.RemoveAt(i % n);
                    stuck = 0;
                }
                else
                {
                    i++;
                    stuck++;
                }
                if (left.Count > 0) i %= left.Count;
            }
            // Whatever is left of an outline that crosses itself is filled as a fan: a small flaw, not a hole.
            for (int i = 1; i + 1 < left.Count; i++)
            {
                triangles.Add(left[0]);
                triangles.Add(left[i]);
                triangles.Add(left[i + 1]);
            }
            return triangles.ToArray();
        }

        static bool IsEar(Vector2[] p, List<int> left, int a, int b, int c)
        {
            if (Cross(p[b] - p[a], p[c] - p[b]) <= 0) return false;
            foreach (int i in left)
            {
                if (i == a || i == b || i == c) continue;
                if (Cross(p[b] - p[a], p[i] - p[a]) >= 0 && Cross(p[c] - p[b], p[i] - p[b]) >= 0 &&
                    Cross(p[a] - p[c], p[i] - p[c]) >= 0) return false;
            }
            return true;
        }

        public static float Area(IReadOnlyList<Vector2> p)
        {
            float twice = 0;
            for (int i = 0, last = p.Count - 1; i < p.Count; last = i++) twice += Cross(p[last], p[i]);
            return twice / 2;
        }

        static float Cross(Vector2 a, Vector2 b) => a.x * b.y - a.y * b.x;
    }
}
