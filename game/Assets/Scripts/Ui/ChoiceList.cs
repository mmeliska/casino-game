using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Starflare.Ui
{
    /// <summary>
    /// A list of choices that never squashes (Mike, 2026-12-15). The menu's way out (a label
    /// marked with <see cref="UiKit.WayOut"/>) goes to the <see cref="BackButton"/> instead of
    /// taking a row, and the list moves in to clear it. When the rest still don't fit the room,
    /// they scroll (a drag, or the mouse wheel), with a thin bar at the side to show there's
    /// more. Scenes and place screens both lay their choices out with it, so a list reads the
    /// same everywhere. ("More options" paging was tried first and dug too deep.)
    /// </summary>
    public static class ChoiceList
    {
        /// <summary>The scrollbar's width, and the gap it keeps from the choices.</summary>
        const float BarWidth = 8, BarGap = 12;

        /// <summary>The height of <paramref name="count"/> one-line buttons stacked with <paramref name="spacing"/>.</summary>
        public static float Height(int count, float spacing) =>
            count <= 0 ? 0 : count * UiKit.ChoiceHeight + (count - 1) * spacing;

        /// <summary>
        /// Adds <paramref name="choices"/> to <paramref name="parent"/> (a vertical group with
        /// <paramref name="spacing"/>), given <paramref name="room"/> for them. The way out goes to
        /// <paramref name="back"/> (shown, or hidden when there's none), and the group's left
        /// padding is <paramref name="baseLeft"/> plus whatever clears it. The rest stand as they are
        /// when they fit, else scroll in the room. Returns the scroll, or null when they fit.
        /// </summary>
        public static ScrollRect Show(RectTransform parent, IReadOnlyList<(string label, UnityAction action)> choices,
            float room, float spacing, BackButton back = null, int baseLeft = 0)
        {
            var listed = new List<(string label, UnityAction action)>();
            UnityAction wayOut = null;
            foreach (var (label, action) in choices)
            {
                if (UiKit.IsWayOut(label) && back != null && wayOut == null) wayOut = action;
                else listed.Add((UiKit.Unmarked(label), action));
            }
            if (back != null)
            {
                if (wayOut != null) back.Show(wayOut);
                else back.Hide();
                var group = parent.GetComponent<VerticalLayoutGroup>();
                if (group != null)
                {
                    group.padding.left = Mathf.Max(baseLeft, Mathf.CeilToInt(back.InsetFor(parent)));
                    LayoutRebuilder.MarkLayoutForRebuild(parent);
                }
            }

            var buttons = new List<RectTransform>();
            foreach (var (label, action) in listed)
                buttons.Add((RectTransform)UiKit.MakeChoiceButton(parent, label, action).transform);
            if (room <= 0 || buttons.Count <= 1 || StackedHeight(parent, buttons, spacing) <= room + 0.5f) return null;

            var scrollGo = new GameObject("Scrolling Choices", typeof(RectTransform), typeof(Image));
            scrollGo.transform.SetParent(parent, false);
            // Clear, but there to catch a drag anywhere in the list.
            scrollGo.GetComponent<Image>().color = Color.clear;
            var layout = scrollGo.AddComponent<LayoutElement>();
            layout.preferredHeight = Mathf.Max(UiKit.ChoiceHeight, room);
            layout.flexibleWidth = 1;

            var viewport = new GameObject("Viewport", typeof(RectTransform), typeof(RectMask2D));
            viewport.transform.SetParent(scrollGo.transform, false);
            var viewportRect = (RectTransform)viewport.transform;
            UiKit.Stretch(viewportRect);
            viewportRect.offsetMax = new Vector2(-(BarWidth + BarGap), 0);

            var content = new GameObject("Choices", typeof(RectTransform), typeof(ContentSizeFitter));
            content.transform.SetParent(viewport.transform, false);
            var contentRect = (RectTransform)content.transform;
            contentRect.anchorMin = new Vector2(0, 1);
            contentRect.anchorMax = Vector2.one;
            contentRect.pivot = new Vector2(0.5f, 1);
            contentRect.offsetMin = contentRect.offsetMax = Vector2.zero;
            UiKit.AddVertical(content, spacing, new RectOffset(0, 0, 0, 0));
            content.GetComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            foreach (var button in buttons) button.SetParent(contentRect, false);

            var scroll = scrollGo.AddComponent<ScrollRect>();
            scroll.viewport = viewportRect;
            scroll.content = contentRect;
            scroll.horizontal = false;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.scrollSensitivity = 40;
            scroll.verticalScrollbar = MakeBar(scrollGo.transform);
            scroll.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.Permanent;
            scroll.verticalNormalizedPosition = 1;
            return scroll;
        }

        /// <summary>
        /// The buttons' height as they'll stand, with the labels that wrap. The layout is run
        /// first, from the column the list sits in if there is one, as that sets the width they wrap at.
        /// </summary>
        static float StackedHeight(RectTransform parent, List<RectTransform> buttons, float spacing)
        {
            bool inColumn = parent.parent != null && parent.parent.GetComponent<LayoutGroup>() != null;
            LayoutRebuilder.ForceRebuildLayoutImmediate(inColumn ? (RectTransform)parent.parent : parent);
            float height = (buttons.Count - 1) * spacing;
            foreach (var button in buttons) height += LayoutUtility.GetPreferredHeight(button);
            return height;
        }

        /// <summary>A thin teal bar down the list's right edge: how far down you are, and that there's more.</summary>
        internal static Scrollbar MakeBar(Transform scroll)
        {
            var track = UiKit.MakeImage(scroll, "Scrollbar", new Color(1, 1, 1, 0.12f));
            track.sprite = UiKit.Rounded;
            track.type = Image.Type.Sliced;
            var trackRect = track.rectTransform;
            trackRect.anchorMin = new Vector2(1, 0);
            trackRect.anchorMax = Vector2.one;
            trackRect.pivot = new Vector2(1, 0.5f);
            trackRect.offsetMin = new Vector2(-BarWidth, 0);
            trackRect.offsetMax = Vector2.zero;

            var area = new GameObject("Sliding Area", typeof(RectTransform));
            area.transform.SetParent(track.transform, false);
            UiKit.Stretch((RectTransform)area.transform);
            var handle = UiKit.MakeImage(area.transform, "Handle", UiKit.Teal);
            handle.sprite = UiKit.Rounded;
            handle.type = Image.Type.Sliced;
            UiKit.Stretch(handle.rectTransform);

            var bar = track.gameObject.AddComponent<Scrollbar>();
            bar.handleRect = handle.rectTransform;
            bar.targetGraphic = handle;
            bar.direction = Scrollbar.Direction.BottomToTop;
            bar.navigation = new Navigation { mode = Navigation.Mode.None };
            return bar;
        }
    }
}
