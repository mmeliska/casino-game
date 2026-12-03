using System;
using System.Collections.Generic;
using Starflare.Ui;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using static Starflare.Ui.UiKit;

namespace Starflare.Blackjack
{
    /// <summary>
    /// The blackjack table's controls: one rounded glass bar along the bottom with a teal edge,
    /// like the header (Mike, 2026-12-01). On the left, a button for each of the table's chips
    /// (+$1, +$5, +$25) and Clear, or while the dealer offers it the insurance choice in their
    /// place, since the chips do nothing during a hand (Mike, 2026-12-01); in the middle, your
    /// bet after a chip-stack icon; on the right, Deal or the actions (Hit, Stand, Double, Split,
    /// each an icon before its name), faded until you've answered the insurance, the main one
    /// edged in coral; and over all three, the table's limits.
    /// What just happened (a win, a shuffle) pops up big in the middle of the table, a win in
    /// green and a loss in red, and fades (Mike, 2026-12-01). A
    /// screen too narrow for the row stacks the parts: the limits, the bet, the chips, the play. Your hand's
    /// total and the dealer's are on the felt beside the cards. Only the look: the table says
    /// what each control does and what it shows.
    /// </summary>
    public sealed class TableBar
    {
        /// <summary>The narrowest screen (canvas units) that lays the bar's three parts in a row.</summary>
        const float RowWidth = 1600;

        /// <summary>An insurance button's width: a little bigger than a chip's, centred where the chips were (Mike, 2026-12-01).</summary>
        const float InsuranceWidth = 330;

        /// <summary>The gap between the bar and the screen's edges.</summary>
        const float Margin = 16;

        /// <summary>How long a popup stays, then how long it takes to fade, in seconds.</summary>
        const float PopupSeconds = 3.2f, PopupFade = 0.4f;

        /// <summary>
        /// The popup's type: big and bold, so the result reads at a glance (Mike, 2026-12-01).
        /// It shrinks only to fit the screen's width.
        /// </summary>
        const float PopupText = 56, PopupLeast = 30;

        /// <summary>A result's text: green when you came out ahead, red when the dealer did (Mike, 2026-12-01).</summary>
        static readonly Color WinText = new Color(0.45f, 0.88f, 0.5f), LossText = new Color(0.96f, 0.36f, 0.36f);

        /// <summary>How big the popup starts as it pops in, and how long it takes to settle, in seconds.</summary>
        const float PopupStart = 1.18f, PopupSettle = 0.18f;

        /// <summary>
        /// Every button is one line tall, its icon before its name, to keep the bar low (Mike,
        /// 2026-12-01); but tall enough for a thumb on a real phone: 120 of the landscape canvas's
        /// 1080 is about 44pt on an iPhone, Apple's smallest touch target (Mike, 2026-12-03).
        /// </summary>
        const float ButtonHeight = 120, LimitsHeight = 34;

        /// <summary>The rule under the limits: as thin as the rules between the three parts.</summary>
        const float RuleThickness = 2;

        /// <summary>
        /// Portrait's bigger buttons, bet and type, for a thumb: the table gives up the height
        /// (Mike, 2026-12-01).
        /// </summary>
        const float TallButtonHeight = 104, TallBetHeight = 84, TallLimitsHeight = 42;

        /// <summary>Stacked, the space between the bet's buttons and the play's, so a thumb doesn't hit the wrong row (Mike, 2026-12-01).</summary>
        const float StackGap = 20;
        static readonly Color Coral = new Color(0.95f, 0.38f, 0.38f);
        static readonly Color CoralFill = new Color(0.2f, 0.06f, 0.07f, 0.95f);
        static readonly Color Label = new Color(Paper.r, Paper.g, Paper.b, 0.75f);
        static readonly Color Divider = new Color(Edge.r, Edge.g, Edge.b, 0.35f);

