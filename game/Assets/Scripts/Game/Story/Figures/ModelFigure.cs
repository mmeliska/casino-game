using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Starflare.Game
{
    /// <summary>
    /// A character as a 3D model wearing her own paintings (Mike, 2026-12-22: the drawn Kasia looked
    /// too much like a cartoon). Each painted pose is a skin on a relief of her (<see cref="FigureSkin"/>).
    /// Held still in a pose she's that painting to the pixel; from there her body turns, her head
    /// and arms move on their joints and the light moves over her as she does. Another pose is
    /// another skin, put on between one frame and the next: two paintings are too different to turn
    /// one into the other, and trying showed (Mike, 2026-12-22).
    ///
    /// She's only made of what the paintings show, so she turns about as far as a person shifting
    /// on their feet, not right round.
    /// </summary>
    public sealed class ModelFigure : IFigureLook
    {
        public const string ShaderName = "Starflare/Skinned Figure";

        /// <summary>Texture pixels to one of the painting's, for a sharp edge; fewer for a painting so tall the texture would be more than a phone's screen can show.</summary>
        const float PixelsPerUnit = 2, MostPixels = 2200;
        const int Samples = 4;

        /// <summary>To tune by eye: how far a full turn of the head is, in degrees; how much of it the body makes; how far a full nod is.</summary>
        const float HeadTurn = 24, BodyTurn = 9, HeadNod = 14;

        /// <summary>How much of the body's own turn the head follows: under 1, she keeps looking at you.</summary>
        const float HeadFollows = 0.35f;

        /// <summary>How far in front of the page a hand on the head is, for where a turn of the head takes it.</summary>
        const float HandStandsOut = 50;

        /// <summary>How far an open mouth (1) opens, and how much of that the jaw drops, in the painting's pixels.</summary>
        const float MouthOpens = 12, JawDrops = 0.3f;

        /// <summary>The painted light: from above and to the left, in front of her. How strongly turning to or from it shows.</summary>
        static readonly Vector3 LightFrom = new Vector3(-0.5f, -0.5f, 0.7f);
        const float LightShows = 0.95f;

        static readonly int
            MapId = Shader.PropertyToID("_FigureMap"), SeenFromId = Shader.PropertyToID("_Eye"), BonesId = Shader.PropertyToID("_Bones"),
            TurnId = Shader.PropertyToID("_Turn"), LooseId = Shader.PropertyToID("_Loose"), LightId = Shader.PropertyToID("_LightFrom"),
            EyeLId = Shader.PropertyToID("_EyeL"), EyeRId = Shader.PropertyToID("_EyeR"), LidsId = Shader.PropertyToID("_Lids"),
            ShutId = Shader.PropertyToID("_Shut"), BrowsId = Shader.PropertyToID("_Brows"), LipsId = Shader.PropertyToID("_Lips"),
            TalkId = Shader.PropertyToID("_Talk"), PictureId = Shader.PropertyToID("_MainTex"),
            ShrugsId = Shader.PropertyToID("_Shrugs"), HeightsId = Shader.PropertyToID("_Heights"), NeckId = Shader.PropertyToID("_Neck"),
            DrawnId = Shader.PropertyToID("_Drawn");

        readonly Dictionary<string, FigureSkin> _skins = new Dictionary<string, FigureSkin>();
        readonly FigureBuild _build;
        readonly FigureSkeleton _bones;
        readonly Matrix4x4[] _matrices = new Matrix4x4[9];
        readonly Material _material;
        readonly MaterialPropertyBlock _block = new MaterialPropertyBlock();
        readonly CommandBuffer _commands;
        readonly RenderTexture _page;
        readonly Vector4 _map;

        FigureSkin _skin;

        public ModelFigure(FigureBuild build)
        {
            _build = build;
            _bones = new FigureSkeleton(build);
            foreach (string tag in build.Tags)
            {
                var skin = FigureSkin.Load(build, tag);
                if (skin != null) _skins[tag] = skin;
            }
            var shader = Shader.Find(ShaderName);
            if (shader == null)
            {
                Debug.LogWarning($"No {ShaderName} shader in this build; 3D figures don't show. Run Starflare > Rebuild Project Setup.");
                return;
            }
            _material = new Material(shader) { name = ShaderName, hideFlags = HideFlags.HideAndDontSave };
            _commands = new CommandBuffer { name = "3D Figure" };
            float width = build.Width, height = build.Height, sharp = Mathf.Min(PixelsPerUnit, MostPixels / height);
            _page = new RenderTexture(Mathf.RoundToInt(width * sharp), Mathf.RoundToInt(height * sharp), 0, RenderTextureFormat.ARGB32)
            {
                name = "3D Figure", hideFlags = HideFlags.HideAndDontSave, filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp,
            };
            // As in FigureTexture: y is down on the page, and in a texture on everything but OpenGL.
            float down = SystemInfo.graphicsUVStartsAtTop ? 1 : -1;
            _map = new Vector4(2 / width, 2 / height * down, -1 - 2 * build.Left / width, -down);
        }

        public Texture Texture => _page;

        /// <summary>The painting she's wearing.</summary>
        public string Wearing => _skin?.Tag;

        public void Draw(FigurePose shown, string tag)
        {
            if (!_skins.TryGetValue(tag, out _skin) && !_skins.TryGetValue(_build.Tags[0], out _skin)) return;
            if (_material == null) return;

            _bones.Take(shown);
            _commands.Clear();
            Render(_skin, shown);
            _commands.SetRenderTarget(_page);
            _commands.SetGlobalTexture(DrawnId, DrawnId);
            _commands.DrawProcedural(Matrix4x4.identity, _material, 2, MeshTopology.Triangles, 3);
            _commands.ReleaseTemporaryRT(DrawnId);
            Graphics.ExecuteCommandBuffer(_commands);
        }

        public void Dispose()
        {
            foreach (var skin in _skins.Values) skin.Dispose();
            if (_material == null) return;
            _commands.Release();
            _page.Release();
            foreach (var it in new Object[] { _page, _material })
            {
                if (Application.isPlaying) Object.Destroy(it);
                else Object.DestroyImmediate(it);
            }
        }

        /// <summary>Draws her in a skin, bent from how it was painted to how she's standing.</summary>
        void Render(FigureSkin skin, FigurePose shown)
        {
            var own = skin.Pose;
            Bend(_build, skin, shown, _bones, _matrices);

            _commands.GetTemporaryRT(DrawnId, _page.width, _page.height, 24, FilterMode.Bilinear, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Default, Samples);
            _commands.SetRenderTarget(DrawnId);
            _commands.ClearRenderTarget(true, true, Color.clear);

            float Moved(Part part) => shown[part] - own[part];
            var turn = new Vector4((Moved(Part.Yaw) + Moved(Part.Turn) * BodyTurn) * Mathf.Deg2Rad, HeadFollows, _build.Waist.x + shown[Part.Sway], 0);
            float open = skin.Lips.z > 0 ? Mathf.Max(0, Moved(Part.MouthOpen)) * MouthOpens : 0;
            float wide = Mathf.Clamp(shown[Part.MouthWide] / own[Part.MouthWide], 0.7f, 1.2f);

            _block.Clear();
            _block.SetVector(MapId, _map);
            _block.SetVector(SeenFromId, _build.SeenFrom);
            _block.SetVector(ShrugsId, new Vector4(_build.NeckL, _build.ShrugsL, _build.NeckR, _build.ShrugsR));
            _block.SetVector(HeightsId, new Vector4(_build.ShoulderTop, _build.ShoulderEnd, _build.TurnsFrom, _build.TurnsTo));
            _block.SetVector(NeckId, new Vector4(_build.NeckBase.x, skin.ShowsTeeth ? 0 : 1, 0, 0));
            _block.SetVector(LooseId, new Vector4(Moved(Part.BraidSwing) + Moved(Part.BraidTip) * 0.5f, Moved(Part.TowelSwing), Moved(Part.ShrugL), Moved(Part.ShrugR)));
            var light = LightFrom.normalized;
            _block.SetVector(LightId, new Vector4(light.x, light.y, light.z, LightShows));
            _block.SetVector(EyeLId, skin.EyeL);
            _block.SetVector(EyeRId, skin.EyeR);
            _block.SetVector(LidsId, skin.Lids);
            _block.SetVector(ShutId, new Vector4(Shut(Part.EyeL), Shut(Part.EyeR), Brow(Part.BrowInL), Brow(Part.BrowInR)));
            _block.SetVector(BrowsId, skin.Brows);
            _block.SetVector(LipsId, skin.Lips);
            _block.SetVector(TalkId, new Vector4(skin.LipSag, open, wide, (skin.Lips.z > 0 ? open : Moved(Part.MouthOpen) * MouthOpens) * JawDrops));

            float Shut(Part eye) => own[eye] < 0.3f ? 0 : Mathf.Clamp01(1 - shown[eye] / own[eye]);
            float Brow(Part inner) => Mathf.Clamp((Moved(inner) + Moved(inner + 1)) / 2, -3, 3);

            for (int pass = 0; pass < 2; pass++)
            {
                turn.w = 0;
                _block.SetVector(TurnId, turn);
                _block.SetMatrixArray(BonesId, _matrices);
                _block.SetTexture(PictureId, skin.BodyPicture);
                _commands.DrawMesh(skin.Body, Matrix4x4.identity, _material, 0, pass, _block);
                // With both hands in pockets or behind a back there's nothing in front.
                if (skin.Arms.vertexCount == 0) continue;
                // Her forearms are always in front: what a painting shows behind something was cut away.
                turn.w = 0.4f;
                _block.SetVector(TurnId, turn);
                _block.SetTexture(PictureId, skin.ArmsPicture);
                _commands.DrawMesh(skin.Arms, Matrix4x4.identity, _material, 0, pass, _block);
            }
        }

        /// <summary>
        /// How each part of a skin moves from where it was painted to where she is now: hips, chest,
        /// head, sleeves, then each forearm and hand. All of them stay put when she's in the skin's own pose.
        /// </summary>
        public static void Bend(FigureBuild build, FigureSkin skin, FigurePose shown, FigureSkeleton bones, Matrix4x4[] into)
        {
            var own = skin.Pose;
            into[0] = Matrix4x4.Translate(new Vector3(shown[Part.Sway] - own[Part.Sway], shown[Part.Drop] - own[Part.Drop], 0));
            into[1] = Chest(build, shown) * Chest(build, own).inverse;
            into[2] = Head(build, shown, bones) * Head(build, own, skin.Bones).inverse;
            for (int side = 0; side < 2; side++)
            {
                Limb now = bones.Arm(side == 0), was = skin.Bones.Arm(side == 0);
                bool onHead = side == 0 && own.LeftHandOnHead;
                if (onHead) now.Wrist = (Vector2)into[2].MultiplyPoint3x4(new Vector3(was.Wrist.x, was.Wrist.y, HandStandsOut)) + Swung(shown) - Swung(own);
                into[3 + side] = Along(was.Shoulder, was.Elbow, now.Shoulder, now.Elbow);
                into[5 + side * 2] = Along(was.Elbow, was.Wrist, now.Elbow, now.Wrist);
                into[6 + side * 2] = onHead
                    ? Matrix4x4.Translate(Swung(shown) - Swung(own)) * into[2]
                    : Matrix4x4.Translate(now.Wrist) * Roll(now.HandAngle - was.HandAngle) * Matrix4x4.Translate(-was.Wrist);
            }
        }

        /// <summary>The left forearm by its own angle and length, so a hand on the head can still rub it.</summary>
        static Vector2 Swung(FigurePose p) => p[Part.ForeLengthL] * InkMesh.Unit(p[Part.ForeL]);

        static Matrix4x4 Roll(float degrees) => Matrix4x4.Rotate(Quaternion.AngleAxis(degrees, Vector3.forward));

        static Matrix4x4 Chest(FigureBuild build, FigurePose p)
        {
            Vector3 waist = build.Waist, middle = new Vector3(build.Middle, 0, 0);
            float breath = p[Part.Breath];
            return Matrix4x4.Translate(waist + new Vector3(p[Part.Sway], p[Part.Drop], 0)) * Roll(p[Part.Lean])
                * Matrix4x4.Translate(-waist + new Vector3(0, -2.2f * breath, 0))
                * Matrix4x4.Translate(middle) * Matrix4x4.Scale(new Vector3(1 + 0.012f * breath, 1, 1 + 0.05f * breath)) * Matrix4x4.Translate(-middle);
        }

        static Matrix4x4 Head(FigureBuild build, FigurePose p, FigureSkeleton bones)
        {
            // y is down and z comes toward you, so a turn to the right and a look up are both positive.
            var turned = Quaternion.AngleAxis(FigureSkeleton.HeadAngle(p), Vector3.forward)
                * Quaternion.AngleAxis(p[Part.Turn] * HeadTurn, Vector3.up)
                * Quaternion.AngleAxis(-p[Part.Nod] * HeadNod, Vector3.right);
            return Matrix4x4.TRS(bones.Neck, turned, Vector3.one) * Matrix4x4.Translate(-(Vector3)build.NeckBase);
        }

        /// <summary>Carries one length of an arm to where it is now, longer or shorter as it points at you less or more.</summary>
        static Matrix4x4 Along(Vector2 from, Vector2 to, Vector2 nowFrom, Vector2 nowTo)
        {
            Vector2 was = to - from, now = nowTo - nowFrom;
            float longer = Mathf.Clamp(now.magnitude / Mathf.Max(1, was.magnitude), 0.6f, 1.6f);
            return Matrix4x4.Translate(nowFrom) * Roll(Mathf.Atan2(now.y, now.x) * Mathf.Rad2Deg)
                * Matrix4x4.Scale(new Vector3(longer, 1, 1))
                * Roll(-Mathf.Atan2(was.y, was.x) * Mathf.Rad2Deg) * Matrix4x4.Translate(-from);
        }
    }
}
