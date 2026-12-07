using System;
using UnityEngine;
using UnityEngine.UI;

namespace Starflare.Bowling
{
    /// <summary>
    /// What's drawn over the lane's textured surfaces (<see cref="LaneSurface"/>): the ink, like
    /// the rest of the game's art (the lanes' edges, the board joints, the foul line, the dots
    /// and arrows), the capping and the pit, the racks on the lanes either side, and the ball and
    /// pins where the sim puts them. All through the same projection as the surfaces, so a board
    /// on screen is a board in the sim. It decides nothing.
    /// </summary>
    public sealed class LaneView : MaskableGraphic
    {
        static readonly Color Ink = new Color(0.04f, 0.03f, 0.03f, 0.92f);
        static readonly Color Hood = new Color(0.12f, 0.09f, 0.07f);

        /// <summary>The deck lights' warmth on the pins and, as it gets there, the ball.</summary>
        static readonly Color DeckWarmth = new Color(1f, 0.93f, 0.82f);

        /// <summary>The ball while it rolls, in the lane's frame; null when it's on the approach or gone.</summary>
        public Vec2? Ball;
        public Color BallColour = Color.red;

        /// <summary>The pins standing at rest.</summary>
        public PinDeck Deck;

        /// <summary>
        /// The moment of the hit to show on your lane, from the pin sim, as the close-up shows it
        /// (Mike, 2026-12-07: the pins moved only in the close-up): the standing pins where they've
        /// been knocked to, the fallen ones lying down; null at rest. <see cref="Deck"/> is the
        /// rack the ball was rolled at.
        /// </summary>
        public PinFrame? Hit;

        /// <summary>The board the aim sweep is on, the bowler's count; null when not aiming.</summary>
        public double? AimBoard;

        public Hand Hand;

        /// <summary>A full rack, for the lanes either side.</summary>
        PinDeck _rack;

        SpriteQuads _pins, _ball, _aim, _lamps;
        LaneGlow _glow, _aimGlow, _ballShine;
        SpinningBall _spinning;

        /// <summary>The board your ball's on, the bowler's count: where the aim arrow swings from.</summary>
        public int StandBoard = LaneGeometry.MiddleBoard;

        /// <summary>
        /// The space the layout leaves the lane, between the scores and the meters: it places the
        /// lane, which is drawn over the whole of this view (the screen).
        /// </summary>
        public RectTransform Frame;

        readonly System.Collections.Generic.List<Graphic> _under = new System.Collections.Generic.List<Graphic>();
        Rect _lastFrame;

        LaneProjection View => ProjectionOver(rectTransform.rect);

        /// <summary>The lanes as drawn now, in this view's space: where the far end, the mural and the lights fall.</summary>
        public LaneProjection Projection => View;

        /// <summary>The projection for a rect the size of this view (the surfaces under it share it).</summary>
        internal LaneProjection ProjectionOver(Rect bounds) => new LaneProjection(bounds, FrameRect(), EyeFt);

        /// <summary>How the lanes are lit and coloured (phase 7d's knobs); setting it redraws everything.</summary>
        public LaneLook Look
        {
            get => _look;
            set
            {
                _look = value ?? new LaneLook();
                if (_glow != null) _glow.Look = _look;
                Redraw();
            }
        }

        LaneLook _look = new LaneLook();

        /// <summary>How far behind the foul line the eye is (<see cref="LaneProjection.DefaultEye"/>); set it, then redraw.</summary>
        public double EyeFt = LaneProjection.DefaultEye;

        /// <summary>The frame in this view's space; the whole view if there's no frame.</summary>
        Rect FrameRect()
        {
            if (Frame == null) return rectTransform.rect;
            var r = Frame.rect;
            Vector2 min = rectTransform.InverseTransformPoint(Frame.TransformPoint(r.min));
            Vector2 max = rectTransform.InverseTransformPoint(Frame.TransformPoint(r.max));
            var frame = Rect.MinMaxRect(min.x, min.y, max.x, max.y);
            return frame.width > 1 && frame.height > 1 ? frame : rectTransform.rect;
        }

