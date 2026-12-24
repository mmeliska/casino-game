using UnityEngine;

namespace Starflare.Game
{
    /// <summary>
    /// Pete's measurements, read off his paintings, and the four poses they show. His suit sleeves bend at the elbow.
    /// </summary>
    public static class PeteFigure
    {
        public static readonly FigureBuild Build = new FigureBuild
        {
            Who = StoryContract.People.Pete,
            Tags = new[] { "pete_neutral", "pete_appraising", "pete_eyes_down", "pete_pin" },
            PoseFor = For,
            Left = -45, Width = 477, Height = 887,
            NeckBase = new Vector2(203, 150), Waist = new Vector2(203, 400),
            ShoulderL = new Vector2(86, 190), ShoulderR = new Vector2(318, 190),
            Middle = 203, NeckL = 163, NeckR = 240, ShrugsL = 90, ShrugsR = 314,
            Chin = 126, Collar = 164, ShoulderTop = 159, ShoulderEnd = 265, ChestEnd = 195, WaistEnd = 410,
            HipsEnd = 440, FeetFrom = 798, TurnsFrom = 430, TurnsTo = 807,
            SeenFrom = new Vector3(193, 328, 1685),
        };

        public static FigurePose For(string tag)
        {
            switch (tag)
            {
                case "pete_appraising": return Appraising();
                case "pete_eyes_down": return EyesDown();
                case "pete_pin": return Pin();
                default: return Neutral();
            }
        }

        /// <summary>Hands behind his back, on the floor and on the clock.</summary>
        public static FigurePose Neutral()
        {
            var p = FigureBuild.Stand(sway: 0, lean: 0, tilt: 0, turn: 0, nod: 0, headX: 0, headY: 0);
            p.Face(brows: (0, 0, 0, 0), eyes: 0.7f, squint: 0.2f, look: Vector2.zero);
            p.Mouth(0.9f, -0.4f, 0);
            Reach(p, true, new Vector2(54, 308), new Vector2(94, 368), 1);
            Reach(p, false, new Vector2(338, 308), new Vector2(302, 366), 1);
            return p;
        }

        /// <summary>Glasses down his nose, looking at you over them.</summary>
        public static FigurePose Appraising()
        {
            var p = FigureBuild.Stand(sway: -2, lean: 0, tilt: -12, turn: -0.1f, nod: 0.4f, headX: -1, headY: 10);
            p.LeftHandOnHead = true;
            p.Face(brows: (1, 0, 1, 3), eyes: 0.85f, squint: 0, look: Vector2.zero);
            p.Mouth(0.95f, 0.3f, 0);
            Reach(p, true, new Vector2(48, 300), new Vector2(110, 184), 0);
            Reach(p, false, new Vector2(354, 322), new Vector2(316, 430), 1);
            return p;
        }

        /// <summary>Hands in his pockets, reading the carpet.</summary>
        public static FigurePose EyesDown()
        {
            var p = FigureBuild.Stand(sway: 0, lean: 0, tilt: 4, turn: 0.3f, nod: 0.8f, headX: 11, headY: 12);
            p.Face(brows: (-2, 0, -2, 0), eyes: 0.2f, squint: 0.2f, look: Vector2.zero);
            p.Mouth(0.9f, -0.5f, 0);
            Reach(p, true, new Vector2(36, 328), new Vector2(84, 442), 1);
            Reach(p, false, new Vector2(350, 326), new Vector2(324, 432), 1);
            return p;
        }

        /// <summary>One hand out for it. The pin.</summary>
        public static FigurePose Pin()
        {
            var p = FigureBuild.Stand(sway: 11, lean: 0, tilt: 12, turn: 0.35f, nod: 0, headX: 8, headY: 8);
            p.Face(brows: (-1, 1, -1, 1), eyes: 0.7f, squint: 0.3f, look: Vector2.zero);
            p.Mouth(1, 0.2f, 0);
            Reach(p, true, new Vector2(124, 312), new Vector2(98, 350), 0);
            Reach(p, false, new Vector2(352, 332), new Vector2(330, 436), 1);
            return p;
        }

        static void Reach(FigurePose pose, bool left, Vector2 elbow, Vector2 wrist, float plant) =>
            Build.Reach(pose, left, elbow, wrist, plant);
    }
}
