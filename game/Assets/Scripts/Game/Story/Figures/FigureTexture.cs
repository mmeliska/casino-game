using System;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace Starflare.Game
{
    /// <summary>
    /// The picture a drawn figure is drawn into, a frame at a time. Going through a texture
    /// rather than straight onto the canvas gives smooth edges (it's multisampled), and lets the
    /// stage treat her as it does a painted pose: the same light, fade and blurred shadow.
    /// </summary>
    public sealed class FigureTexture : IDisposable
    {
        public const string ShaderName = "Starflare/Ink Figure";
        const int Samples = 4;

        static readonly int MapId = Shader.PropertyToID("_FigureMap");

        readonly Mesh _mesh;
        readonly Material _material;
        readonly CommandBuffer _commands;
        readonly Vector4 _map;

        /// <summary>
        /// A page <paramref name="width"/> by <paramref name="height"/> of the figure's own units,
        /// starting at <paramref name="left"/>, at <paramref name="pixelsPerUnit"/>.
        /// </summary>
        public FigureTexture(float left, float width, float height, float pixelsPerUnit)
        {
            var shader = Shader.Find(ShaderName);
            if (shader == null)
            {
                Debug.LogWarning($"No {ShaderName} shader in this build; drawn figures don't show. Run Starflare > Rebuild Project Setup.");
                return;
            }
            _material = new Material(shader) { name = ShaderName, hideFlags = HideFlags.HideAndDontSave };
            _mesh = new Mesh { name = "Drawn Figure", hideFlags = HideFlags.HideAndDontSave };
            _mesh.MarkDynamic();
            _commands = new CommandBuffer { name = "Drawn Figure" };
            Texture = new RenderTexture(Mathf.RoundToInt(width * pixelsPerUnit), Mathf.RoundToInt(height * pixelsPerUnit), 24, RenderTextureFormat.ARGB32)
            {
                name = "Drawn Figure", antiAliasing = Samples, hideFlags = HideFlags.HideAndDontSave,
                filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp,
            };
            // The page has y down, and so does a texture on Metal, Vulkan and Direct3D; OpenGL's has y up.
            float down = SystemInfo.graphicsUVStartsAtTop ? 1 : -1;
            _map = new Vector4(2 / width, 2 / height * down, -1 - 2 * left / width, -down);
        }

        public RenderTexture Texture { get; }

        public void Draw(InkMesh figure)
        {
            if (Texture == null) return;
            figure.CopyTo(_mesh);
            _material.SetVector(MapId, _map);
            _commands.Clear();
            _commands.SetRenderTarget(Texture);
            _commands.ClearRenderTarget(true, true, Color.clear);
            for (int pass = 0; pass < 3; pass++) _commands.DrawMesh(_mesh, Matrix4x4.identity, _material, pass, pass);
            Graphics.ExecuteCommandBuffer(_commands);
        }

        public void Dispose()
        {
            if (Texture == null) return;
            _commands.Release();
            Texture.Release();
            Drop(Texture);
            Drop(_mesh);
            Drop(_material);
        }

        static void Drop(Object it)
        {
            if (Application.isPlaying) Object.Destroy(it);
            else Object.DestroyImmediate(it);
        }
    }
}
