using System;
using System.Collections.Generic;
using UnityEngine;

namespace Starflare.Game
{
    /// <summary>
    /// Kasia, drawn in code: the look on her page (dark braid, bar towel, sleeves rolled up) and
    /// the proportions and colours of her painted poses, as shapes and ink lines. Give it a
    /// <see cref="FigurePose"/> and it draws her standing that way, back to front, into an
    /// <see cref="InkMesh"/>. It holds the drawing and nothing about time: <see cref="LiveFigure"/>
    /// moves her. Left and right are the viewer's.
    /// </summary>
    public sealed class KasiaDrawing
    {
        /// <summary>The page she's drawn on: the painted poses' height, wider for her arms.</summary>
        public const float Width = 560, Height = 887;

        /// <summary>The page's left edge, in the painted poses' pixels.</summary>
        public const float LeftEdge = 206.5f - Width / 2;

        const float Ink = 2.6f, FineInk = 1.6f;

        static readonly Color32
            Skin = Rgb(0xB97D5A), SkinLight = Rgb(0xCB9370), SkinGlow = Rgb(0xC28864), SkinShade = Rgb(0x8A553C), SkinDark = Rgb(0x5E3726), Flush = Rgb(0xB5664C, 150),
            Hair = Rgb(0x2C201B), HairLight = Rgb(0x5C463A), HairWarm = Rgb(0x8E6242),
            Shirt = Rgb(0x78665D), ShirtShade = Rgb(0x4D403A), ShirtLight = Rgb(0x9C877C),
            Vest = Rgb(0x3D2D28), VestShade = Rgb(0x211815), VestLight = Rgb(0x58433B),
            Jeans = Rgb(0x37322F), JeansShade = Rgb(0x1B1816), JeansLight = Rgb(0x423C38),
            Boot = Rgb(0x6A4731), BootShade = Rgb(0x38241A), BootLight = Rgb(0x825A3E), Sole = Rgb(0x2B1F18),
            Towel = Rgb(0xC9BDB3), TowelShade = Rgb(0x887B74), Stripe = Rgb(0x93332F),
            Gold = Rgb(0xC79245), GoldLight = Rgb(0xF0CB83), Tank = Rgb(0x232021), TankShade = Rgb(0x141213),
            Lip = Rgb(0xA4594B), LipDark = Rgb(0x7C3E35), LipLight = Rgb(0xC9806D), Mouth = Rgb(0x35120F), Tooth = Rgb(0xEFE6DA), Tongue = Rgb(0x9C4A42),
            EyeWhite = Rgb(0xEADFD2), EyeShade = Rgb(0xA99586), Iris = Rgb(0x6B5230), Pupil = Rgb(0x120C0A),
            Rose = Rgb(0x8A3A34), RoseDark = Rgb(0x64231F), RoseLight = Rgb(0xA6554C), Leaf = Rgb(0x3F4C37), LeafDark = Rgb(0x2B3828),
            Black = InkMesh.InkColor;

        readonly Func<Vector2, Vector2> _body, _towel, _head, _face, _backHair;
        readonly List<Vector2> _spine = new List<Vector2>(32), _upper = new List<Vector2>(32), _lower = new List<Vector2>(32), _edge = new List<Vector2>(32);
        readonly Vector2[] _braid = new Vector2[BraidJoints];
        readonly FigureSkeleton _bones = new FigureSkeleton(KasiaFigure.Build);

        InkMesh _m;
        FigurePose _p;

        public KasiaDrawing()
        {
            _body = Body;
            _towel = TowelBend;
            _head = Head;
            _face = p => Head(Turned(p));
            _backHair = p => Head(p - new Vector2(_p[Part.Turn] * 4, 0));
        }

        public void Draw(InkMesh mesh, FigurePose pose)
        {
            _m = mesh;
            _p = pose;
            _bones.Take(pose);

            var left = _bones.Arm(true);
            var right = _bones.Arm(false);

            BackHair();
            Legs();
            Torso();
            if (!pose.SleevesInFront) Sleeves(left, right);
            if (pose.LeftArmBehindHead) Hand(left);
            Neck();
            VestAndCollar();
            if (pose.SleevesInFront) Sleeves(left, right);
            TowelOnShoulder();
            if (pose.LeftArmBehindHead)
            {
                Cuff(left);
                Forearm(left, false);
            }
            HeadAndFace();
            Braid();
            Forearm(right, true);
            if (!pose.LeftArmBehindHead)
            {
                Forearm(left, true);
                Cuff(left);
            }
            Cuff(right);
        }

        // ---- How she bends ----

        Vector2 Body(Vector2 p) => _bones.Body(p);
        Vector2 Head(Vector2 p) => _bones.Head(p);

        /// <summary>The towel hangs from her shoulder and swings below it.</summary>
        Vector2 TowelBend(Vector2 p)
        {
            float hang = Mathf.InverseLerp(168, 280, p.y);
            return Body(p) + new Vector2(_p[Part.TowelSwing] * hang * hang, 0);
        }

        /// <summary>
        /// A small turn or nod without a third dimension: what's nearest the front of the face
        /// slides furthest, so the features bunch toward the side she turns to.
        /// </summary>
        Vector2 Turned(Vector2 p)
        {
            float across = (p.x - 214) / 36;
            float round = Mathf.Sqrt(Mathf.Max(0, 1 - across * across));
            p.x += _p[Part.Turn] * (2 + 10 * round);
            p.y += _p[Part.Nod] * (1.5f + 5 * round);
            // The jaw drops with the mouth.
            if (p.y > 108) p.y += Mathf.Min(1, (p.y - 108) / 22) * 7 * _p[Part.MouthOpen];
            return p;
        }

        // ---- Hair behind the head ----

        static readonly InkPath
            HairBack = InkPath.Shape("206,17 186,21 168,31 156,46 151,64 149,84 151,104 152,122 160,137 178,146 214,130 240,140 250,128 256,108 260,88 259,66 253,48 243,35 231,25 219,18"),
            HairBackShade = InkPath.Shape("172,100 168,120 176,146 214,140 246,140 258,110 250,90 214,120");

        static readonly InkPath[] Wisps =
        {
            InkPath.Line("178,30 162,29 154,38 155,47", 3), InkPath.Line("165,46 149,50 141,58 145,67", 3),
            InkPath.Line("154,70 139,78 133,88 138,96 149,96", 3), InkPath.Line("154,100 141,108 136,119 141,129 150,132", 3),
            InkPath.Line("152,112 146,122 150,136 146,144", 3), InkPath.Line("251,50 260,57 259,68", 3),
            InkPath.Line("257,68 268,76 270,88 262,100", 3), InkPath.Line("258,78 273,83 278,92 274,102", 3),
            InkPath.Line("255,96 267,109 269,122 261,131", 3), InkPath.Line("253,112 262,125 262,140 257,150", 3),
            InkPath.Line("196,20 184,17 176,22", 3), InkPath.Line("226,20 236,19 242,26", 3),
        };

