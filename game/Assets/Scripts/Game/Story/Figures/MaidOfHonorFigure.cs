using UnityEngine;

namespace Starflare.Game
{
    /// <summary>
    /// The maid of honor's measurements, read off her paintings, and the two poses they show. Her arms are bare to the shoulder.
    /// </summary>
    public static class MaidOfHonorFigure
    {
        /// <summary>As their pose tags have it: they aren't one of the story's people.</summary>
        public const string Who = "maid_of_honor";

        public static readonly FigureBuild Build = new FigureBuild
        {
            Who = Who,
            Tags = new[] { "maid_of_honor_neutral", "maid_of_honor_hand_out" },
            PoseFor = For,
            Left = -60, Width = 608, Height = 1420,
            NeckBase = new Vector2(222, 250), Waist = new Vector2(216, 500),
            ShoulderL = new Vector2(112, 322), ShoulderR = new Vector2(340, 304),
            Middle = 216, NeckL = 186, NeckR = 256, ShrugsL = 116, ShrugsR = 336,
            Chin = 224, Collar = 262, ShoulderTop = 265, ShoulderEnd = 435, ChestEnd = 312, WaistEnd = 510,
            HipsEnd = 540, FeetFrom = 1278, TurnsFrom = 530, TurnsTo = 1292,
            SeenFrom = new Vector3(244, 525, 2698),
        };

        public static FigurePose For(string tag)
        {
            switch (tag)
            {
                case "maid_of_honor_hand_out": return HandOut();
                default: return Neutral();
            }
        }

        /// <summary>Hands together in front of her, watching the room.</summary>
        public static FigurePose Neutral()
        {
            var p = FigureBuild.Stand(sway: 0, lean: 0, tilt: 8, turn: 0.5f, nod: 0.1f, headX: 0, headY: 0);
            p.Face(brows: (1, 1, 1, 1), eyes: 0.9f, squint: 0.1f, look: Vector2.zero);
            p.Mouth(1, 0.7f, 0);
            // One hand holds the other.
            Reach(p, true, new Vector2(124, 505), new Vector2(192, 672), 1);
            Reach(p, false, new Vector2(320, 505), new Vector2(248, 662), 1);
            return p;
        }

        /// <summary>One hand out: go on, then, you tell it.</summary>
        public static FigurePose HandOut()
        {
            var p = FigureBuild.Stand(sway: 40, lean: 0, tilt: 8, turn: 0.5f, nod: 0.1f, headX: -4, headY: 2);
            p.Does = Gesture.Halt;
            p.Face(brows: (1, 1, 1, 1), eyes: 0.9f, squint: 0.1f, look: Vector2.zero);
            p.Mouth(1, 0.7f, 0);
            Reach(p, true, new Vector2(150, 486), new Vector2(108, 396), 0);
            Reach(p, false, new Vector2(388, 505), new Vector2(420, 665), 0);
            return p;
        }

        static void Reach(FigurePose pose, bool left, Vector2 elbow, Vector2 wrist, float plant) =>
            Build.Reach(pose, left, elbow, wrist, plant);
    }
}