        readonly Dictionary<string, Button> _controls = new Dictionary<string, Button>();
        readonly RectTransform _bar, _row, _left, _middle, _play, _popup, _underLimits, _stackGap;
        readonly VerticalLayoutGroup _stack;
        readonly CanvasGroup _popupFade;
        readonly TMP_Text _betTitle, _bet, _limits, _insureLabel, _popupText;
        readonly GameObject _dealRow, _actionRow;
        readonly List<GameObject> _betControls = new List<GameObject>();
        readonly List<GameObject> _insuranceControls = new List<GameObject>();
        readonly List<LayoutElement> _playButtons = new List<LayoutElement>(), _betButtons = new List<LayoutElement>(), _icons = new List<LayoutElement>();
        readonly List<TMP_Text> _labels = new List<TMP_Text>();
        float _height, _top, _popupLeft, _popupAge, _screenWidth;
        bool _popupStays;

        public IReadOnlyDictionary<string, Button> Controls => _controls;

        /// <summary>The bar's top edge, in canvas units up from the screen's bottom, after <see cref="Fit"/>.</summary>
        public float Top => _top;

        /// <param name="press">Wraps a control's action with its id, for the table's coach.</param>
        public TableBar(Transform parent, int[] chips, Func<string, Action, UnityAction> press,
            Action<int> chip, Action clear, Action deal, Action hit, Action stand,
            Action doubleDown, Action split, Action insure, Action noInsurance)
        {
            var bar = MakePanel(parent, "Bar", new Color(UiKit.Panel.r, UiKit.Panel.g, UiKit.Panel.b, 0.95f));
            bar.raycastTarget = false;
            _bar = bar.rectTransform;
            _bar.Find("Edge").gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            AddVertical(bar.gameObject, 4, new RectOffset(24, 24, 8, 12));
            _stack = bar.GetComponent<VerticalLayoutGroup>();

            // The row (on a wide screen): the chips, a rule, the bet, a rule, the play.
            _row = Row(_bar, "Row", 24, TextAnchor.MiddleCenter);

            // Left: a button for each chip, and Clear; or, while it's offered, the insurance choice.
            // Centred in their part of the row, as the play is in its own (Mike, 2026-12-01).
            _left = Row(_row, "Chips", 10, TextAnchor.MiddleCenter);
            Height(_left, ButtonHeight);
            foreach (int value in chips)
                _betControls.Add(Add(BlackjackControls.Chip(value), BetButton(_left, $"Chip {value}", "+$" + ChipFace(value), press(BlackjackControls.Chip(value), () => chip(value)))));
            _betControls.Add(Add(BlackjackControls.Clear, BetButton(_left, "Clear", "Clear", press(BlackjackControls.Clear, clear))));
            var insureButton = BetButton(_left, "Insurance", "Insurance", press(BlackjackControls.Insurance, insure), InsuranceWidth);
            _insuranceControls.Add(Add(BlackjackControls.Insurance, insureButton));
            _insureLabel = insureButton.GetComponentInChildren<TMP_Text>();
            // Its label may be the longer "Insurance needs $2 bet", so it shrinks to fit.
            _insureLabel.enableAutoSizing = true;
            _insureLabel.fontSizeMin = 16;
            _insureLabel.fontSizeMax = 28;
            _insureLabel.rectTransform.offsetMin = new Vector2(20, 0);
            _insureLabel.rectTransform.offsetMax = new Vector2(-20, 0);
            _insuranceControls.Add(Add(BlackjackControls.NoInsurance, BetButton(_left, "No insurance", "No insurance", press(BlackjackControls.NoInsurance, noInsurance), InsuranceWidth)));
            // The insurance buttons keep their size: wider than a chip's, never squeezed by the row.
            foreach (var control in _insuranceControls) control.GetComponent<LayoutElement>().minWidth = InsuranceWidth;
            Rule(_row);

            // Middle: your bet.
            _middle = Row(_row, "Bet", 12, TextAnchor.MiddleCenter);
            Height(_middle, 64);
            var title = _betTitle = MakeText(_middle, "Bet", 32, TextAnchor.MiddleCenter, 0);
            title.color = Label;
            NoWrap(title);
            var stack = MakeImage(_middle, "Icon", Coral);
            stack.sprite = Glyphs.ChipStack;
            stack.raycastTarget = false;
            Fixed(stack.rectTransform, 44, 44);
            _bet = MakeText(_middle, "", 48, TextAnchor.MiddleCenter, 0);
            _bet.color = Paper;
            NoWrap(_bet);
            Rule(_row);

            // Right: Deal or the actions, centred.
            _play = Column(_row, "Play", 0);
            var dealRow = Row(_play, "Deal", 12, TextAnchor.MiddleCenter);
            _dealRow = dealRow.gameObject;
            Add(BlackjackControls.Deal, PlayButton(dealRow, "Deal", "Deal", Glyphs.Card, 300, press(BlackjackControls.Deal, deal)));
            var actions = Row(_play, "Actions", 12, TextAnchor.MiddleCenter);
            _actionRow = actions.gameObject;
            Add(BlackjackControls.Hit, PlayButton(actions, "Hit", "Hit", Glyphs.Card, 185, press(BlackjackControls.Hit, hit)));
            Add(BlackjackControls.Stand, PlayButton(actions, "Stand", "Stand", Glyphs.Hand, 185, press(BlackjackControls.Stand, stand)));
            Add(BlackjackControls.Double, PlayButton(actions, "Double", "Double", Glyphs.ChipStack, 185, press(BlackjackControls.Double, doubleDown)));
            Add(BlackjackControls.Split, PlayButton(actions, "Split", "Split", Glyphs.Cards, 185, press(BlackjackControls.Split, split)));
            Primary(BlackjackControls.Deal);
            Primary(BlackjackControls.Hit);

            // Over all three: the table's limits (and an unprinted felt's rules).
            _limits = MakeText(_bar, "", 28, TextAnchor.MiddleCenter, 0);
            _limits.color = Label;
            NoWrap(_limits);
            Height(_limits.rectTransform, LimitsHeight);

            // A rule across the bar between the limits and the controls under them (Mike, 2026-12-01).
            var under = MakeImage(_bar, "Under Limits", Divider);
            under.raycastTarget = false;
            _underLimits = under.rectTransform;
            var underLayout = under.gameObject.AddComponent<LayoutElement>();
            underLayout.preferredHeight = underLayout.minHeight = RuleThickness;
            underLayout.flexibleWidth = 1;

            _stackGap = (RectTransform)new GameObject("Stack Gap", typeof(RectTransform)).transform;
            _stackGap.SetParent(_bar, false);
            Height(_stackGap, StackGap);

            // What just happened, in the middle of the table, edged like the bar.
            var popup = MakePanel(parent, "Popup", new Color(UiKit.Panel.r, UiKit.Panel.g, UiKit.Panel.b, 0.97f));
            popup.raycastTarget = false;
            _popup = popup.rectTransform;
            _popup.Find("Edge").gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            var line = popup.gameObject.AddComponent<HorizontalLayoutGroup>();
            line.padding = new RectOffset(44, 44, 20, 20);
            line.childAlignment = TextAnchor.MiddleCenter;
            line.childControlWidth = line.childControlHeight = true;
            line.childForceExpandWidth = line.childForceExpandHeight = false;
            var fit = popup.gameObject.AddComponent<ContentSizeFitter>();
            fit.horizontalFit = fit.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            _popupText = MakeText(_popup, "", (int)PopupText, TextAnchor.MiddleCenter, 0);
            _popupText.fontStyle = FontStyles.Bold;
            _popupText.color = Paper;
            NoWrap(_popupText);
            _popupFade = popup.gameObject.AddComponent<CanvasGroup>();
            _popupFade.blocksRaycasts = _popupFade.interactable = false;
            _popup.gameObject.SetActive(false);
        }