        /// <summary>Fat curls that break the outline of her hair up, under the loose strands.</summary>
        static readonly InkPath[] Locks =
        {
            InkPath.Line("190,24 172,24 158,36 154,54", 3), InkPath.Line("168,42 151,52 145,68 152,84", 3),
            InkPath.Line("156,72 144,86 142,103 152,116", 3), InkPath.Line("154,100 145,116 149,132 163,139", 3),
            InkPath.Line("238,30 253,40 262,56 259,72", 3), InkPath.Line("254,62 267,77 266,94 256,106", 3),
            InkPath.Line("256,90 265,106 262,123 250,134", 3), InkPath.Line("202,22 215,13 231,16 242,28", 3),
        };

        static readonly float[] LockWidths = { 5, 6, 5, 3.5f, 0.6f };

        void BackHair()
        {
            foreach (var wisp in Wisps) Strand(wisp, 2.2f, Black);
            foreach (var lock1 in Locks)
            {
                Trail(lock1);
                _m.Band(_edge, LockWidths, Hair, Ink, 0, false);
                _m.ShadeBand(0.2f, 0.45f, HairLight, 0.1f, 0.8f);
            }
            _m.Shape(HairBack, _backHair, Hair, Ink);
            _m.Shade(HairBackShade, _backHair, Black);
        }

        /// <summary>A loose strand: the root's fixed and the tip lags behind as her head moves.</summary>
        void Strand(InkPath path, float width, Color32 color)
        {
            Trail(path);
            // Fat at the root, thin at the tip.
            _m.Line(_edge, width, color, 0.9f);
        }

        void Trail(InkPath path)
        {
            _edge.Clear();
            for (int i = 0; i < path.Points.Length; i++)
            {
                float t = (float)i / (path.Points.Length - 1);
                _edge.Add(_backHair(path.Points[i]) + new Vector2(_p[Part.HairSwing] * t * t, 0));
            }
        }

        // ---- Legs and boots ----

        static readonly InkPath
            BootL = InkPath.Shape("75,808 73,832 66,848 63,866 95,874 128,868 127,848 121,830 121,808"),
            SoleL = InkPath.Shape("62,861! 62,873 76,878 114,878 128,873 128,861! 96,867"),
            BootLShade = InkPath.Shape("108,806 112,836 118,852 114,870 130,872 130,806"),
            BootLToe = InkPath.Shape("76,846 84,838 98,838 104,846 92,852"),
            BootR = InkPath.Shape("264,808 265,840 261,852 290,864 322,870 371,863 369,847 352,839 337,832 327,808"),
            SoleR = InkPath.Shape("260,845! 260,860 300,869 330,875 371,867 373,856 340,862 300,857"),
            BootRShade = InkPath.Shape("262,806 266,842 290,852 330,858 372,862 366,872 262,866"),
            BootRToe = InkPath.Shape("332,840 346,841 358,847 352,853 336,849"),
            Trousers = InkPath.Shape("160,346! 146,372! 126,392 114,420 109,450 106,490 105,540 108,570 102,594 99,620 90,640 82,665 75,700 68,728 62,742 71,756 60,772 66,790 70,818! 96,824 123,818! 126,800 135,785 138,768 136,752 143,715 152,675 158,650 166,632 172,605 182,570 196,530 213,492! 222,525 230,555 236,590 242,625 240,640 246,652 243,680 246,715 254,745 252,765 261,785 264,818! 292,826 327,814! 326,795 330,780 321,766 325,752 317,738 320,700 318,652 305,633 313,615 309,580 317,540 321,490 327,450 323,420 312,394 296,372! 284,346!", 9),
            LegShadeL = InkPath.Shape("213,480 214,494 196,532 182,572 172,606 160,652 144,716 137,756 138,790 122,820 112,818 124,780 128,730 140,668 152,620 160,570 178,520", 9),
            LegShadeR = InkPath.Shape("222,440 214,490 222,528 236,592 240,642 242,690 252,750 264,820 284,824 272,770 262,700 262,640 254,580 246,510 240,450", 9),
            HipShade = InkPath.Shape("112,372 112,406 150,424 200,446 226,448 250,440 292,428 330,410 330,372", 9),
            LegLightL = InkPath.Shape("122,440 116,500 116,552 128,556 140,500 142,446", 9),
            LegLightR = InkPath.Shape("276,470 280,540 284,596 296,590 302,530 300,470", 9),
            Fly = InkPath.Line("236,400 238,430 232,462", 6);

        static readonly (InkPath line, float width)[] TrouserFolds =
        {
            (InkPath.Line("112,452 160,456 226,460", 8), 5), (InkPath.Line("222,466 190,480 164,500", 8), 6),
            (InkPath.Line("326,446 286,452 232,460", 8), 5), (InkPath.Line("236,466 262,480 284,488", 8), 6),
            (InkPath.Line("106,576 126,560 150,530", 8), 5), (InkPath.Line("98,626 126,612 158,608", 8), 9),
            (InkPath.Line("90,650 124,640 164,622", 8), 7), (InkPath.Line("240,634 268,630 306,634", 8), 9),
            (InkPath.Line("248,656 280,642 312,622", 8), 6), (InkPath.Line("318,660 296,650 270,668", 8), 5),
            (InkPath.Line("64,744 98,752 134,744", 8), 8), (InkPath.Line("62,776 96,770 136,762", 8), 9),
            (InkPath.Line("72,798 100,790 130,790", 8), 5), (InkPath.Line("252,748 288,760 322,752", 8), 8),
            (InkPath.Line("256,776 290,776 328,780", 8), 9), (InkPath.Line("262,800 294,794 326,798", 8), 5),
        };

        static readonly InkPath[] Laces =
        {
            InkPath.Line("84,822 98,828 112,822"), InkPath.Line("84,830 98,836 112,830"),
            InkPath.Line("298,820 312,826 326,822"), InkPath.Line("304,829 320,833 334,830"),
        };

        void Legs()
        {
            _m.Shape(BootL, _body, Boot, Ink);
            _m.Shade(BootLShade, _body, BootShade);
            _m.Shade(BootLToe, _body, BootLight);
            _m.Shape(SoleL, _body, Sole, Ink);
            _m.Shape(BootR, _body, Boot, Ink);
            _m.Shade(BootRShade, _body, BootShade);
            _m.Shade(BootRToe, _body, BootLight);
            _m.Shape(SoleR, _body, Sole, Ink);
            foreach (var lace in Laces) _m.Line(lace, _body, 2.4f, Black, 0.3f);

            _m.Shape(Trousers, _body, Jeans, Ink + 0.4f);
            _m.Shade(LegLightL, _body, JeansLight);
            _m.Shade(LegLightR, _body, JeansLight);
            _m.Shade(LegShadeL, _body, JeansShade);
            _m.Shade(LegShadeR, _body, JeansShade);
            _m.Shade(HipShade, _body, JeansShade);
            foreach (var (line, width) in TrouserFolds) _m.Fold(line, _body, width, Black);
            _m.Fold(Fly, _body, 1.6f, Black, 0.3f);
        }

        // ---- Shirt, vest, towel ----