        /// <summary>A surface drawn under this view, through its projection: redrawn with it.</summary>
        public void AddUnder(Graphic surface) => _under.Add(surface);

        /// <summary>Redraws if the layout has moved the frame since the last look; call every frame.</summary>
        public void FollowFrame()
        {
            var frame = FrameRect();
            if (frame == _lastFrame) return;
            _lastFrame = frame;
            Redraw();
        }

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            var r = rectTransform.rect;
            if (r.width <= 0 || r.height <= 0) return;
            var view = View;
            int n = LaneProjection.Neighbours;
            double pitch = LaneProjection.Pitch, room = (n + 0.5) * pitch;

            // The capping between lanes, then the pit across the far end of all of them.
            for (int lane = -n; lane < n; lane++)
            {
                double mid = (lane + 0.5) * pitch;
                Strip(vh, view, 0, LaneGeometry.PitFt, mid - LaneProjection.Capping / 2, mid + LaneProjection.Capping / 2,
                    new Color(0.2f, 0.13f, 0.08f), Math.Max(LaneProjection.Dim(lane), LaneProjection.Dim(lane + 1)));
            }
            Strip(vh, view, LaneGeometry.PitFt, LaneProjection.FarFt, -room, room, BallLook.Pit, 1, false);
            // The pit behind the pins, dark up to the masking panel's foot; under the mural, each
            // lane's hood with its deck light along its underside (the glow adds the light's spill).
            Shapes.Quad(vh, new Vector2(r.xMin, view.FarY), new Vector2(r.xMin, view.MaskingY),
                new Vector2(r.xMax, view.MaskingY), new Vector2(r.xMax, view.FarY), BallLook.Pit);
            foreach (var light in LaneLights.All)
                if (light.Kind == LaneLightKind.Deck) HoodOver(vh, view, light);
            // The mural faded back, so it sits behind the pins as the mock-up's does (phase 7d).
            if (_look.MuralFade > 0)
            {
                float muralTop = Mathf.Min(r.yMax, view.MaskingTopY);
                Shapes.Quad(vh, new Vector2(r.xMin, view.MaskingY), new Vector2(r.xMin, muralTop),
                    new Vector2(r.xMax, muralTop), new Vector2(r.xMax, view.MaskingY), new Color(0.07f, 0.06f, 0.07f, Mathf.Clamp01(_look.MuralFade)));
            }
            Shapes.Line(vh, new Vector2(r.xMin, view.MaskingY), new Vector2(r.xMax, view.MaskingY), 4, Ink);
            // The masking panel's top edge, against the wall above it (a surface, under this).
            if (view.MaskingTopY < r.yMax)
                Shapes.Line(vh, new Vector2(r.xMin, view.MaskingTopY), new Vector2(r.xMax, view.MaskingTopY), 4, Ink);

            // Ink: every lane's edges and its gutters' outer edges; your lane's board joints.
            for (int lane = -n; lane <= n; lane++)
            {
                double centre = lane * pitch;
                foreach (double x in new[] { LaneGeometry.HalfWidth, -LaneGeometry.HalfWidth, LaneGeometry.KickbackX, -LaneGeometry.KickbackX })
                    InkLine(vh, view, centre + x, 0, LaneGeometry.PitFt, 0.012, Ink, false);
            }
            // The gutters glossy: one hard highlight down each, dimmer on the lanes further out (phase 7d).
            for (int lane = -n; lane <= n; lane++)
            {
                double centre = lane * pitch, along = LaneGeometry.HalfWidth + (LaneGeometry.KickbackX - LaneGeometry.HalfWidth) * 0.35;
                var shine = new Color(GutterShine.r, GutterShine.g, GutterShine.b, GutterShine.a * LaneProjection.Dim(lane));
                InkLine(vh, view, centre + along, 0, LaneGeometry.PitFt, 0.008, shine, false);
                InkLine(vh, view, centre - along, 0, LaneGeometry.PitFt, 0.008, shine, false);
            }
            // The board joints, clear (phase 7d; they were faint at 0.3).
            var joint = new Color(0.25f, 0.15f, 0.06f, 0.42f);
            for (int b = 1; b < LaneGeometry.Boards; b++)
                InkLine(vh, view, LaneGeometry.HalfWidth - b * LaneGeometry.BoardWidth, 0, 46, 0.003, joint, true);