        /// <summary>
        /// Lays the bar out for a screen of this width, inside the safe area's sides: a row when the
        /// screen is wide enough, down by the screen's bottom edge, otherwise stacked above the safe
        /// area's bottom, the limits, the bet, the chips, then the play.
        /// </summary>
        public void Fit(float width, float left, float right, float bottom)
        {
            _screenWidth = width - left - right;
            bool row = width >= RowWidth;
            if (row)
            {
                Place(_limits.transform, _bar, 1);
                Place(_underLimits, _bar, 2);
                _row.SetSiblingIndex(3);
                Place(_left, _row, 0);
                Place(_middle, _row, 2);
                Place(_play, _row, 4);
                // The chips and the play share what the bet leaves, so the bet is centred.
                Width(_left, 1, 1);
                Width(_middle, 360, 0);
                Width(_play, 1, 1);
                _height = 8 + LimitsHeight + 4 + RuleThickness + 4 + ButtonHeight + 12;
                Size(ButtonHeight, ButtonHeight, LimitsHeight, 36, 42, 56, 28);
            }
            else
            {
                Place(_limits.transform, _bar, 1);
                Place(_underLimits, _bar, 2);
                Place(_middle, _bar, 3);
                Place(_left, _bar, 4);
                Place(_stackGap, _bar, 5);
                Place(_play, _bar, 6);
                Width(_left, 0, 1);
                Width(_middle, 0, 1);
                Width(_play, 0, 1);
                _height = 8 + TallLimitsHeight + RuleThickness + TallBetHeight + 2 * TallButtonHeight + StackGap + 5 * 4 + 12;
                Size(TallButtonHeight, TallBetHeight, TallLimitsHeight, 40, 48, 64, 34);
            }
            _row.gameObject.SetActive(row);
            _stackGap.gameObject.SetActive(!row);
            foreach (var button in _playButtons) button.flexibleWidth = row ? 0 : 1;
            foreach (var button in _betButtons) button.flexibleWidth = row ? 0 : 1;
            // Landscape's row sits down by the home indicator, not above it, so the taller buttons
            // don't push the table up and cut off the top of Rosa's hair (Mike, 2026-12-03).
            float y = Margin + (row ? 0 : bottom);
            _top = y + _height;
            Pin(_bar, Vector2.zero, new Vector2(1, 0), new Vector2(Margin + left, y), new Vector2(-Margin - right, y + _height));
            LayoutRebuilder.MarkLayoutForRebuild(_bar);
        }

