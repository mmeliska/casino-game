using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Starflare.Game;
using UnityEngine;

namespace Starflare.Tests
{
    /// <summary>
    /// Kasia in code, as a drawing and in 3D, and everyone else in 3D: every tag they have a painting for has a
    /// pose, the drawing gets from one to another without jumping and the 3D ones cut, a mouth follows its line, and for less
    /// motion they keep still.
    /// </summary>
    public class LiveFigureTests
    {
        static readonly string[] Tags = { "kasia_neutral", "kasia_joke", "kasia_stern", "kasia_asks" };

        static readonly string[] InThreeD =
        {
            "kasia", "dot", "juan", "jeff", "kristi", "gus", "mitch", "sam", "chris", "curtis", "jalen", "rosa", "ray", "pete",
            "doreen", "raffy", "maid_of_honor", "brides_brother", "trucker",
        };

        /// <summary>Both hands in pockets or behind a back.</summary>
        static readonly string[] NoHandsShow = { "gus_neutral", "jalen_neutral", "ray_hands_in_pockets", "pete_neutral", "pete_eyes_down", "trucker_neutral" };

        /// <summary>Rosa at her table, cut off at the waist: no scene stands her there, and the blackjack table has its own pictures.</summary>
        static readonly string[] OnlyPainted = { "rosa_table", "rosa_table_cards", "rosa_table_nod", "rosa_table_teaching" };

        static readonly string[] Everyones = InThreeD.SelectMany(who => FigureBuild.For(who).Tags).ToArray();

        static FigureBuild BuildOf(string tag) => FigureBuild.For(SceneLooks.CharacterOf(tag));

        LiveFigure _kasia;

        [SetUp]
        public void SetUp() => _kasia = new LiveFigure(KasiaFigure.Build, FigureStyle.Drawn);

        [TearDown]
        public void TearDown() => _kasia.Dispose();

        [Test]
        public void HerShadersAreFound()
        {
            Assert.That(Shader.Find(FigureTexture.ShaderName), Is.Not.Null);
            Assert.That(Shader.Find(ModelFigure.ShaderName), Is.Not.Null);
        }

        [Test]
        public void EveryPose_HasASkin_ThatFitsItsPainting([ValueSource(nameof(Everyones))] string tag)
        {
            var skin = FigureSkin.Load(BuildOf(tag), tag);
            Assert.That(skin, Is.Not.Null, "run tools/make_figure_3d.py");
            try
            {
                // Juan's come in two sizes; all of his skins are the everyday one's.
                var build = BuildOf(tag);
                var painting = Resources.Load<Sprite>("Poses/" + build.Tags[0]).rect.size;
                Assert.That(new Vector2(build.Width + build.Left * 2, build.Height), Is.EqualTo(painting), "the page has the painting in its middle");
                foreach (var picture in new[] { skin.BodyPicture, skin.ArmsPicture })
                    Assert.That(new Vector2(picture.width, picture.height), Is.EqualTo(painting), "the mesh is measured in the painting's own pixels");
                Assert.That(skin.Body.triangles.Length, Is.GreaterThan(1000));
                Assert.That(skin.Arms.triangles.Length, NoHandsShow.Contains(tag) ? Is.Zero : (NUnit.Framework.Constraints.IResolveConstraint)Is.GreaterThan(600));
                foreach (var mesh in new[] { skin.Body, skin.Arms })
                {
                    Assert.That(mesh.vertices.All(p => !float.IsNaN(p.x + p.y + p.z) && p.z >= -0.01f && p.z < 120), Is.True);
                }
            }
            finally
            {
                skin.Dispose();
            }
        }

        [Test]
        public void InASkinsOwnPose_NothingMoves([ValueSource(nameof(Everyones))] string tag)
        {
            // Which is what makes her the painting exactly when she's still.
            var skin = FigureSkin.Load(BuildOf(tag), tag);
            var bones = new FigureSkeleton(BuildOf(tag));
            var pose = BuildOf(tag).PoseFor(tag);
            var moves = new Matrix4x4[9];
            bones.Take(pose);
            ModelFigure.Bend(BuildOf(tag), skin, pose, bones, moves);
            foreach (var move in moves)
                for (int i = 0; i < 16; i++) Assert.That(move[i], Is.EqualTo(Matrix4x4.identity[i]).Within(0.01f));

            // And a turned head takes her nose with it, toward the viewer's right.
            pose[Part.Turn] += 0.5f;
            bones.Take(pose);
            ModelFigure.Bend(BuildOf(tag), skin, pose, bones, moves);
            var nose = new Vector3(214, 90, 70);
            Assert.That(moves[2].MultiplyPoint3x4(nose).x, Is.GreaterThan(nose.x + 5));
            skin.Dispose();
        }

        [Test]
        public void SheBreathes_AsDeepAsTheMotionSays([Values(0, 0.6f)] float depth)
        {
            using var figure = new LiveFigure(KasiaFigure.Build, FigureStyle.Drawn, new FigureMotion { BreathDepth = depth });
            float at = KasiaFigure.For("kasia_neutral")[Part.Breath], deepest = 0;
            for (int i = 0; i < 300; i++)
            {
                figure.Work(1 / 60f);
                deepest = Mathf.Max(deepest, Mathf.Abs(figure.Shown[Part.Breath] - at));
            }
            Assert.That(deepest, Is.EqualTo(depth).Within(0.01f));
        }

