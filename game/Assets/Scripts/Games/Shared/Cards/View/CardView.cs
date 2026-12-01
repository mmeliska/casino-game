using UnityEngine;
using UnityEngine.UI;

namespace Starflare.Cards.View
{
    /// <summary>
    /// One playing card, drawn from the deck's artwork in one of two ways. Flat, it faces you and
    /// fills its rectangle: for menus, lessons and records. On a felt
    /// (<see cref="FeltPerspective"/>), it lies on the table's surface as a four-sided shape in
    /// the picture's perspective, its face, edge and contact shadows all projected together, lit
    /// by the room (<see cref="CardLighting"/>). Its rectangle then covers the felt picture, so
    /// it moves and scales with the felt on every screen.
    ///
    /// The card's face is a grid of small quads rather than two triangles, so the art bends with
    /// the perspective instead of shearing along a diagonal. Turning over lifts the card along
    /// one long edge and the side showing changes halfway. Everything is one mesh on the deck's
    /// texture, so a table full of cards is drawn in one batch.
    /// </summary>
    public sealed class CardView : MaskableGraphic
    {
        /// <summary>The face's grid: quads across and up a card.</summary>
        const int Across = 4;

        const int Up = 6;

        /// <summary>
        /// How far a card rises as it turns over, as a share of standing on its edge: a dealer
        /// rolls it over low along the felt rather than flipping it upright.
        /// </summary>
        const float TurnRise = 0.2f;

        CardDeck _deck;
        FeltPerspective _felt;
        CardLighting _light = CardLighting.Neutral;
        Card _card;
        CardPose _pose = new CardPose(Vector2.zero, 0, true);
        float _alpha = 1;

        public Card Card => _card;

        public CardPose Pose => _pose;

        /// <summary>Faded out on its way to the tray; multiplies the graphic's colour.</summary>
        public float Alpha
        {
            get => _alpha;
            set
            {
                if (Mathf.Approximately(_alpha, value)) return;
                _alpha = value;
                SetVerticesDirty();
            }
        }

        public override Texture mainTexture => _deck?.Texture != null ? _deck.Texture : s_WhiteTexture;

        /// <summary>Makes a card under <paramref name="parent"/>, stretched over it; on that felt if one's given, else flat.</summary>
        public static CardView Make(Transform parent, CardDeck deck, FeltPerspective felt = null, CardLighting light = null)
        {
            var go = new GameObject("Card", typeof(RectTransform), typeof(CanvasRenderer));
            go.transform.SetParent(parent, false);
            var rect = (RectTransform)go.transform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            var view = go.AddComponent<CardView>();
            view.raycastTarget = false;
            view.Init(deck, felt, light);
            return view;
        }

        public void Init(CardDeck deck, FeltPerspective felt, CardLighting light)
        {
            _deck = deck;
            _felt = felt;
            _light = light ?? CardLighting.Neutral;
            SetMaterialDirty();
            SetVerticesDirty();
        }

        public void Show(Card card, CardPose pose)
        {
            _card = card;
            _pose = pose;
            name = card.ToString();
            SetVerticesDirty();
        }

        /// <summary>A flat card facing you, face up or down: for a menu or a lesson.</summary>
        public void Show(Card card, bool faceUp) => Show(card, new CardPose(Vector2.zero, 0, faceUp));

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            if (_deck == null) return;
            var rect = rectTransform.rect;
            if (rect.width <= 0 || rect.height <= 0) return;
            if (_felt != null) OnFelt(vh, rect);
            else Flat(vh, rect);
        }

        // ---- On the felt ----

        void OnFelt(VertexHelper vh, Rect rect)
        {
            var felt = _felt;
            var centre = felt.ToFelt(_pose.Spot);
            float width = felt.CardWidth * Mathf.Max(0.01f, _pose.Scale);
            float depth = width / CardDeck.Aspect;
            float turn = _pose.Turn * Mathf.Deg2Rad;
            float cos = Mathf.Cos(turn), sin = Mathf.Sin(turn);
            // Turning over: the card swings about its long axis, lifted so its low edge stays on the felt.
            float swing = (1 - Mathf.Clamp01(_pose.Face)) * Mathf.PI;
            float across = Mathf.Cos(swing), rise = Mathf.Sin(swing) * TurnRise;
            float lift = _pose.Lift * width + Mathf.Abs(rise) * width / 2;
            float vertical = felt.VerticalAt(centre);

            Vector3 Point(float u, float v, bool onFelt, Vector2 shift)
            {
                float x = u * width * across + shift.x, z = v * depth + shift.y;
                float y = onFelt ? 0 : lift + u * width * rise;
                // Clockwise on the felt as you look down: away from you turns to the right.
                return centre + new Vector3(x * cos + z * sin, y, -x * sin + z * cos);
            }

            Vector2 Local(Vector3 point)
            {
                var p = felt.Place(point, centre, vertical);
                return new Vector2(rect.xMin + p.x * rect.width, rect.yMin + (1 - p.y) * rect.height);
            }

            Color Lit(Vector3 point)
            {
                var p = felt.ToPicture(point);
                return _light.At(p, felt.Aspect);
            }

            // The shadows: a tight one right along the edges, and one cast from the lamp, both
            // further out and softer the higher the card is lifted.
            float half = width * Mathf.Abs(across) / 2, halfDepth = depth / 2;
            float raised = lift / width;
            Shadow(vh, Vector2.zero, width * (0.018f + 0.1f * raised), _light.ContactOpacity * (1 - Mathf.Clamp01(raised * 3)), half, halfDepth, Point, Local);
            var cast = _light.ShadowOffset * (1 + 4 * raised) * width;
            Shadow(vh, new Vector2(cast.x, -cast.y), width * _light.ShadowSoftness * (1 + 3 * raised), _light.ShadowOpacity, half, halfDepth, Point, Local);

            // The edge: the card's own shape, dropped a hair down the picture under its near side.
            float drop = _light.Thickness * width * felt.Scale(_pose.Spot) * rect.height * Mathf.Abs(across);
            if (drop > 0.05f)
                Grid(vh, CardDeck.Blank, false, (u, v) => Local(Point(u, v, false, Vector2.zero)) - new Vector2(0, drop),
                    (u, v) => Tinted(_light.Edge * Lit(Point(u, v, false, Vector2.zero))));

            // The face, or the back once it's turned past halfway (drawn mirrored back to reading order).
            bool face = across >= 0;
            var uv = face ? CardDeck.Face(_card) : CardDeck.Back;
            Grid(vh, uv, !face, (u, v) => Local(Point(u, v, false, Vector2.zero)), (u, v) => Tinted(Lit(Point(u, v, false, Vector2.zero))));
        }

