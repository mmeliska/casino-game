using UnityEngine;

namespace Starflare.Game
{
    /// <summary>
    /// Jalen's measurements, read off his paintings, and the four poses they show.
    /// </summary>
    public static class JalenFigure
    {
        public static readonly FigureBuild Build = new FigureBuild
        {
            Who = StoryContract.People.Jalen,
            Tags = new[] { "jalen_neutral", "jalen_caught", "jalen_gaming", "jalen_tired" },
            PoseFor = For,
            Left = -45, Width = 467, Height = 1049,
            NeckBase = new Vector2(212, 168), Waist = new Vector2(215, 430),
            ShoulderL = new Vector2(108, 206), ShoulderR = new Vector2(298, 206),
            Middle = 215, NeckL = 178, NeckR = 240, ShrugsL = 112, ShrugsR = 294,
            Chin = 136, Collar = 182, ShoulderTop = 177, ShoulderEnd = 303, ChestEnd = 219, WaistEnd = 440,
            HipsEnd = 470, FeetFrom = 944, TurnsFrom = 460, TurnsTo = 955,
            SeenFrom = new Vector3(188, 388, 1993),
        };

        public static FigurePose For(string tag)
        {
            switch (tag)
            {
                case "jalen_caught": return Caught();
                case "jalen_gaming": return Gaming();
                case "jalen_tired": return Tired();
                default: return Neutral();
            }
        }

        /// <summary>Hands behind his back, on his best behavior.</summary>
        public static FigurePose Neutral()
        {
            var p = FigureBuild.Stand(sway: 0, lean: 0, tilt: 3, turn: 0.3f, nod: 0, headX: 0, headY: 0);
            p.Face(brows: (1, 1, 1, 1), eyes: 0.85f, squint: 0.1f, look: Vector2.zero);
            p.Mouth(1, 0.6f, 0);
            Reach(p, true, new Vector2(94, 364), new Vector2(114, 446), 1);
            Reach(p, false, new Vector2(296, 352), new Vector2(284, 396), 1);
            return p;
        }

        /// <summary>A hand up mid-explanation, eyes on whoever just walked in.</summary>
        public static FigurePose Caught()
        {
            var p = FigureBuild.Stand(sway: -3, lean: 0, tilt: -4, turn: 0.7f, nod: -0.3f, headX: -23, headY: 4);
            p.Face(brows: (3, 3, 3, 3), eyes: 1, squint: 0, look: Vector2.zero);
            p.Mouth(0.8f, -0.2f, 0.4f);
            Reach(p, true, new Vector2(56, 362), new Vector2(106, 312), 0);
            Reach(p, false, new Vector2(316, 374), new Vector2(320, 482), 0);
            return p;
        }

        /// <summary>A fist up, the other hand wide: he just won one.</summary>
        public static FigurePose Gaming()
        {
            var p = FigureBuild.Stand(sway: -49, lean: 0, tilt: 14, turn: 0.3f, nod: 0, headX: -1, headY: 10);
            p.Does = Gesture.Laugh;
            p.Face(brows: (0, 2, 0, 2), eyes: 0.5f, squint: 0.7f, look: Vector2.zero);
            p.Mouth(1.15f, 1, 0.7f);
            Reach(p, true, new Vector2(62, 332), new Vector2(88, 238), 0);
            Reach(p, false, new Vector2(248, 394), new Vector2(288, 456), 0);
            return p;
        }

        /// <summary>Bent under a long shift, arms hanging, still smiling at you.</summary>
        public static FigurePose Tired()
        {
            var p = FigureBuild.Stand(sway: -14, lean: 0, tilt: -14, turn: 0.1f, nod: 0.5f, headX: -12, headY: 40);
            p.Face(brows: (3, 0, 3, 1), eyes: 0.65f, squint: 0.2f, look: Vector2.zero);
            p.Mouth(1, 0.5f, 0);
            Reach(p, true, new Vector2(94, 408), new Vector2(106, 548), 0);
            Reach(p, false, new Vector2(286, 408), new Vector2(276, 548), 0);
            return p;
        }

        static void Reach(FigurePose pose, bool left, Vector2 elbow, Vector2 wrist, float plant) =>
            Build.Reach(pose, left, elbow, wrist, plant);
    }
}
