using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Starflare.Ui
{
    /// <summary>
    /// The one way out of a menu (Mike, 2026-12-15): a round "‹" in the bottom-left corner, the
    /// same spot on every screen, instead of a "Get up" or "Step back outside" taking a row in the
    /// list. It's there only when the choices have a way out (<see cref="UiKit.WayOut"/>); in the
    /// middle of a scene where you have to choose, there's none. Pressing it picks that choice,
    /// so its line ("Holler if you need me") still plays.
    /// </summary>
    public sealed class BackButton
    {
        /// <summary>Its side, and how far it sits in from the corner.</summary>
        public const float Side = 112, Margin = 40;

        readonly GameObject _go;
        UnityAction _action;

        public RectTransform Rect { get; }
        public bool Showing => _go.activeSelf;

        public BackButton(Transform safeArea)
        {
            var image = UiKit.MakePanel(safeArea, "Back Button", UiKit.ChoiceFill);
            _go = image.gameObject;
            Rect = image.rectTransform;
            Rect.anchorMin = Rect.anchorMax = Rect.pivot = Vector2.zero;
            Rect.anchoredPosition = new Vector2(Margin, Margin);
            Rect.sizeDelta = new Vector2(Side, Side);

            var chevron = UiKit.MakeImage(image.transform, "Chevron", UiKit.Teal);
            chevron.sprite = Glyphs.ChevronLeft;
            chevron.raycastTarget = false;
            chevron.rectTransform.anchorMin = chevron.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            chevron.rectTransform.sizeDelta = new Vector2(64, 64);

            var button = _go.AddComponent<Button>();
            button.targetGraphic = image;
            button.navigation = new Navigation { mode = Navigation.Mode.None };
            button.onClick.AddListener(() => _action?.Invoke());
            _go.SetActive(false);
        }

        public void Show(UnityAction action)
        {
            _action = action;
            _go.SetActive(true);
            _go.transform.SetAsLastSibling();
        }

        public void Hide()
        {
            _action = null;
            _go.SetActive(false);
        }

        /// <summary>Presses it, as a tap would: for tests, and the phone's own back key later.</summary>
        public void Press() { if (Showing) _action?.Invoke(); }

        /// <summary>
        /// How far <paramref name="column"/>'s left edge must move in, in its own units, to clear the
        /// button with a gap: nothing when it's hidden or the column starts right of it.
        /// </summary>
        public float InsetFor(RectTransform column, float gap = 24)
        {
            if (!Showing) return 0;
            var mine = new Vector3[4];
            var theirs = new Vector3[4];
            Rect.GetWorldCorners(mine);
            column.GetWorldCorners(theirs);
            float scale = column.lossyScale.x;
            if (scale <= 0) return 0;
            float needed = (mine[2].x - theirs[0].x) / scale + gap;
            return Mathf.Max(0, needed);
        }
    }
}