        static readonly InkPath
            TailL = InkPath.Shape("138,362! 142,386 166,408 198,427 227,438! 236,404 243,362!"),
            TailR = InkPath.Shape("250,362! 262,396 277,431! 300,419 319,403! 312,372 300,360"),
            TailShadeL = InkPath.Shape("146,360 150,384 184,402 208,418 226,392 246,364"),
            TailShadeR = InkPath.Shape("250,358 268,416 288,402 318,384 316,356"),
            ShirtBody = InkPath.Shape("188,156 150,167 122,178 106,200 116,240 136,285 150,330 150,350 222,354 294,350 290,330 302,285 318,250 334,212 326,190 298,169 258,158 238,150 205,152"),
            ShirtSide = InkPath.Shape("150,196 138,230 130,282 160,300 170,220"),
            ShirtSideR = InkPath.Shape("292,190 298,230 300,290 280,300 280,200"),
            NeckSkin = InkPath.Shape("181,112 182,142 172,166 188,190 206,212 226,234 252,230 262,196 262,168 240,148 237,112"),
            ChinShade = InkPath.Shape("178,110 184,128 196,138 210,143 224,140 234,130 242,112"),
            NeckShade = InkPath.Shape("228,132 226,150 230,176 238,182 250,170 240,148 238,120"),
            ChestShade = InkPath.Shape("176,164 190,192 210,216 224,230 230,226 212,206 198,186 188,168"),
            CollarBoneL = InkPath.Line("190,176 204,178 216,184"),
            CollarBoneR = InkPath.Line("250,174 238,177 226,184"),
            NeckCordL = InkPath.Line("196,142 204,162 214,180"),
            NeckCordR = InkPath.Line("234,142 230,162 224,180"),
            TankTop = InkPath.Shape("206,212! 220,227 236,229 254,220! 260,240 254,262 241,280! 222,248"),
            TankEdge = InkPath.Line("206,216 220,231 236,233 256,224"),
            ChainL = InkPath.Line("190,172 206,192 227,208"),
            ChainR = InkPath.Line("248,168 242,190 230,208"),
            PlacketL = InkPath.Shape("184,164! 200,190 222,226 243,268! 242,288! 226,262 204,226 180,176!"),
            PlacketR = InkPath.Shape("254,164! 254,196 258,226 243,268! 242,288! 260,262 270,226 272,176!"),
            VestShape = InkPath.Shape("172,166! 200,214 226,258 241,286! 256,262 268,226 272,166! 286,168! 292,200 296,235 306,262 299,290 290,312 286,330 291,345 304,362 313,376! 290,394 268,406! 256,384 243,352! 226,378 206,404! 170,390 130,372! 139,352 150,338 152,322 142,300 130,274! 146,255 153,225 157,195 164,168!"),
            VestSideShade = InkPath.Shape("300,240 280,270 268,310 270,350 286,392 320,390 320,240"),
            VestFoldShade = InkPath.Shape("144,322 180,312 226,322 240,318 200,330 170,330"),
            VestLightL = InkPath.Shape("164,190 160,230 154,262 166,264 178,230 182,196"),
            VestFront = InkPath.Line("241,286 241,320 243,352"),
            PocketL = InkPath.Shape("158,330! 184,333 211,339! 206,351! 180,346 157,341!"),
            PocketR = InkPath.Shape("264,338! 280,336 293,333! 296,344! 282,349 267,351!"),
            CollarL = InkPath.Shape("186,148! 176,160 172,176 186,199! 194,186 202,180! 190,164"),
            CollarR = InkPath.Shape("239,144! 252,156 266,166 272,188! 258,191 246,180! 244,160"),
            CollarShadeL = InkPath.Shape("188,152 186,170 188,200 206,182 192,160"),
            CollarShadeR = InkPath.Shape("238,146 246,162 248,184 262,194 274,190 256,176"),
            TowelShape = InkPath.Shape("250,156! 260,180 265,214 269,244 270,258! 278,260 285,254! 287,268 298,271 303,265! 308,277 322,275! 318,245 309,210 298,181 285,161 268,155"),
            TowelShadeA = InkPath.Shape("262,166 274,196 280,230 286,262 292,258 288,224 282,192 272,164"),
            TowelShadeB = InkPath.Shape("278,162 292,196 300,232 305,272 311,268 306,228 298,190 286,164"),
            TowelFoldA = InkPath.Line("266,158 280,196 285,254"),
            TowelFoldB = InkPath.Line("280,160 296,206 303,265"),
            StripeA = InkPath.Line("264,240 276,243 288,241"), StripeB = InkPath.Line("264,248 276,251 288,249"),
            StripeC = InkPath.Line("284,249 295,254 306,252"), StripeD = InkPath.Line("284,257 295,262 306,260"),
            StripeE = InkPath.Line("300,256 312,259 326,256"), StripeF = InkPath.Line("300,264 312,267 326,264");

        static readonly (InkPath line, float width)[] VestFolds =
        {
            (InkPath.Line("150,322 186,312 226,324"), 5), (InkPath.Line("152,300 176,302 204,296"), 4),
            (InkPath.Line("238,296 214,302 196,314"), 3), (InkPath.Line("246,300 264,306 286,304"), 4),
            (InkPath.Line("246,330 266,324 290,326"), 5), (InkPath.Line("240,352 222,360 206,372"), 3),
            (InkPath.Line("148,266 160,276 164,292"), 4),
        };

        static readonly Vector2[] Buttons = { new Vector2(243, 292), new Vector2(242.5f, 320), new Vector2(243, 346) };
        static readonly Vector2[] ShirtButtons = { new Vector2(211, 221), new Vector2(226, 246), new Vector2(236, 380), new Vector2(231, 402) };

        void Torso()
        {
            _m.Shape(TailL, _body, Shirt, Ink);
            _m.Shade(TailShadeL, _body, ShirtShade);
            _m.Shape(TailR, _body, Shirt, Ink);
            _m.Shade(TailShadeR, _body, ShirtShade);
            for (int i = 2; i < ShirtButtons.Length; i++) _m.Oval(Body(ShirtButtons[i]), 2.2f, 2.2f, 0, ShirtLight, 1.1f);
            _m.Shape(ShirtBody, _body, Shirt, Ink);
            _m.Shade(ShirtSide, _body, ShirtShade);
            _m.Shade(ShirtSideR, _body, ShirtShade);
        }

