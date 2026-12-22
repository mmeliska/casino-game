using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Starflare.Game
{
    /// <summary>
    /// Builds one frame of a drawn figure in the art's own manner: flat colour, a hard shadow
    /// shape, and black ink that swells and tapers. It's drawn back to front: each fill starts a
    /// new part in front of the last, and the shades and inside lines that follow belong to that
    /// part and never spill outside it (the Starflare/Ink Figure shader clips them by depth).
    /// It keeps its lists between frames, so redrawing makes no garbage.
    /// </summary>
    public sealed class InkMesh
    {
        const int MostParts = 1023;

        /// <summary>The ink's lean: heavier on edges facing away from the light, up and to the left.</summary>
        static readonly Vector2 AwayFromLight = new Vector2(0.6f, 0.8f);

        readonly List<Vector3> _vertices = new List<Vector3>(16384);
        readonly List<Color32> _colors = new List<Color32>(16384);
        readonly List<int> _fills = new List<int>(16384), _shades = new List<int>(16384), _ink = new List<int>(32768);
        readonly List<Vector2> _points = new List<Vector2>(512), _left = new List<Vector2>(64), _right = new List<Vector2>(64);
        int _part;

        public int Parts => _part;
        public int VertexCount => _vertices.Count;

        float Depth => (_part + 1f) / (MostParts + 1f);

        public void Clear()
        {
            _vertices.Clear();
            _colors.Clear();
            _fills.Clear();
            _shades.Clear();
            _ink.Clear();
            _part = 0;
        }

        public void CopyTo(Mesh mesh)
        {
            mesh.Clear();
            mesh.indexFormat = IndexFormat.UInt32;
            mesh.subMeshCount = 3;
            mesh.SetVertices(_vertices);
            mesh.SetColors(_colors);
            mesh.SetTriangles(_fills, 0, false);
            mesh.SetTriangles(_shades, 1, false);
            mesh.SetTriangles(_ink, 2, false);
        }

        /// <summary>A new part in front of everything so far: a filled shape, inked round its edge.</summary>
        public void Shape(InkPath path, Func<Vector2, Vector2> bend, Color32 color, float ink)
        {
            NewPart();
            Fill(_fills, path, bend, color);
            if (ink > 0) Stroke(_ink, true, ink, InkColor, 0, true);
        }

        /// <summary>A shadow or a patch of colour on the part just drawn, cut off at its edge.</summary>
        public void Shade(InkPath path, Func<Vector2, Vector2> bend, Color32 color) => Fill(_shades, path, bend, color);

        /// <summary>A line on the part just drawn, cut off at its edge: a fold, a seam, a highlight.</summary>
        public void Fold(InkPath path, Func<Vector2, Vector2> bend, float width, Color32 color, float taper = 1)
        {
            Load(path, bend);
            Stroke(_shades, path.Closed, width, color, taper, false);
        }

        /// <summary>A line that isn't cut off: a stray hair, a necklace. It lies on top of the part just drawn.</summary>
        public void Line(InkPath path, Func<Vector2, Vector2> bend, float width, Color32 color, float taper = 1)
        {
            Load(path, bend);
            Stroke(_ink, path.Closed, width, color, taper, false);
        }

        /// <summary>The same, through points worked out this frame.</summary>
        public void Line(IReadOnlyList<Vector2> points, float width, Color32 color, float taper = 1, bool clipped = false)
        {
            Load(points);
            Stroke(clipped ? _shades : _ink, false, width, color, taper, false);
        }

        public void Oval(Vector2 centre, float across, float down, float degrees, Color32 color, float ink)
        {
            NewPart();
            Oval(_fills, centre, across, down, degrees, color);
            if (ink > 0) Stroke(_ink, true, ink, InkColor, 0, true);
        }

        public void ShadeOval(Vector2 centre, float across, float down, float degrees, Color32 color) =>
            Oval(_shades, centre, across, down, degrees, color);

        /// <summary>
        /// A limb, a finger or a lock of hair: a band down <paramref name="spine"/>, as wide each
        /// side as <paramref name="halfWidths"/> says from its start to its end, with a round far
        /// end. The ink starts <paramref name="inkFrom"/> of the way along, so it can grow out of
        /// the shape behind it. <paramref name="inkStart"/> takes the ink round the near end too.
        /// </summary>
        public void Band(IReadOnlyList<Vector2> spine, IReadOnlyList<float> halfWidths, Color32 color, float ink,
            float inkFrom = 0, bool roundEnd = true, bool roundStart = false, bool inkStart = false)
        {
            NewPart();
            Edges(spine, halfWidths);
            Strip(_fills, _left, _right, color);
            int n = spine.Count;
            float endWidth = halfWidths[halfWidths.Count - 1];
            float end = Mathf.Atan2(spine[n - 1].y - spine[n - 2].y, spine[n - 1].x - spine[n - 2].x) * Mathf.Rad2Deg;
            float start = Mathf.Atan2(spine[0].y - spine[1].y, spine[0].x - spine[1].x) * Mathf.Rad2Deg;
            if (roundStart) Cap(spine[0], halfWidths[0], start, color);
            if (roundEnd) Cap(spine[n - 1], endWidth, end, color);
            if (ink <= 0) return;

            // One line up the left side, round the end and back down the right.
            _points.Clear();
            int from = Mathf.Clamp(Mathf.RoundToInt(inkFrom * (n - 1)), 0, n - 2);
            for (int i = from; i < n; i++) _points.Add(_left[i]);
            if (roundEnd)
                for (int i = 1; i < 8; i++) _points.Add(spine[n - 1] + endWidth * Unit(end - 90 + 180f * i / 8));
            for (int i = n - 1; i >= from; i--) _points.Add(_right[i]);
            if (inkStart)
            {
                for (int i = 1; i < 8; i++) _points.Add(spine[0] + halfWidths[0] * Unit(start - 90 + 180f * i / 8));
                Stroke(_ink, true, ink, InkColor, 0, true);
                return;
            }
            Stroke(_ink, false, ink, InkColor, inkFrom > 0 ? 0.35f : 0, true);
        }

        /// <summary>
        /// Shade down the band just drawn, between two places across it (0 its left edge, 1 its
        /// right, looking along it).
        /// </summary>
        public void ShadeBand(float from, float to, Color32 color, float start = 0, float end = 1)
        {
            int n = _left.Count, first = Mathf.RoundToInt(start * (n - 1)), last = Mathf.RoundToInt(end * (n - 1));
            int at = _vertices.Count;
            for (int i = first; i <= last; i++)
            {
                // Pinched to a point at any end that stops short, so a shadow never ends in a square edge.
                float along = last == first ? 0 : (float)(i - first) / (last - first);
                float wide = 1;
                if (start > 0) wide *= Mathf.SmoothStep(0, 1, along * 3);
                if (end < 1) wide *= Mathf.SmoothStep(0, 1, (1 - along) * 3);
                Add(Vector2.LerpUnclamped(_left[i], _right[i], to + (from - to) * wide), color);
                Add(Vector2.LerpUnclamped(_left[i], _right[i], to), color);
            }
            Join(_shades, at, last - first + 1);
        }

        /// <summary>A new part between two lines with the same number of points: an eye between its lids, an open mouth.</summary>
        public void Between(IReadOnlyList<Vector2> upper, IReadOnlyList<Vector2> lower, Color32 color)
        {
            NewPart();
            Strip(_fills, upper, lower, color);
        }

        /// <summary>The same, on the part just drawn.</summary>
        public void ShadeBetween(IReadOnlyList<Vector2> upper, IReadOnlyList<Vector2> lower, Color32 color) =>
            Strip(_shades, upper, lower, color);

        public static readonly Color32 InkColor = new Color32(14, 10, 9, 255);

        public static Vector2 Unit(float degrees) =>
            new Vector2(Mathf.Cos(degrees * Mathf.Deg2Rad), Mathf.Sin(degrees * Mathf.Deg2Rad));

        void NewPart()
        {
            if (_part < MostParts) _part++;
        }

        void Load(InkPath path, Func<Vector2, Vector2> bend)
        {
            _points.Clear();
            foreach (var point in path.Points) _points.Add(bend(point));
        }

        void Load(IReadOnlyList<Vector2> points)
        {
            _points.Clear();
            for (int i = 0; i < points.Count; i++) _points.Add(points[i]);
        }

        void Fill(List<int> into, InkPath path, Func<Vector2, Vector2> bend, Color32 color)
        {
            Load(path, bend);
            int at = _vertices.Count;
            foreach (var point in _points) Add(point, color);
            foreach (int i in path.Triangles) into.Add(at + i);
        }

        void Oval(List<int> into, Vector2 centre, float across, float down, float degrees, Color32 color)
        {
            Vector2 x = Unit(degrees) * across, y = Unit(degrees + 90) * down;
            int steps = Mathf.Clamp(Mathf.CeilToInt((across + down) * 1.2f), 8, 28);
            int at = _vertices.Count;
            _points.Clear();
            Add(centre, color);
            for (int i = 0; i < steps; i++)
            {
                var unit = Unit(360f * i / steps);
                var point = centre + x * unit.x + y * unit.y;
                _points.Add(point);
                Add(point, color);
                into.Add(at);
                into.Add(at + 1 + i);
                into.Add(at + 1 + (i + 1) % steps);
            }
        }

        void Cap(Vector2 centre, float radius, float degrees, Color32 color)
        {
            const int steps = 8;
            int at = _vertices.Count;
            Add(centre, color);
            for (int i = 0; i <= steps; i++) Add(centre + radius * Unit(degrees - 90 + 180f * i / steps), color);
            for (int i = 0; i < steps; i++)
            {
                _fills.Add(at);
                _fills.Add(at + 1 + i);
                _fills.Add(at + 2 + i);
            }
        }

        /// <summary>The two edges of a band, its left and right looking along it (on a page with y down).</summary>
        void Edges(IReadOnlyList<Vector2> spine, IReadOnlyList<float> halfWidths)
        {
            _left.Clear();
            _right.Clear();
            int n = spine.Count;
            for (int i = 0; i < n; i++)
            {
                var along = (spine[Mathf.Min(i + 1, n - 1)] - spine[Mathf.Max(i - 1, 0)]).normalized;
                var side = new Vector2(along.y, -along.x) * Sample(halfWidths, (float)i / (n - 1));
                _left.Add(spine[i] + side);
                _right.Add(spine[i] - side);
            }
        }

        /// <summary>A profile read part way along, eased between its entries.</summary>
        public static float Sample(IReadOnlyList<float> profile, float t)
        {
            float at = Mathf.Clamp01(t) * (profile.Count - 1);
            int i = Mathf.Min((int)at, profile.Count - 2);
            return i < 0 ? profile[0] : Mathf.SmoothStep(profile[i], profile[i + 1], at - i);
        }

        void Strip(List<int> into, IReadOnlyList<Vector2> one, IReadOnlyList<Vector2> other, Color32 color)
        {
            int at = _vertices.Count;
            for (int i = 0; i < one.Count; i++)
            {
                Add(one[i], color);
                Add(other[i], color);
            }
            Join(into, at, one.Count);
        }

        static void Join(List<int> into, int at, int pairs)
        {
            for (int i = 0; i + 1 < pairs; i++, at += 2)
            {
                into.Add(at);
                into.Add(at + 1);
                into.Add(at + 2);
                into.Add(at + 2);
                into.Add(at + 1);
                into.Add(at + 3);
            }
        }

        /// <summary>
        /// Lays ink along the loaded points. <paramref name="taper"/> is how much of the line, from
        /// each end, thins to nothing (1 is a stroke fattest in the middle). A
        /// <paramref name="weighted"/> line is an outline: heavier on the side away from the light.
        /// </summary>
        void Stroke(List<int> into, bool closed, float width, Color32 color, float taper, bool weighted)
        {
            int n = _points.Count;
            if (n < 2) return;
            float turn = weighted ? Mathf.Sign(InkPath.Area(_points)) : 0;
            int at = _vertices.Count;
            int count = closed ? n + 1 : n;
            for (int k = 0; k < count; k++)
            {
                int i = k % n;
                var before = _points[closed ? (i + n - 1) % n : Mathf.Max(i - 1, 0)];
                var after = _points[closed ? (i + 1) % n : Mathf.Min(i + 1, n - 1)];
                Vector2 into1 = (_points[i] - before).normalized, out1 = (after - _points[i]).normalized;
                if (into1 == Vector2.zero) into1 = out1;
                if (out1 == Vector2.zero) out1 = into1;
                var along = (into1 + out1).normalized;
                if (along == Vector2.zero) along = out1;
                var normal = new Vector2(along.y, -along.x);
                float mitre = 1 / Mathf.Max(0.6f, Vector2.Dot(normal, new Vector2(out1.y, -out1.x)));
                float half = width / 2 * mitre;
                if (weighted) half *= 1 + 0.45f * Vector2.Dot(normal * turn, AwayFromLight);
                if (taper > 0 && !closed)
                {
                    float t = (float)k / (count - 1), edge = Mathf.Min(t, 1 - t) * 2 / taper;
                    half *= Mathf.Sin(Mathf.Clamp01(edge) * Mathf.PI / 2) * 0.9f + 0.1f;
                }
                Add(_points[i] + normal * half, color);
                Add(_points[i] - normal * half, color);
            }
            Join(into, at, count);
        }

        void Add(Vector2 point, Color32 color)
        {
            _vertices.Add(new Vector3(point.x, point.y, Depth));
            _colors.Add(color);
        }
    }
}
