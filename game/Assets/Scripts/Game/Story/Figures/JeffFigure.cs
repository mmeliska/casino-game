using UnityEngine;

namespace Starflare.Game
{
    /// <summary>
    /// Jeff's measurements, read off his paintings, and the three poses they show.
    /// </summary>
    public static class JeffFigure
    {
        public static readonly FigureBuild Build = new FigureBuild
        {
            Who = StoryContract.People.Jeff,
            Tags = new[] { "jeff_neutral", "jeff_story", "jeff_wince" },
            PoseFor = For,
            Left = -45, Width = 558, Height = 886,
            NeckBase = new Vector2(240, 142), Waist = new Vector2(245, 430),
            ShoulderL = new Vector2(105, 180), ShoulderR = new Vector2(358, 178),
            Middle = 255, NeckL = 195, NeckR = 285, ShrugsL = 112, ShrugsR = 350,
            Chin = 134, Collar = 172, ShoulderTop = 165, ShoulderEnd = 300, ChestEnd = 210, WaistEnd = 440,
            HipsEnd = 470, FeetFrom = 790, TurnsFrom = 450, TurnsTo = 800,
            SeenFrom = new Vector3(234, 330, 1700),
        };

        public static FigurePose For(string tag)
        {
            switch (tag)
            {
                case "jeff_story": return Story();
                case "jeff_wince": return Wince();
                default: return Neutral();
            }
        }

        /// <summary>Hands on his hips, laughing already.</summary>
        public static FigurePose Neutral()
        {
            var p = FigureBuild.Stand(sway: 0, lean: 0, tilt: 3, turn: 0.15f, nod: 0, headX: 0, headY: 0);
            p.Face(brows: (1, 1, 1, 1), eyes: 0.55f, squint: 0.6f, look: Vector2.zero);
            p.Mouth(1.05f, 1, 0.4f);
            Reach(p, true, new Vector2(68, 290), new Vector2(122, 378), 1);
            Reach(p, false, new Vector2(408, 290), new Vector2(385, 372), 1);
            return p;
        }

        /// <summary>One hand up and going, well into it.</summary>
        public static FigurePose Story()
        {
            var p = FigureBuild.Stand(sway: 5, lean: 0, tilt: -12, turn: 0.6f, nod: -0.3f, headX: -20, headY: 0);
            p.Does = Gesture.Halt;
            p.Face(brows: (3, 3, 3, 3), eyes: 0.9f, squint: 0, look: Vector2.zero);
            p.Mouth(1, 0.6f, 0.7f);
            Reach(p, true, new Vector2(68, 268), new Vector2(65, 198), 0);
            Reach(p, false, new Vector2(394, 350), new Vector2(385, 415), 1);
            return p;
        }

        /// <summary>One hand on the back of his neck, eyes screwed shut.</summary>
        public static FigurePose Wince()
        {
            var p = FigureBuild.Stand(sway: 0, lean: 0, tilt: -25, turn: 0.6f, nod: 0.2f, headX: -12, headY: 0);
            p.Does = Gesture.Rub;
            p.LeftArmBehindHead = true;
            p.Face(brows: (-3, -1, -3, -1), eyes: 0.1f, squint: 1, look: Vector2.zero);
            p.Mouth(0.9f, -0.4f, 0.2f);
            Reach(p, true, new Vector2(58, 178), new Vector2(165, 128), 0);
            Reach(p, false, new Vector2(395, 355), new Vector2(400, 445), 0);
            return p;
        }

        static void Reach(FigurePose pose, bool left, Vector2 elbow, Vector2 wrist, float plant) =>
            Build.Reach(pose, left, elbow, wrist, plant);
    }
}