        void Neck()
        {
            // The neck joins a head that moves to a body that doesn't.
            _m.Shape(NeckSkin, _neckBend ??= NeckBend, Skin, Ink);
            _m.Shade(NeckShade, _neckBend, SkinShade);
            _m.Shade(ChestShade, _body, SkinShade);
            _m.Fold(NeckCordL, _neckBend, 2.2f, SkinShade);
            _m.Fold(NeckCordR, _neckBend, 2.2f, SkinShade);
            _m.Fold(CollarBoneL, _body, 2, SkinShade);
            _m.Fold(CollarBoneR, _body, 2, SkinShade);
            _m.Shade(ChinShade, _neckBend, SkinDark);
            _m.Shape(TankTop, _body, Tank, FineInk);
            _m.Fold(TankEdge, _body, 1.6f, VestLight, 0.4f);
            _m.Line(ChainL, _body, 2.6f, Black, 0.2f);
            _m.Line(ChainR, _body, 2.6f, Black, 0.2f);
            _m.Line(ChainL, _body, 1.2f, Gold, 0.2f);
            _m.Line(ChainR, _body, 1.2f, Gold, 0.2f);
            var pendant = Body(new Vector2(228.5f, 214));
            _m.Oval(pendant, 6.4f, 6.8f, 0, Gold, FineInk);
            _m.ShadeOval(pendant + new Vector2(-1, -1), 3.2f, 3.4f, 0, GoldLight);
        }

        Func<Vector2, Vector2> _neckBend;

        Vector2 NeckBend(Vector2 p)
        {
            float withHead = 1 - Mathf.SmoothStep(0, 1, Mathf.InverseLerp(118, 172, p.y));
            return Vector2.Lerp(Body(p), Head(p + new Vector2(_p[Part.Turn] * 3, 0)), withHead);
        }

        void VestAndCollar()
        {
            _m.Shape(PlacketL, _body, Shirt, FineInk);
            _m.Shape(PlacketR, _body, ShirtShade, FineInk);
            for (int i = 0; i < 2; i++) _m.Oval(Body(ShirtButtons[i]), 2, 2, 0, ShirtLight, 1.1f);
            _m.Shape(VestShape, _body, Vest, Ink);
            _m.Shade(VestLightL, _body, VestLight);
            _m.Shade(VestSideShade, _body, VestShade);
            _m.Shade(VestFoldShade, _body, VestShade);
            foreach (var (line, width) in VestFolds) _m.Fold(line, _body, width, Black);
            _m.Fold(VestFront, _body, 2, Black, 0.1f);
            _m.Shape(PocketL, _body, Vest, FineInk);
            _m.Shape(PocketR, _body, VestShade, FineInk);
            foreach (var button in Buttons)
            {
                _m.Oval(Body(button), 3.4f, 3.4f, 0, Gold, 1.4f);
                _m.ShadeOval(Body(button) + new Vector2(-0.8f, -0.8f), 1.5f, 1.5f, 0, GoldLight);
            }
            _m.Shape(CollarL, _body, Shirt, Ink);
            _m.Shade(CollarShadeL, _body, ShirtShade);
            _m.Shape(CollarR, _body, Shirt, Ink);
            _m.Shade(CollarShadeR, _body, ShirtShade);
        }

        void TowelOnShoulder()
        {
            _m.Shape(TowelShape, _towel, Towel, Ink);
            _m.Shade(TowelShadeA, _towel, TowelShade);
            _m.Shade(TowelShadeB, _towel, TowelShade);
            foreach (var stripe in new[] { StripeA, StripeB, StripeC, StripeD, StripeE, StripeF }) _m.Fold(stripe, _towel, 3.6f, Stripe, 0.05f);
            _m.Fold(TowelFoldA, _towel, 2, Black, 0.6f);
            _m.Fold(TowelFoldB, _towel, 2, Black, 0.6f);
        }

        // ---- Arms and hands ----

        static readonly float[] SleeveWidths = { 27, 33, 33, 31, 31 };
        static readonly float[] ForearmWidths = { 22, 25, 21, 16, 13.6f };
        static readonly float[] FingerWidths = { 5.8f, 6.3f, 5.6f, 4.6f };
        static readonly float[] ThumbWidths = { 9, 7.5f, 6, 5 };

        void Sleeves(Limb left, Limb right)
        {
            Sleeve(left);
            Sleeve(right);
        }

        void Sleeve(Limb arm)
        {
            Spine(arm.Shoulder, arm.Elbow, 9, arm.Left ? 4 : -4);
            // It grows out of the shirt's shoulder: a round top with no ink across it.
            _m.Band(_spine, SleeveWidths, Shirt, Ink, 0.001f, true, true);
            bool downLeft = ShadeOnLeft(arm.Shoulder, arm.Elbow);
            _m.ShadeBand(downLeft ? 0.36f : 0.64f, downLeft ? 0 : 1, ShirtShade, 0.1f);
            var along = arm.Elbow - arm.Shoulder;
            var side = new Vector2(along.y, -along.x).normalized;
            // Ink over the outside of the shoulder, dying out where it meets the shirt.
            float outward = arm.Left ? -1 : 1;
            _edge.Clear();
            for (int i = -3; i <= 6; i++)
            {
                float turn = i * 10 * Mathf.Deg2Rad;
                _edge.Add(arm.Shoulder + (side * (outward * Mathf.Cos(turn)) - along.normalized * Mathf.Sin(turn)) * (SleeveWidths[0] + (i < 0 ? -i * 0.9f : 0)));
            }
            _m.Line(_edge, Ink * 1.25f, Black, 0.7f);
            // Folds bunch toward the roll of the sleeve.
            for (int i = 0; i < 4; i++)
            {
                float t = 0.38f + i * 0.17f, reach = i % 2 == 0 ? 1 : -1;
                var a = arm.Shoulder + along * t + side * (32 * reach);
                var b = arm.Shoulder + along * (t + 0.1f) + side * (2 * reach);
                var c = arm.Shoulder + along * (t + 0.02f) - side * (14 * reach);
                Curve(a, b, c);
                _m.Line(_edge, 4.5f, i == 3 ? Black : ShirtShadeDeep, 1, true);
            }
        }

        static readonly Color32 ShirtShadeDeep = Rgb(0x2E2522);

        void Forearm(Limb arm, bool withHand)
        {
            // The wrist is one round joint under both, so its outline holds however far the hand bends.
            _m.Oval(arm.Wrist, WristWidth + 1.4f, WristWidth + 1.4f, 0, Black, 0);
            if (withHand) Thumb(arm);
            Spine(arm.Elbow, arm.Wrist, 11, arm.Left ? 3 : -3);
            _m.Band(_spine, ForearmWidths, Skin, Ink, 0, false, !withHand);
            if (!withHand) ElbowInk(arm);
            bool downLeft = ShadeOnLeft(arm.Elbow, arm.Wrist);
            _m.ShadeBand(downLeft ? 0.3f : 0.7f, downLeft ? 0 : 1, SkinShade);
            _m.ShadeBand(downLeft ? 0.62f : 0.38f, downLeft ? 0.78f : 0.22f, SkinLight, 0.2f, 0.85f);
            if (!arm.Left) Tattoo(arm);
            _m.Oval(arm.Wrist, WristWidth - 1.2f, WristWidth - 1.2f, 0, Skin, 0);
            if (withHand) Hand(arm);
        }

        /// <summary>A bare elbow, bent up out of its sleeve: the arm behind her head.</summary>
        void ElbowInk(Limb arm)
        {
            var away = (arm.Elbow - arm.Wrist).normalized;
            float at = Mathf.Atan2(away.y, away.x) * Mathf.Rad2Deg;
            _edge.Clear();
            for (int i = 0; i <= 12; i++) _edge.Add(arm.Elbow + ForearmWidths[0] * InkMesh.Unit(at - 95 + 190f * i / 12));
            _m.Line(_edge, Ink * 1.2f, Black, 0.15f);
        }

