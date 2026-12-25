using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace Starflare.Game
{
    /// <summary>
    /// What a plate in layers is drawn from: its room, with its lights alive, and either what's
    /// outside the window (<see cref="RoomWindow"/>) or who's in tonight (<see cref="RoomCrowd"/>).
    /// The game has no whole picture of these plates: <see cref="Art.Plate"/> hands out a stand-in,
    /// and <see cref="RoomView"/> draws the layers over it.
    /// </summary>
    public sealed class RoomSkin : IDisposable
    {
        public const int MaxLights = 16;

        public readonly string Tag;

        /// <summary>The painting's size.</summary>
        public readonly Vector2 Size;

        /// <summary>The whole plate as one flat sheet, in its pixels.</summary>
        public readonly Mesh Sheet;

        /// <summary>What flickers: where, its reach, and in w its <see cref="LightKind"/>.</summary>
        public readonly Vector4[] Lights;

        /// <summary>The televisions: each one's corners, and a sheet over it.</summary>
        public readonly IReadOnlyList<(Vector2[] corners, Mesh sheet)> Screens;

        /// <summary>The glass and what's outside it, or null.</summary>
        public readonly RoomWindow Window;

        /// <summary>Who's in, or null for a place whose pictures have no people in them.</summary>
        public readonly RoomCrowd Crowd;

        RoomSkin(string tag, Vector2 size, RoomWindow window, RoomCrowd crowd)
        {
            Tag = tag;
            Size = size;
            Window = window;
            Crowd = crowd;
            Lights = RoomLights.For(tag);
            Screens = Array.ConvertAll(RoomLights.Screens(tag), corners => (corners, ScreenOver(corners, tag)));
            Sheet = SheetOver(new Rect(Vector2.zero, size), tag);
        }

        /// <summary>The layers of a plate, or null if it isn't in layers or a file's missing (reported by <see cref="Art"/>). Who's in is this <paramref name="visit"/>'s, or as painted without one.</summary>
        public static RoomSkin For(Sprite plate, RoomVisit visit = null)
        {
            var window = RoomWindow.For(plate.name);
            var crowd = RoomCrowd.For(plate.name, visit);
            return window != null || crowd != null ? new RoomSkin(plate.name, plate.rect.size, window, crowd) : null;
        }

        /// <summary>Whether a plate's in layers, so there's no picture of it whole.</summary>
        public static bool Has(string plate) => RoomWindow.Has(plate) || RoomCrowd.Has(plate);

        /// <summary>The picture nearest to a plate in layers, the plate's size, for its image to hold while the layers are drawn over it. Null if the file's missing.</summary>
        public static Texture2D Nearest(string plate) => RoomCrowd.Has(plate) ? RoomCrowd.Room() : RoomWindow.Nearest(plate);

        public void Dispose()
        {
            Crowd?.Dispose();
            foreach (var (_, sheet) in Screens) Drop(sheet);
            Drop(Sheet);
        }

        internal static void Drop(Mesh mesh)
        {
            if (Application.isPlaying) Object.Destroy(mesh);
            else Object.DestroyImmediate(mesh);
        }

        /// <summary>A sheet over a television, with how far across and down it each point is.</summary>
        static Mesh ScreenOver(Vector2[] corners, string name)
        {
            const int steps = 8;
            var points = new Vector3[(steps + 1) * (steps + 1)];
            var across = new Vector2[points.Length];
            var triangles = new List<int>();
            for (int i = 0; i < points.Length; i++)
            {
                int column = i % (steps + 1), row = i / (steps + 1);
                var at = across[i] = new Vector2(column, row) / steps;
                points[i] = Vector2.Lerp(Vector2.Lerp(corners[0], corners[1], at.x), Vector2.Lerp(corners[3], corners[2], at.x), at.y);
                if (column < steps && row < steps) triangles.AddRange(new[] { i, i + 1, i + steps + 1, i + 1, i + steps + 2, i + steps + 1 });
            }
            var mesh = new Mesh { name = name + " television", hideFlags = HideFlags.HideAndDontSave, vertices = points, uv = across };
            mesh.triangles = triangles.ToArray();
            mesh.bounds = new Bounds(Vector3.zero, Vector3.one * 10000);
            return mesh;
        }

        /// <summary>A flat sheet over part of a plate, fine enough for a small light on it to be round.</summary>
        internal static Mesh SheetOver(Rect at, string name)
        {
            const float step = 8;
            int columns = Mathf.CeilToInt(at.width / step) + 1, rows = Mathf.CeilToInt(at.height / step) + 1;
            var points = new Vector3[columns * rows];
            for (int i = 0; i < points.Length; i++)
                points[i] = new Vector3(Mathf.Min(at.x + i % columns * step, at.xMax), Mathf.Min(at.y + i / columns * step, at.yMax));
            var triangles = new int[(columns - 1) * (rows - 1) * 6];
            int corners = 0;
            for (int row = 0; row < rows - 1; row++)
            {
                for (int column = 0; column < columns - 1; column++)
                {
                    int a = row * columns + column, b = a + 1, c = a + columns, d = c + 1;
                    triangles[corners++] = a;
                    triangles[corners++] = b;
                    triangles[corners++] = c;
                    triangles[corners++] = b;
                    triangles[corners++] = d;
                    triangles[corners++] = c;
                }
            }
            var mesh = new Mesh { name = name, hideFlags = HideFlags.HideAndDontSave, indexFormat = points.Length > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
            mesh.vertices = points;
            mesh.triangles = triangles;
            // The shader puts it on the picture, whatever its own bounds say.
            mesh.bounds = new Bounds(Vector3.zero, Vector3.one * 10000);
            return mesh;
        }
    }
}