        /// <summary>Centres the popup on this point of the screen: the table's, on the felt between the two hands.</summary>
        public void PopupAt(Vector2 centre)
        {
            _popup.anchorMin = _popup.anchorMax = Vector2.zero;
            _popup.pivot = new Vector2(0.5f, 0.5f);
            _popup.anchoredPosition = centre;
        }

        /// <summary>Sets the buttons', the bet's and the limits' sizes for the row or the stack.</summary>
        void Size(float button, float bet, float limits, float label, float icon, float betText, float limitsText)
        {
            foreach (var layout in _playButtons) layout.preferredHeight = layout.minHeight = button;
            foreach (var layout in _betButtons) layout.preferredHeight = layout.minHeight = button;
            foreach (var layout in _icons) layout.preferredWidth = layout.minWidth = layout.preferredHeight = layout.minHeight = icon;
            foreach (var text in _labels) text.fontSize = label;
            _insureLabel.fontSizeMax = label;
            Height(_left, button);
            Height(_middle, bet);
            Height(_limits.rectTransform, limits);
            _bet.fontSize = betText;
            _betTitle.fontSize = betText * 2 / 3;
            _limits.fontSize = limitsText;
        }

        /// <summary>
        /// Pops up what just happened over the felt, then fades it; one that <paramref name="stays"/>
        /// (being broke) stays up until the next.
        /// </summary>
        /// <param name="outcome">How the round came out for you: above 0 a win (green), below a loss (red), 0 neither.</param>
        public void Say(string message, bool stays = false, int outcome = 0)
        {
            if (string.IsNullOrEmpty(message))
            {
                _popup.gameObject.SetActive(false);
                return;
            }
            // Each line its own (a split's hands, a practice hand's note), as big as the screen allows.
            _popupText.text = message;
            _popupText.fontSize = PopupText;
            _popupText.color = outcome > 0 ? WinText : outcome < 0 ? LossText : Paper;
            float room = _screenWidth - 2 * Margin - 2 * 44;
            float wide = _popupText.GetPreferredValues(message).x;
            if (room > 0 && wide > room) _popupText.fontSize = Mathf.Max(PopupLeast, PopupText * room / wide);
            _popupLeft = PopupSeconds + PopupFade;
            _popupAge = ReducedMotion.Asked() ? PopupSettle : 0;
            _popupStays = stays;
            _popupFade.alpha = 1;
            _popup.localScale = Vector3.one * (_popupAge < PopupSettle ? PopupStart : 1);
            _popup.gameObject.SetActive(true);
        }