        [Test]
        public void In3D_AChangeOfPose_IsACut([ValueSource(nameof(InThreeD))] string who)
        {
            var build = FigureBuild.For(who);
            using var figure = new LiveFigure(build, FigureStyle.Model);
            var small = new[] { Part.ForeL, Part.ForeR, Part.UpperL, Part.UpperR, Part.HeadX, Part.Tilt };
            foreach (string tag in build.Tags.Skip(1).Append(build.Tags[0]))
            {
                for (int i = 0; i < 60; i++) figure.Work(1 / 60f);
                figure.MoveTo(tag);
                // From the very next frame she's in it, and only her small movements are left.
                for (int i = 0; i < 90; i++)
                {
                    figure.Work(1 / 60f);
                    foreach (var part in small)
                        Assert.That(figure.Shown[part], Is.EqualTo(build.PoseFor(tag)[part]).Within(10), $"{tag} {part}, frame {i}");
                    if (i < 10) Assert.That(figure.Shown[Part.EyeL], Is.EqualTo(build.PoseFor(tag)[Part.EyeL]).Within(0.01f), "no blink on the cut");
                }
            }
        }

        [Test]
        public void In3D_SheWearsThePosesOwnPainting()
        {
            var model = new ModelFigure(KasiaFigure.Build);
            foreach (string tag in Tags)
            {
                model.Draw(KasiaFigure.For(tag), tag);
                Assert.That(model.Wearing, Is.EqualTo(tag));
            }
            model.Dispose();
        }

        [Test]
        public void WhoeverIsntMadeInTheStyle_IsPainted()
        {
            var was = LiveFigures.Style;
            try
            {
                LiveFigures.Style = FigureStyle.Model;
                foreach (string who in InThreeD) Assert.That(LiveFigures.StyleFor(who), Is.EqualTo(FigureStyle.Model));
                Assert.That(LiveFigures.StyleFor("stella"), Is.EqualTo(FigureStyle.Painted));
                LiveFigures.Style = FigureStyle.Drawn;
                Assert.That(LiveFigures.StyleFor("kasia"), Is.EqualTo(FigureStyle.Drawn));
                Assert.That(LiveFigures.StyleFor("dot"), Is.EqualTo(FigureStyle.Painted));
            }
            finally
            {
                LiveFigures.Style = was;
            }
        }

        [Test]
        public void EveryPaintingOfThem_HasAPose([ValueSource(nameof(InThreeD))] string who)
        {
            var build = FigureBuild.For(who);
            var painted = Resources.LoadAll<Sprite>("Poses").Select(s => s.name).Where(n => SceneLooks.CharacterOf(n) == who).Except(OnlyPainted);
            Assert.That(painted, Is.EquivalentTo(build.Tags), "a new painted pose needs its numbers in their figure's For");
            for (int i = 1; i < build.Tags.Length; i++)
                Assert.That(build.PoseFor(build.Tags[i])[Part.ForeL], Is.Not.EqualTo(build.PoseFor(build.Tags[0])[Part.ForeL]), build.Tags[i] + " fell back to the everyday one");
        }

        [Test]
        public void EveryPainting_IsWithinReachOfItsShoulders([ValueSource(nameof(Everyones))] string tag)
        {
            // An arm read off wrong shows as one longer than anybody's.
            var pose = BuildOf(tag).PoseFor(tag);
            float tall = Mathf.Max(1, BuildOf(tag).Height / 1024);
            foreach (var part in new[] { Part.UpperLengthL, Part.UpperLengthR, Part.ForeLengthL, Part.ForeLengthR })
                Assert.That(pose[part], Is.InRange(20f, 200f * tall), part.ToString());
        }

        [Test]
        public void ReadOffAPainting_AnArmGoesWhereItWasPainted()
        {
            var bones = new FigureSkeleton(DotFigure.Build);
            // Leaning back with her shoulders level, which is the hardest of them.
            bones.Take(DotFigure.Story());
            Assert.That(Vector2.Distance(bones.Arm(true).Elbow, new Vector2(100, 290)), Is.LessThan(0.1f));
            Assert.That(Vector2.Distance(bones.Arm(true).Wrist, new Vector2(76, 217)), Is.LessThan(0.1f));
            Assert.That(Vector2.Distance(bones.Arm(false).Wrist, new Vector2(343, 208)), Is.LessThan(0.1f));
        }

