using UnityEngine;

namespace Starflare.Game
{
    /// <summary>
    /// Chris's measurements, read off his paintings, and the three poses they show.
    /// </summary>
    public static class ChrisFigure
    {
        public static readonly FigureBuild Build = new FigureBuild
        {
            Who = StoryContract.People.Chris,
            Tags = new[] { "chris_neutral", "chris_laugh", "chris_stuck" },
            PoseFor = For,
            Left = -45, Width = 411, Height = 887,
            NeckBase = new Vector2(172, 150), Waist = new Vector2(165, 350),
            ShoulderL = new Vector2(68, 180), ShoulderR = new Vector2(260, 180),
            Middle = 165, NeckL = 140, NeckR = 200, ShrugsL = 72, ShrugsR = 256,
            Chin = 128, Collar = 160, ShoulderTop = 155, ShoulderEnd = 261, ChestEnd = 191, WaistEnd = 360,
            HipsEnd = 390, FeetFrom = 798, TurnsFrom = 380, TurnsTo = 807,
            SeenFrom = new Vector3(160, 328, 1685),
        };

        public static FigurePose For(string tag)
        {
            switch (tag)
            {
                case "chris_laugh": return Laugh();
                case "chris_stuck": return Stuck();
                default: return Neutral();
            }
        }

        /// <summary>Hands at his sides, a bar towel on his shoulder, glad to see you.</summary>
        public static FigurePose Neutral()
        {
            var p = FigureBuild.Stand(sway: 0, lean: 0, tilt: 5, turn: 0.1f, nod: 0, headX: 0, headY: 0);
            p.Face(brows: (0, 0, 0, 0), eyes: 0.75f, squint: 0.3f, look: Vector2.zero);
            p.Mouth(1, 0.9f, 0.2f);
            Reach(p, true, new Vector2(50, 322), new Vector2(52, 445), 0);
            Reach(p, false, new Vector2(278, 338), new Vector2(287, 442), 0);
            return p;
        }

        /// <summary>Arms folded, head back, laughing.</summary>
        public static FigurePose Laugh()
        {
            var p = FigureBuild.Stand(sway: -4, lean: 0, tilt: 16, turn: 0.5f, nod: -0.4f, headX: -12, headY: 0);
            p.Does = Gesture.Laugh;
            p.Face(brows: (1, 1, 1, 1), eyes: 0.1f, squint: 0.9f, look: Vector2.zero);
            p.Mouth(1, 1, 0.7f);
            // Folded, so both go with the hips and neither slides on the other.
            Reach(p, true, new Vector2(88, 298), new Vector2(182, 292), 1);
            Reach(p, false, new Vector2(256, 292), new Vector2(126, 248), 1);
            return p;
        }

        /// <summary>Hand on his beard, stuck on it.</summary>
        public static FigurePose Stuck()
        {
            var p = FigureBuild.Stand(sway: -9, lean: 0, tilt: -12, turn: 0.4f, nod: -0.3f, headX: -11, headY: 0);
            p.LeftHandOnHead = true;
            p.Face(brows: (1, -1, 2, 3), eyes: 0.85f, squint: 0.1f, look: Vector2.zero);
            p.Mouth(0.8f, -0.2f, 0);
            Reach(p, true, new Vector2(74, 278), new Vector2(142, 160), 0);
            Reach(p, false, new Vector2(264, 336), new Vector2(276, 442), 0);
            return p;
        }

        static void Reach(FigurePose pose, bool left, Vector2 elbow, Vector2 wrist, float plant) =>
            Build.Reach(pose, left, elbow, wrist, plant);
    }
}