        /// <summary>Runs the popup's clock.</summary>
        public void Tick(float seconds)
        {
            if (!_popup.gameObject.activeSelf) return;
            if (_popupAge < PopupSettle)
            {
                // Pops in: a little big, settling to its size.
                _popupAge += seconds;
                float t = Mathf.Clamp01(_popupAge / PopupSettle);
                _popup.localScale = Vector3.one * Mathf.Lerp(PopupStart, 1, 1 - (1 - t) * (1 - t));
            }
            if (_popupStays) return;
            _popupLeft -= seconds;
            _popupFade.alpha = Mathf.Clamp01(_popupLeft / PopupFade);
            if (_popupLeft <= 0) _popup.gameObject.SetActive(false);
        }

        /// <summary>Your bet, or the stake in play; gold for a practice hand on the house.</summary>
        public void ShowBet(string bet, bool practice)
        {
            _bet.text = bet;
            _bet.color = practice ? Gold : Paper;
        }

        public void ShowLimits(string limits) => _limits.text = limits;

        /// <summary>
        /// Which controls show: Deal while you bet, the actions during a hand; the chips on the
        /// left, or the insurance choice in their place while it's offered. Insurance out of reach
        /// (a $1 bet) shows the Insurance button alone, its label saying why; the table fades it.
        /// </summary>
        /// <param name="declinable">Whether No insurance shows beside it: only when it's really offered.</param>
        public void ShowPlay(bool betting, bool insurance, string insuranceLabel, bool declinable)
        {
            _dealRow.SetActive(betting);
            _actionRow.SetActive(!betting);
            foreach (var control in _betControls) control.SetActive(!insurance);
            _insuranceControls[0].SetActive(insurance);
            _insuranceControls[1].SetActive(insurance && declinable);
            if (insurance) _insureLabel.text = insuranceLabel;
        }

        /// <summary>Fades every control that can't be pressed now, after the table has set them.</summary>
        public void Dim()
        {
            foreach (var control in _controls.Values)
                control.GetComponent<CanvasGroup>().alpha = control.interactable ? 1 : 0.38f;
        }

        /// <summary>A chip's face: "25", "1K".</summary>
        public static string ChipFace(int value) => value >= 1000 && value % 1000 == 0 ? $"{value / 1000}K" : value.ToString();

        GameObject Add(string id, Button button)
        {
            button.gameObject.AddComponent<CanvasGroup>();
            _controls[id] = button;
            return button.gameObject;
        }

        /// <summary>Edges a control in coral: the one you'll press most (Deal, Hit).</summary>
        void Primary(string id)
        {
            var button = _controls[id];
            button.GetComponent<Image>().color = CoralFill;
            button.transform.Find("Edge").GetComponent<Image>().color = Coral;
            foreach (var graphic in button.transform.Find("Content").GetComponentsInChildren<Graphic>())
                graphic.color = new Color(1f, 0.72f, 0.7f);
        }

        /// <summary>A glass button with a teal edge, its icon (if any) before its name.</summary>
        Button PlayButton(Transform parent, string name, string label, Sprite icon, float width, UnityAction onClick)
        {
            var image = MakePanel(parent, name + " Button", ChoiceFill);
            var layout = image.gameObject.AddComponent<LayoutElement>();
            layout.preferredHeight = layout.minHeight = ButtonHeight;
            layout.preferredWidth = width;
            _playButtons.Add(layout);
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
            if (icon != null)
            {
                var glyph = MakeImage(content.transform, "Icon", Paper);
                glyph.sprite = icon;
                glyph.raycastTarget = false;
                glyph.preserveAspect = true;
                Fixed(glyph.rectTransform, 34, 34);
                _icons.Add(glyph.GetComponent<LayoutElement>());
            }
            var text = MakeText(content.transform, label, 30, TextAnchor.MiddleCenter, 0);
            _labels.Add(text);
            text.color = Paper;
            NoWrap(text);
            return button;
        }