        delegate Vector3 PointOf(float u, float v, bool onFelt, Vector2 shift);

        delegate Vector2 LocalOf(Vector3 point);

        /// <summary>
        /// A soft-edged shadow the card's shape on the felt, <paramref name="soft"/> either side of
        /// its edge: a three-by-three grid, dark inside and clear at its outer ring.
        /// </summary>
        /// <param name="shift">Where the shadow falls from the card, on the felt: x to the right, y away from you; the room's, whatever the card's turn.</param>
        void Shadow(VertexHelper vh, Vector2 shift, float soft, float opacity, float half, float halfDepth, PointOf point, LocalOf local)
        {
            if (opacity <= 0.001f) return;
            float inX = Mathf.Min(soft, half), inZ = Mathf.Min(soft, halfDepth);
            float[] xs = { -half - soft, -half + inX, half - inX, half + soft };
            float[] zs = { -halfDepth - soft, -halfDepth + inZ, halfDepth - inZ, halfDepth + soft };
            var offset = new Vector3(shift.x, 0, shift.y);
            int start = vh.currentVertCount;
            var uv = CardDeck.Solid;
            for (int j = 0; j < 4; j++)
                for (int i = 0; i < 4; i++)
                {
                    // The card's footprint, turned with it, then moved the room's way.
                    var at = point(0, 0, true, new Vector2(xs[i], zs[j])) + offset;
                    bool inner = (i == 1 || i == 2) && (j == 1 || j == 2);
                    var colour = new Color(0, 0, 0, inner ? opacity : 0);
                    vh.AddVert(local(at), Tinted(colour), uv);
                }
            for (int j = 0; j < 3; j++)
                for (int i = 0; i < 3; i++)
                {
                    int a = start + j * 4 + i;
                    vh.AddTriangle(a, a + 4, a + 5);
                    vh.AddTriangle(a, a + 5, a + 1);
                }
        }

        // ---- Flat ----

        void Flat(VertexHelper vh, Rect rect)
        {
            float w = rect.width, h = rect.height;
            if (w / h > CardDeck.Aspect) w = h * CardDeck.Aspect;
            else h = w / CardDeck.Aspect;
            w *= _pose.Scale;
            h *= _pose.Scale;
            float swing = (1 - Mathf.Clamp01(_pose.Face)) * Mathf.PI;
            float across = Mathf.Cos(swing);
            float turn = -_pose.Turn * Mathf.Deg2Rad;
            float cos = Mathf.Cos(turn), sin = Mathf.Sin(turn);
            var centre = rect.center;
            var light = Tinted(new Color(_light.Tint.r * _light.Brightness, _light.Tint.g * _light.Brightness, _light.Tint.b * _light.Brightness, _light.Tint.a));
            bool face = across >= 0;
            Grid(vh, face ? CardDeck.Face(_card) : CardDeck.Back, !face, (u, v) =>
            {
                float x = u * w * across, y = v * h;
                return centre + new Vector2(x * cos - y * sin, x * sin + y * cos);
            }, (u, v) => light);
        }

        // ---- Mesh ----

        Color32 Tinted(Color c)
        {
            var tint = color;
            return new Color(c.r * tint.r, c.g * tint.g, c.b * tint.b, c.a * tint.a * _alpha);
        }

        /// <summary>A card-shaped grid from u, v = -½ to ½, textured with the atlas cell <paramref name="uv"/>.</summary>
        static void Grid(VertexHelper vh, Rect uv, bool mirrored, System.Func<float, float, Vector2> at, System.Func<float, float, Color32> colour)
        {
            int start = vh.currentVertCount;
            for (int j = 0; j <= Up; j++)
                for (int i = 0; i <= Across; i++)
                {
                    float u = (float)i / Across - 0.5f, v = (float)j / Up - 0.5f;
                    float tu = mirrored ? 0.5f - u : u + 0.5f;
                    vh.AddVert(at(u, v), colour(u, v), new Vector2(uv.xMin + tu * uv.width, uv.yMin + (v + 0.5f) * uv.height));
                }
            for (int j = 0; j < Up; j++)
                for (int i = 0; i < Across; i++)
                {
                    int a = start + j * (Across + 1) + i;
                    vh.AddTriangle(a, a + Across + 1, a + Across + 2);
                    vh.AddTriangle(a, a + Across + 2, a + 1);
                }
        }
    }
}