            // The foul line across every lane and approach.
            Strip(vh, view, -0.1, 0.1, -room, room, Ink, 1, false);

            foreach (int board in LaneGeometry.DotBoards) Dot(vh, view, board, LaneGeometry.DotsFt);
            foreach (int board in LaneGeometry.ApproachDotBoards) Dot(vh, view, board, LaneGeometry.ApproachDotsFt);
            foreach (int board in LaneGeometry.Arrows)
            {
                Arrow(vh, view, board, LaneGeometry.ArrowWidthBoards / 2 + 0.35, LaneGeometry.ArrowLengthFt + 0.25, Ink);
                Arrow(vh, view, board, LaneGeometry.ArrowWidthBoards / 2, LaneGeometry.ArrowLengthFt, BallLook.Mark);
            }
            foreach (int board in LaneGeometry.RangeFinderBoards)
                Strip(vh, view, LaneGeometry.RangeFindersFromFt, LaneGeometry.RangeFindersToFt,
                    Lane(board + 0.3, 0).X, Lane(board - 0.3, 0).X, BallLook.Mark, 1, false);

        }

        /// <summary>The highlight down each gutter.</summary>
        static readonly Color GutterShine = new Color(0.86f, 0.8f, 0.7f, 0.45f);

        /// <summary>
        /// A lane's hood: a dark box hanging under the mural. Its light is seen by what it lights,
        /// the glow's spill and the pins, not as a line: the gold strip along its foot is gone
        /// (phase 7d, from the mock-up).
        /// </summary>
        static void HoodOver(VertexHelper vh, LaneProjection view, LaneLight light)
        {
            var under = light.On(view);
            float half = view.Px(LaneProjection.Pitch / 2 * 0.97, light.Ft);
            float top = view.MaskingY;
            Shapes.Quad(vh, new Vector2(under.x - half, under.y), new Vector2(under.x - half, top),
                new Vector2(under.x + half, top), new Vector2(under.x + half, under.y), Hood);
        }

        /// <summary>
        /// Adds the layers over the lane, back to front: the glow, the pins, the lamps hung over
        /// the lanes, the rolling ball and the aim. The pins and ball are drawn from their sprites
        /// (or in shapes while they aren't in); the lamps only once their picture is in, and their
        /// glow with them. There's no ball return (Mike, 2026-12-07).
        /// Call once, before anything else goes on the lane.
        /// </summary>
        public void AddLayers(Sprite pinUp, Sprite lamp = null)
        {
            _glow = LaneGlow.Make(transform, ProjectionOver);
            _glow.Lamps = lamp != null;
            _pins = SpriteQuads.Make(transform, "Pins", DrawPins);
            _pins.Sprite = pinUp;
            _lamps = SpriteQuads.Make(transform, "Lamps", DrawLamps);
            _lamps.Sprite = lamp;
            _ball = SpriteQuads.Make(transform, "Rolling Ball", DrawBall);
            _spinning = SpinningBall.Make(transform, "Spinning Ball", 35, r =>
            {
                var (show, centre, radius) = BallPlace(ProjectionOver(r));
                return (show, centre, radius, BallTurn);
            });
            // A soft shine on the rolling ball's upper side, added on (phase 7d).
            _ballShine = LaneGlow.Make(transform, "Ball Shine", ProjectionOver, (vh, view) =>
            {
                var (show, centre, radius) = BallPlace(view);
                if (show) BallShine(vh, centre, radius);
            });
            _aimGlow = LaneGlow.Make(transform, "Aim Glow", ProjectionOver, AimGlow);
            _aim = SpriteQuads.Make(transform, "Aim Arrow", (vh, r, layer) =>
            {
                if (AimBoard.HasValue) AimArrow(vh, ProjectionOver(r), AimBoard.Value);
            });
        }