        /// <summary>A small glass button for the bet: a chip's +$5, or Clear.</summary>
        Button BetButton(Transform parent, string name, string label, UnityAction onClick, float width = 150)
        {
            var image = MakePanel(parent, name + " Button", ChoiceFill);
            var layout = image.gameObject.AddComponent<LayoutElement>();
            layout.preferredHeight = layout.minHeight = ButtonHeight;
            layout.preferredWidth = width;
            layout.flexibleWidth = 1;
            _betButtons.Add(layout);
            var button = image.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            button.onClick.AddListener(onClick);
            button.navigation = new Navigation { mode = Navigation.Mode.None };
            var text = MakeText(image.transform, label, 28, TextAnchor.MiddleCenter, 0);
            _labels.Add(text);
            Stretch(text.rectTransform);
            text.color = Paper;
            NoWrap(text);
            return button;
        }

        /// <summary>A part of the bar, laying its children top to bottom.</summary>
        static RectTransform Column(Transform parent, string name, float spacing)
        {
            var column = (RectTransform)new GameObject(name, typeof(RectTransform), typeof(LayoutElement)).transform;
            column.SetParent(parent, false);
            AddVertical(column.gameObject, spacing, new RectOffset());
            column.GetComponent<VerticalLayoutGroup>().childAlignment = TextAnchor.MiddleCenter;
            return column;
        }

        /// <summary>A thin upright teal rule between the row's parts.</summary>
        static GameObject Rule(Transform parent)
        {
            var rule = MakeImage(parent, "Divider", Divider);
            rule.raycastTarget = false;
            var layout = rule.gameObject.AddComponent<LayoutElement>();
            layout.preferredWidth = layout.minWidth = 2;
            layout.preferredHeight = 100;
            return rule.gameObject;
        }

        static void Place(Transform child, Transform parent, int index)
        {
            child.SetParent(parent, false);
            child.SetSiblingIndex(index);
        }

        static RectTransform Row(Transform parent, string name, float spacing, TextAnchor alignment)
        {
            var row = (RectTransform)new GameObject(name, typeof(RectTransform), typeof(LayoutElement)).transform;
            row.SetParent(parent, false);
            var group = row.gameObject.AddComponent<HorizontalLayoutGroup>();
            group.spacing = spacing;
            group.childAlignment = alignment;
            group.childControlWidth = group.childControlHeight = true;
            group.childForceExpandWidth = group.childForceExpandHeight = false;
            return row;
        }

        static void Fixed(RectTransform rect, float width, float height)
        {
            var layout = rect.GetComponent<LayoutElement>();
            if (layout == null) layout = rect.gameObject.AddComponent<LayoutElement>();
            layout.preferredWidth = layout.minWidth = width;
            layout.preferredHeight = layout.minHeight = height;
            layout.flexibleWidth = 0;
        }

        static void Height(RectTransform rect, float height)
        {
            var layout = rect.GetComponent<LayoutElement>();
            if (layout == null) layout = rect.gameObject.AddComponent<LayoutElement>();
            layout.preferredHeight = layout.minHeight = height;
        }

        static void Width(RectTransform rect, float width, float flexible)
        {
            var layout = rect.GetComponent<LayoutElement>();
            if (layout == null) layout = rect.gameObject.AddComponent<LayoutElement>();
            layout.preferredWidth = width > 0 ? width : -1;
            layout.minWidth = width > 0 ? width : 0;
            layout.flexibleWidth = flexible;
        }

        static void Fit(TMP_Text text, float largest)
        {
            text.enableAutoSizing = true;
            text.fontSizeMin = 10;
            text.fontSizeMax = largest;
            text.textWrappingMode = TextWrappingModes.NoWrap;
        }
    }
}
