using UnityEngine;

namespace Starflare.Game
{
    /// <summary>
    /// Gus's measurements, read off his paintings, and the five poses they show. His jacket sleeves bend at the elbow.
    /// </summary>
    public static class GusFigure
    {
        public static readonly FigureBuild Build = new FigureBuild
        {
            Who = StoryContract.People.Gus,
            Tags = new[] { "gus_neutral", "gus_confession", "gus_eyes_down", "gus_old_days", "gus_welcome" },
            PoseFor = For,
            Left = -45, Width = 463, Height = 793,
            NeckBase = new Vector2(187, 140), Waist = new Vector2(187, 360),
            ShoulderL = new Vector2(82, 168), ShoulderR = new Vector2(290, 168),
            Middle = 187, NeckL = 150, NeckR = 225, ShrugsL = 86, ShrugsR = 286,
            Chin = 114, Collar = 150, ShoulderTop = 145, ShoulderEnd = 240, ChestEnd = 178, WaistEnd = 370,
            HipsEnd = 400, FeetFrom = 714, TurnsFrom = 390, TurnsTo = 722,
            SeenFrom = new Vector3(186, 293, 1507),
        };

        public static FigurePose For(string tag)
        {
            switch (tag)
            {
                case "gus_confession": return Confession();
                case "gus_eyes_down": return EyesDown();
                case "gus_old_days": return OldDays();
                case "gus_welcome": return Welcome();
                default: return Neutral();
            }
        }

        /// <summary>Hands in his pockets, pleased with the room.</summary>
        public static FigurePose Neutral()
        {
            var p = FigureBuild.Stand(sway: 0, lean: 0, tilt: 0, turn: 0, nod: 0, headX: 0, headY: 0);
            p.Face(brows: (0, 0, 0, 0), eyes: 0.8f, squint: 0.2f, look: Vector2.zero);
            p.Mouth(1, 0.8f, 0);
            Reach(p, true, new Vector2(40, 285), new Vector2(74, 385), 1);
            Reach(p, false, new Vector2(328, 285), new Vector2(300, 385), 1);
            return p;
        }

        /// <summary>Head bowed, arms hanging: the part he has never told.</summary>
        public static FigurePose Confession()
        {
            var p = FigureBuild.Stand(sway: 9, lean: 0, tilt: 8, turn: 0.4f, nod: 0.9f, headX: 16, headY: 18);
            p.Face(brows: (-2, -1, -2, -1), eyes: 0.2f, squint: 0.3f, look: Vector2.zero);
            p.Mouth(0.85f, -0.7f, 0);
            Reach(p, true, new Vector2(62, 292), new Vector2(84, 416), 0);
            Reach(p, false, new Vector2(314, 300), new Vector2(304, 414), 0);
            return p;
        }

        /// <summary>Hands folded in front of him, looking at the floor.</summary>
        public static FigurePose EyesDown()
        {
            var p = FigureBuild.Stand(sway: 0, lean: 0, tilt: 2, turn: 0.15f, nod: 0.8f, headX: 1, headY: 12);
            p.Face(brows: (-2, -1, -2, -1), eyes: 0.2f, squint: 0.2f, look: Vector2.zero);
            p.Mouth(0.85f, -0.6f, 0);
            // His fingers are laced: one piece, and it goes with his hips.
            Reach(p, true, new Vector2(52, 285), new Vector2(152, 338), 1);
            Reach(p, false, new Vector2(320, 285), new Vector2(244, 338), 1);
            return p;
        }

        /// <summary>One hand up beside his face, back when the place was full.</summary>
        public static FigurePose OldDays()
        {
            var p = FigureBuild.Stand(sway: 19, lean: 0, tilt: -14, turn: 0.55f, nod: -0.3f, headX: -2, headY: 2);
            p.Does = Gesture.Halt;
            p.Face(brows: (3, 2, 3, 2), eyes: 0.85f, squint: 0.1f, look: Vector2.zero);
            p.Mouth(1, 0.7f, 0.4f);
            Reach(p, true, new Vector2(52, 268), new Vector2(46, 192), 0);
            Reach(p, false, new Vector2(342, 290), new Vector2(322, 382), 1);
            return p;
        }

        /// <summary>A hand held out to you, and the whole room behind it.</summary>
        public static FigurePose Welcome()
        {
            var p = FigureBuild.Stand(sway: 26, lean: 0, tilt: -10, turn: 0.35f, nod: -0.3f, headX: 9, headY: -4);
            p.Face(brows: (2, 2, 2, 2), eyes: 0.7f, squint: 0.3f, look: Vector2.zero);
            p.Mouth(1, 0.8f, 0);
            Reach(p, true, new Vector2(124, 232), new Vector2(96, 238), 0);
            Reach(p, false, new Vector2(342, 296), new Vector2(326, 380), 1);
            return p;
        }

        static void Reach(FigurePose pose, bool left, Vector2 elbow, Vector2 wrist, float plant) =>
            Build.Reach(pose, left, elbow, wrist, plant);
    }
}