        /// <summary>How wide a lamp's shade is, in metres.</summary>
        /// <remarks>Drawn smaller than a real shade (it was 0.55 m), so the lamps read as hung further out over the lanes (Mike, 2026-12-07).</remarks>
        public const double LampWidth = 0.38;

        /// <summary>The bulb's height up the lamp's picture, as a share of it: the light hangs there.</summary>
        const float LampBulb = 0.15f;

        /// <summary>
        /// A lamp over every lane (<see cref="LaneLights"/>), its bulb where the light is, the
        /// lanes furthest out first and dimmer; only once its picture is in.
        /// </summary>
        void DrawLamps(VertexHelper vh, Rect r, SpriteQuads layer)
        {
            if (layer.Sprite == null) return;
            var view = ProjectionOver(r);
            for (int out_ = LaneProjection.Neighbours; out_ >= 0; out_--)
                foreach (int lane in out_ == 0 ? new[] { 0 } : new[] { -out_, out_ })
                {
                    var lamp = LaneLights.Lamp(lane);
                    var bulb = lamp.On(view);
                    float width = view.Px(LampWidth, lamp.Ft), height = width * layer.Aspect;
                    float s = lamp.Strength;
                    layer.Box(vh, new Rect(bulb.x - width / 2, bulb.y - height * LampBulb, width, height), new Color(s, s, s, 1));
                }
        }

        /// <summary>Are the lamps drawn (their picture is in)?</summary>
        public bool LampsShown => _lamps != null && _lamps.Sprite != null;

        /// <summary>Redraws only the aim's arrow: it moves every frame while the aim runs.</summary>
        public void RedrawAim()
        {
            if (_aimGlow != null) _aimGlow.Redraw();
            if (_aim != null) _aim.Redraw();
        }

        /// <summary>How the rolling ball is turned now (<see cref="BallSpin"/>).</summary>
        public Turn BallTurn = Turn.None;

        /// <summary>The rolling ball's surface for this delivery (<see cref="LaneArt.SurfaceFor"/>).</summary>
        public Texture BallSurface
        {
            set { if (_spinning != null) _spinning.Surface = value; }
        }

        /// <summary>The racks on the lanes either side, farthest first, then yours.</summary>
        void DrawPins(VertexHelper vh, Rect r, SpriteQuads layer)
        {
            var view = ProjectionOver(r);
            var rack = _rack ??= PinDeck.Exact(0);
            double pitch = LaneProjection.Pitch;
            // Every rack, the lanes furthest out first, then yours: first their reflections in the
            // lane (phase 7d), then the pins over them.
            var pins = new System.Collections.Generic.List<(Vec2 at, Color light)>();
            for (int lane = LaneProjection.Neighbours; lane >= 1; lane--)
                foreach (int side in new[] { -1, 1 })
                {
                    // The racks either side nearly as bright as yours, as the mock-up's are (phase 7d; they were 0.8 of the lane's light).
                    var dim = DeckWarmth * Mathf.Lerp(1, LaneProjection.Dim(lane), 0.6f);
                    for (int i = PinDeck.Pins - 1; i >= 0; i--)
                        pins.Add((rack.PositionOf(i) + new Vec2(side * lane * pitch, 0), dim));
                }
            var fallen = new System.Collections.Generic.List<(Vec2 at, Vec2 from)>();
            if (Deck != null && Hit.HasValue)
            {
                // The hit on your lane: each pin where the sim has it, the far ones first.
                var frame = Hit.Value;
                var order = new System.Collections.Generic.List<int>();
                for (int i = 0; i < PinDeck.Pins; i++)
                    if (Deck.IsStanding(i) && LaneGeometry.Feet(frame.Pins[i].Y) < LaneGeometry.PitFt) order.Add(i);
                order.Sort((a, b) => frame.Pins[b].Y.CompareTo(frame.Pins[a].Y));
                foreach (int i in order)
                    if (frame.Down[i]) fallen.Add((frame.Pins[i], Deck.PositionOf(i)));
                    else pins.Add((frame.Pins[i], DeckWarmth));
            }
            else if (Deck != null)
                for (int i = PinDeck.Pins - 1; i >= 0; i--)
                    if (Deck.IsStanding(i)) pins.Add((Deck.PositionOf(i), DeckWarmth));
            if (layer.Sprite != null && _look.Mirror > 0)
                foreach (var (at, light) in pins) Mirror(vh, view, layer, at, light, _look.Mirror);
            foreach (var (at, from) in fallen) Fallen(vh, view, layer, at, from);
            foreach (var (at, light) in pins) Pin(vh, view, layer, at, light);
        }

