using UnityEngine;
using UnityEngine.UI;

namespace Starflare.Bowling
{
    /// <summary>
    /// The light on the lanes, added on over the lane's ink and under the pins ("The look pass",
    /// phase 2): each deck light's reflection running down its lane from the pit, gone by the
    /// arrows; a faint sheen down every lane; a halo under each hood and over each rack; and,
    /// once the lamps are drawn (phase 3), a halo round each lamp and its reflection. All
    /// placed from <see cref="LaneLights"/> through the lane's projection, drawn with one soft
    /// texture made here and the additive shader, so there's no art to wait for. Kept to
    /// <see cref="QuadBudget"/> quads: additive overdraw is what costs on a phone. The lamps'
    /// glows only show with the lamps themselves, so nothing glows in mid-air.
    /// </summary>
    public sealed class LaneGlow : MaskableGraphic
    {
        /// <summary>The most quads the glow may draw in one go.</summary>
        public const int QuadBudget = 80;

        /// <summary>How far down the lane a deck light's reflection reaches, and how bright it is there: gone by the arrows.</summary>
        static readonly double[] ReflectionFt = { LaneGeometry.PitFt, 50, 34, LaneGeometry.MiddleArrowFt };
        static readonly float[] ReflectionStrength = { 0.42f, 0.2f, 0.06f, 0 };

        /// <summary>A lamp's reflection: from under it toward you, faint, and how far it runs.</summary>
        const float LampReflectionStrength = 0.14f;
        const double LampReflectionFt = 16;

        /// <summary>Half the reflection's width, in metres: a soft band down the middle of the lane.</summary>
        const double ReflectionHalf = 0.3;

        /// <summary>The sheen: broad and faint, from just past the foul line to the deck.</summary>
        static readonly double[] SheenFt = { 2, LaneGeometry.HeadPinFt };
        static readonly float[] SheenStrength = { 0.03f, 0.08f };

        System.Func<Rect, LaneProjection> _source;
        System.Action<VertexHelper, LaneProjection> _draw;
        Texture2D _falloff;
        Material _material;

        /// <summary>The room's glow (the lights' reflections, sheen and halos), stretched over its parent, placed by <paramref name="source"/>.</summary>
        public static LaneGlow Make(Transform parent, System.Func<Rect, LaneProjection> source) => Make(parent, "Glow", source, null);

