using UnityEngine;

namespace Starflare.Game
{
    /// <summary>
    /// Ray's measurements, read off his paintings, and the five poses they show. His leather sleeves bend at the elbow.
    /// </summary>
    public static class RayFigure
    {
        public static readonly FigureBuild Build = new FigureBuild
        {
            Who = StoryContract.People.Ray,
            Tags = new[] { "ray_neutral", "ray_flat", "ray_hands_in_pockets", "ray_pitch", "ray_shrink" },
            PoseFor = For,
            Left = -45, Width = 636, Height = 887,
            NeckBase = new Vector2(290, 150), Waist = new Vector2(290, 350),
            ShoulderL = new Vector2(168, 172), ShoulderR = new Vector2(374, 190),
            Middle = 290, NeckL = 240, NeckR = 330, ShrugsL = 172, ShrugsR = 370,
            Chin = 114, Collar = 155, ShoulderTop = 150, ShoulderEnd = 256, ChestEnd = 186, WaistEnd = 360,
            HipsEnd = 390, FeetFrom = 798, TurnsFrom = 380, TurnsTo = 807,
            SeenFrom = new Vector3(273, 328, 1685),
        };

        public static FigurePose For(string tag)
        {
            switch (tag)
            {
                case "ray_flat": return Flat();
                case "ray_hands_in_pockets": return HandsInPockets();
                case "ray_pitch": return Pitch();
                case "ray_shrink": return Shrink();
                default: return Neutral();
            }
        }

        /// <summary>Arms wide, all teeth: where has he been, he has been worried sick.</summary>
        public static FigurePose Neutral()
        {
            var p = FigureBuild.Stand(sway: 0, lean: 0, tilt: -14, turn: 0.35f, nod: -0.3f, headX: 0, headY: 0);
            p.Face(brows: (3, 3, 3, 3), eyes: 0.7f, squint: 0.5f, look: Vector2.zero);
            p.Mouth(1.1f, 1, 0.4f);
            Reach(p, true, new Vector2(142, 256), new Vector2(97, 246), 0);
            Reach(p, false, new Vector2(404, 276), new Vector2(462, 266), 0);
            return p;
        }

        /// <summary>Arms down, no smile. The number, please.</summary>
        public static FigurePose Flat()
        {
            var p = FigureBuild.Stand(sway: 2, lean: 0, tilt: 0, turn: 0, nod: 0.1f, headX: -8, headY: 0);
            p.Face(brows: (-2, 0, -2, 0), eyes: 0.8f, squint: 0.1f, look: Vector2.zero);
            p.Mouth(0.85f, -0.5f, 0);
            Reach(p, true, new Vector2(130, 325), new Vector2(145, 430), 0);
            Reach(p, false, new Vector2(415, 325), new Vector2(406, 430), 0);
            return p;
        }

        /// <summary>Hands in his jacket, looking off over your head.</summary>
        public static FigurePose HandsInPockets()
        {
            var p = FigureBuild.Stand(sway: 1, lean: 0, tilt: -8, turn: 0.8f, nod: -0.7f, headX: -29, headY: -5);
            p.Face(brows: (-1, 1, -1, 1), eyes: 0.7f, squint: 0.2f, look: Vector2.zero);
            p.Mouth(0.8f, -0.6f, 0);
            Reach(p, true, new Vector2(112, 325), new Vector2(146, 398), 1);
            Reach(p, false, new Vector2(436, 325), new Vector2(396, 392), 1);
            return p;
        }

        /// <summary>Bent down to you, one finger out, one eye shut: listen.</summary>
        public static FigurePose Pitch()
        {
            var p = FigureBuild.Stand(sway: 1, lean: 0, tilt: -8, turn: 0.5f, nod: 0.4f, headX: -5, headY: 32);
            p.Face(brows: (-2, 0, 2, 3), eyes: 0.8f, squint: 0.4f, look: Vector2.zero);
            p.Mouth(1.1f, 1, 0.3f);
            Reach(p, true, new Vector2(124, 284), new Vector2(202, 252), 0);
            Reach(p, false, new Vector2(420, 290), new Vector2(396, 376), 1);
            return p;
        }

        /// <summary>One hand down, one in his jacket, half a smile that wants something.</summary>
        public static FigurePose Shrink()
        {
            var p = FigureBuild.Stand(sway: -3, lean: 0, tilt: 4, turn: 0.4f, nod: 0.3f, headX: -9, headY: 12);
            p.Face(brows: (2, 0, 2, 0), eyes: 0.9f, squint: 0, look: Vector2.zero);
            p.Mouth(0.95f, 0.3f, 0);
            Reach(p, true, new Vector2(128, 330), new Vector2(156, 458), 0);
            Reach(p, false, new Vector2(424, 325), new Vector2(406, 402), 1);
            return p;
        }

        static void Reach(FigurePose pose, bool left, Vector2 elbow, Vector2 wrist, float plant) =>
            Build.Reach(pose, left, elbow, wrist, plant);
    }
}
