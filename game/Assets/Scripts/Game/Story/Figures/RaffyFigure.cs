using UnityEngine;

namespace Starflare.Game
{
    /// <summary>
    /// Raffy's measurements, read off his paintings, and the four poses they show. His everyday one is side-on, on his way past.
    /// </summary>
    public static class RaffyFigure
    {
        public static readonly FigureBuild Build = new FigureBuild
        {
            Who = StoryContract.People.Raffy,
            Tags = new[] { "raffy_neutral", "raffy_hiding", "raffy_last_payment", "raffy_nervous_laugh" },
            PoseFor = For,
            Left = -45, Width = 458, Height = 1086,
            NeckBase = new Vector2(132, 186), Waist = new Vector2(178, 430),
            ShoulderL = new Vector2(110, 262), ShoulderR = new Vector2(212, 250),
            Middle = 178, NeckL = 124, NeckR = 152, ShrugsL = 114, ShrugsR = 208,
            Chin = 158, Collar = 200, ShoulderTop = 195, ShoulderEnd = 325, ChestEnd = 238, WaistEnd = 440,
            HipsEnd = 470, FeetFrom = 977, TurnsFrom = 460, TurnsTo = 988,
            SeenFrom = new Vector3(184, 402, 2063),
        };

        public static FigurePose For(string tag)
        {
            switch (tag)
            {
                case "raffy_hiding": return Hiding();
                case "raffy_last_payment": return LastPayment();
                case "raffy_nervous_laugh": return NervousLaugh();
                default: return Neutral();
            }
        }

        /// <summary>On his way past, one hand up, grinning too hard.</summary>
        public static FigurePose Neutral()
        {
            var p = FigureBuild.Stand(sway: 0, lean: 0, tilt: 4, turn: 0.3f, nod: 0, headX: 0, headY: 0);
            p.Does = Gesture.Halt;
            p.Face(brows: (2, 2, 2, 2), eyes: 1, squint: 0.1f, look: Vector2.zero);
            p.Mouth(1.05f, 0.9f, 0.3f);
            Reach(p, true, new Vector2(64, 378), new Vector2(42, 262), 0);
            Reach(p, false, new Vector2(236, 412), new Vector2(220, 514), 0);
            return p;
        }

        /// <summary>Hood up, hands pulled in to his chest, looking behind him.</summary>
        public static FigurePose Hiding()
        {
            var p = FigureBuild.Stand(sway: -28, lean: 0, tilt: -10, turn: 0.5f, nod: 0.1f, headX: 18, headY: 36);
            p.Face(brows: (2, 0, 2, 0), eyes: 1, squint: 0, look: Vector2.zero);
            p.Mouth(0.95f, -0.6f, 0.3f);
            // Both hands are pulled in against him, and neither slides on the other.
            Reach(p, true, new Vector2(50, 432), new Vector2(92, 406), 1);
            Reach(p, false, new Vector2(236, 388), new Vector2(132, 320), 1);
            return p;
        }

        /// <summary>Square on, hands at his sides, nothing left to say about it.</summary>
        public static FigurePose LastPayment()
        {
            var p = FigureBuild.Stand(sway: 29, lean: 0, tilt: 0, turn: 0, nod: 0, headX: 27, headY: 4);
            p.Face(brows: (0, 0, 0, 0), eyes: 0.8f, squint: 0, look: Vector2.zero);
            p.Mouth(0.95f, -0.4f, 0);
            Reach(p, true, new Vector2(58, 405), new Vector2(80, 560), 0);
            Reach(p, false, new Vector2(314, 405), new Vector2(297, 562), 0);
            return p;
        }

        /// <summary>A hand on the back of his neck, laughing it off.</summary>
        public static FigurePose NervousLaugh()
        {
            var p = FigureBuild.Stand(sway: 48, lean: 0, tilt: -14, turn: 0.3f, nod: 0, headX: 26, headY: 8);
            p.Does = Gesture.Rub;
            p.LeftHandOnHead = true;
            p.Face(brows: (2, 1, 2, 1), eyes: 0.1f, squint: 0.9f, look: Vector2.zero);
            p.Mouth(1.05f, 0.9f, 0.5f);
            Reach(p, true, new Vector2(36, 186), new Vector2(142, 158), 0);
            Reach(p, false, new Vector2(318, 405), new Vector2(300, 564), 0);
            return p;
        }

        static void Reach(FigurePose pose, bool left, Vector2 elbow, Vector2 wrist, float plant) =>
            Build.Reach(pose, left, elbow, wrist, plant);
    }
}
