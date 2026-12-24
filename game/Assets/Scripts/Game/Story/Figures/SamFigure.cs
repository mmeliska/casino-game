using UnityEngine;

namespace Starflare.Game
{
    /// <summary>
    /// Sam's measurements, read off her paintings, and the three poses they show.
    /// </summary>
    public static class SamFigure
    {
        public static readonly FigureBuild Build = new FigureBuild
        {
            Who = StoryContract.People.Sam,
            Tags = new[] { "sam_neutral", "sam_jab", "sam_soft" },
            PoseFor = For,
            Left = -45, Width = 462, Height = 1024,
            NeckBase = new Vector2(220, 165), Waist = new Vector2(225, 385),
            ShoulderL = new Vector2(125, 188), ShoulderR = new Vector2(306, 202),
            Middle = 225, NeckL = 180, NeckR = 262, ShrugsL = 129, ShrugsR = 302,
            Chin = 134, Collar = 178, ShoulderTop = 173, ShoulderEnd = 296, ChestEnd = 214, WaistEnd = 395,
            HipsEnd = 425, FeetFrom = 922, TurnsFrom = 415, TurnsTo = 932,
            SeenFrom = new Vector3(186, 379, 1946),
        };

        public static FigurePose For(string tag)
        {
            switch (tag)
            {
                case "sam_jab": return Jab();
                case "sam_soft": return Soft();
                default: return Neutral();
            }
        }

        /// <summary>One hand on her hip, half a smile, the towel over her shoulder.</summary>
        public static FigurePose Neutral()
        {
            var p = FigureBuild.Stand(sway: 0, lean: 0, tilt: -6, turn: 0.2f, nod: -0.3f, headX: 0, headY: 0);
            p.Face(brows: (0, 1, 2, 3), eyes: 0.75f, squint: 0.2f, look: Vector2.zero);
            p.Mouth(1, 0.5f, 0);
            Reach(p, true, new Vector2(42, 312), new Vector2(112, 394), 1);
            Reach(p, false, new Vector2(322, 372), new Vector2(336, 492), 0);
            return p;
        }

        /// <summary>Pointing right at you, laughing.</summary>
        public static FigurePose Jab()
        {
            var p = FigureBuild.Stand(sway: -10, lean: 0, tilt: -14, turn: 0.3f, nod: 0.3f, headX: -8, headY: 30);
            p.Does = Gesture.Halt;
            p.Face(brows: (-1, 1, 2, 4), eyes: 0.6f, squint: 0.6f, look: Vector2.zero);
            p.Mouth(1.1f, 1, 0.7f);
            Reach(p, true, new Vector2(114, 338), new Vector2(150, 264), 0);
            Reach(p, false, new Vector2(290, 352), new Vector2(300, 470), 0);
            return p;
        }

        /// <summary>Arms folded, looking off to one side, pleased about something.</summary>
        public static FigurePose Soft()
        {
            var p = FigureBuild.Stand(sway: -24, lean: 0, tilt: -10, turn: -0.1f, nod: -0.2f, headX: -2, headY: 3);
            p.Face(brows: (1, 1, 2, 3), eyes: 0.8f, squint: 0.2f, look: Vector2.zero);
            p.Mouth(1, 0.7f, 0);
            // Folded, so both go with the hips and neither slides on the other.
            Reach(p, true, new Vector2(128, 320), new Vector2(225, 326), 1);
            Reach(p, false, new Vector2(290, 326), new Vector2(176, 286), 1);
            return p;
        }

        static void Reach(FigurePose pose, bool left, Vector2 elbow, Vector2 wrist, float plant) =>
            Build.Reach(pose, left, elbow, wrist, plant);
    }
}
