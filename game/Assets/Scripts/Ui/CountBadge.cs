using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static Starflare.Ui.UiKit;

namespace Starflare.Ui
{
    /// <summary>
    /// A red disc with a count in it, for texts you haven't read (Mike, 2026-12-18): on the phone
    /// button, the Messages tile and a thread. It hides itself at none.
    /// </summary>
    public sealed class CountBadge : MonoBehaviour
    {
        static readonly Color Red = new Color(0.78f, 0.16f, 0.16f);

        TMP_Text _label;

        /// <summary>What it shows; 0 when it's hidden.</summary>
        public int Count { get; private set; }

        public static CountBadge Make(Transform parent, float side)
        {
            var disc = MakeImage(parent, "Count Badge", Red);
            disc.sprite = Circle;
            disc.raycastTarget = false;
            disc.rectTransform.sizeDelta = new Vector2(side, side);
            var badge = disc.gameObject.AddComponent<CountBadge>();
            badge._label = MakeText(disc.transform, "", (int)(side * 0.6f), TextAnchor.MiddleCenter, 0);
            badge._label.fontStyle = FontStyles.Bold;
            NoWrap(badge._label);
            Stretch(badge._label.rectTransform);
            badge.Show(0);
            return badge;
        }

        public void Show(int count)
        {
            Count = count;
            _label.text = count > 9 ? "9+" : count.ToString();
            gameObject.SetActive(count > 0);
        }

        /// <summary>Sits it on a corner of its parent, the disc's middle <paramref name="inset"/> in from it.</summary>
        public CountBadge OnTopRight(float inset)
        {
            var rect = (RectTransform)transform;
            rect.anchorMin = rect.anchorMax = Vector2.one;
            rect.anchoredPosition = new Vector2(-inset, -inset);
            return this;
        }
    }
}
