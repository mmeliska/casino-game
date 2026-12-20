using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Starflare.Ui
{
    /// <summary>One row of a <see cref="Checklist"/>: its words, whether it's ticked, whether it can be pressed, and the press.</summary>
    public readonly struct CheckItem
    {
        public readonly string Label;
        public readonly bool Ticked;
        public readonly bool Open;
        public readonly UnityAction Toggle;

        public CheckItem(string label, bool ticked, bool open, UnityAction toggle)
        {
            Label = label;
            Ticked = ticked;
            Open = open;
            Toggle = toggle;
        }
    }

    /// <summary>
    /// Boxes to tick, for a choice of several things at once (Kasia's mornings; Mike, 2026-12-19):
    /// the choices' dark glass with a box at the left. Every row stays put as you tick, and one
    /// you can't have (you're at the most) dims. A list in portrait; in landscape, where there's
    /// less height, it goes in columns.
    /// </summary>
    public static class Checklist
    {
        public const int LandscapeColumns = 3;
        public const float Spacing = 12;
        /// <summary>The least a row shrinks to when the room is short: still a thumb's height.</summary>
        public const float LeastRow = 80;
        /// <summary>The words' size, and in columns, where "Wednesdays" has to fit a third of the width.</summary>
        const int WordSize = 44, ColumnWordSize = 38;
        const float BoxSide = 52, BoxLeft = 32, TextGap = 22, DimmedAlpha = 0.4f;

        static int Rows(int count, int columns) => (count + columns - 1) / columns;

        /// <summary>
        /// Adds the <paramref name="items"/> to <paramref name="parent"/> (a vertical group) in
        /// <paramref name="columns"/>, its rows shrinking to fit <paramref name="room"/>. Returns its height.
        /// </summary>
        public static float Show(RectTransform parent, IReadOnlyList<CheckItem> items, int columns, float room)
        {
            int rows = Rows(items.Count, columns);
            if (rows == 0) return 0;
            float gaps = (rows - 1) * Spacing;
            float rowHeight = Mathf.Clamp((room - gaps) / rows, LeastRow, UiKit.ChoiceHeight);

            var go = new GameObject("Checklist", typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var list = UiKit.AddVertical(go, Spacing, new RectOffset(0, 0, 0, 0));
            for (int r = 0; r < rows; r++)
            {
                var row = UiKit.MakeRow(list, "Row");
                row.GetComponent<HorizontalLayoutGroup>().spacing = Spacing;
                for (int c = 0; c < columns; c++)
                {
                    int i = r * columns + c;
                    // An empty cell keeps the last row's boxes in line with the ones above.
                    var cell = i < items.Count ? MakeItem(row, items[i], columns > 1 ? ColumnWordSize : WordSize) : new GameObject("Empty", typeof(RectTransform));
                    cell.transform.SetParent(row, false);
                    var layout = cell.AddComponent<LayoutElement>();
                    layout.minWidth = layout.preferredWidth = 0;
                    layout.flexibleWidth = 1;
                    layout.minHeight = layout.preferredHeight = rowHeight;
                }
            }
            return rows * rowHeight + gaps;
        }

        static GameObject MakeItem(Transform parent, CheckItem item, int wordSize)
        {
            var panel = UiKit.MakePanel(parent, item.Label + " Check", UiKit.ChoiceFill);
            var button = UiKit.MakeChoiceGlass(panel, item.Toggle);
            button.interactable = item.Open;
            if (!item.Open) panel.gameObject.AddComponent<CanvasGroup>().alpha = DimmedAlpha;

            var box = UiKit.MakeImage(panel.transform, "Box", item.Ticked ? UiKit.Teal : UiKit.Edge);
            box.sprite = item.Ticked ? UiKit.Rounded : UiKit.RoundedFrame;
            box.type = Image.Type.Sliced;
            box.pixelsPerUnitMultiplier = 2;
            box.raycastTarget = false;
            var middleLeft = new Vector2(0, 0.5f);
            UiKit.Pin(box.rectTransform, middleLeft, middleLeft,
                new Vector2(BoxLeft, -BoxSide / 2), new Vector2(BoxLeft + BoxSide, BoxSide / 2));
            if (item.Ticked)
            {
                var tick = UiKit.MakeImage(box.transform, "Tick", UiKit.InkBlack);
                tick.sprite = Glyphs.Tick;
                tick.raycastTarget = false;
                UiKit.Stretch(tick.rectTransform);
            }

            var text = UiKit.MakeText(panel.transform, item.Label, wordSize, TextAnchor.MiddleLeft, 0);
            UiKit.NoWrap(text);
            UiKit.Stretch(text.rectTransform);
            text.rectTransform.offsetMin = new Vector2(BoxLeft + BoxSide + TextGap, 0);
            text.rectTransform.offsetMax = new Vector2(-16, 0);
            return panel.gameObject;
        }
    }
}
