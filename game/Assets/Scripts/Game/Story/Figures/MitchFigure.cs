using UnityEngine;

namespace Starflare.Game
{
    /// <summary>
    /// Mitch's measurements, read off his paintings, and the four poses they show.
    /// </summary>
    public static class MitchFigure
    {
        public static readonly FigureBuild Build = new FigureBuild
        {
            Who = StoryContract.People.Mitch,
            Tags = new[] { "mitch_neutral", "mitch_haybale", "mitch_shrug", "mitch_still" },
            PoseFor = For,
            Left = -45, Width = 513, Height = 887,
            NeckBase = new Vector2(205, 150), Waist = new Vector2(212, 400),
            ShoulderL = new Vector2(116, 176), ShoulderR = new Vector2(290, 176),
            Middle = 212, NeckL = 172, NeckR = 236, ShrugsL = 120, ShrugsR = 286,
            Chin = 126, Collar = 160, ShoulderTop = 155, ShoulderEnd = 261, ChestEnd = 191, WaistEnd = 410,
            HipsEnd = 440, FeetFrom = 798, TurnsFrom = 430, TurnsTo = 807,
            SeenFrom = new Vector3(211, 328, 1685),
        };

        public static FigurePose For(string tag)
        {
            switch (tag)
            {
                case "mitch_haybale": return Haybale();
                case "mitch_shrug": return Shrug();
                case "mitch_still": return Still();
                default: return Neutral();
            }
        }

        /// <summary>Arms folded, not sold yet.</summary>
        public static FigurePose Neutral()
        {
            var p = FigureBuild.Stand(sway: 0, lean: 0, tilt: 10, turn: 0.2f, nod: -0.4f, headX: 0, headY: 0);
            p.Face(brows: (-1, 1, -2, 0), eyes: 0.65f, squint: 0.2f, look: Vector2.zero);
            p.Mouth(0.95f, -0.6f, 0);
            // Folded, so both go with the hips and neither slides on the other.
            Reach(p, true, new Vector2(124, 280), new Vector2(210, 276), 1);
            Reach(p, false, new Vector2(300, 262), new Vector2(165, 244), 1);
            return p;
        }

        /// <summary>Hands in his pockets, half a smile.</summary>
        public static FigurePose Haybale()
        {
            var p = FigureBuild.Stand(sway: 13, lean: 0, tilt: -8, turn: 0, nod: 0, headX: -6, headY: 0);
            p.Face(brows: (0, 0, 1, 2), eyes: 0.7f, squint: 0.4f, look: Vector2.zero);
            p.Mouth(1, 0.7f, 0);
            Reach(p, true, new Vector2(96, 318), new Vector2(122, 402), 1);
            Reach(p, false, new Vector2(334, 318), new Vector2(316, 402), 1);
            return p;
        }

        /// <summary>Both palms up. How should he know?</summary>
        public static FigurePose Shrug()
        {
            var p = FigureBuild.Stand(sway: 13, lean: 0, tilt: -12, turn: 0.6f, nod: -0.1f, headX: -13, headY: -4);
            p.Face(brows: (3, 2, 3, 3), eyes: 1, squint: 0, look: Vector2.zero);
            p.Mouth(0.95f, -0.2f, 0);
            Reach(p, true, new Vector2(114, 296), new Vector2(98, 260), 0);
            Reach(p, false, new Vector2(328, 296), new Vector2(334, 264), 0);
            return p;
        }

        /// <summary>Arms at his sides, giving you nothing.</summary>
        public static FigurePose Still()
        {
            var p = FigureBuild.Stand(sway: 14, lean: 0, tilt: 0, turn: 0, nod: 0, headX: -2, headY: 0);
            p.Face(brows: (-2, 0, -2, 0), eyes: 0.7f, squint: 0.2f, look: Vector2.zero);
            p.Mouth(0.9f, -0.5f, 0);
            Reach(p, true, new Vector2(90, 318), new Vector2(86, 432), 0);
            Reach(p, false, new Vector2(334, 318), new Vector2(336, 432), 0);
            return p;
        }

        static void Reach(FigurePose pose, bool left, Vector2 elbow, Vector2 wrist, float plant) =>
            Build.Reach(pose, left, elbow, wrist, plant);
    }
}
