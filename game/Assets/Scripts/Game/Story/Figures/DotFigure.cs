using UnityEngine;

namespace Starflare.Game
{
    /// <summary>
    /// Dot's measurements, read off her paintings, and the five poses they show. Her poses are given
    /// by where the paintings have her elbows and wrists.
    /// </summary>
    public static class DotFigure
    {
        public static readonly FigureBuild Build = new FigureBuild
        {
            Who = StoryContract.People.Dot,
            Tags = new[] { "dot_neutral", "dot_story", "dot_warning", "dot_two_ten", "dot_doorway" },
            PoseFor = For,
            Left = -41, Width = 480, Height = 791,
            NeckBase = new Vector2(208, 152), Waist = new Vector2(209, 345),
            ShoulderL = new Vector2(112, 188), ShoulderR = new Vector2(302, 188),
            Middle = 209, NeckL = 180, NeckR = 238, ShrugsL = 125, ShrugsR = 290,
            Chin = 132, Collar = 164, ShoulderTop = 170, ShoulderEnd = 265, ChestEnd = 190, WaistEnd = 360,
            HipsEnd = 385, FeetFrom = 700, TurnsFrom = 360, TurnsTo = 710,
            SeenFrom = new Vector3(205, 300, 1700),
        };

        public static FigurePose For(string tag)
        {
            switch (tag)
            {
                case "dot_story": return Story();
                case "dot_warning": return Warning();
                case "dot_two_ten": return TwoTen();
                case "dot_doorway": return Doorway();
                default: return Neutral();
            }
        }

        /// <summary>Hands clasped in front of her, a big smile for whoever's at the desk.</summary>
        public static FigurePose Neutral()
        {
            var p = Stand(sway: 0, lean: 0, tilt: -8, turn: 0.1f, nod: 0);
            p.Face(brows: (1, 1, 1, 1), eyes: 0.7f, squint: 0.3f, look: Vector2.zero);
            p.Mouth(1, 1, 0);
            // Clasped, so both hands go with her hips and neither slides on the other.
            Reach(p, true, new Vector2(100, 303), new Vector2(172, 303), 1);
            Reach(p, false, new Vector2(311, 304), new Vector2(240, 304), 1);
            return p;
        }

        /// <summary>Head back laughing at her own story, both hands up.</summary>
        public static FigurePose Story()
        {
            var p = Stand(sway: 22, lean: -10, tilt: -8, turn: 0.6f, nod: -0.8f);
            p.Does = Gesture.Laugh;
            p[Part.HeadY] = -3;
            p[Part.ShrugL] = 20;
            p[Part.ShrugR] = -14;
            p.Face(brows: (3, 3, 3, 3), eyes: 0.4f, squint: 1, look: Vector2.zero);
            p[Part.EyeR] = 0.1f;
            p.Mouth(1.1f, 1.2f, 0.8f);
            Reach(p, true, new Vector2(100, 290), new Vector2(76, 217), 0);
            Reach(p, false, new Vector2(318, 282), new Vector2(343, 208), 0);
            return p;
        }

        /// <summary>A palm up: not that, not here.</summary>
        public static FigurePose Warning()
        {
            var p = Stand(sway: 5, lean: 0, tilt: -12, turn: 0.55f, nod: 0.2f);
            p.Does = Gesture.Halt;
            p[Part.HeadX] = 2;
            p[Part.HeadY] = 6;
            p.Face(brows: (3, 1, 3, 1), eyes: 0.9f, squint: 0.1f, look: Vector2.zero);
            p.Mouth(0.95f, -0.3f, 0);
            Reach(p, true, new Vector2(92, 298), new Vector2(138, 277), 0);
            Reach(p, false, new Vector2(302, 310), new Vector2(312, 392), 0);
            return p;
        }

        /// <summary>Straight at you, arms at her sides.</summary>
        public static FigurePose TwoTen()
        {
            var p = Stand(sway: -4, lean: 0, tilt: 0, turn: 0, nod: 0);
            p[Part.HeadX] = -4;
            p.Face(brows: (-1, -1, -1, -1), eyes: 0.75f, squint: 0.2f, look: Vector2.zero);
            p.Mouth(0.9f, -0.6f, 0);
            Reach(p, true, new Vector2(104, 308), new Vector2(95, 392), 0);
            Reach(p, false, new Vector2(291, 308), new Vector2(302, 392), 0);
            return p;
        }

        /// <summary>Arms folded, chin up, looking past you.</summary>
        public static FigurePose Doorway()
        {
            var p = Stand(sway: 22, lean: -10, tilt: 1, turn: 0.7f, nod: -0.8f);
            p[Part.HeadY] = -3;
            p[Part.ShrugL] = 16;
            p[Part.ShrugR] = -14;
            p.Face(brows: (1, 1, 1, 1), eyes: 0.8f, squint: 0.2f, look: Vector2.zero);
            p.Mouth(0.9f, -0.5f, 0);
            Reach(p, true, new Vector2(172, 268), new Vector2(265, 235), 0);
            Reach(p, false, new Vector2(312, 268), new Vector2(200, 226), 0);
            return p;
        }

        static FigurePose Stand(float sway, float lean, float tilt, float turn, float nod) => new FigurePose
        {
            [Part.Sway] = sway, [Part.Lean] = lean, [Part.Tilt] = tilt, [Part.Turn] = turn, [Part.Nod] = nod,
        };

        static void Reach(FigurePose pose, bool left, Vector2 elbow, Vector2 wrist, float plant) =>
            new FigureSkeleton(Build).Reach(pose, left, elbow, wrist, plant);
    }
}