        const float WristWidth = 13.4f;

        void Cuff(Limb arm)
        {
            // The sleeve's fat roll round the elbow, square to the forearm.
            var along = (arm.Wrist - arm.Elbow).normalized;
            var side = new Vector2(along.y, -along.x);
            var centre = arm.Elbow + along * 2;
            Curve(centre + side * 19 - along * 2, centre + along * 3, centre - side * 19 - along * 2);
            _m.Band(_edge, CuffWidths, Shirt, Ink, 0, true, true, true);
            // Travelling across from one side to the other, its right is the way the forearm doesn't go.
            _m.ShadeBand(0.34f, 0, ShirtShade);
            for (int fold = 0; fold < 3; fold++)
            {
                float at = -8 + fold * 8, reach = fold == 1 ? 26 : 20, slip = fold == 1 ? -5 : 5;
                Curve(centre + side * (reach + slip) + along * (at - 3), centre + side * slip + along * (at + 3), centre - side * (reach - slip) + along * (at - 1));
                _m.Line(_edge, 2.8f, ShirtShadeDeep, 1, true);
            }
        }

        static readonly float[] CuffWidths = { 13, 17, 17, 13 };

        void Thumb(Limb arm)
        {
            if (arm.HandSize < 0.05f) return;
            int i = FigurePose.PalmPoints + 12;
            Finger(OnHand(arm, i), OnHand(arm, i + 1), OnHand(arm, i + 2), ThumbWidths, arm.HandSize);
        }

        /// <summary>One of the hand's points, where it is on the page.</summary>
        Vector2 OnHand(Limb arm, int i)
        {
            var point = (arm.Left ? _p.LeftHand : _p.RightHand)[i] * arm.HandSize;
            return arm.Hand + InkMesh.Unit(arm.HandAngle) * point.x + InkMesh.Unit(arm.HandAngle + 90) * point.y;
        }

        /// <summary>The palm and fingers. The thumb's behind them, and goes on first.</summary>
        void Hand(Limb arm)
        {
            if (arm.HandSize < 0.05f) return;

            // The palm: its outer edges are inked, and the side the fingers grow from isn't.
            _upper.Clear();
            _lower.Clear();
            for (int i = 0; i < 4; i++)
            {
                _upper.Add(OnHand(arm, i));
                _lower.Add(OnHand(arm, FigurePose.PalmPoints - 1 - i));
            }
            Smooth(_upper);
            Smooth(_lower);
            _m.Between(_upper, _lower, Skin);
            _m.Line(_upper, Ink, Black, 0.15f);
            _m.Line(_lower, Ink + 0.6f, Black, 0.15f);
            // Under the hand is in shadow.
            _spine.Clear();
            for (int i = 0; i < _upper.Count; i++) _spine.Add(Vector2.Lerp(_upper[i], _lower[i], Mathf.Lerp(0.68f, 1, Mathf.InverseLerp(0.45f, 0.85f, (float)i / (_upper.Count - 1)))));
            _m.ShadeBetween(_spine, _lower, SkinShade);
            // Skin over the joint, so no line crosses the wrist.
            _m.Oval(arm.Hand, (WristWidth - 1.2f) * arm.HandSize, (WristWidth - 1.2f) * arm.HandSize, 0, Skin, 0);
            for (int finger = 3; finger >= 0; finger--)
            {
                int i = FigurePose.PalmPoints + finger * 3;
                Finger(OnHand(arm, i), OnHand(arm, i + 1), OnHand(arm, i + 2), FingerWidths, arm.HandSize);
            }
        }

        readonly float[] _fingerWidths = new float[4];

        void Finger(Vector2 a, Vector2 b, Vector2 c, float[] widths, float size)
        {
            for (int i = 0; i < 4; i++) _fingerWidths[i] = widths[i] * size;
            Curve(a, b, c);
            _m.Band(_edge, _fingerWidths, Skin, 2, 0.12f, true, true);
            bool downLeft = ShadeOnLeft(a, c);
            _m.ShadeBand(downLeft ? 0.28f : 0.72f, downLeft ? 0 : 1, SkinShade, 0.2f, 1);
            // The nail, a shade lighter, just short of the tip.
            var tip = (c - b).normalized;
            _m.ShadeOval(c + tip * 0.6f * size, 3.2f * size, 2.3f * size, Mathf.Atan2(tip.y, tip.x) * Mathf.Rad2Deg, SkinLight);
        }

        /// <summary>The rose on her forearm, laid out along it so it turns with the arm.</summary>
        void Tattoo(Limb arm)
        {
            var along = arm.Wrist - arm.Elbow;
            float length = along.magnitude;
            along /= length;
            var side = new Vector2(along.y, -along.x);
            float angle = Mathf.Atan2(along.y, along.x) * Mathf.Rad2Deg;
            var centre = arm.Elbow + along * (length * 0.42f);
            Vector2 At(float u, float v) => centre + along * u + side * v;

            for (int i = 0; i < 7; i++)
            {
                float turn = i * 360f / 7 + 12;
                var out1 = InkMesh.Unit(turn);
                var leaf = At(out1.x * 21, out1.y * 16);
                float leafAngle = angle - turn;
                _m.ShadeOval(leaf, 10.5f, 5.6f, leafAngle, LeafDark);
                _m.ShadeOval(leaf, 9, 4.2f, leafAngle, Leaf);
                _edge.Clear();
                _edge.Add(At(out1.x * 13, out1.y * 10));
                _edge.Add(At(out1.x * 29, out1.y * 22));
                _m.Line(_edge, 1.3f, LeafDark, 0.5f, true);
            }
            _m.ShadeOval(centre, 14, 13, angle, RoseDark);
            for (int i = 0; i < 5; i++)
            {
                var petal = InkMesh.Unit(i * 72 + 20);
                _m.ShadeOval(At(petal.x * 7.5f, petal.y * 7), 6.2f, 5.2f, angle - (i * 72 + 110), Rose);
            }
            _m.ShadeOval(centre, 6.4f, 6, angle, RoseDark);
            _m.ShadeOval(At(-0.6f, 0.8f), 5, 4.6f, angle, RoseLight);
            _m.ShadeOval(At(0.6f, -0.4f), 3.2f, 3, angle, Rose);
            _m.ShadeOval(At(0.2f, 0), 1.5f, 1.4f, angle, RoseDark);
        }

        // ---- Head ----

        static readonly Vector2 MouthAt = new Vector2(214, 105);

