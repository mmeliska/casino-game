using UnityEngine;

namespace Starflare.Game
{
    /// <summary>
    /// Curtis's measurements, read off his paintings, and the three poses they show.
    /// </summary>
    public static class CurtisFigure
    {
        public static readonly FigureBuild Build = new FigureBuild
        {
            Who = StoryContract.People.Curtis,
            Tags = new[] { "curtis_neutral", "curtis_careful", "curtis_puzzled" },
            PoseFor = For,
            Left = -45, Width = 555, Height = 1024,
            NeckBase = new Vector2(230, 178), Waist = new Vector2(228, 440),
            ShoulderL = new Vector2(128, 200), ShoulderR = new Vector2(346, 200),
            Middle = 228, NeckL = 190, NeckR = 275, ShrugsL = 132, ShrugsR = 342,
            Chin = 155, Collar = 190, ShoulderTop = 185, ShoulderEnd = 308, ChestEnd = 226, WaistEnd = 450,
            HipsEnd = 480, FeetFrom = 922, TurnsFrom = 470, TurnsTo = 932,
            SeenFrom = new Vector3(232, 379, 1946),
        };

        public static FigurePose For(string tag)
        {
            switch (tag)
            {
                case "curtis_careful": return Careful();
                case "curtis_puzzled": return Puzzled();
                default: return Neutral();
            }
        }

        /// <summary>Hands in his pockets, a crooked smile.</summary>
        public static FigurePose Neutral()
        {
            var p = FigureBuild.Stand(sway: 0, lean: 0, tilt: -14, turn: 0, nod: 0, headX: 0, headY: 0);
            p.Face(brows: (2, 0, 2, 1), eyes: 0.75f, squint: 0.2f, look: Vector2.zero);
            p.Mouth(1, 0.6f, 0);
            Reach(p, true, new Vector2(88, 376), new Vector2(110, 455), 1);
            Reach(p, false, new Vector2(380, 370), new Vector2(350, 456), 1);
            return p;
        }

        /// <summary>Both palms up and out: easy, now.</summary>
        public static FigurePose Careful()
        {
            var p = FigureBuild.Stand(sway: -20, lean: 0, tilt: -4, turn: 0.5f, nod: 0, headX: 16, headY: 0);
            p.Does = Gesture.Halt;
            p.Face(brows: (4, 0, 4, 0), eyes: 1, squint: 0, look: Vector2.zero);
            p.Mouth(1, -0.3f, 0.4f);
            Reach(p, true, new Vector2(62, 340), new Vector2(110, 304), 0);
            Reach(p, false, new Vector2(370, 348), new Vector2(382, 312), 0);
            return p;
        }

        /// <summary>Scratching the back of his head, eyes down, trying to make it come out.</summary>
        public static FigurePose Puzzled()
        {
            var p = FigureBuild.Stand(sway: 17, lean: 0, tilt: 8, turn: 0.4f, nod: 0.7f, headX: -1, headY: 18);
            p.Does = Gesture.Rub;
            p.LeftHandOnHead = true;
            p.Face(brows: (-3, 0, -3, 1), eyes: 0.2f, squint: 0.4f, look: Vector2.zero);
            p.Mouth(0.85f, -0.4f, 0);
            Reach(p, true, new Vector2(78, 158), new Vector2(148, 112), 0);
            Reach(p, false, new Vector2(402, 394), new Vector2(410, 505), 0);
            return p;
        }

        static void Reach(FigurePose pose, bool left, Vector2 elbow, Vector2 wrist, float plant) =>
            Build.Reach(pose, left, elbow, wrist, plant);
    }
}
