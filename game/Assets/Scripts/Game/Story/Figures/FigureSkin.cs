using System;
using System.IO;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Starflare.Game
{
    /// <summary>
    /// One painted pose as a skin for the 3D model: the painting with the forearms cut out of it, the
    /// forearms, a relief mesh for each, and where the eyes, brows and lips are. All of it is made
    /// from the painting by tools/make_figure_3d.py, which says what's in the file.
    /// </summary>
    public sealed class FigureSkin : IDisposable
    {
        public readonly string Tag;
        public readonly FigurePose Pose;
        public readonly FigureSkeleton Bones;
        public readonly Texture2D BodyPicture, ArmsPicture;

        /// <summary>The body, and whatever of the arms is in front of it: empty when both hands are out of sight.</summary>
        public readonly Mesh Body, Arms;

        /// <summary>Each eye's middle, half length and slope in radians, and how far its lids are from that line.</summary>
        public readonly Vector4 EyeL, EyeR, Lids;

        /// <summary>The line between the lips, the same way, and how far it sags. No length: her mouth's already open.</summary>
        public readonly Vector4 Lips;
        public readonly float LipSag;

        /// <summary>The painted smile already shows her teeth, so the mouth opens under them and none are added.</summary>
        public readonly bool ShowsTeeth;
        public readonly Vector4 Brows;

        FigureSkin(FigureBuild build, string tag, byte[] shape, Texture2D body, Texture2D arms)
        {
            Tag = tag;
            Pose = build.PoseFor(tag);
            Bones = new FigureSkeleton(build);
            Bones.Take(Pose);
            BodyPicture = body;
            ArmsPicture = arms;

            using var file = new BinaryReader(new MemoryStream(shape));
            (EyeL, Lids.x, Lids.y) = (Line(file), file.ReadSingle(), file.ReadSingle());
            (EyeR, Lids.z, Lids.w) = (Line(file), file.ReadSingle(), file.ReadSingle());
            Lips = Line(file);
            LipSag = file.ReadSingle();
            ShowsTeeth = file.ReadSingle() > 0;
            Brows = new Vector4(file.ReadSingle(), file.ReadSingle(), file.ReadSingle(), file.ReadSingle());

            int armCount = file.ReadInt32();
            var mesh = new Relief(build);
            for (int i = 0; i < 2; i++) mesh.AddBody(file);
            Body = mesh.Build(tag + " body");
            mesh = new Relief(build);
            for (int i = 0; i < armCount; i++) mesh.AddArm(file, file.ReadInt32() == 0, Pose.LeftHandOnHead);
            Arms = mesh.Build(tag + " arms");
        }

        /// <summary>The skin for a pose, or null (reported by <see cref="Art"/>) if its files aren't there.</summary>
        public static FigureSkin Load(FigureBuild build, string tag)
        {
            var shape = Art.FigureShape(tag);
            var body = Art.Figure(tag + "_body");
            var arms = Art.Figure(tag + "_arms");
            return shape == null || body == null || arms == null ? null : new FigureSkin(build, tag, shape.bytes, body, arms);
        }

        public void Dispose()
        {
            Drop(Body);
            Drop(Arms);
        }

        static void Drop(Object it)
        {
            if (Application.isPlaying) Object.Destroy(it);
            else Object.DestroyImmediate(it);
        }

        static Vector4 Line(BinaryReader file) =>
            new Vector4(file.ReadSingle(), file.ReadSingle(), file.ReadSingle(), file.ReadSingle() * Mathf.Deg2Rad);

        /// <summary>A mesh made of grids of depths, each point sharing its weight between the bones.</summary>
        sealed class Relief
        {
            readonly FigureBuild _build;
            Vector3[] _points = Array.Empty<Vector3>(), _normals = Array.Empty<Vector3>();
            Vector2[] _at = Array.Empty<Vector2>();
            Vector4[] _body = Array.Empty<Vector4>(), _loose = Array.Empty<Vector4>(), _arms = Array.Empty<Vector4>();
            int[] _triangles = Array.Empty<int>();
            int _corners;

            float _left, _top, _step;
            int _columns, _rows;

            public Relief(FigureBuild build) => _build = build;

            public void AddBody(BinaryReader file)
            {
                var depth = Grid(file);
                float[] sleeveL = Floats(file), sleeveR = Floats(file), braid = Floats(file), towel = Floats(file), foreL = Floats(file), foreR = Floats(file);
                Add(depth, depth, 0.5f, (i, p) =>
                {
                    _body[i] = new Vector4(_build.OverFeet(p.y), _build.OfChest(p.y), _build.OfHead(p.y), 0);
                }, (i, from) =>
                {
                    _body[i].w = sleeveL[from];
                    _loose[i] = new Vector4(sleeveR[from], braid[from], towel[from], 0);
                    _arms[i] = new Vector4(foreL[from], 0, foreR[from], 0);
                });
            }

            public void AddArm(BinaryReader file, bool left, bool handOnHead)
            {
                var depth = Grid(file);
                float[] mask = Floats(file), hand = Floats(file), fore = Floats(file);
                Add(depth, mask, 0.01f, null, (i, from) =>
                {
                    // Above the elbow a bare arm goes with the sleeve.
                    _body[i].w = left ? 1 : 0;
                    // A hand on the head keeps the head's share of the body's turn, as a sleeve that high does.
                    if (left && handOnHead) _body[i].z = Mathf.Max(hand[from], _build.OfHead(_at[i].y));
                    _loose[i].x = left ? 0 : 1;
                    _arms[i] = left ? new Vector4(fore[from], hand[from], 0, 0) : new Vector4(0, 0, fore[from], hand[from]);
                });
            }

            float[] Grid(BinaryReader file)
            {
                (_left, _top, _step) = (file.ReadSingle(), file.ReadSingle(), file.ReadSingle());
                (_columns, _rows) = ((int)file.ReadSingle(), (int)file.ReadSingle());
                return Floats(file);
            }

            float[] Floats(BinaryReader file)
            {
                var values = new float[_columns * _rows];
                Buffer.BlockCopy(file.ReadBytes(values.Length * sizeof(float)), 0, values, 0, values.Length * sizeof(float));
                return values;
            }

            /// <summary>Adds the squares of a grid where any corner's <paramref name="there"/> is over <paramref name="least"/>.</summary>
            void Add(float[] depth, float[] there, float least, Action<int, Vector2> weigh, Action<int, int> weighFrom)
            {
                int first = _points.Length, count = depth.Length;
                Array.Resize(ref _points, first + count);
                Array.Resize(ref _normals, first + count);
                Array.Resize(ref _at, first + count);
                Array.Resize(ref _body, first + count);
                Array.Resize(ref _loose, first + count);
                Array.Resize(ref _arms, first + count);
                Array.Resize(ref _triangles, _triangles.Length + (_columns - 1) * (_rows - 1) * 6);
                for (int row = 0; row < _rows; row++)
                {
                    for (int column = 0; column < _columns; column++)
                    {
                        int from = row * _columns + column, i = first + from;
                        var at = new Vector2(_left + column * _step, _top + row * _step);
                        float z = depth[from];
                        // Drawn in, so that seen in perspective it lands where it was painted.
                        var eye = _build.SeenFrom;
                        float nearer = (eye.z - z) / eye.z;
                        _points[i] = new Vector3(eye.x + (at.x - eye.x) * nearer, eye.y + (at.y - eye.y) * nearer, z);
                        int left = from - (column > 0 ? 1 : 0), right = from + (column < _columns - 1 ? 1 : 0);
                        int up = from - (row > 0 ? _columns : 0), down = from + (row < _rows - 1 ? _columns : 0);
                        _normals[i] = new Vector3((depth[left] - depth[right]) / (2 * _step), (depth[up] - depth[down]) / (2 * _step), 1).normalized;
                        _at[i] = at;
                        weigh?.Invoke(i, at);
                        weighFrom(i, from);
                        if (column == _columns - 1 || row == _rows - 1) continue;
                        if (Mathf.Max(Mathf.Max(there[from], there[from + 1]), Mathf.Max(there[from + _columns], there[from + _columns + 1])) <= least) continue;
                        foreach (int corner in new[] { i, i + 1, i + _columns, i + 1, i + _columns + 1, i + _columns }) _triangles[_corners++] = corner;
                    }
                }
            }

            public Mesh Build(string name)
            {
                Array.Resize(ref _triangles, _corners);
                var mesh = new Mesh { name = name, hideFlags = HideFlags.HideAndDontSave, vertices = _points, normals = _normals, uv = _at };
                mesh.SetUVs(1, _body);
                mesh.SetUVs(2, _loose);
                mesh.SetUVs(3, _arms);
                mesh.triangles = _triangles;
                // The shader puts it on the page, whatever its own bounds say.
                mesh.bounds = new Bounds(Vector3.zero, Vector3.one * 10000);
                mesh.UploadMeshData(false);
                return mesh;
            }
        }
    }
}