        /// <summary>
        /// A glow layer of its own, drawn by <paramref name="draw"/> (the aim's, which moves every
        /// frame while the aim runs, so the room's glow isn't rebuilt with it).
        /// </summary>
        public static LaneGlow Make(Transform parent, string name, System.Func<Rect, LaneProjection> source, System.Action<VertexHelper, LaneProjection> draw)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(LaneGlow));
            go.transform.SetParent(parent, false);
            var rect = (RectTransform)go.transform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            var glow = go.GetComponent<LaneGlow>();
            glow.raycastTarget = false;
            glow._source = source;
            glow._draw = draw;
            glow._falloff = MakeFalloff();
            glow._material = Starflare.Ui.Additive.MakeMaterial($"Lane {name}");
            glow.material = glow._material;
            glow.enabled = glow._material != null;
            return glow;
        }

        public override Texture mainTexture => _falloff != null ? _falloff : s_WhiteTexture;

        /// <summary>Is it drawn additively (false if the shader's missing from the build)?</summary>
        public bool Additive => _material != null;

        /// <summary>Are the lamps drawn? Their halos and reflections only show with them.</summary>
        public bool Lamps
        {
            get => _lamps;
            set
            {
                if (_lamps == value) return;
                _lamps = value;
                SetVerticesDirty();
            }
        }

        bool _lamps;

        /// <summary>The lane's look: how glossy the streaks are and how pale the sheen (phase 7d).</summary>
        public LaneLook Look
        {
            get => _look;
            set
            {
                _look = value ?? new LaneLook();
                SetVerticesDirty();
            }
        }

        LaneLook _look = new LaneLook();

        public void Redraw() => SetVerticesDirty();

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            var r = rectTransform.rect;
            if (r.width <= 0 || r.height <= 0 || _source == null) return;
            if (_draw != null) _draw(vh, _source(r));
            else Build(vh, _source(r), _lamps, _look);
        }

        /// <summary>The glow's quads for this view; public so the budget can be checked.</summary>
        public static void Build(VertexHelper vh, LaneProjection view, bool lamps, LaneLook look = null)
        {
            look ??= new LaneLook();
            foreach (var light in LaneLights.All)
            {
                if (light.Kind == LaneLightKind.Lamp)
                {
                    if (!lamps) continue;
                    LampHalo(vh, view, light);
                    Band(vh, view, light.X, ReflectionHalf, light.Ft, light.Ft - LampReflectionFt,
                        Lit(light, LampReflectionStrength * look.Gloss), Lit(light, 0));
                    continue;
                }
                Reflection(vh, view, light, look.Gloss);
                Sheen(vh, view, light, look.Pale);
                HoodHalo(vh, view, light);
                RackHalo(vh, view, light);
            }
        }

        /// <summary>The glow round a lamp's bulb.</summary>
        static void LampHalo(VertexHelper vh, LaneProjection view, LaneLight light)
        {
            var at = light.On(view);
            // As much bigger than the shade as it was at the old size.
            float radius = view.Px(0.45 * LaneView.LampWidth / 0.55, light.Ft);
            Soft(vh, new Rect(at.x - radius, at.y - radius, 2 * radius, 2 * radius), Lit(light, 0.45f));
        }

        /// <summary>The deck light on the oiled lane: a soft band toward you, brightest by the pins.</summary>
        static void Reflection(VertexHelper vh, LaneProjection view, LaneLight light, float gloss)
        {
            for (int k = 0; k + 1 < ReflectionFt.Length; k++)
                Band(vh, view, light.X, ReflectionHalf, ReflectionFt[k], ReflectionFt[k + 1],
                    Lit(light, ReflectionStrength[k] * gloss), Lit(light, ReflectionStrength[k + 1] * gloss));
        }

        /// <summary>
        /// The broad sheen down every lane; with the look's pale (phase 7d) it's stronger and
        /// whiter, lifting the maple from dark orange toward pale amber.
        /// </summary>
        static void Sheen(VertexHelper vh, LaneProjection view, LaneLight light, float pale)
        {
            float lift = 1 + 4 * pale;
            var colour = Color.Lerp(light.Colour, Color.white, 0.6f * pale);
            for (int k = 0; k + 1 < SheenFt.Length; k++)
                Band(vh, view, light.X, LaneGeometry.HalfWidth, SheenFt[k], SheenFt[k + 1],
                    Lit(light, colour, SheenStrength[k] * lift), Lit(light, colour, SheenStrength[k + 1] * lift));
        }

        /// <summary>The light spilling out under the hood, across its lane.</summary>
        static void HoodHalo(VertexHelper vh, LaneProjection view, LaneLight light)
        {
            var at = light.On(view);
            float half = view.Px(LaneGeometry.KickbackX * 1.15, light.Ft);
            float tall = view.Px(0.22, light.Ft);
            Soft(vh, new Rect(at.x - half, at.y - tall, 2 * half, 2 * tall), Lit(light, 0.5f));
        }

        /// <summary>The light on the pins' heads: one soft pool over the rack.</summary>
        static void RackHalo(VertexHelper vh, LaneProjection view, LaneLight light)
        {
            double ft = (LaneGeometry.HeadPinFt + LaneGeometry.PitFt) / 2;
            var centre = view.Project(light.X, ft) + new Vector2(0, view.Px(0.3, ft));
            float half = view.Px(LaneGeometry.HalfWidth * 1.1, ft);
            float tall = view.Px(0.35, ft);
            Soft(vh, new Rect(centre.x - half, centre.y - tall, 2 * half, 2 * tall), Lit(light, 0.22f));
        }

        static Color Lit(LaneLight light, float strength) => Lit(light, light.Colour, strength);

        static Color Lit(LaneLight light, Color c, float strength) => new Color(c.r, c.g, c.b, Mathf.Clamp01(strength * light.Strength));

        /// <summary>
        /// A band down the lane, soft across: the falloff's middle row, so it fades at its sides
        /// and the vertex colours fade it along its length.
        /// </summary>
        static void Band(VertexHelper vh, LaneProjection view, double x, double half, double fromFt, double toFt, Color from, Color to)
        {
            if (from.a <= 0 && to.a <= 0) return;
            int i = vh.currentVertCount;
            vh.AddVert(view.Project(x - half, fromFt), from, new Vector2(0, 0.5f));
            vh.AddVert(view.Project(x - half, toFt), to, new Vector2(0, 0.5f));
            vh.AddVert(view.Project(x + half, toFt), to, new Vector2(1, 0.5f));
            vh.AddVert(view.Project(x + half, fromFt), from, new Vector2(1, 0.5f));
            vh.AddTriangle(i, i + 1, i + 2);
            vh.AddTriangle(i, i + 2, i + 3);
        }

        /// <summary>A soft round glow this many units across and up from its centre.</summary>
        public static void Soft(VertexHelper vh, Vector2 centre, float across, float up, Color colour) =>
            Soft(vh, new Rect(centre.x - across, centre.y - up, 2 * across, 2 * up), colour);

        /// <summary>The whole round falloff stretched over a box.</summary>
        static void Soft(VertexHelper vh, Rect box, Color colour)
        {
            if (colour.a <= 0) return;
            int i = vh.currentVertCount;
            vh.AddVert(new Vector2(box.xMin, box.yMin), colour, new Vector2(0, 0));
            vh.AddVert(new Vector2(box.xMin, box.yMax), colour, new Vector2(0, 1));
            vh.AddVert(new Vector2(box.xMax, box.yMax), colour, new Vector2(1, 1));
            vh.AddVert(new Vector2(box.xMax, box.yMin), colour, new Vector2(1, 0));
            vh.AddTriangle(i, i + 1, i + 2);
            vh.AddTriangle(i, i + 2, i + 3);
        }

        /// <summary>White, its alpha falling off smoothly from the middle to nothing at the edge.</summary>
        static Texture2D MakeFalloff()
        {
            const int size = 64;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                name = "Lane Glow Falloff",
                wrapMode = TextureWrapMode.Clamp,
                hideFlags = HideFlags.HideAndDontSave,
            };
            var pixels = new Color32[size * size];
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float dx = (x + 0.5f) / size * 2 - 1, dy = (y + 0.5f) / size * 2 - 1;
                float t = Mathf.Clamp01(1 - Mathf.Sqrt(dx * dx + dy * dy));
                pixels[y * size + x] = new Color32(255, 255, 255, (byte)(t * t * (3 - 2 * t) * 255));
            }
            texture.SetPixels32(pixels);
            texture.Apply();
            return texture;
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            if (_material != null) Destroy(_material);
            if (_falloff != null) Destroy(_falloff);
        }
    }
}