        [Test]
        public void AHandOnTheHead_GoesWhereTheHeadDoes(
            [Values("chris_stuck", "curtis_puzzled", "doreen_tired", "pete_appraising", "trucker_short", "raffy_nervous_laugh")] string tag)
        {
            var build = BuildOf(tag);
            var skin = FigureSkin.Load(build, tag);
            var bones = new FigureSkeleton(build);
            var pose = build.PoseFor(tag);
            pose[Part.Tilt] += 5;
            pose[Part.Turn] += 0.1f;
            pose[Part.Sway] += 3;
            bones.Take(pose);
            var moves = new Matrix4x4[9];
            ModelFigure.Bend(build, skin, pose, bones, moves);
            var wrist = skin.Bones.Arm(true).Wrist;
            var hand = new Vector3(wrist.x, wrist.y, 50);
            var withHead = moves[2].MultiplyPoint3x4(hand);
            skin.Dispose();
            Assert.That(Vector3.Distance(withHead, hand), Is.GreaterThan(2), "the head moved");
            Assert.That(Vector3.Distance(moves[6].MultiplyPoint3x4(hand), withHead), Is.LessThan(0.01f), "the hand");
            Assert.That(Vector2.Distance(moves[5].MultiplyPoint3x4(hand), withHead), Is.LessThan(0.5f), "and the end of the forearm");
        }

        [Test]
        public void ALongSleeve_BendsWithTheForearm()
        {
            // Gus with his hand up: from the elbow to the cuff his jacket goes with the forearm, and above it with the upper arm.
            var skin = FigureSkin.Load(GusFigure.Build, "gus_old_days");
            try
            {
                Assert.That(At(new Vector2(40, 225)), Is.GreaterThan(0.9f), "the forearm of the sleeve");
                Assert.That(At(new Vector2(98, 185)), Is.LessThan(0.1f), "the upper arm of it");
                Assert.That(At(new Vector2(200, 300)), Is.LessThan(0.1f), "his front");
            }
            finally
            {
                skin.Dispose();
            }

            float At(Vector2 spot)
            {
                var weights = new List<Vector4>();
                skin.Body.GetUVs(3, weights);
                var spots = skin.Body.uv;
                int nearest = Enumerable.Range(0, spots.Length).OrderBy(i => (spots[i] - spot).sqrMagnitude).First();
                return weights[nearest].x;
            }
        }

        [Test]
        public void ClaspedHandsAndFoldedArms_StayTogether([Values("dot_neutral", "juan_flat", "kristi_neutral", "gus_eyes_down", "mitch_neutral", "rosa_neutral", "doreen_neutral")] string tag)
        {
            using var figure = new LiveFigure(BuildOf(tag), FigureStyle.Model);
            var bones = new FigureSkeleton(BuildOf(tag));
            bones.Take(BuildOf(tag).PoseFor(tag));
            var apart = bones.Arm(false).Wrist - bones.Arm(true).Wrist;
            figure.Enter(tag, false);
            for (int i = 0; i < 200; i++)
            {
                figure.Work(0.05f);
                bones.Take(figure.Shown);
                Assert.That(Vector2.Distance(bones.Arm(false).Wrist - bones.Arm(true).Wrist, apart), Is.LessThan(0.5f));
            }
        }

        [Test]
        public void EveryPaintedPose_HasADrawnOne()
        {
            var painted = Resources.LoadAll<Sprite>("Poses").Select(s => s.name).Where(n => SceneLooks.CharacterOf(n) == "kasia");
            Assert.That(painted, Is.EquivalentTo(Tags), "a new painted pose needs its numbers in KasiaFigure.For");
            var poses = Tags.Select(KasiaFigure.For).ToArray();
            for (int i = 1; i < poses.Length; i++)
                Assert.That(poses[i][Part.ForeL], Is.Not.EqualTo(poses[0][Part.ForeL]), Tags[i] + " fell back to neutral");
        }

        [Test]
        public void EveryPose_DrawsOnThePage([ValueSource(nameof(Tags))] string tag)
        {
            var mesh = new InkMesh();
            new KasiaDrawing().Draw(mesh, KasiaFigure.For(tag));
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
            Assert.That(_kasia.Shown[Part.ForeL], Is.EqualTo(KasiaFigure.Stern()[Part.ForeL]).Within(0.01f));
        }

        [Test]
        public void HerFace_ChangesBeforeHerBody()
        {
            _kasia.Enter("kasia_neutral", false);
            _kasia.MoveTo("kasia_stern");
            Run(0.2f);
            Assert.That(Share(Part.Smile), Is.GreaterThan(Share(Part.ForeL) + 0.2f));
        }

        float Share(Part part) => Mathf.InverseLerp(KasiaFigure.Neutral()[part], KasiaFigure.Stern()[part], _kasia.Shown[part]);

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
            Assert.That(LiveFigure.MouthFor('m').open, Is.EqualTo(0));
            Assert.That(LiveFigure.MouthFor('A').open, Is.EqualTo(1));
            Assert.That(LiveFigure.MouthFor('.').open, Is.EqualTo(0));
            Assert.That(LiveFigure.MouthFor('w').wide, Is.LessThan(LiveFigure.MouthFor('e').wide));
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
            Assert.That(KasiaFigure.Neutral()[Part.EyeL], Is.GreaterThan(0.5f));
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
                    if (part != Part.Count) Assert.That(_kasia.Shown[part], Is.EqualTo(KasiaFigure.Stern()[part]).Within(0.001f), part.ToString());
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
