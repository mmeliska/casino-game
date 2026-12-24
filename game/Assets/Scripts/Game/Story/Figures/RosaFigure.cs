using UnityEngine;

namespace Starflare.Game
{
    /// <summary>
    /// Rosa's measurements, read off her paintings, and the four poses a scene uses. Her pictures at the table stay paintings: she's cut off at the waist in them.
    /// </summary>
    public static class RosaFigure
    {
        public static readonly FigureBuild Build = new FigureBuild
        {
            Who = StoryContract.People.Rosa,
            Tags = new[] { "rosa_neutral", "rosa_eyes_down", "rosa_one_finger", "rosa_teaching" },
            PoseFor = For,
            Left = -45, Width = 424, Height = 1086,
            NeckBase = new Vector2(180, 215), Waist = new Vector2(185, 470),
            ShoulderL = new Vector2(66, 256), ShoulderR = new Vector2(272, 258),
            Middle = 185, NeckL = 142, NeckR = 210, ShrugsL = 70, ShrugsR = 268,
            Chin = 188, Collar = 228, ShoulderTop = 223, ShoulderEnd = 353, ChestEnd = 266, WaistEnd = 480,
            HipsEnd = 510, FeetFrom = 977, TurnsFrom = 500, TurnsTo = 988,
            SeenFrom = new Vector3(167, 402, 2063),
        };

        public static FigurePose For(string tag)
        {
            switch (tag)
            {
                case "rosa_eyes_down": return EyesDown();
                case "rosa_one_finger": return OneFinger();
                case "rosa_teaching": return Teaching();
                default: return Neutral();
            }
        }

        /// <summary>Hands clasped in front of her, waiting for the table to settle.</summary>
        public static FigurePose Neutral()
        {
            var p = FigureBuild.Stand(sway: 0, lean: 0, tilt: 0, turn: 0.2f, nod: -0.1f, headX: 0, headY: 0);
            p.Face(brows: (-1, 1, -1, 1), eyes: 0.85f, squint: 0, look: Vector2.zero);
            p.Mouth(1, -0.1f, 0);
            // Clasped, so both go with the hips and neither slides on the other.
            Reach(p, true, new Vector2(82, 446), new Vector2(152, 526), 1);
            Reach(p, false, new Vector2(264, 446), new Vector2(214, 520), 1);
            return p;
        }

        /// <summary>Arms at her sides, looking at the floor.</summary>
        public static FigurePose EyesDown()
        {
            var p = FigureBuild.Stand(sway: -2, lean: 0, tilt: 0, turn: 0, nod: 0.7f, headX: 0, headY: 10);
            p.Face(brows: (-2, 0, -2, 0), eyes: 0.1f, squint: 0.1f, look: Vector2.zero);
            p.Mouth(1, -0.3f, 0);
            Reach(p, true, new Vector2(58, 456), new Vector2(54, 558), 0);
            Reach(p, false, new Vector2(284, 456), new Vector2(292, 558), 0);
            return p;
        }

        /// <summary>One finger up: once, she lets it go.</summary>
        public static FigurePose OneFinger()
        {
            var p = FigureBuild.Stand(sway: 2, lean: 0, tilt: -5, turn: 0.5f, nod: 0, headX: 4, headY: 0);
            p.Does = Gesture.Halt;
            p.Face(brows: (-3, 1, -2, 3), eyes: 0.8f, squint: 0.1f, look: Vector2.zero);
            p.Mouth(0.95f, -0.4f, 0);
            Reach(p, true, new Vector2(76, 392), new Vector2(98, 306), 0);
            Reach(p, false, new Vector2(286, 458), new Vector2(292, 556), 0);
            return p;
        }

        /// <summary>A palm held out over the cards that are not there yet.</summary>
        public static FigurePose Teaching()
        {
            var p = FigureBuild.Stand(sway: 4, lean: 0, tilt: -10, turn: 0.3f, nod: 0, headX: -4, headY: 0);
            p.Face(brows: (1, 2, 2, 3), eyes: 0.85f, squint: 0, look: Vector2.zero);
            p.Mouth(1, 0.2f, 0);
            Reach(p, true, new Vector2(84, 430), new Vector2(76, 396), 0);
            Reach(p, false, new Vector2(292, 458), new Vector2(300, 556), 0);
            return p;
        }

        static void Reach(FigurePose pose, bool left, Vector2 elbow, Vector2 wrist, float plant) =>
            Build.Reach(pose, left, elbow, wrist, plant);
    }
}
