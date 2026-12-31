using Starflare.Ui;
using UnityEngine;
using UnityEngine.UI;

namespace Starflare.Darts
{
    /// <summary>Hits on a number at Cricket, chalked the bar way: a stroke, a cross, and the cross ringed once it's closed.</summary>
    public sealed class MarkView : MaskableGraphic
    {
        int _hits;

        public int Hits
        {
            get => _hits;
            set
            {
                if (_hits == value) return;
                _hits = value;
                SetVerticesDirty();
            }
        }

        public static MarkView Make(Transform parent, string name)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(MarkView));
            go.transform.SetParent(parent, false);
            var mark = go.GetComponent<MarkView>();
            mark.raycastTarget = false;
            return mark;
        }

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            var r = rectTransform.rect;
            float size = Mathf.Min(r.width, r.height) * 0.36f, arm = size * 0.66f;
            var c = r.center;
            if (_hits >= 1) Shapes.Line(vh, c + new Vector2(-arm, -arm), c + new Vector2(arm, arm), 6, color);
            if (_hits >= 2) Shapes.Line(vh, c + new Vector2(-arm, arm), c + new Vector2(arm, -arm), 6, color);
            if (_hits < 3) return;
            const int around = 32;
            for (int s = 0; s < around; s++)
            {
                float a = s * Mathf.PI * 2 / around, b = (s + 1) * Mathf.PI * 2 / around;
                Shapes.Line(vh, c + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * size, c + new Vector2(Mathf.Cos(b), Mathf.Sin(b)) * size, 5, color);
            }
        }
    }
}