        /// <summary>
        /// A knocked-down pin on your lane during the hit: the upright picture turned to lie on its
        /// side the way it was knocked, a little darker in the shadow under the rack.
        /// </summary>
        static void Fallen(VertexHelper vh, LaneProjection view, SpriteQuads layer, Vec2 at, Vec2 from)
        {
            var box = PinBox(view, layer, at);
            float w = box.width;
            var centre = new Vector2(box.center.x, box.yMin + w * 0.35f);
            var tint = DeckWarmth * 0.82f;
            tint.a = 1;
            if (layer.Sprite == null)
            {
                Shapes.Box(vh, new Rect(centre.x - box.height / 2, centre.y - w * 0.3f, box.height, w * 0.6f), BallLook.Pin * tint);
                return;
            }
            // Head toward where it was knocked; across the lane it lies flat, down the lane foreshortened.
            double dx = at.X - from.X, dy = at.Y - from.Y;
            float degrees = Mathf.Abs((float)dx) < 1e-4f && Mathf.Abs((float)dy) < 1e-4f ? 90 : (dx < 0 ? -90 : 90);
            float along = Mathf.Lerp(1f, 0.45f, Mathf.Clamp01((float)(Mathf.Abs((float)dy) / (Mathf.Abs((float)dx) + Mathf.Abs((float)dy) + 1e-6f))));
            layer.Turned(vh, centre, w * 0.95f, box.height * along, degrees, tint);
        }

        /// <summary>How much of a pin's height its reflection takes, down the lane toward you.</summary>
        const float MirrorSquash = 0.45f;

        /// <summary>A pin's reflection in the oiled deck: its picture upside down under its foot, squashed and fading.</summary>
        static void Mirror(VertexHelper vh, LaneProjection view, SpriteQuads layer, Vec2 at, Color light, float strength)
        {
            var box = PinBox(view, layer, at);
            layer.Mirrored(vh, box, MirrorSquash, new Color(light.r, light.g, light.b, strength), new Color(light.r, light.g, light.b, 0));
        }

        /// <summary>Where a pin's picture goes: a little wider than its belly, its foot just under the spot.</summary>
        static Rect PinBox(LaneProjection view, SpriteQuads layer, Vec2 at)
        {
            double ft = LaneGeometry.Feet(at.Y);
            var foot = view.Project(at);
            float w = view.Px(PinDeck.PinRadius, ft);
            float width = w * 2.3f, height = width * layer.Aspect;
            return new Rect(foot.x - width / 2, foot.y - w * 0.3f, width, height);
        }

        /// <summary>The rolling ball's ink ring (and its colour, if there's no surface to spin); the sphere goes over it.</summary>
        void DrawBall(VertexHelper vh, Rect r, SpriteQuads layer)
        {
            var (show, centre, radius) = BallPlace(ProjectionOver(r));
            if (!show) return;
            Shapes.Circle(vh, centre, radius + Mathf.Max(1.5f, radius * 0.12f), Ink, 1f, 28);
            var colour = BallColour * BallLight();
            colour.a = BallColour.a;
            Shapes.Circle(vh, centre, radius, colour, 1f, 28);
        }

