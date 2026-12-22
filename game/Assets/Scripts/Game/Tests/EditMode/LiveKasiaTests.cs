using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Starflare.Game;
using UnityEngine;

namespace Starflare.Tests
{
    /// <summary>
    /// Kasia in code, as a drawing and in 3D: every tag she has a painting for has a pose, she gets from one to
    /// another without jumping, her mouth follows her line, and for less motion she keeps still.
    /// </summary>
    public class LiveKasiaTests
    {
        static readonly string[] Tags = { "kasia_neutral", "kasia_joke", "kasia_stern", "kasia_asks" };

        LiveKasia _kasia;

        [SetUp]
        public void SetUp() => _kasia = new LiveKasia(FigureStyle.Drawn);

        [TearDown]
        public void TearDown() => _kasia.Dispose();

        [Test]
        public void HerShadersAreFound()
        {
            Assert.That(Shader.Find(FigureTexture.ShaderName), Is.Not.Null);
            Assert.That(Shader.Find(ModelKasia.ShaderName), Is.Not.Null);
        }

        [Test]
        public void EveryPose_HasASkin_ThatFitsItsPainting([ValueSource(nameof(Tags))] string tag)
        {
            var skin = KasiaSkin.Load(tag);
            Assert.That(skin, Is.Not.Null, "run tools/make_kasia_3d.py");
            try
            {
                var painting = Resources.Load<Sprite>("Poses/" + tag).rect.size;
                foreach (var picture in new[] { skin.BodyPicture, skin.ArmsPicture })
                    Assert.That(new Vector2(picture.width, picture.height), Is.EqualTo(painting), "the mesh is measured in the painting's own pixels");
                foreach (var mesh in new[] { skin.Body, skin.Arms })
                {
                    Assert.That(mesh.triangles.Length, Is.GreaterThan(1000));
                    Assert.That(mesh.vertices.All(p => !float.IsNaN(p.x + p.y + p.z) && p.z >= -0.01f && p.z < 120), Is.True);
                }
            }
            finally
            {
                skin.Dispose();
            }
        }

        [Test]
        public void InASkinsOwnPose_NothingMoves([ValueSource(nameof(Tags))] string tag)
        {
            // Which is what makes her the painting exactly when she's still.
            var skin = KasiaSkin.Load(tag);
            var bones = new KasiaSkeleton();
            var pose = KasiaPose.For(tag);
            var moves = new Matrix4x4[9];
            bones.Take(pose);
            ModelKasia.Bend(skin, pose, bones, moves);
            foreach (var move in moves)
                for (int i = 0; i < 16; i++) Assert.That(move[i], Is.EqualTo(Matrix4x4.identity[i]).Within(0.01f));

            // And a turned head takes her nose with it, toward the viewer's right.
            pose[Part.Turn] += 0.5f;
            bones.Take(pose);
            ModelKasia.Bend(skin, pose, bones, moves);
            var nose = new Vector3(214, 90, 70);
            Assert.That(moves[2].MultiplyPoint3x4(nose).x, Is.GreaterThan(nose.x + 5));
            skin.Dispose();
        }

        [Test]
        public void In3D_SheChangesPainting_PartWayThroughTheMove()
        {
            var model = new ModelKasia();
            var from = KasiaPose.For("kasia_neutral");
            model.Draw(from, "kasia_neutral", 1);
            Assert.That(model.Wearing, Is.EqualTo("kasia_neutral"));
            model.Draw(from, "kasia_stern", 0);
            Assert.That(model.Wearing, Is.EqualTo("kasia_neutral"), "the old one carries her off");
            model.Draw(from, "kasia_joke", 0);
            Assert.That(model.Wearing, Is.EqualTo("kasia_neutral"), "a change of mind before it shows");
            model.Draw(KasiaPose.For("kasia_joke"), "kasia_joke", 0.8f);
            Assert.That(model.Wearing, Is.EqualTo("kasia_joke"));
            model.Draw(KasiaPose.For("kasia_joke"), "kasia_asks", 0);
            Assert.That(model.Wearing, Is.EqualTo("kasia_joke"));
            model.Dispose();
        }

        [Test]
        public void OnlyKasiaMoves() => Assert.That(LiveFigures.StyleFor("dot"), Is.EqualTo(FigureStyle.Painted));

        [Test]
        public void EveryPaintedPose_HasADrawnOne()
        {
            var painted = Resources.LoadAll<Sprite>("Poses").Select(s => s.name).Where(n => SceneLooks.CharacterOf(n) == "kasia");
            Assert.That(painted, Is.EquivalentTo(Tags), "a new painted pose needs its numbers in KasiaPose.For");
            var poses = Tags.Select(KasiaPose.For).ToArray();
            for (int i = 1; i < poses.Length; i++)
                Assert.That(poses[i][Part.ForeL], Is.Not.EqualTo(poses[0][Part.ForeL]), Tags[i] + " fell back to neutral");
        }

