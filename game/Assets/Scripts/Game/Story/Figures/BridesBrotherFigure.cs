using UnityEngine;

namespace Starflare.Game
{
    /// <summary>
    /// The bride's brother's measurements, read off his paintings, and the two poses they show. His suit sleeves bend at the elbow.
    /// </summary>
    public static class BridesBrotherFigure
    {
        /// <summary>As their pose tags have it: they aren't one of the story's people.</summary>
        public const string Who = "brides_brother";

        public static readonly FigureBuild Build = new FigureBuild
        {
            Who = Who,
            Tags = new[] { "brides_brother_neutral", "brides_brother_hand_out" },
            PoseFor = For,
            Left = -60, Width = 591, Height = 1285,
            NeckBase = new Vector2(288, 225), Waist = new Vector2(290, 555),
            ShoulderL = new Vector2(150, 255), ShoulderR = new Vector2(398, 278),
            Middle = 290, NeckL = 225, NeckR = 330, ShrugsL = 154, ShrugsR = 394,
            Chin = 182, Collar = 238, ShoulderTop = 233, ShoulderEnd = 387, ChestEnd = 283, WaistEnd = 565,
            HipsEnd = 595, FeetFrom = 1156, TurnsFrom = 585, TurnsTo = 1169,
            SeenFrom = new Vector3(235, 475, 2442),
        };

        public static FigurePose For(string tag)
        {
            switch (tag)
            {
                case "brides_brother_hand_out": return HandOut();
                default: return Neutral();
            }
        }

        /// <summary>A hand up, hello, and the other in his pocket.</summary>
        public static FigurePose Neutral()
        {
            var p = FigureBuild.Stand(sway: 0, lean: 0, tilt: -10, turn: -0.3f, nod: -0.1f, headX: 0, headY: 0);
            p.Does = Gesture.Halt;
            p.Face(brows: (2, 2, 2, 2), eyes: 0.85f, squint: 0.2f, look: Vector2.zero);
            p.Mouth(1.1f, 1, 0.3f);
            Reach(p, true, new Vector2(64, 412), new Vector2(84, 258), 0);
            Reach(p, false, new Vector2(430, 475), new Vector2(414, 588), 1);
            return p;
        }

        /// <summary>A hand out to you, all charm.</summary>
        public static FigurePose HandOut()
        {
            var p = FigureBuild.Stand(sway: -2, lean: 0, tilt: -10, turn: -0.3f, nod: -0.1f, headX: 0, headY: -3);
            p.Face(brows: (1, 1, 1, 1), eyes: 0.8f, squint: 0.1f, look: Vector2.zero);
            p.Mouth(1, 0.6f, 0);
            Reach(p, true, new Vector2(164, 400), new Vector2(130, 376), 0);
            Reach(p, false, new Vector2(414, 465), new Vector2(426, 652), 0);
            return p;
        }

        static void Reach(FigurePose pose, bool left, Vector2 elbow, Vector2 wrist, float plant) =>
            Build.Reach(pose, left, elbow, wrist, plant);
    }
}