        /// <summary>Where the rolling ball is drawn: resting on the lane at its point, as big as it is there.</summary>
        (bool show, Vector2 centre, float radius) BallPlace(LaneProjection view)
        {
            if (!Ball.HasValue) return (false, default, 0);
            var at = Ball.Value;
            float radius = view.Px(0.108, LaneGeometry.Feet(at.Y));
            return (true, view.Project(at) + new Vector2(0, radius * 0.6f), radius);
        }

        /// <summary>
        /// The light on the rolling ball: plain down the lane, warming as it nears the deck lights
        /// (a tint, nothing more).
        /// </summary>
        public Color BallLight()
        {
            if (!Ball.HasValue) return Color.white;
            float t = Mathf.Clamp01((float)((LaneGeometry.Feet(Ball.Value.Y) - 44) / (LaneGeometry.HeadPinFt - 44)));
            return Color.Lerp(Color.white, DeckWarmth, t);
        }

        /// <summary>A pin standing on its spot in this light: its picture, or a shape outlined in ink.</summary>
        static void Pin(VertexHelper vh, LaneProjection view, SpriteQuads layer, Vec2 at, Color light)
        {
            double ft = LaneGeometry.Feet(at.Y);
            var foot = view.Project(at);
            float w = view.Px(PinDeck.PinRadius, ft);
            if (layer.Sprite != null)
            {
                // The picture's pin, outline and all, a little wider than the pin's belly.
                layer.Box(vh, PinBox(view, layer, at), new Color(light.r, light.g, light.b, 1));
                return;
            }
            float h = w * 3.2f, edge = Mathf.Max(1f, w * 0.18f);
            Color body = BallLook.Pin * light, neck = BallLook.PinNeck * light, ink = Ink;
            body.a = neck.a = 1;
            Shapes.Circle(vh, foot + new Vector2(0, h * 0.35f), w + edge, ink, 1.4f, 14);
            Shapes.Circle(vh, foot + new Vector2(0, h * 0.85f), w * 0.55f + edge, ink, 1.1f, 10);
            Shapes.Circle(vh, foot + new Vector2(0, h * 0.35f), w, body, 1.4f, 14);
            Shapes.Box(vh, new Rect(foot.x - w * 0.45f, foot.y + h * 0.55f, w * 0.9f, h * 0.18f), neck);
            Shapes.Circle(vh, foot + new Vector2(0, h * 0.85f), w * 0.55f, body, 1.1f, 10);
        }

        /// <summary>
        /// A ball's shine: a soft white highlight on its upper left, where the lamps catch it
        /// (phase 7d). The rolling ball's and the one waiting on the approach.
        /// </summary>
        public static void BallShine(VertexHelper vh, Vector2 centre, float radius) =>
            LaneGlow.Soft(vh, centre + new Vector2(-0.32f * radius, 0.38f * radius), radius * 0.42f, radius * 0.32f, new Color(1, 0.97f, 0.92f, 0.55f));

        /// <summary>How many chevrons the aim is drawn with.</summary>
        public const int Chevrons = 5;

        /// <summary>A chevron's half-width across and its length down the lane, in metres, before it shrinks down the lane.</summary>
        const double ChevronHalf = 0.075, ChevronLength = 0.45;