        [Test]
        public void EveryPose_DrawsOnThePage([ValueSource(nameof(Tags))] string tag)
        {
            var mesh = new InkMesh();
            new KasiaDrawing().Draw(mesh, KasiaPose.For(tag));
            var built = new Mesh();
            mesh.CopyTo(built);
            var points = built.vertices;
            Object.DestroyImmediate(built);

            Assert.That(points.Length, Is.GreaterThan(1000));
            Assert.That(points.All(p => !float.IsNaN(p.x) && !float.IsNaN(p.y)), Is.True);
            Assert.That(points.Min(p => p.x), Is.GreaterThan(KasiaDrawing.LeftEdge), "cut off at the left");
            Assert.That(points.Max(p => p.x), Is.LessThan(KasiaDrawing.LeftEdge + KasiaDrawing.Width), "cut off at the right");
            Assert.That(points.Min(p => p.y), Is.GreaterThan(0), "cut off at the top");
            Assert.That(mesh.Parts, Is.LessThan(1000), "more parts than there are depths to tell them apart");
        }

        [Test]
        public void AChangeOfPose_StartsWhereSheWas_AndArrives()
        {
            _kasia.Enter("kasia_neutral", false);
            _kasia.Work(0.5f);
            float was = _kasia.Shown[Part.ForeL];
            _kasia.MoveTo("kasia_joke");
            _kasia.Work(0.001f);
            Assert.That(_kasia.Shown[Part.ForeL], Is.EqualTo(was).Within(1f), "no jump");

            // Turned round half way there, she goes on from half way.
            Run(0.25f);
            float half = _kasia.Shown[Part.ForeL];
            Assert.That(half, Is.InRange(-70f, 55f));
            _kasia.MoveTo("kasia_stern");
            _kasia.Work(0.001f);
            Assert.That(_kasia.Shown[Part.ForeL], Is.EqualTo(half).Within(6f), "no jump half way");

            Run(1);
            Assert.That(_kasia.Shown[Part.ForeL], Is.EqualTo(KasiaPose.Stern()[Part.ForeL]).Within(0.01f));
        }

        [Test]
        public void HerFace_ChangesBeforeHerBody()
        {
            _kasia.Enter("kasia_neutral", false);
            _kasia.MoveTo("kasia_stern");
            Run(0.2f);
            Assert.That(Share(Part.Smile), Is.GreaterThan(Share(Part.ForeL) + 0.2f));
        }

        float Share(Part part) => Mathf.InverseLerp(KasiaPose.Neutral()[part], KasiaPose.Stern()[part], _kasia.Shown[part]);

        [Test]
        public void HerMouth_MovesToHerLine_AndStops()
        {
            _kasia.Enter("kasia_neutral", false);
            _kasia.Say("Your tab's in the book.");
            var open = new List<float>();
            for (int i = 0; i < 40; i++)
            {
                _kasia.Work(1 / 30f);
                open.Add(_kasia.Shown[Part.MouthOpen]);
            }
            Assert.That(open.Max(), Is.GreaterThan(0.2f));
            Run(1);
            Assert.That(_kasia.Talking, Is.False);
            Assert.That(_kasia.Shown[Part.MouthOpen], Is.EqualTo(0).Within(0.01f));

            _kasia.Say("Your tab's in the book.");
            Run(0.3f);
            _kasia.Say("");
            Assert.That(_kasia.Talking, Is.False, "somebody else's line");
        }

        [Test]
        public void Lips_MeetOnAnM_AndOpenOnAnA()
        {
            Assert.That(LiveKasia.MouthFor('m').open, Is.EqualTo(0));
            Assert.That(LiveKasia.MouthFor('A').open, Is.EqualTo(1));
            Assert.That(LiveKasia.MouthFor('.').open, Is.EqualTo(0));
            Assert.That(LiveKasia.MouthFor('w').wide, Is.LessThan(LiveKasia.MouthFor('e').wide));
        }

        [Test]
        public void SheBlinks()
        {
            _kasia.Enter("kasia_neutral", false);
            float least = 1;
            for (int i = 0; i < 60 * 6; i++)
            {
                _kasia.Work(1 / 60f);
                least = Mathf.Min(least, _kasia.Shown[Part.EyeL]);
            }
            Assert.That(least, Is.LessThan(0.1f), "at least once in six seconds");
            Assert.That(KasiaPose.Neutral()[Part.EyeL], Is.GreaterThan(0.5f));
        }

        [Test]
        public void ForLessMotion_SheHoldsThePose()
        {
            _kasia.Enter("kasia_neutral", true);
            _kasia.MoveTo("kasia_stern");
            _kasia.Say("The book never forgets.");
            for (int i = 0; i < 20; i++)
            {
                _kasia.Work(0.1f);
                foreach (Part part in System.Enum.GetValues(typeof(Part)))
                    if (part != Part.Count) Assert.That(_kasia.Shown[part], Is.EqualTo(KasiaPose.Stern()[part]).Within(0.001f), part.ToString());
            }
        }

        [Test]
        public void AShape_IsFilledExactly()
        {
            // An L: a fan from any one corner would spill outside it.
            var path = InkPath.Shape("0,0! 30,0! 30,10! 10,10! 10,30! 0,30!");
            float filled = 0;
            for (int i = 0; i < path.Triangles.Length; i += 3)
            {
                Vector2 a = path.Points[path.Triangles[i]], b = path.Points[path.Triangles[i + 1]], c = path.Points[path.Triangles[i + 2]];
                filled += Mathf.Abs((b.x - a.x) * (c.y - a.y) - (b.y - a.y) * (c.x - a.x)) / 2;
            }
            Assert.That(filled, Is.EqualTo(500).Within(0.1f));
        }

        void Run(float seconds)
        {
            for (float t = 0; t < seconds; t += 1 / 60f) _kasia.Work(1 / 60f);
        }
    }
}
