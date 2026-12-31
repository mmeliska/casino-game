using Starflare.Ui;
using UnityEngine;
using UnityEngine.UI;

namespace Starflare.Darts
{
    /// <summary>
    /// A dart in the board as the thrower sees it: its point exactly where it landed, the barrel
    /// foreshortened up toward you and the flight's four vanes at the end. Yours are teal, a
    /// regular's coral.
    /// </summary>
    public sealed class DartView : MaskableGraphic
    {
        static readonly Color Ink = new Color(0.03f, 0.02f, 0.02f), Brass = new Color(0.83f, 0.68f, 0.36f);

        /// <summary>The far end from the point, in millimetres, and the flight's half width.</summary>
        static readonly Vector2 Tail = new Vector2(5, 17);
        const float Vane = 11;

        /// <summary>Canvas units to a millimetre.</summary>
        float _scale = 1;

        public static DartView Make(Transform parent, bool yours)
        {
            var go = new GameObject(yours ? "Your Dart" : "Their Dart", typeof(RectTransform), typeof(CanvasRenderer), typeof(DartView));
            go.transform.SetParent(parent, false);
            var dart = go.GetComponent<DartView>();
            dart.raycastTarget = false;
            dart.color = yours ? UiKit.Teal : GlassBar.Coral;
            dart.rectTransform.anchorMin = dart.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            dart.rectTransform.sizeDelta = Vector2.zero;
            return dart;
        }

        public void Place(Vector2 at, float scale)
        {
            rectTransform.anchoredPosition = at;
            if (Mathf.Approximately(scale, _scale)) return;
            _scale = scale;
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            var tail = Tail * _scale;
            // Its shadow falls down the board, away from the lamp.
            var shadow = new Color(0, 0, 0, 0.35f);
            Shapes.Line(vh, Vector2.zero, new Vector2(tail.x * 1.4f, -tail.y * 0.7f), 4 * _scale, shadow);
            Shapes.Line(vh, Vector2.zero, tail, 5.4f * _scale, Ink);
            Shapes.Line(vh, tail * 0.08f, tail * 0.95f, 3.2f * _scale, Brass);
            float turn = 28 * Mathf.Deg2Rad;
            for (int i = 0; i < 4; i++) Fin(vh, tail, turn + i * Mathf.PI / 2, 1.18f, Ink);
            for (int i = 0; i < 4; i++) Fin(vh, tail, turn + i * Mathf.PI / 2, 1, i % 2 == 0 ? color : Color.Lerp(color, Color.black, 0.3f));
            Shapes.Circle(vh, tail, 1.8f * _scale, Ink, 1, 10);
        }

        void Fin(VertexHelper vh, Vector2 at, float angle, float grow, Color colour)
        {
            var along = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * Vane * _scale * grow;
            var across = new Vector2(-along.y, along.x) * 0.24f;
            Shapes.Quad(vh, at, at + along * 0.6f + across, at + along, at + along * 0.6f - across, colour);
        }
    }
}
