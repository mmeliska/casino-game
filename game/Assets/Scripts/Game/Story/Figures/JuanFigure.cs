using UnityEngine;

namespace Starflare.Game
{
    /// <summary>
    /// Juan's measurements, read off his paintings, and the seven poses they show. The paintings come
    /// from two sheets of different sizes; these are in the everyday pose's pixels, which
    /// tools/make_figure_3d.py brings the others to.
    /// </summary>
    public static class JuanFigure
    {
        public static readonly FigureBuild Build = new FigureBuild
        {
            Who = StoryContract.People.Juan,
            Tags = new[] { "juan_neutral", "juan_flat", "juan_annoyed", "juan_back_lot", "juan_pointing", "juan_shrug", "juan_still" },
            PoseFor = For,
            Left = -40, Width = 521, Height = 1024,
            NeckBase = new Vector2(218, 182), Waist = new Vector2(232, 440),
            ShoulderL = new Vector2(115, 238), ShoulderR = new Vector2(327, 245),
            Middle = 230, NeckL = 185, NeckR = 260, ShrugsL = 122, ShrugsR = 318,
            Chin = 172, Collar = 210, ShoulderTop = 215, ShoulderEnd = 340, ChestEnd = 250, WaistEnd = 465,
            HipsEnd = 500, FeetFrom = 920, TurnsFrom = 470, TurnsTo = 930,
            SeenFrom = new Vector3(220, 380, 1900),
        };

        public static FigurePose For(string tag)
        {
            switch (tag)
            {
                case "juan_flat": return Flat();
                case "juan_annoyed": return Annoyed();
                case "juan_back_lot": return BackLot();
                case "juan_pointing": return Pointing();
                case "juan_shrug": return Shrug();
                case "juan_still": return Still();
                default: return Neutral();
            }
        }

        /// <summary>Hands in his pockets, a grin.</summary>
        public static FigurePose Neutral()
        {
            var p = FigureBuild.Stand(sway: 0, lean: 0, tilt: -10, turn: 0.5f, nod: 0, headX: 0, headY: 0);
            p.Face(brows: (1, 1, 1, 1), eyes: 0.65f, squint: 0.4f, look: Vector2.zero);
            p.Mouth(1, 1, 0);
            Reach(p, true, new Vector2(88, 365), new Vector2(140, 480), 1);
            Reach(p, false, new Vector2(352, 365), new Vector2(335, 478), 1);
            return p;
        }

        /// <summary>Arms folded, not impressed.</summary>
        public static FigurePose Flat()
        {
            var p = FigureBuild.Stand(sway: -16, lean: 0, tilt: -6, turn: 0.55f, nod: -0.3f, headX: -5, headY: -4);
            p.Face(brows: (-1, -1, -1, -1), eyes: 0.7f, squint: 0.2f, look: Vector2.zero);
            p.Mouth(0.95f, -0.5f, 0);
            // Folded, so both go with the hips and neither slides on the other.
            Reach(p, true, new Vector2(142, 330), new Vector2(272, 308), 1);
            Reach(p, false, new Vector2(328, 345), new Vector2(200, 318), 1);
            return p;
        }

        /// <summary>Hands on his hips, head back.</summary>
        public static FigurePose Annoyed()
        {
            var p = FigureBuild.Stand(sway: 5, lean: 0, tilt: -12, turn: 0.55f, nod: -0.3f, headX: -1, headY: -4);
            p.Face(brows: (-1, -1, -1, -1), eyes: 0.65f, squint: 0.25f, look: Vector2.zero);
            p.Mouth(0.95f, -0.6f, 0);
            Reach(p, true, new Vector2(62, 335), new Vector2(125, 435), 1);
            Reach(p, false, new Vector2(376, 330), new Vector2(350, 432), 1);
            return p;
        }

        /// <summary>Hands deep in his pockets out behind the lanes, looking off past you.</summary>
        public static FigurePose BackLot()
        {
            var p = FigureBuild.Stand(sway: -4, lean: 0, tilt: -10, turn: 0.6f, nod: -0.3f, headX: 1, headY: 1);
            p.Face(brows: (0, 0, 0, 0), eyes: 0.8f, squint: 0.1f, look: Vector2.zero);
            p.Mouth(0.95f, -0.5f, 0);
            Reach(p, true, new Vector2(100, 385), new Vector2(162, 485), 1);
            Reach(p, false, new Vector2(347, 385), new Vector2(345, 478), 1);
            return p;
        }

        /// <summary>Two fingers at you, the other palm up: you see what he means.</summary>
        public static FigurePose Pointing()
        {
            var p = FigureBuild.Stand(sway: 5, lean: 0, tilt: -14, turn: 0.6f, nod: 0, headX: 5, headY: -2);
            p.Does = Gesture.Halt;
            p.Face(brows: (1, 1, 1, 1), eyes: 0.65f, squint: 0.35f, look: Vector2.zero);
            p.Mouth(1.05f, 0.7f, 0);
            Reach(p, true, new Vector2(110, 262), new Vector2(105, 205), 0);
            Reach(p, false, new Vector2(345, 395), new Vector2(345, 358), 0);
            return p;
        }

        /// <summary>Both palms up. What can you do.</summary>
        public static FigurePose Shrug()
        {
            var p = FigureBuild.Stand(sway: -6, lean: 0, tilt: -10, turn: 0.35f, nod: 0.1f, headX: 5, headY: -4);
            p.Face(brows: (3, 1, 3, 1), eyes: 0.85f, squint: 0, look: Vector2.zero);
            p.Mouth(0.9f, -0.5f, 0);
            Reach(p, true, new Vector2(122, 382), new Vector2(98, 345), 0);
            Reach(p, false, new Vector2(316, 384), new Vector2(350, 350), 0);
            return p;
        }

        /// <summary>Square to you, arms at his sides, giving nothing away.</summary>
        public static FigurePose Still()
        {
            var p = FigureBuild.Stand(sway: -10, lean: 0, tilt: 0, turn: 0, nod: 0, headX: -4, headY: 0);
            p.Face(brows: (-2, -1, -2, -1), eyes: 0.6f, squint: 0.3f, look: Vector2.zero);
            p.Mouth(0.95f, -0.7f, 0);
            Reach(p, true, new Vector2(95, 375), new Vector2(93, 505), 0);
            Reach(p, false, new Vector2(335, 378), new Vector2(342, 505), 0);
            return p;
        }

        static void Reach(FigurePose pose, bool left, Vector2 elbow, Vector2 wrist, float plant) =>
            Build.Reach(pose, left, elbow, wrist, plant);
    }
}