        static readonly InkPath
            FaceShape = InkPath.Shape("191,42 183,62 180,84 180,99 184,111 192,121 203,130 209,133 219,133 226,130 236,121 243,110 247,97 247.5,82 245,60 237,42 214,34", 3),
            FaceShade = InkPath.Shape("240,50 243,74 240,94 234,112 222,124 208,130 214,136 236,130 252,108 254,60", 3),
            FaceShadeL = InkPath.Shape("178,60 186,72 184,92 186,110 194,124 180,124 172,90", 3),
            HairlineShade = InkPath.Shape("188,70 196,54 204,46 216,43 230,45 240,56 246,74 252,60 240,36 214,30 190,38 178,66", 3),
            EarL = InkPath.Shape("179,86 170,87 163,94 164,104 170,112 177,111 181,104", 3),
            EarR = InkPath.Shape("245,90 251,92 252,102 247,111 243,106", 3),
            EarLineL = InkPath.Line("176,92 169,93 168,101 173,106", 3),
            NoseShade = InkPath.Shape("210,68 212,79 209.5,87 206.5,92 210,95.5 213,96 211.5,89 214,80 213,69", 3),
            NoseUnder = InkPath.Shape("207.5,94 212,95 217,97.5 221,95 224.5,93.5 223,96.5 217,99.5 210,97.5", 3),
            NoseLight = InkPath.Shape("216,70 217,82 216,88 219,88 220,80 219,70", 3),
            NoseWingL = InkPath.Line("208.5,87 206,91.5 207.5,95 210.5,95", 2),
            NoseWingR = InkPath.Line("223.5,88 225.2,92 223.5,94.8 221,94.5", 2),
            NoseBase = InkPath.Line("211,95.5 214,96 217,98.5 220,96 222,95", 2),
            SocketL = InkPath.Shape("186,75 194,70 204,71 210,76 207,84 197,85 187,82", 3),
            SocketR = InkPath.Shape("222,76 228,71 237,70 244,75 243,82 234,85 225,84", 3),
            CheekL = InkPath.Shape("184,88 194,87 202,92 199,100 189,103 183,97", 3),
            CheekR = InkPath.Shape("229,92 237,88 245,89 245,97 239,102 231,99", 3),
            CheekLightL = InkPath.Shape("187,87 195,86 201,89 194,91", 3),
            ForeheadLight = InkPath.Shape("198,60 206,51 220,48 226,52 214,55 204,62", 3),
            ChinLight = InkPath.Shape("208,123 213,120.5 218,121.5 217,125 211,126", 3),
            SmileLineL = InkPath.Line("203,93 197,97 192,103", 2),
            SmileLineR = InkPath.Line("227,93 232,97 236,103", 2),
            CreaseL = InkPath.Line("213,62 212.5,66 213.5,71", 2),
            CreaseR = InkPath.Line("219,61 219.5,65 218.5,70", 2),
            HairFrontL = InkPath.Shape("218,17 206,18 196,16 184,23 172,30 163,42 156,54 153,70 150,84 155,96 164,95 170,87 177,84 181,76 187,66 191,56 199,47 209,41 220,39 226,28", 3),
            HairFrontR = InkPath.Shape("214,18 228,18 238,27 248,36 253,50 260,62 258,76 260,90 252,103 248,94 247.5,82 244,66 237,52 228,43 216,39 210,28", 3),
            HairShadeL = InkPath.Shape("192,54 183,74 172,90 160,98 164,86 172,72 182,54 198,42 216,37 204,46", 3),
            HairShadeR = InkPath.Shape("238,48 248,64 252,86 250,116 258,100 260,70 250,46 232,34 220,38", 3),
            LockL = InkPath.Line("199,45 196,56 189,68 181,79 178,92", 3),
            LockL2 = InkPath.Line("197,46 191,58 183,70 177,82", 3);

        static readonly (InkPath line, float width, bool warm)[] HairLines =
        {
            (InkPath.Line("214,21 196,23 178,34 166,52", 3), 4, false), (InkPath.Line("214,26 198,30 182,44 170,66", 3), 4.5f, false),
            (InkPath.Line("212,31 200,36 186,52 174,78", 3), 3.5f, false), (InkPath.Line("170,40 160,58 157,80", 3), 3, true),
            (InkPath.Line("200,20 184,27 172,38", 3), 1.8f, true), (InkPath.Line("164,66 159,78 159,90", 3), 3, false),
            (InkPath.Line("222,22 236,31 246,46", 3), 3.5f, false), (InkPath.Line("222,29 238,42 249,64", 3), 4, false),
            (InkPath.Line("244,50 252,70 253,92", 3), 2.6f, false), (InkPath.Line("234,26 246,38 253,54", 3), 1.6f, true),
        };

        void HeadAndFace()
        {
            Ear(EarL, new Vector2(170, 113), true);
            Ear(EarR, new Vector2(248, 111), false);

            _m.Shape(FaceShape, _face, Skin, Ink);
            _m.Shade(ForeheadLight, _face, SkinGlow);
            _m.Shade(FaceShade, _face, SkinShade);
            _m.Shade(FaceShadeL, _face, SkinShade);
            _m.Shade(HairlineShade, _face, SkinShade);
            var flush = Flush;
            flush.a = (byte)(Flush.a * Mathf.Clamp01(_p[Part.Blush]));
            _m.Shade(CheekL, _face, flush);
            _m.Shade(CheekR, _face, flush);
            _m.Shade(CheekLightL, _face, SkinGlow);
            _m.Shade(ChinLight, _face, SkinGlow);
            _m.Shade(SocketL, _face, SkinShade);
            _m.Shade(SocketR, _face, SkinShade);
            Nose();
            float smile = Mathf.Clamp01(_p[Part.Smile]);
            if (smile > 0.1f)
            {
                _m.Fold(SmileLineL, _face, 1.9f * smile, SkinDark);
                _m.Fold(SmileLineR, _face, 1.9f * smile, SkinDark);
            }
            float crease = _p[Part.Crease];
            if (crease > 0.1f)
            {
                _m.Fold(CreaseL, _face, 1.6f * crease, SkinDark);
                _m.Fold(CreaseR, _face, 1.6f * crease, SkinDark);
            }
            MouthAndLips();
            Eye(true);
            Eye(false);
            Brow(true);
            Brow(false);
            FrontHair();
        }

        void Ear(InkPath ear, Vector2 lobe, bool left)
        {
            // An ear slides against the turn: it's behind the middle of the head.
            _m.Shape(ear, _backHair, left ? Skin : SkinShade, FineInk + 0.4f);
            if (left) _m.Fold(EarLineL, _backHair, 2.4f, SkinDark);
            var hang = InkMesh.Unit(90 - _p[Part.EarringSwing]);
            float down = left ? 10.5f : 9.5f, across = left ? 5.2f : 4;
            var centre = _backHair(lobe) + hang * down;
            _edge.Clear();
            for (int i = 0; i <= 18; i++)
            {
                var u = InkMesh.Unit(-90 + i * 20);
                _edge.Add(centre + new Vector2(u.x * across + u.y * -hang.x * 2, u.y * down));
            }
            _m.Line(_edge, 3.4f, Black, 0);
            _m.Line(_edge, 1.7f, Gold, 0);
        }

