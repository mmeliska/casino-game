using System;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace Starflare.Game
{
    /// <summary>
    /// Draws a <see cref="RoomSkin"/> from where you're standing into a texture the shape of the
    /// plate. From the spot it was painted from it's the painting; step aside and what's near slides
    /// past what's far, and what was hidden behind it shows.
    /// </summary>
    public sealed class RoomPicture : IDisposable
    {
        public const string ShaderName = "Starflare/Painted Room";

        /// <summary>The texture's pixels for each of the painting's: over 1, so drawing it twice doesn't soften it.</summary>
        const float Sharpness = 1.5f;

        /// <summary>The nearness that stays put as you step across, about the middle of the room, so neither end moves far.</summary>
        const float StillAt = 1.6f;

        static readonly int
            SizeId = Shader.PropertyToID("_RoomSize"), VanishId = Shader.PropertyToID("_Vanish"), StandId = Shader.PropertyToID("_Stand"),
            PlateId = Shader.PropertyToID("_MainTex"), BehindId = Shader.PropertyToID("_Behind"), LayersId = Shader.PropertyToID("_Layers"),
            LayerId = Shader.PropertyToID("_Layer"), LightsId = Shader.PropertyToID("_Lights"), BrighterId = Shader.PropertyToID("_Brighter"),
            LightCountId = Shader.PropertyToID("_LightCount"), ViewId = Shader.PropertyToID("_View"), WindowId = Shader.PropertyToID("_Window"),
            FallId = Shader.PropertyToID("_Fall"), FallenId = Shader.PropertyToID("_Fallen"), OpenId = Shader.PropertyToID("_Open"),
            LightId = Shader.PropertyToID("_Light"), WetId = Shader.PropertyToID("_Wet"), WetWhereId = Shader.PropertyToID("_WetWhere"),
            ExtrasId = Shader.PropertyToID("_Extras");

        readonly Material _material;
        readonly CommandBuffer _commands;
        readonly RenderTexture _page;
        readonly MaterialPropertyBlock _block = new MaterialPropertyBlock();
        readonly Vector4[] _lights = new Vector4[RoomSkin.MaxLights];
        readonly float[] _brighter = new float[RoomSkin.MaxLights];

        public RoomPicture(Vector2 size)
        {
            var shader = Shader.Find(ShaderName);
            if (shader == null)
            {
                Debug.LogWarning($"No {ShaderName} shader in this build; rooms stay painted. Run Starflare > Rebuild Project Setup.");
                return;
            }
            _material = new Material(shader) { name = ShaderName, hideFlags = HideFlags.HideAndDontSave };
            _commands = new CommandBuffer { name = "Painted Room" };
            _page = new RenderTexture(Mathf.RoundToInt(size.x * Sharpness), Mathf.RoundToInt(size.y * Sharpness), 0, RenderTextureFormat.ARGB32)
            {
                name = "Painted Room", hideFlags = HideFlags.HideAndDontSave, filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp,
            };
        }

        public Texture Texture => _page;

        /// <param name="stand">Where you're standing: across, up and in (<see cref="RoomMotion.At"/>).</param>
        /// <param name="brighter">How much brighter each of the room's lights is than painted.</param>
        /// <param name="fall">The rain or snow outside a room in layers (<see cref="RoomMotion.FallAt"/>).</param>
        public void Draw(RoomSkin room, Texture plate, Vector3 stand, Func<int, float> brighter, Fall fall = default)
        {
            if (_material == null) return;
            for (int i = 0; i < room.Lights.Length; i++)
            {
                _lights[i] = room.Lights[i];
                _brighter[i] = brighter(i);
            }
            _block.Clear();
            // y is down on the painting, and in a texture on everything but OpenGL.
            _block.SetVector(SizeId, new Vector4(room.Size.x, room.Size.y, SystemInfo.graphicsUVStartsAtTop ? 1 : -1, 0));
            _block.SetVector(VanishId, room.Vanish);
            // Up on the page is less y.
            _block.SetVector(StandId, new Vector4(stand.x, -stand.y, stand.z, StillAt));
            var window = room.Window;
            _block.SetTexture(PlateId, window != null ? window.Room : plate);
            _block.SetTexture(ViewId, window != null ? window.View : Texture2D.blackTexture);
            // No width: no window, or nothing that's only there in the wet.
            _block.SetVector(WindowId, window != null ? Corner(window.Where) : Vector4.zero);
            _block.SetVector(WetWhereId, window != null ? Corner(window.WetWhere) : Vector4.zero);
            _block.SetTexture(WetId, window?.Wet != null ? window.Wet : Texture2D.blackTexture);
            _block.SetTexture(LightId, window?.Light != null ? window.Light : Texture2D.blackTexture);
            _block.SetTexture(OpenId, window?.Open != null ? window.Open : Texture2D.whiteTexture);
            _block.SetVector(ExtrasId, new Vector4(window?.Light != null ? 1 : 0, window?.FallSize ?? 1, window?.Horizon ?? 0, 0));
            _block.SetVector(FallId, new Vector4((float)fall.Kind, fall.Amount, fall.Strength, fall.Slant));
            _block.SetVector(FallenId, new Vector4(fall.Fallen.x, fall.Fallen.y, fall.Fallen.z, fall.Drift));
            _block.SetTexture(BehindId, room.Behind);
            _block.SetTexture(LayersId, room.Layers);
            _block.SetVectorArray(LightsId, _lights);
            _block.SetFloatArray(BrighterId, _brighter);
            _block.SetInt(LightCountId, room.Lights.Length);

            _commands.Clear();
            _commands.SetRenderTarget(_page);
            _commands.ClearRenderTarget(false, true, Color.black);
            for (int layer = 0; layer < room.Meshes.Length; layer++)
            {
                _block.SetInt(LayerId, layer);
                _commands.DrawMesh(room.Meshes[layer], Matrix4x4.identity, _material, 0, 0, _block);
            }
            Graphics.ExecuteCommandBuffer(_commands);
        }

        static Vector4 Corner(Rect at) => new Vector4(at.x, at.y, at.width, at.height);

        public void Dispose()
        {
            if (_material == null) return;
            _commands.Release();
            _page.Release();
            foreach (var it in new Object[] { _page, _material })
            {
                if (Application.isPlaying) Object.Destroy(it);
                else Object.DestroyImmediate(it);
            }
        }
    }
}
