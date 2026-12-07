using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using static Starflare.Ui.UiKit;

namespace Starflare.Ui
{
    /// <summary>
    /// A table's controls in one rounded glass bar along the bottom with a teal edge, like the
    /// header: blackjack's (Mike, 2026-12-01) and bowling's (the look pass, phase 6; Mike,
    /// 2026-12-06). Here are the parts both share: the bar, the thin teal rules between its parts,
    /// and its glass buttons, each an icon before its name, the one you'll press most edged in
    /// coral. Each game lays out its own bar from them; games never reference each other.
    /// </summary>
    public static class GlassBar
    {
        /// <summary>
        /// Every button is one line tall, its icon before its name, to keep the bar low (Mike,
        /// 2026-12-01); but tall enough for a thumb on a real phone: 120 of the landscape canvas's
        /// 1080 is about 44pt on an iPhone, Apple's smallest touch target (Mike, 2026-12-03).
        /// </summary>
        public const float ButtonHeight = 120;

        /// <summary>The gap between the bar and the screen's edges.</summary>
        public const float Margin = 16;

        /// <summary>How thick the rules are, across the bar or between its parts.</summary>
        public const float RuleThickness = 2;

        public static readonly Color Coral = new Color(0.95f, 0.38f, 0.38f);
        public static readonly Color CoralFill = new Color(0.2f, 0.06f, 0.07f, 0.95f);

        /// <summary>A title in the bar (Bet, a meter's name): paper, a little faded.</summary>
        public static readonly Color Label = new Color(Paper.r, Paper.g, Paper.b, 0.75f);

        public static readonly Color Divider = new Color(Edge.r, Edge.g, Edge.b, 0.35f);

        /// <summary>The bar itself: the kit's glass panel, nearly solid, laying its children top to bottom.</summary>
        public static RectTransform Make(Transform parent, string name, RectOffset padding)
        {
            var bar = MakePanel(parent, name, new Color(UiKit.Panel.r, UiKit.Panel.g, UiKit.Panel.b, 0.95f));
            bar.raycastTarget = false;
            var rect = bar.rectTransform;
            rect.Find("Edge").gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            AddVertical(bar.gameObject, 4, padding);
            return rect;
        }

        /// <summary>Sets the bar along the bottom, this far up, inside these side insets; returns its top.</summary>
        public static float PinAlongBottom(RectTransform bar, float left, float right, float y, float height)
        {
            Pin(bar, Vector2.zero, new Vector2(1, 0), new Vector2(Margin + left, y), new Vector2(-Margin - right, y + height));
            LayoutRebuilder.MarkLayoutForRebuild(bar);
            return y + height;
        }

        /// <summary>A thin upright teal rule between a row's parts.</summary>
        public static GameObject Rule(Transform parent)
        {
            var rule = MakeImage(parent, "Divider", Divider);
            rule.raycastTarget = false;
            var layout = rule.gameObject.AddComponent<LayoutElement>();
            layout.preferredWidth = layout.minWidth = RuleThickness;
            layout.preferredHeight = 100;
            return rule.gameObject;
        }

        /// <summary>A thin teal rule across the bar.</summary>
        public static RectTransform Across(Transform parent, string name)
        {
            var rule = MakeImage(parent, name, Divider);
            rule.raycastTarget = false;
            var layout = rule.gameObject.AddComponent<LayoutElement>();
            layout.preferredHeight = layout.minHeight = RuleThickness;
            layout.flexibleWidth = 1;
            return rule.rectTransform;
        }

        /// <summary>
        /// A glass button with a teal edge, its icon (if any) before its name; the name's text
        /// and the icon's size come back so a game can resize them for the way up.
        /// </summary>
        public static Button Button(Transform parent, string name, string label, Sprite icon, float width, UnityAction onClick,
            out TMP_Text text, out LayoutElement iconSize)
        {
            var image = MakePanel(parent, name + " Button", ChoiceFill);
            var layout = image.gameObject.AddComponent<LayoutElement>();
            layout.preferredHeight = layout.minHeight = ButtonHeight;
            layout.preferredWidth = width;
            layout.flexibleWidth = 1;
            layout.minWidth = 0;
            var button = image.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            button.onClick.AddListener(onClick);
            button.navigation = new Navigation { mode = Navigation.Mode.None };

            var content = new GameObject("Content", typeof(RectTransform));
            content.transform.SetParent(image.transform, false);
            Stretch((RectTransform)content.transform);
            var stack = content.AddComponent<HorizontalLayoutGroup>();
            stack.spacing = 10;
            stack.padding = new RectOffset(12, 12, 0, 0);
            stack.childAlignment = TextAnchor.MiddleCenter;
            stack.childControlWidth = stack.childControlHeight = true;
            stack.childForceExpandWidth = stack.childForceExpandHeight = false;
            iconSize = null;
            if (icon != null)
            {
                var glyph = MakeImage(content.transform, "Icon", Paper);
                glyph.sprite = icon;
                glyph.raycastTarget = false;
                glyph.preserveAspect = true;
                iconSize = glyph.gameObject.AddComponent<LayoutElement>();
                iconSize.preferredWidth = iconSize.minWidth = iconSize.preferredHeight = iconSize.minHeight = 34;
                iconSize.flexibleWidth = 0;
            }
            text = MakeText(content.transform, label, 30, TextAnchor.MiddleCenter, 0);
            text.color = Paper;
            NoWrap(text);
            return button;
        }

        /// <summary>Edges a button in coral: the one you'll press most (Deal, Hit; Bowl).</summary>
        public static void MakePrimary(Button button)
        {
            button.GetComponent<Image>().color = CoralFill;
            button.transform.Find("Edge").GetComponent<Image>().color = Coral;
            foreach (var graphic in button.transform.Find("Content").GetComponentsInChildren<Graphic>())
                graphic.color = new Color(1f, 0.72f, 0.7f);
        }
    }
}
