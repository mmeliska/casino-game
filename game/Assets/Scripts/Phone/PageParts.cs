using System;
using Starflare.Ui;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static Starflare.Ui.UiKit;

namespace Starflare.Phone
{
    /// <summary>What Jobs, the Wallet and Messages build their lists and pages from, so they all read the same way.</summary>
    static class PageParts
    {
        public const int NameSize = 44, SmallSize = 34, BodySize = 38, HeadingSize = 40;
        public const float PageFace = 240;
        const float ActionHeight = 120, LabelWidth = 150;

        public static readonly Color Dim = new Color(Paper.r, Paper.g, Paper.b, 0.6f);
        static readonly Color RowFill = new Color(1f, 1f, 1f, 0.05f);

        /// <summary>Text shown as written, never read as markup, that lets a drag through to the page.</summary>
        public static TMP_Text PageText(Transform parent, string content, int size, Color color, FontStyles style = FontStyles.Normal)
        {
            var text = MakeText(parent, content, size, TextAnchor.UpperLeft, 0);
            text.color = color;
            text.fontStyle = style;
            text.richText = false;
            text.raycastTarget = false;
            return text;
        }

        /// <summary>Room above a piece of text, so the parts of a page don't run together.</summary>
        public static TMP_Text Spaced(TMP_Text text, float above)
        {
            text.margin = new Vector4(0, above, 0, 0);
            return text;
        }

        /// <summary>A gap on the page, on top of the space either side of everything in it.</summary>
        public static void Space(Transform page, float height)
        {
            var gap = new GameObject("Space", typeof(RectTransform), typeof(LayoutElement));
            gap.transform.SetParent(page, false);
            gap.GetComponent<LayoutElement>().preferredHeight = height;
        }

        /// <summary>A row that opens something: dark glass, its contents side by side.</summary>
        public static Button TapRow(Transform page, string name, Action onTap)
        {
            var fill = MakeImage(page, name, RowFill);
            fill.sprite = Rounded;
            fill.type = Image.Type.Sliced;
            var button = fill.gameObject.AddComponent<Button>();
            button.onClick.AddListener(() => onTap());
            var group = fill.gameObject.AddComponent<HorizontalLayoutGroup>();
            group.padding = new RectOffset(24, 24, 18, 18);
            group.spacing = 24;
            group.childControlWidth = group.childControlHeight = true;
            group.childForceExpandWidth = group.childForceExpandHeight = false;
            group.childAlignment = TextAnchor.MiddleLeft;
            return button;
        }

        /// <summary>Lines of text one under another, taking the width a row has left.</summary>
        public static RectTransform Column(Transform row)
        {
            var go = new GameObject("Words", typeof(RectTransform), typeof(LayoutElement));
            go.transform.SetParent(row, false);
            go.GetComponent<LayoutElement>().flexibleWidth = 1;
            var column = AddVertical(go, 4, new RectOffset());
            column.GetComponent<VerticalLayoutGroup>().childAlignment = TextAnchor.MiddleLeft;
            return column;
        }

        /// <summary>The top of a page: whose it is, their face beside its name and a line under it.</summary>
        public static void PageTop(Transform page, string who, Sprite face, string name, string under)
        {
            var top = MakeRow(page, "Who");
            var group = top.GetComponent<HorizontalLayoutGroup>();
            group.childForceExpandWidth = false;
            group.childAlignment = TextAnchor.MiddleLeft;
            group.spacing = 32;
            FaceTile.Build(top, who, face, PageFace);
            var words = Column(top);
            PageText(words, name, NameSize + 8, Paper, FontStyles.Bold);
            PageText(words, under, BodySize, Teal);
        }

        /// <summary>A label and what it's for, side by side: "When   Tomorrow night, 8:00 PM till close".</summary>
        public static void Fact(Transform page, string label, string value)
        {
            var row = MakeRow(page, label);
            var group = row.GetComponent<HorizontalLayoutGroup>();
            group.childForceExpandWidth = false;
            group.spacing = 24;
            var name = PageText(row, label, BodySize, Dim);
            var width = name.gameObject.AddComponent<LayoutElement>();
            width.minWidth = width.preferredWidth = LabelWidth;
            PageText(row, value, BodySize, Gold, FontStyles.Bold).gameObject.AddComponent<LayoutElement>().flexibleWidth = 1;
        }

        /// <summary>
        /// The way to a place: a button with how long the trip takes under it, or "You're here."
        /// and no button (null) when you are.
        /// </summary>
        public static Button WayThere(Transform page, string place, bool here, string trip, Action go)
        {
            if (here)
            {
                Spaced(PageText(page, "You're here.", BodySize, Dim, FontStyles.Italic), 16);
                return null;
            }
            var button = PageButton(page, $"Go to {place}", go);
            if (trip.Length > 0) PageText(page, trip, SmallSize, Dim);
            return button;
        }

        /// <summary>A page's button, a little clear of what's above it, at the height of a place's actions.</summary>
        public static Button PageButton(Transform page, string label, Action onTap)
        {
            Space(page, 8);
            var button = MakeChoiceButton(page, label, () => onTap());
            var layout = button.GetComponent<LayoutElement>();
            if (layout == null) layout = button.gameObject.AddComponent<LayoutElement>();
            layout.minHeight = layout.preferredHeight = ActionHeight;
            return button;
        }

        /// <summary>Empties the page and scrolls it back to the top.</summary>
        public static void Empty(ScrollRect scroll)
        {
            var page = scroll.content;
            // Destroyed at the end of the frame; out of the layout now.
            for (int i = page.childCount - 1; i >= 0; i--)
            {
                var child = page.GetChild(i);
                child.SetParent(null, false);
                UnityEngine.Object.Destroy(child.gameObject);
            }
            scroll.verticalNormalizedPosition = 1;
        }
    }
}