        /// <summary>
        /// Where each of the aim's chevrons sits on the lane: evenly from your ball to where the
        /// aim crosses the lane's arrows, the last on the crossing; which way it points; and how
        /// big and how strong it is, each a little smaller and fainter down the lane.
        /// </summary>
        public (Vec2 at, Vec2 along, Vec2 across, double size, float fade)[] ChevronPlaces(double aim)
        {
            var from = Lane(StandBoard, 0);
            var over = Lane(aim, LaneGeometry.ArrowFt(aim));
            var d = over - from;
            double length = Math.Sqrt(d.X * d.X + d.Y * d.Y);
            var along = new Vec2(d.X / length, d.Y / length);
            var across = new Vec2(along.Y, -along.X);
            var places = new (Vec2, Vec2, Vec2, double, float)[Chevrons];
            for (int i = 0; i < Chevrons; i++)
                places[i] = (from + d * ((i + 1) / (double)Chevrons), along, across, 1 - 0.1 * i, 1 - 0.13f * i);
            return places;
        }

        /// <summary>
        /// The aim: a row of teal chevrons from your ball to where it crosses the lane's arrows,
        /// inked under like the rest of the lane's marks, swinging from the board your ball's on
        /// while the aim runs. The teal is the speed bar's cool end (Mike, 2026-12-06; it was a
        /// short gold arrow and a dot).
        /// </summary>
        void AimArrow(VertexHelper vh, LaneProjection view, double aim)
        {
            var places = ChevronPlaces(aim);
            foreach (var c in places)
            {
                var ink = Ink;
                ink.a *= c.fade;
                Chevron(vh, view, c, 4, ink);
            }
            foreach (var c in places)
            {
                var teal = Starflare.Ui.UiKit.Teal;
                teal.a = c.fade;
                Chevron(vh, view, c, 0, teal);
            }
        }

        /// <summary>One chevron, pointing down the lane, its arms this many pixels wider than its own (for the ink under it).</summary>
        static void Chevron(VertexHelper vh, LaneProjection view, (Vec2 at, Vec2 along, Vec2 across, double size, float fade) c, float wider, Color colour)
        {
            double half = ChevronHalf * c.size, length = ChevronLength * c.size;
            var tip = view.Project(c.at + c.along * (length / 2));
            var left = view.Project(c.at - c.along * (length / 2) + c.across * half);
            var right = view.Project(c.at - c.along * (length / 2) - c.across * half);
            float width = Mathf.Max(3f, view.Px(0.022 * c.size, LaneGeometry.Feet(c.at.Y))) + wider;
            Shapes.Line(vh, left, tip, width, colour);
            Shapes.Line(vh, right, tip, width, colour);
            Shapes.Circle(vh, tip, width / 2, colour, 1, 10);
        }

        /// <summary>The chevrons' teal glow, on the aim's own additive layer under them.</summary>
        void AimGlow(VertexHelper vh, LaneProjection view)
        {
            if (!AimBoard.HasValue) return;
            foreach (var c in ChevronPlaces(AimBoard.Value))
            {
                double length = ChevronLength * c.size;
                var front = view.Project(c.at + c.along * (length / 2));
                var back = view.Project(c.at - c.along * (length / 2));
                float across = view.Px(ChevronHalf * c.size * 2.4, LaneGeometry.Feet(c.at.Y));
                float up = Mathf.Abs(front.y - back.y) * 1.3f + across * 0.3f;
                var teal = Starflare.Ui.UiKit.Teal;
                teal.a = 0.35f * c.fade;
                LaneGlow.Soft(vh, view.Project(c.at), across, up, teal);
            }
        }

        /// <summary>An arrow on its board in the V, pointing down the lane: this long, this many boards either side of its middle at the base.</summary>
        void Arrow(VertexHelper vh, LaneProjection view, int board, double halfBoards, double lengthFt, Color colour)
        {
            double ft = LaneGeometry.ArrowFt(board);
            var tip = view.Project(Lane(board, ft + lengthFt / 2));
            var left = view.Project(Lane(board + halfBoards, ft - lengthFt / 2));
            var right = view.Project(Lane(board - halfBoards, ft - lengthFt / 2));
            Shapes.Triangle(vh, left, tip, right, colour);
        }

