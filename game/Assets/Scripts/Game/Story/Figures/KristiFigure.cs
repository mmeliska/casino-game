using UnityEngine;

namespace Starflare.Game
{
    /// <summary>
    /// Kristi's measurements, read off her paintings, and the three poses they show.
    /// </summary>
    public static class KristiFigure
    {
        public static readonly FigureBuild Build = new FigureBuild
        {
            Who = StoryContract.People.Kristi,
            Tags = new[] { "kristi_neutral", "kristi_flat", "kristi_sizing" },
            PoseFor = For,
            Left = -45, Width = 520, Height = 1024,
            NeckBase = new Vector2(250, 184), Waist = new Vector2(255, 410),
            ShoulderL = new Vector2(165, 205), ShoulderR = new Vector2(340, 228),
            Middle = 255, NeckL = 215, NeckR = 285, ShrugsL = 168, ShrugsR = 335,
            Chin = 166, Collar = 205, ShoulderTop = 200, ShoulderEnd = 320, ChestEnd = 240, WaistEnd = 420,
            HipsEnd = 450, FeetFrom = 920, TurnsFrom = 440, TurnsTo = 930,
            SeenFrom = new Vector3(215, 380, 1900),
        };

        public static FigurePose For(string tag)
        {
            switch (tag)
            {
                case "kristi_flat": return Flat();
                case "kristi_sizing": return Sizing();
                default: return Neutral();
            }
        }

        /// <summary>Arms folded, half a smile.</summary>
        public static FigurePose Neutral()
        {
            var p = FigureBuild.Stand(sway: 0, lean: 0, tilt: -8, turn: 0.35f, nod: 0, headX: 0, headY: 0);
            p.Face(brows: (1, 1, 2, 1), eyes: 0.85f, squint: 0.2f, look: Vector2.zero);
            p.Mouth(1, 0.7f, 0);
            // Folded, so both go with the hips and neither slides on the other.
            Reach(p, true, new Vector2(172, 335), new Vector2(305, 310), 1);
            Reach(p, false, new Vector2(358, 345), new Vector2(235, 335), 1);
            return p;
        }

        /// <summary>One hand on her hip, waiting for you to finish.</summary>
        public static FigurePose Flat()
        {
            var p = FigureBuild.Stand(sway: -37, lean: 0, tilt: -6, turn: 0, nod: -0.1f, headX: -3, headY: 0);
            p.Face(brows: (0, 0, 1, 1), eyes: 0.8f, squint: 0.1f, look: Vector2.zero);
            p.Mouth(0.9f, -0.2f, 0);
            Reach(p, true, new Vector2(105, 368), new Vector2(78, 515), 0);
            Reach(p, false, new Vector2(392, 330), new Vector2(312, 420), 1);
            return p;
        }

        /// <summary>Hands in her pockets, chin up, looking you over.</summary>
        public static FigurePose Sizing()
        {
            var p = FigureBuild.Stand(sway: -22, lean: 0, tilt: 14, turn: 0.6f, nod: -0.7f, headX: 10, headY: -4);
            p.Face(brows: (1, 1, 1, 1), eyes: 0.6f, squint: 0.2f, look: Vector2.zero);
            p.Mouth(0.85f, -0.4f, 0);
            Reach(p, true, new Vector2(95, 352), new Vector2(160, 450), 1);
            Reach(p, false, new Vector2(326, 360), new Vector2(347, 440), 1);
            return p;
        }

        static void Reach(FigurePose pose, bool left, Vector2 elbow, Vector2 wrist, float plant) =>
            Build.Reach(pose, left, elbow, wrist, plant);
    }
}
