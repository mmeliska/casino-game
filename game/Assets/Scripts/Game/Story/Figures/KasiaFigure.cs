using UnityEngine;

namespace Starflare.Game
{
    /// <summary>Kasia's measurements, read off her paintings, and the four poses they show.</summary>
    public static class KasiaFigure
    {
        public static readonly FigureBuild Build = new FigureBuild
        {
            Who = StoryContract.People.Kasia,
            Tags = new[] { "kasia_neutral", "kasia_joke", "kasia_stern", "kasia_asks" },
            PoseFor = For,
            IsDrawn = true,
            Left = KasiaDrawing.LeftEdge, Width = KasiaDrawing.Width, Height = KasiaDrawing.Height,
            NeckBase = new Vector2(212, 158), Waist = new Vector2(216, 385),
            ShoulderL = new Vector2(126, 206), ShoulderR = new Vector2(312, 204),
            Middle = 218, NeckL = 190, NeckR = 240, ShrugsL = 130, ShrugsR = 300,
            Chin = 134, Collar = 172, ShoulderTop = 180, ShoulderEnd = 290, ChestEnd = 210, WaistEnd = 400,
            HipsEnd = 430, FeetFrom = 790, TurnsFrom = 400, TurnsTo = 800,
            SeenFrom = new Vector3(212, 330, 1700),
        };

        /// <summary>The pose a scene's tag asks for; any tag she has no pose for is neutral.</summary>
        public static FigurePose For(string tag)
        {
            switch (tag)
            {
                case "kasia_joke": return Joke();
                case "kasia_stern": return Stern();
                case "kasia_asks": return Asks();
                default: return Neutral();
            }
        }

        /// <summary>Hands on her hips, a brisk knowing smile.</summary>
        public static FigurePose Neutral()
        {
            var p = new FigurePose();
            p.Arm(true, 133, 106, 59, 108, 2, 1, OnHip);
            p.Arm(false, 51, 104, 122, 108, 178, 1, OnHip);
            p.Face(brows: (0.6f, 0.6f, 0.6f, 1.6f), eyes: 0.8f, squint: 0.3f, look: Vector2.zero);
            p.Mouth(1, 0.85f, 0);
            p[Part.Blush] = 0.7f;
            return p;
        }

        /// <summary>Laughing at her own joke, one hand waving it off.</summary>
        public static FigurePose Joke()
        {
            var p = new FigurePose { Does = Gesture.Laugh };
            p.Arm(true, 112, 122, -78, 92, -98, 0, Open);
            p.Arm(false, 51, 104, 122, 108, 178, 1, OnHip);
            p[Part.Sway] = 5;
            p[Part.Lean] = -4;
            p[Part.HeadX] = -8;
            p[Part.HeadY] = 1;
            p[Part.Tilt] = -9;
            p[Part.Turn] = 0.35f;
            p[Part.Nod] = -0.5f;
            p.Face(brows: (2, 3, 2, 3), eyes: 0.1f, squint: 1, look: Vector2.zero);
            p.Mouth(1.12f, 1.25f, 0.85f);
            p[Part.Teeth] = 1;
            p[Part.Blush] = 1;
            return p;
        }

        /// <summary>Arms folded, unsmiling, one eyebrow up.</summary>
        public static FigurePose Stern()
        {
            var p = new FigurePose { SleevesInFront = true };
            p.Arm(true, 82, 88, -7, 190, -7, 0, Flat);
            p[Part.HandSizeL] = 0;
            p.Arm(false, 76, 88, 176, 140, 206, 0, Flat);
            p[Part.HandXR] = 2;
            p[Part.HandYR] = -36;
            p[Part.HandSizeR] = 0.86f;
            p[Part.Sway] = -3;
            p[Part.Lean] = 1;
            p[Part.HeadX] = 3;
            p[Part.HeadY] = -2;
            p[Part.Tilt] = 2;
            p[Part.Turn] = 0.65f;
            p[Part.Nod] = -0.35f;
            p.Face(brows: (0.5f, 5.5f, -2.2f, -0.5f), eyes: 0.74f, squint: 0.35f, look: new Vector2(-0.1f, 0));
            p.Mouth(0.88f, -0.4f, 0);
            p[Part.Crease] = 0.5f;
            p[Part.Blush] = 0.25f;
            return p;
        }

        /// <summary>One hand rubbing the back of her neck, worried, looking off to the side.</summary>
        public static FigurePose Asks()
        {
            var p = new FigurePose { LeftArmBehindHead = true, Does = Gesture.Rub };
            p.Arm(true, 160, 52, -33, 102, -30, 0, Flat);
            p.Arm(false, 80, 120, 94, 116, 94, 0, Relaxed);
            p[Part.ShrugL] = 5;
            p[Part.Sway] = 2;
            p[Part.HeadX] = 7;
            p[Part.HeadY] = 5;
            p[Part.Tilt] = 6;
            p[Part.Turn] = 0.95f;
            p[Part.Nod] = 0.5f;
            p.Face(brows: (3.5f, -1.5f, 3, -2), eyes: 0.95f, squint: 0.05f, look: new Vector2(0.75f, 0.1f));
            p.Mouth(0.74f, -0.75f, 0);
            p[Part.MouthSkew] = 0.6f;
            p[Part.Crease] = 1;
            p[Part.Blush] = 0.3f;
            return p;
        }

        // The left hand's shapes, the wrist at 0,0 and the hand reaching along x: the palm round
        // from the wrist, then the index, middle, ring and little fingers and the thumb.
        const string OnHip = "0,-13 14,-19 30,-25 40,-22 43,-10 39,4 26,14 0,13 " +
                             "36,-20 53,-29 69,-25 40,-12 57,-13 71,-1 39,-3 53,1 65,10 31,5 41,12 50,22 " +
                             "10,-8 18,-12 26,-14";
        const string Open = "0,-12 16,-21 36,-28 50,-19 54,-2 52,13 28,19 0,12 " +
                            "50,7 72,3 92,-3 52,-4 74,-12 95,-20 48,-15 68,-23 85,-32 37,-22 50,-31 62,-40 " +
                            "18,12 37,27 54,41";
        const string Flat = "0,-12 14,-17 32,-21 40,-17 42,-6 40,6 30,14 0,12 " +
                            "35,-15 54,-18 71,-17 38,-6 58,-7 76,-5 37,3 55,3 72,5 33,11 48,12 61,14 " +
                            "8,-8 14,-10 20,-12";
        const string Relaxed = "0,-12 14,-17 30,-19 39,-15 42,-5 39,6 28,13 0,12 " +
                               "34,-13 51,-16 65,-11 38,-5 56,-6 71,-2 36,3 53,3 66,6 31,10 46,11 56,13 " +
                               "10,-12 27,-23 42,-24";
    }
}