        /// <summary>A guide dot, ¾ in across, outlined in ink.</summary>
        void Dot(VertexHelper vh, LaneProjection view, int board, double ft)
        {
            var at = view.Project(Lane(board, ft));
            float radius = Mathf.Max(1.5f, view.Px(0.75 / 2 * LaneGeometry.MetresPerInch, ft) * 1.4f);
            Shapes.Circle(vh, at, radius + 1.5f, Ink, 0.5f, 10);
            Shapes.Circle(vh, at, radius, BallLook.Mark, 0.5f, 10);
        }

        /// <summary>
        /// A line down the lanes at one x, in short pieces because the projection bends it; this
        /// thick in metres, never under a pixel, and fading out down the lane if asked, so the
        /// board joints don't shimmer where they crowd together.
        /// </summary>
        static void InkLine(VertexHelper vh, LaneProjection view, double x, double fromFt, double toFt, double metres, Color colour, bool fade)
        {
            var rows = LaneProjection.Rows(fromFt, toFt, 2);
            for (int k = 0; k + 1 < rows.Length; k++)
            {
                double ft = (rows[k] + rows[k + 1]) / 2;
                var c = colour;
                if (fade) c.a *= Mathf.Clamp01(1 - (float)((ft - fromFt) / (toFt - fromFt)));
                if (c.a <= 0.01f) continue;
                Shapes.Line(vh, view.Project(x, rows[k]), view.Project(x, rows[k + 1]), Mathf.Max(1f, view.Px(metres, ft)), c);
            }
        }

        /// <summary>A band across the lanes between two feet and two x's (metres), lit like the lane.</summary>
        static void Strip(VertexHelper vh, LaneProjection view, double fromFt, double toFt, double fromX, double toX, Color colour, float dim, bool lit = true)
        {
            var rows = LaneProjection.Rows(fromFt, toFt, 3);
            for (int k = 0; k + 1 < rows.Length; k++)
            {
                float light = lit ? LaneProjection.Light(rows[k]) * dim : 1;
                var c = new Color(colour.r * light, colour.g * light, colour.b * light, colour.a);
                Shapes.Quad(vh, view.Project(fromX, rows[k]), view.Project(fromX, rows[k + 1]), view.Project(toX, rows[k + 1]), view.Project(toX, rows[k]), c);
            }
        }

        /// <summary>A point on the lane by the bowler's board count.</summary>
        Vec2 Lane(double board, double feet)
        {
            double laneBoard = Hand == Hand.Right ? board : LaneGeometry.Mirror(board);
            return LaneGeometry.Point(laneBoard, feet);
        }

        /// <summary>Where a lane point (metres, the lane's frame) falls in this view's rect.</summary>
        public Vector2 Project(Vec2 at) => View.Project(at);

        /// <summary>Screen units per metre across, at a depth.</summary>
        public double PxPerMetre(double ft) => View.PxPerMetre(ft);

        /// <summary>The lane's x (metres) under a point of this rect at a depth: the approach ball's drag.</summary>
        public double LaneXAt(float localX, double ft) => View.LaneXAt(localX, ft);

        /// <summary>The ball's size on the approach, for the ball you drag.</summary>
        public float BallPx(double ft) => View.Px(0.108, ft);

        /// <summary>Redraws: call when anything it shows has moved.</summary>
        public void Redraw()
        {
            SetVerticesDirty();
            foreach (var surface in _under) surface.SetVerticesDirty();
            if (_pins != null) _pins.Redraw();
            if (_glow != null) _glow.Redraw();
            if (_ball != null) _ball.Redraw();
            if (_spinning != null)
            {
                _spinning.color = BallLight();
                _spinning.Redraw();
            }
            if (_aimGlow != null) _aimGlow.Redraw();
            if (_aim != null) _aim.Redraw();
            if (_ballShine != null) _ballShine.Redraw();
            if (_lamps != null) _lamps.Redraw();
        }

        protected override void OnRectTransformDimensionsChange()
        {
            base.OnRectTransformDimensionsChange();
            SetVerticesDirty();
        }
    }
}
