using System;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace Starflare.Game
{
    /// <summary>
    /// Draws a <see cref="RoomSkin"/> into a texture the shape of the plate: the room, with what's
    /// outside its window, what's on its televisions, then whoever's in, back to front.
    /// </summary>
    public sealed class RoomPicture : IDisposable
    {
        public const string ShaderName = "Starflare/Painted Room";

        /// <summary>The texture's pixels for each of the painting's: over 1, so drawing it twice doesn't soften it.</summary>
        const float Sharpness = 1.5f;

        static readonly int
            SizeId = Shader.PropertyToID("_RoomSize"), PlateId = Shader.PropertyToID("_MainTex"), PieceId = Shader.PropertyToID("_Piece"), LightsId = Shader.PropertyToID("_Lights"), BrighterId = Shader.PropertyToID("_Brighter"),
            LightCountId = Shader.PropertyToID("_LightCount"), ViewId = Shader.PropertyToID("_View"), WindowId = Shader.PropertyToID("_Window"),
            FallId = Shader.PropertyToID("_Fall"), FallenId = Shader.PropertyToID("_Fallen"), OpenId = Shader.PropertyToID("_Open"),
            LightId = Shader.PropertyToID("_Light"), WetId = Shader.PropertyToID("_Wet"), WetWhereId = Shader.PropertyToID("_WetWhere"),
            ExtrasId = Shader.PropertyToID("_Extras"),
            ShotId = Shader.PropertyToID("_Shot"), ShotLightId = Shader.PropertyToID("_ShotLight"), ScreenTopId = Shader.PropertyToID("_ScreenTop"), ScreenBottomId = Shader.PropertyToID("_ScreenBottom");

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

        /// <param name="brighter">How much brighter each of the room's lights is than painted.</param>
        /// <param name="fall">The rain or snow outside a room in layers (<see cref="RoomMotion.FallAt"/>).</param>
        /// <param name="shot">What's on each of its televisions (<see cref="RoomMotion.ShotAt"/>); as painted without it.</param>
        public void Draw(RoomSkin room, Texture plate, Func<int, float> brighter, Fall fall = default, Func<int, Shot> shot = null)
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
            _block.SetVectorArray(LightsId, _lights);
            _block.SetFloatArray(BrighterId, _brighter);
            _block.SetInt(LightCountId, room.Lights.Length);

            _commands.Clear();
            _commands.SetRenderTarget(_page);
            _commands.ClearRenderTarget(false, true, Color.black);
            // No width: it's the room.
            _block.SetVector(PieceId, Vector4.zero);
            _commands.DrawMesh(room.Sheet, Matrix4x4.identity, _material, 0, 0, _block);
            if (shot != null)
            {
                for (int i = 0; i < room.Screens.Count; i++)
                {
                    var (corners, sheet) = room.Screens[i];
                    var on = shot(i);
                    // In w: it's a television.
                    _block.SetVector(ShotId, new Vector4(on.Middle.x, on.Middle.y, on.Zoom, 1));
                    _block.SetVector(ShotLightId, on.Light);
                    _block.SetVector(ScreenTopId, new Vector4(corners[0].x, corners[0].y, corners[1].x, corners[1].y));
                    _block.SetVector(ScreenBottomId, new Vector4(corners[3].x, corners[3].y, corners[2].x, corners[2].y));
                    _commands.DrawMesh(sheet, Matrix4x4.identity, _material, 0, 0, _block);
                }
                _block.SetVector(ShotId, Vector4.zero);
            }
            if (room.Crowd != null)
            {
                foreach (var group in room.Crowd.Groups)
                {
                    _block.SetTexture(PlateId, group.Picture);
                    _block.SetVector(PieceId, Corner(group.Where));
                    _commands.DrawMesh(group.Sheet, Matrix4x4.identity, _material, 0, 0, _block);
                }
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
