using Starflare.Ui;
using UnityEngine;
using UnityEngine.UI;

namespace Starflare.Darts
{
    /// <summary>
    /// Where you're pointing and how hard you'd throw: a dot that sways with your hand, and one
    /// ring pulsing round it, nothing else (Mike, 2026-12-31). The ring turns gold and thickens at
    /// the right size, so the moment to let go is seen in shape and colour both.
    /// </summary>
    public sealed class AimRing : MaskableGraphic
    {
        static readonly Color Ink = new Color(0.02f, 0.02f, 0.02f, 0.85f);
        static readonly Color Hard = GlassBar.Coral, Soft = UiKit.Teal;

        /// <summary>The ring's radius when the throw's just right, how far it swings either side of that, and the dot's, in canvas units.</summary>
        const float Right = 58, Swing = 34, Dot = 7;

        /// <summary>How near the right size the ring counts as right, for its look only.</summary>
        const float Near = 0.18f;

        float _power;

        /// <summary>How hard you'd throw now, -1 to 1 (<see cref="SteadyHand.Power"/>).</summary>
        public float Power
        {
            get => _power;
            set
            {
                _power = value;
                SetVerticesDirty();
            }
        }

        public bool OnMark => Mathf.Abs(_power) <= Near;

        public static AimRing Make(Transform parent)
        {
            var go = new GameObject("Aim Ring", typeof(RectTransform), typeof(CanvasRenderer), typeof(AimRing));
            go.transform.SetParent(parent, false);
            var ring = go.GetComponent<AimRing>();
            ring.raycastTarget = false;
            ring.rectTransform.anchorMin = ring.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            ring.rectTransform.sizeDelta = Vector2.zero;
            go.SetActive(false);
            return ring;
        }

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            float radius = Right + Swing * _power, width = OnMark ? 18 : 10;
            Hoop(vh, radius, width + 6, Ink);
            Hoop(vh, radius, width, OnMark ? UiKit.Gold : _power > 0 ? Hard : Soft);
            Shapes.Circle(vh, Vector2.zero, Dot + 3, Ink, 1, 16);
            Shapes.Circle(vh, Vector2.zero, Dot, Color.white, 1, 16);
        }

        static void Hoop(VertexHelper vh, float radius, float width, Color colour)
        {
            const int around = 48;
            float inner = radius - width / 2, outer = radius + width / 2;
            for (int s = 0; s < around; s++)
            {
                float a = s * Mathf.PI * 2 / around, b = (s + 1) * Mathf.PI * 2 / around;
                var from = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                var to = new Vector2(Mathf.Cos(b), Mathf.Sin(b));
                Shapes.Quad(vh, from * inner, from * outer, to * outer, to * inner, colour);
            }
        }
    }
}
