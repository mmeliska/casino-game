using UnityEngine;

namespace Starflare.Game
{
    /// <summary>
    /// The trucker's measurements, read off his paintings, and the three poses they show.
    /// </summary>
    public static class TruckerFigure
    {
        /// <summary>As their pose tags have it: they aren't one of the story's people.</summary>
        public const string Who = "trucker";

        public static readonly FigureBuild Build = new FigureBuild
        {
            Who = Who,
            Tags = new[] { "trucker_neutral", "trucker_short", "trucker_thanks" },
            PoseFor = For,
            Left = -45, Width = 432, Height = 724,
            NeckBase = new Vector2(174, 118), Waist = new Vector2(172, 325),
            ShoulderL = new Vector2(72, 152), ShoulderR = new Vector2(278, 154),
            Middle = 172, NeckL = 118, NeckR = 222, ShrugsL = 76, ShrugsR = 274,
            Chin = 106, Collar = 136, ShoulderTop = 131, ShoulderEnd = 218, ChestEnd = 161, WaistEnd = 335,
            HipsEnd = 365, FeetFrom = 652, TurnsFrom = 355, TurnsTo = 659,
            SeenFrom = new Vector3(171, 268, 1376),
        };

        public static FigurePose For(string tag)
        {
            switch (tag)
            {
                case "trucker_short": return Short();
                case "trucker_thanks": return Thanks();
                default: return Neutral();
            }
        }

        /// <summary>Hands in his jacket pockets, looking off to one side.</summary>
        public static FigurePose Neutral()
        {
            var p = FigureBuild.Stand(sway: 0, lean: 0, tilt: 0, turn: -0.6f, nod: 0, headX: 0, headY: 0);
            p.Face(brows: (0, 0, 0, 0), eyes: 0.8f, squint: 0.2f, look: Vector2.zero);
            p.Mouth(1, -0.3f, 0);
            Reach(p, true, new Vector2(36, 246), new Vector2(92, 288), 1);
            Reach(p, false, new Vector2(308, 242), new Vector2(270, 288), 1);
            return p;
        }

        /// <summary>A hand on the back of his neck, laughing at himself: he can't cover it.</summary>
        public static FigurePose Short()
        {
            var p = FigureBuild.Stand(sway: 17, lean: 0, tilt: 10, turn: 0.4f, nod: 0.8f, headX: -3, headY: 12);
            p.Does = Gesture.Rub;
            p.LeftHandOnHead = true;
            p.Face(brows: (0, 1, 0, 1), eyes: 0.15f, squint: 0.8f, look: Vector2.zero);
            p.Mouth(1, 0.8f, 0.3f);
            Reach(p, true, new Vector2(34, 136), new Vector2(134, 94), 0);
            Reach(p, false, new Vector2(296, 266), new Vector2(290, 374), 0);
            return p;
        }

        /// <summary>One hand held out, head back: he owes you.</summary>
        public static FigurePose Thanks()
        {
            var p = FigureBuild.Stand(sway: 5, lean: 0, tilt: -12, turn: 0.5f, nod: -0.5f, headX: 11, headY: 2);
            p.Face(brows: (2, 2, 2, 2), eyes: 0.8f, squint: 0.2f, look: Vector2.zero);
            p.Mouth(1, 0.6f, 0.2f);
            Reach(p, true, new Vector2(32, 256), new Vector2(86, 234), 0);
            Reach(p, false, new Vector2(304, 266), new Vector2(300, 376), 0);
            return p;
        }

        static void Reach(FigurePose pose, bool left, Vector2 elbow, Vector2 wrist, float plant) =>
            Build.Reach(pose, left, elbow, wrist, plant);
    }
}
