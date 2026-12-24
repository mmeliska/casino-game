using System;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace Starflare.Game
{
    /// <summary>
    /// One plate as a 3D room: its walls, floor and ceiling, then what stands in the middle of it,
    /// then what's nearest you, each a mesh wearing the plate. All of it is made from the paintings
    /// by tools/make_room_3d.py, which says what's in the files.
    /// </summary>
    public sealed class RoomSkin : IDisposable
    {
        public const int MaxLights = 16;

        public readonly string Tag;

        /// <summary>The painting's size, and the point its lines run to.</summary>
        public readonly Vector2 Size, Vanish;

        /// <summary>The colours behind what's in the way, and where each layer is.</summary>
        public readonly Texture2D Behind, Layers;

        /// <summary>The room, the middle and the near things. A point's z is its nearness: 1 at the back wall, 2 half as far off.</summary>
        public readonly Mesh[] Meshes;

        /// <summary>What flickers: where, its reach, and in w its <see cref="LightKind"/>.</summary>
        public readonly Vector4[] Lights;

        /// <summary>The glass and what's outside it, if the room's in layers; else null.</summary>
        public readonly RoomWindow Window;

        RoomSkin(string tag, byte[] shape, Texture2D behind, Texture2D layers)
        {
            Tag = tag;
            Behind = behind;
            Layers = layers;
            using var file = new BinaryReader(new MemoryStream(shape));
            Size = new Vector2(file.ReadSingle(), file.ReadSingle());
            Vanish = new Vector2(file.ReadSingle(), file.ReadSingle());
            float step = file.ReadSingle(), margin = file.ReadSingle();
            int columns = file.ReadInt32(), rows = file.ReadInt32();
            Lights = new Vector4[Mathf.Min(file.ReadInt32(), MaxLights)];
            for (int i = 0; i < Lights.Length; i++) Lights[i] = new Vector4(file.ReadSingle(), file.ReadSingle(), file.ReadSingle(), file.ReadSingle());
            Meshes = new Mesh[3];
            for (int i = 0; i < Meshes.Length; i++) Meshes[i] = Build(file.ReadUInt16, columns, rows, step, margin, tag + " " + i);
        }

        /// <summary>A plate that's only lit, or in layers: one flat sheet, fine enough for a small light to be round.</summary>
        RoomSkin(string tag, Vector2 size, Vector4[] lights, RoomWindow window)
        {
            Window = window;
            Tag = tag;
            Size = size;
            Vanish = size / 2;
            Behind = Layers = Texture2D.blackTexture;
            Lights = lights;
            const float step = 8;
            Meshes = new[] { Build(() => 4096, Mathf.CeilToInt(size.x / step) + 1, Mathf.CeilToInt(size.y / step) + 1, step, 0, tag) };
        }

        /// <summary>One sheet: there's nothing to step aside and look behind.</summary>
        public bool IsFlat => Meshes.Length == 1;

        /// <summary>What a plate can be shown as: a 3D room if it's been made into one, the plate with its lights alive and its window in layers if it has them, or null.</summary>
        public static RoomSkin For(Sprite plate)
        {
            if (Has(plate.name)) return Load(plate.name);
            var lights = RoomLights.For(plate.name);
            var window = RoomWindow.For(plate.name);
            return lights.Length > 0 || window != null ? new RoomSkin(plate.name, plate.rect.size, lights, window) : null;
        }

        /// <summary>Whether a plate's been made into a 3D room.</summary>
        public static bool Has(string plate) => Art.HasRoom(plate);

        /// <summary>The 3D room for a plate, or null (reported by <see cref="Art"/>) if a file's missing.</summary>
        public static RoomSkin Load(string plate)
        {
            var shape = Art.RoomShape(plate);
            Texture2D behind = Art.Room(plate + "_behind"), layers = Art.Room(plate + "_layers");
            return shape == null || behind == null || layers == null ? null : new RoomSkin(plate, shape.bytes, behind, layers);
        }

        public void Dispose()
        {
            foreach (var mesh in Meshes)
            {
                if (Application.isPlaying) Object.Destroy(mesh);
                else Object.DestroyImmediate(mesh);
            }
        }

        static Mesh Build(Func<ushort> nearness, int columns, int rows, float step, float margin, string name)
        {
            var points = new Vector3[columns * rows];
            for (int i = 0; i < points.Length; i++)
                points[i] = new Vector3(i % columns * step - margin, i / columns * step - margin, nearness() / 4096f);
            var triangles = new int[(columns - 1) * (rows - 1) * 6];
            int corners = 0;
            for (int row = 0; row < rows - 1; row++)
            {
                for (int column = 0; column < columns - 1; column++)
                {
                    int a = row * columns + column, b = a + 1, c = a + columns, d = c + 1;
                    // Nearness 0 is nothing there.
                    if (points[a].z * points[b].z * points[c].z * points[d].z <= 0) continue;
                    triangles[corners++] = a;
                    triangles[corners++] = b;
                    triangles[corners++] = c;
                    triangles[corners++] = b;
                    triangles[corners++] = d;
                    triangles[corners++] = c;
                }
            }
            Array.Resize(ref triangles, corners);
            var mesh = new Mesh { name = name, hideFlags = HideFlags.HideAndDontSave, indexFormat = points.Length > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
            mesh.vertices = points;
            mesh.triangles = triangles;
            // The shader puts it on the picture, whatever its own bounds say.
            mesh.bounds = new Bounds(Vector3.zero, Vector3.one * 10000);
            return mesh;
        }
    }
}
