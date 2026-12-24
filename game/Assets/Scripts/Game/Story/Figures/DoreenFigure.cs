using UnityEngine;

namespace Starflare.Game
{
    /// <summary>
    /// Doreen's measurements, read off her paintings, and the three poses they show.
    /// </summary>
    public static class DoreenFigure
    {
        public static readonly FigureBuild Build = new FigureBuild
        {
            Who = StoryContract.People.Doreen,
            Tags = new[] { "doreen_neutral", "doreen_reciting", "doreen_tired" },
            PoseFor = For,
            Left = -45, Width = 430, Height = 1021,
            NeckBase = new Vector2(178, 192), Waist = new Vector2(182, 430),
            ShoulderL = new Vector2(90, 206), ShoulderR = new Vector2(256, 218),
            Middle = 182, NeckL = 152, NeckR = 210, ShrugsL = 94, ShrugsR = 252,
            Chin = 157, Collar = 192, ShoulderTop = 187, ShoulderEnd = 310, ChestEnd = 228, WaistEnd = 440,
            HipsEnd = 470, FeetFrom = 919, TurnsFrom = 460, TurnsTo = 929,
            SeenFrom = new Vector3(170, 378, 1940),
        };

        public static FigurePose For(string tag)
        {
            switch (tag)
            {
                case "doreen_reciting": return Reciting();
                case "doreen_tired": return Tired();
                default: return Neutral();
            }
        }

        /// <summary>Hands folded in front of her, half a smile.</summary>
        public static FigurePose Neutral()
        {
            var p = FigureBuild.Stand(sway: 0, lean: 0, tilt: -10, turn: 0.5f, nod: 0, headX: 0, headY: 0);
            p.Face(brows: (0, 0, 0, 0), eyes: 0.9f, squint: 0.1f, look: Vector2.zero);
            p.Mouth(1, 0.8f, 0);
            // Her fingers are laced: one piece, and it goes with her hips.
            Reach(p, true, new Vector2(76, 390), new Vector2(146, 446), 1);
            Reach(p, false, new Vector2(280, 388), new Vector2(226, 440), 1);
            return p;
        }

        /// <summary>One finger up, eyes on the ceiling, getting it word for word.</summary>
        public static FigurePose Reciting()
        {
            var p = FigureBuild.Stand(sway: 20, lean: 0, tilt: -12, turn: 0.5f, nod: -0.6f, headX: -20, headY: -4);
            p.Does = Gesture.Halt;
            p.Face(brows: (2, 2, 2, 2), eyes: 1, squint: 0, look: Vector2.zero);
            p.Mouth(0.9f, 0, 0.3f);
            Reach(p, true, new Vector2(46, 345), new Vector2(82, 238), 0);
            Reach(p, false, new Vector2(292, 388), new Vector2(286, 526), 0);
            return p;
        }

        /// <summary>A yawn behind her hand, eyes shut.</summary>
        public static FigurePose Tired()
        {
            var p = FigureBuild.Stand(sway: -4, lean: 0, tilt: -12, turn: 0.4f, nod: 0.3f, headX: -4, headY: 2);
            p.LeftHandOnHead = true;
            p.Face(brows: (0, 0, 0, 0), eyes: 0.1f, squint: 0.4f, look: Vector2.zero);
            p.Mouth(0.8f, 0, 0.6f);
            Reach(p, true, new Vector2(60, 326), new Vector2(142, 212), 0);
            Reach(p, false, new Vector2(278, 392), new Vector2(272, 532), 0);
            return p;
        }

        static void Reach(FigurePose pose, bool left, Vector2 elbow, Vector2 wrist, float plant) =>
            Build.Reach(pose, left, elbow, wrist, plant);
    }
}