        void Nose()
        {
            _m.Shade(NoseShade, _face, SkinShade);
            _m.Shade(NoseLight, _face, SkinLight);
            _m.Shade(NoseUnder, _face, SkinShade);
            _m.Fold(NoseWingL, _face, 1.8f, SkinDark);
            _m.Fold(NoseWingR, _face, 1.8f, SkinDark);
            _m.Fold(NoseBase, _face, 2.1f, Black);
            _m.ShadeOval(_face(new Vector2(218, 88.5f)), 2.2f, 1.7f, 0, SkinLight);
        }

        const int LidSteps = 10;

        void Eye(bool left)
        {
            float open = Mathf.Max(0, _p[left ? Part.EyeL : Part.EyeR]);
            float squint = Mathf.Clamp01(_p[left ? Part.SquintL : Part.SquintR]);
            // The inner corner, the outer corner, and how far each lid bows between them. Shut
            // tight with a full squint, both lids bow up: a laugh.
            Vector2 inner = left ? new Vector2(206.5f, 79.5f) : new Vector2(222.5f, 79.5f);
            Vector2 outer = left ? new Vector2(186.5f, 78) : new Vector2(243, 78);
            float lower = Mathf.Lerp(3.4f, -3.2f, squint * (1.15f - 0.65f * Mathf.Clamp01(open)));
            float upper = -Mathf.Max(6.6f * open, -lower + 0.3f);
            if (open < 0.05f && squint < 0.5f) upper = lower = 2.6f;

            _upper.Clear();
            _lower.Clear();
            for (int i = 0; i <= LidSteps; i++)
            {
                float t = (float)i / LidSteps;
                var on = Vector2.Lerp(inner, outer, t);
                // The upper lid peaks over the iris, the lower a little further out.
                float arc = Mathf.Sin(Mathf.PI * Mathf.Pow(t, 0.9f)), sag = Mathf.Sin(Mathf.PI * Mathf.Pow(t, 1.15f));
                _upper.Add(_face(on + new Vector2(0, upper * arc)));
                _lower.Add(_face(on + new Vector2(0, lower * sag)));
            }
            _m.Between(_upper, _lower, EyeWhite);

            var look = new Vector2(_p[Part.LookX] * 4.2f, _p[Part.LookY] * 2.2f);
            var iris = _face(Vector2.Lerp(inner, outer, 0.48f) + new Vector2(0, -1.4f) + look);
            _m.ShadeOval(iris, 4.9f, 5, 0, Black);
            _m.ShadeOval(iris, 4, 4.1f, 0, Iris);
            _m.ShadeOval(iris, 2.1f, 2.2f, 0, Pupil);
            _m.ShadeOval(iris + new Vector2(-1.4f, -1.5f), 1.1f, 1.1f, 0, EyeWhite);
            // The lid's own shadow on the eye.
            _edge.Clear();
            for (int i = 0; i <= LidSteps; i++) _edge.Add(_upper[i] + new Vector2(0, 1));
            _m.Line(_edge, 2, new Color32(40, 26, 20, 120), 0.3f, true);

            // Lashes: the upper lid's heavy, flicked out past the corner.
            _edge.Clear();
            _edge.AddRange(_upper);
            _edge.Add(_face(outer + new Vector2(left ? -2.6f : 2.6f, -1.6f)));
            _m.Line(_edge, 3.1f, Black, 0.55f);
            _m.Line(_lower, 1.3f, SkinDark, 0.9f);
            if (open > 0.3f)
            {
                _edge.Clear();
                for (int i = 1; i <= LidSteps; i++) _edge.Add(_upper[i] + new Vector2(0, -3.1f));
                _m.Line(_edge, 1.3f, SkinDark, 1);
            }
        }

        static readonly float[] BrowWidths = { 1.3f, 2, 1.8f, 1.2f, 0.3f };

        void Brow(bool left)
        {
            float inUp = _p[left ? Part.BrowInL : Part.BrowInR], outUp = _p[left ? Part.BrowOutL : Part.BrowOutR];
            float side = left ? -1 : 1, x = left ? 208.5f : 222;
            _spine.Clear();
            for (int i = 0; i <= 8; i++)
            {
                float t = i / 8f;
                float arch = -3.6f * Mathf.Sin(Mathf.PI * Mathf.Pow(t, 1.3f) * 0.86f);
                float y = 68.6f + arch + 1.8f * t - Mathf.Lerp(inUp, outUp, Mathf.SmoothStep(0, 1, t));
                _spine.Add(_face(new Vector2(x + side * 25 * t, y)));
            }
            _m.Band(_spine, BrowWidths, Black, 0, 0, false);
        }

        void MouthAndLips()
        {
            float wide = 17.5f * _p[Part.MouthWide], smile = _p[Part.Smile], open = Mathf.Max(0, _p[Part.MouthOpen]), skew = _p[Part.MouthSkew];
            Vector2 corner = new Vector2(wide, smile > 0 ? -4.6f * smile : -3.2f * smile);
            float drop = 15 * open;

            // Where the lips meet, or the two edges of an open mouth.
            _upper.Clear();
            _lower.Clear();
            for (int i = 0; i <= 12; i++)
            {
                float t = i / 12f, across = t * 2 - 1, mid = 1 - across * across;
                float ends = corner.y * Mathf.Pow(Mathf.Abs(across), 2.6f) + skew * across * 2.2f;
                float bow = 0.8f * Mathf.Cos(across * Mathf.PI * 2) * mid * (1 - 0.8f * Mathf.Clamp01(Mathf.Abs(smile)));
                var on = MouthAt + new Vector2(across * corner.x, ends + bow + (smile > 0 ? 1.2f * smile * mid : 0));
                _upper.Add(Jawless(on + new Vector2(0, -1.2f * open * mid)));
                _lower.Add(Jawless(on + new Vector2(0, drop * Mathf.Pow(mid, 0.7f))));
            }

            // The upper lip, then the lower, each from the opening out.
            float full = 1 - 0.3f * Mathf.Clamp01(smile);
            _spine.Clear();
            for (int i = 0; i <= 12; i++)
            {
                float across = i / 6f - 1, mid = Mathf.Pow(1 - across * across, 0.8f);
                float peak = 1 - 0.28f * Mathf.Exp(-across * across * 40);
                _spine.Add(_upper[i] - new Vector2(0, 5 * full * mid * peak));
            }
            _m.Between(_spine, _upper, LipDark);
            _m.Line(_spine, 1, SkinDark, 1);
            _spine.Clear();
            for (int i = 0; i <= 12; i++)
            {
                float across = i / 6f - 1, mid = Mathf.Pow(1 - across * across, 0.9f);
                _spine.Add(_lower[i] + new Vector2(0, 5.6f * full * mid));
            }
            _m.Between(_lower, _spine, Lip);
            _m.ShadeOval((_lower[5] + _spine[5]) / 2, 4.5f, 1.2f, 0, LipLight);
            // A soft shadow under it, inside the middle of the lip's width.
            _edge.Clear();
            for (int i = 3; i <= 9; i++) _edge.Add(_spine[i] + new Vector2(0, 1.3f));
            _m.Line(_edge, 1.8f, SkinDark, 1);

            if (open > 0.03f)
            {
                _m.Between(_upper, _lower, Mouth);
                _m.ShadeOval(_lower[6] + new Vector2(0, 1), wide * 0.55f, drop * 0.42f, 0, Tongue);
                float show = Mathf.Max(_p[Part.Teeth], Mathf.Clamp01(open * 1.6f) * 0.6f);
                _edge.Clear();
                for (int i = 0; i <= 12; i++) _edge.Add(Vector2.Lerp(_upper[i], _lower[i], 0.46f * show));
                _m.ShadeBetween(_upper, _edge, Tooth);
                _m.Line(_edge, 1, SkinDark, 0.8f, true);
                _m.Line(_lower, 1.6f, Black, 0.8f);
            }
            _m.Line(_upper, 2.3f, Black, 0.7f);
        }

        /// <summary>The mouth opens by its own numbers, so the jaw's drop isn't added twice.</summary>
        Vector2 Jawless(Vector2 p)
        {
            float jaw = p.y > 108 ? Mathf.Min(1, (p.y - 108) / 22) * 7 * _p[Part.MouthOpen] : 0;
            return Head(Turned(p) - new Vector2(0, jaw));
        }

        void FrontHair()
        {
            Strand(LockL, 3.4f, Black);
            Strand(LockL2, 2.6f, Black);
            _m.Shape(HairFrontR, _face, Hair, Ink);
            _m.Shade(HairShadeR, _face, Black);
            HairHighlights(6, HairLines.Length);
            _m.Shape(HairFrontL, _face, Hair, Ink);
            _m.Shade(HairShadeL, _face, Black);
            HairHighlights(0, 6);
        }

        void HairHighlights(int from, int to)
        {
            for (int i = from; i < to; i++)
                _m.Fold(HairLines[i].line, _face, HairLines[i].width, HairLines[i].warm ? HairWarm : HairLight);
        }

        // ---- The braid ----

        const int BraidJoints = 10;

        /// <summary>
        /// The braid hangs over her shoulder from behind her ear: plaits, a tie, and a loose tail.
        /// Its top goes with her head, the middle lies on her chest, and the end swings.
        /// </summary>
        void Braid()
        {
            Vector2 top = _backHair(new Vector2(166, 128)), rest = Body(new Vector2(170, 232)), end = Body(new Vector2(171, 312));
            float swing = _p[Part.BraidSwing], tip = _p[Part.BraidTip];
            for (int i = 0; i < BraidJoints; i++)
            {
                float t = (float)i / (BraidJoints - 1);
                var on = Vector2.Lerp(Vector2.Lerp(top, Body(new Vector2(163, 176)), Mathf.Min(1, t * 2)), rest, Mathf.SmoothStep(0, 1, t));
                _braid[i] = on + new Vector2(swing * t * t, 0);
            }

            // The loose end first, so the tie sits on it.
            Curve(_braid[BraidJoints - 1], (rest + end) / 2 + new Vector2(swing + (tip - swing) * 0.4f - 2, 0), end + new Vector2(tip, 0));
            _m.Band(_edge, TailWidths, Hair, Ink, 0, false);
            _m.ShadeBand(0.62f, 1, Black);
            _m.ShadeBand(0.16f, 0.3f, HairLight, 0.1f, 0.9f);
            _m.ShadeBand(0.42f, 0.52f, HairLight, 0.15f, 0.8f);
            _m.ShadeBand(0.05f, 0.1f, HairWarm, 0.2f, 0.7f);

            for (int i = 0; i < BraidJoints - 1; i++)
            {
                var along = (_braid[i + 1] - _braid[i]).normalized;
                var side = new Vector2(along.y, -along.x);
                float down = Mathf.Atan2(along.y, along.x) * Mathf.Rad2Deg;
                float lean = i % 2 == 0 ? 1 : -1, size = Mathf.Lerp(1.12f, 0.74f, (float)i / (BraidJoints - 2));
                var centre = _braid[i] + side * (lean * 6 * size);
                _m.Oval(centre, 16 * size, 10 * size, down + lean * 44, Hair, Ink);
                _m.ShadeOval(centre + along * 6 * size, 13 * size, 4.6f * size, down + lean * 44, Black);
                _m.ShadeOval(centre - along * 1.5f * size + side * lean * 1.5f, 11 * size, 1.3f * size, down + lean * 40, HairLight);
                _m.ShadeOval(centre - along * 4.2f * size + side * lean * 2, 9 * size, 0.9f * size, down + lean * 48, HairLight);
                _m.ShadeOval(centre - along * 6.6f * size + side * lean * 3, 6 * size, 0.8f * size, down + lean * 44, HairWarm);
            }
            _m.Oval(_braid[BraidJoints - 1], 6.4f, 4, 0, HairWarm, FineInk);
        }

        static readonly float[] TailWidths = { 5, 13, 16, 12, 1 };

        // ---- Small helpers ----

        /// <summary>The light's from the upper left, so shadow falls on whichever side of a limb faces down and right.</summary>
        static bool ShadeOnLeft(Vector2 from, Vector2 to)
        {
            var along = to - from;
            return along.y * 0.7f - along.x > 0;
        }

        void Spine(Vector2 from, Vector2 to, int points, float bow)
        {
            var side = new Vector2(to.y - from.y, from.x - to.x).normalized;
            _spine.Clear();
            for (int i = 0; i < points; i++)
            {
                float t = (float)i / (points - 1);
                _spine.Add(Vector2.Lerp(from, to, t) + side * (-bow * Mathf.Sin(Mathf.PI * t)));
            }
        }

        /// <summary>A curve through three points, left in <see cref="_edge"/>.</summary>
        void Curve(Vector2 a, Vector2 b, Vector2 c)
        {
            // The handle that makes a quadratic pass through b half way.
            var handle = 2 * b - (a + c) / 2;
            _edge.Clear();
            for (int i = 0; i <= 8; i++)
            {
                float t = i / 8f, u = 1 - t;
                _edge.Add(a * (u * u) + handle * (2 * u * t) + c * (t * t));
            }
        }

        readonly List<Vector2> _corners = new List<Vector2>(8);

        /// <summary>Rounds four points into a curve through them all.</summary>
        void Smooth(List<Vector2> points)
        {
            _corners.Clear();
            _corners.AddRange(points);
            points.Clear();
            int n = _corners.Count;
            for (int i = 0; i + 1 < n; i++)
            {
                Vector2 before = _corners[Mathf.Max(0, i - 1)], a = _corners[i], b = _corners[i + 1], after = _corners[Mathf.Min(n - 1, i + 2)];
                for (int s = 0; s < 4; s++)
                {
                    float t = s / 4f, t2 = t * t, t3 = t2 * t;
                    points.Add(0.5f * (2 * a + (b - before) * t + (2 * before - 5 * a + 4 * b - after) * t2 + (3 * a - before - 3 * b + after) * t3));
                }
            }
            points.Add(_corners[n - 1]);
        }

        static Color32 Rgb(int hex, byte alpha = 255) => new Color32((byte)(hex >> 16), (byte)(hex >> 8), (byte)hex, alpha);
    }
}
