using System.Collections.Generic;
using Starflare.Cards;
using Starflare.Cards.View;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static Starflare.Ui.UiKit;

namespace Starflare.Blackjack
{
    /// <summary>
    /// A hand in a glass window down the left of the screen, as in the reference (Mike,
    /// 2026-12-01): the dealer's in the top-left corner and yours right below it, the cards flat
    /// and facing you, big enough to read at a glance, each hand's total beside it. The cards
    /// still lie on the felt; a window mirrors the felt as it is, so a card shows here once it
    /// has slid out of the shoe, the hole card turns here as it turns there, and a total counts
    /// only what's face up. After a split your window has a row for each hand, the one you're
    /// playing edged in gold. Hidden until the first deal.
    ///
    /// In portrait the two windows sit side by side under the table's picture, where the cards
    /// already show big, so each is one line: its title and its totals, no card faces (Mike,
    /// 2026-12-01). After a split your totals line up left to right, hand by hand.
    /// </summary>
    public sealed class HandWindow
    {
        public const float Width = 390;
        public const float Margin = 20;

        /// <summary>The gap between one window and the next below it.</summary>
        public const float Gap = 12;

        const float Title = 56;
        const float Bottom = 16;
        const float CardHeight = 124;

        /// <summary>A row's card height when three or more hands share the window.</summary>
        const float SmallCardHeight = 84;

        const float RowGap = 10;
        const float CardsWidth = 214;
        const float TotalWidth = 76;

        /// <summary>A soft total's box: wider, so "soft 15" has the same room around it as "15" (Mike, 2026-12-01).</summary>
        const float SoftTotalWidth = 124;

        /// <summary>A total's box wide enough for what it says.</summary>
        public static float BoxWidth(string total) => total.StartsWith("soft") ? SoftTotalWidth : TotalWidth;

        /// <summary>A window with one row: the dealer's, and yours until you split.</summary>
        public static float OneRow => Title + CardHeight + Bottom;

        /// <summary>A portrait window's height: one line, its title and its totals.</summary>
        public const float CompactHeight = 96;

        /// <summary>The gap between one total and the next in a portrait window after a split.</summary>
        const float CompactGap = 8;

        readonly CardDeck _deck;
        readonly RectTransform _panel;
        readonly TMP_Text _label;
        readonly string _title, _titleSplit;
        readonly List<Row> _rows = new List<Row>();
        readonly List<Card> _shown = new List<Card>();
        readonly List<float> _faces = new List<float>();
        readonly List<bool> _up = new List<bool>();
        float _top;
        float _height;
        bool _compact;

        public GameObject Root => _panel.gameObject;

        /// <summary>How tall the window is now.</summary>
        public float Height => _height;

        /// <param name="titleSplit">The title once a split gives it more than one row ("Your hands").</param>
        public HandWindow(Transform parent, CardDeck deck, string title, string titleSplit = null)
        {
            _deck = deck;
            _title = title;
            _titleSplit = titleSplit ?? title;
            var panel = MakePanel(parent, title, new Color(Panel.r, Panel.g, Panel.b, 0.92f));
            panel.raycastTarget = false;
            _panel = panel.rectTransform;

            var label = _label = MakeText(_panel, title, 34, TextAnchor.UpperLeft, 0);
            label.color = Paper;
            label.raycastTarget = false;
            Pin(label.rectTransform, new Vector2(0, 1), Vector2.one, new Vector2(22, -Title), new Vector2(-16, -12));

            _height = OneRow;
            _panel.gameObject.SetActive(false);
        }

        /// <summary>Where the window's top edge sits, down from the safe area's top.</summary>
        public void Place(float top)
        {
            _top = top;
            if (_compact)
            {
                _compact = false;
                _label.alignment = TextAlignmentOptions.TopLeft;
                Pin(_label.rectTransform, new Vector2(0, 1), Vector2.one, new Vector2(22, -Title), new Vector2(-16, -12));
            }
            Pin(_panel, new Vector2(0, 1), new Vector2(0, 1), new Vector2(Margin + 4, -top - _height), new Vector2(Margin + 4 + Width, -top));
        }

        /// <summary>
        /// Portrait: one line, its bottom-left corner and width in the safe area, from its bottom-left.
        /// </summary>
        public void PlaceCompact(float left, float bottom, float width)
        {
            _compact = true;
            _height = CompactHeight;
            _label.alignment = TextAlignmentOptions.MidlineLeft;
            Pin(_label.rectTransform, Vector2.zero, new Vector2(1, 1), new Vector2(22, 0), new Vector2(-16, 0));
            Pin(_panel, Vector2.zero, Vector2.zero, new Vector2(left, bottom), new Vector2(left + width, bottom + CompactHeight));
        }

        /// <summary>
        /// Shows a hand on each row as it lies on the felt this moment: the cards in the slots
        /// named <c>prefix + 0</c>, <c>prefix + 1</c>, … ("d" the dealer's, "h1." your second hand).
        /// </summary>
        /// <param name="active">The row edged in gold, the hand you're playing; -1 for none.</param>
        /// <param name="soft">Whether a soft total says so ("soft 17"), as yours do.</param>
        public void Mirror(CardLayer felt, IReadOnlyList<string> prefixes, int active, bool soft)
        {
            bool any = false;
            for (int r = 0; r < prefixes.Count; r++)
                if (Landed(felt, prefixes[r]) > 0) any = true;
            if (_panel.gameObject.activeSelf != any) _panel.gameObject.SetActive(any);
            if (!any) return;

            float cardHeight = prefixes.Count >= 3 ? SmallCardHeight : CardHeight;
            float height = Title + Bottom + prefixes.Count * cardHeight + (prefixes.Count - 1) * RowGap;
            if (!_compact && !Mathf.Approximately(height, _height))
            {
                _height = height;
                Place(_top);
            }

            string title = prefixes.Count > 1 ? _titleSplit : _title;
            if (_label.text != title) _label.text = title;
            while (_rows.Count < prefixes.Count) _rows.Add(new Row(_panel));
            for (int r = 0; r < _rows.Count; r++)
            {
                bool used = r < prefixes.Count;
                if (_rows[r].Root.activeSelf != used) _rows[r].Root.SetActive(used);
            }
            if (_compact)
            {
                // Right to left from the window's edge, so your first hand stands leftmost.
                float right = 0;
                for (int r = prefixes.Count - 1; r >= 0; r--)
                {
                    Landed(felt, prefixes[r]);
                    right += _rows[r].ShowCompact(_deck, _shown, _faces, _up, right, r == active, soft) + CompactGap;
                }
                return;
            }
            for (int r = 0; r < prefixes.Count; r++)
            {
                Landed(felt, prefixes[r]);
                float bottom = Bottom + (prefixes.Count - 1 - r) * (cardHeight + RowGap);
                _rows[r].Show(_deck, _shown, _faces, _up, bottom, cardHeight, r == active, soft);
            }
        }

        /// <summary>Gathers the hand's cards that are out of the shoe, and how far each has turned; returns how many.</summary>
        int Landed(CardLayer felt, string prefix)
        {
            _shown.Clear();
            _faces.Clear();
            for (int i = 0; ; i++)
            {
                var card = felt.Find(prefix + i);
                if (card == null) break;
                if (!card.enabled) continue;
                _shown.Add(card.Card);
                _faces.Add(card.Pose.Face);
            }
            return _shown.Count;
        }

        /// <summary>
        /// The total of a hand's face-up cards (the dealer's upcard alone while the hole card's
        /// down), "soft" first when asked and it is, and whether it's bust.
        /// </summary>
        public static string Showing(IReadOnlyList<Card> cards, IReadOnlyList<bool> faceUp, bool soft, out bool bust)
        {
            var hand = new Hand();
            for (int i = 0; i < cards.Count; i++)
                if (faceUp[i]) hand.Add(cards[i]);
            bust = hand.IsBust;
            if (hand.Cards.Count == 0) return "";
            return soft && hand.IsSoft && !bust && hand.Total < 21 ? $"soft {hand.Total}" : hand.Total.ToString();
        }

        /// <summary>One hand in the window: its cards and its total.</summary>
        sealed class Row
        {
            public readonly GameObject Root;
            readonly RectTransform _rect, _cards, _box;
            readonly Image _frame;
            readonly TMP_Text _total;
            readonly List<CardView> _views = new List<CardView>();

            public Row(RectTransform panel)
            {
                Root = new GameObject("Hand", typeof(RectTransform));
                Root.transform.SetParent(panel, false);
                _rect = (RectTransform)Root.transform;

                var cards = new GameObject("Cards", typeof(RectTransform));
                cards.transform.SetParent(_rect, false);
                _cards = (RectTransform)cards.transform;
                Pin(_cards, Vector2.zero, new Vector2(0, 1), new Vector2(22, 0), new Vector2(22 + CardsWidth, 0));

                var box = MakePanel(_rect, "Total", ChoiceFill);
                box.raycastTarget = false;
                _box = box.rectTransform;
                _frame = MakeImage(box.transform, "Playing", Gold);
                _frame.sprite = RoundedFrame;
                _frame.type = Image.Type.Sliced;
                _frame.raycastTarget = false;
                Stretch(_frame.rectTransform);
                _total = MakeText(box.transform, "", 40, TextAnchor.MiddleCenter, 0);
                _total.raycastTarget = false;
                _total.enableAutoSizing = true;
                _total.fontSizeMin = 16;
                _total.fontSizeMax = 40;
                _total.textWrappingMode = TextWrappingModes.NoWrap;
                Stretch(_total.rectTransform);
                _total.rectTransform.offsetMin = new Vector2(6, 2);
                _total.rectTransform.offsetMax = new Vector2(-6, -2);
            }

            public void Show(CardDeck deck, List<Card> shown, List<float> faces, List<bool> up, float bottom, float cardHeight, bool playing, bool soft)
            {
                Pin(_rect, Vector2.zero, new Vector2(1, 0), new Vector2(0, bottom), new Vector2(0, bottom + cardHeight));
                if (!_cards.gameObject.activeSelf) _cards.gameObject.SetActive(true);
                Lay(deck, shown, faces, up, cardHeight, playing, soft);
            }

            /// <summary>Only the total, its box's right edge this far in from the window's (less its margin); no card faces. Returns the box's width.</summary>
            public float ShowCompact(CardDeck deck, List<Card> shown, List<float> faces, List<bool> up, float right, bool playing, bool soft)
            {
                if (_cards.gameObject.activeSelf) _cards.gameObject.SetActive(false);
                float width = Lay(deck, shown, faces, up, CardHeight, playing, soft);
                Pin(_rect, new Vector2(1, 0), Vector2.one, new Vector2(-right - width - 18, 0), new Vector2(-right, 0));
                return width;
            }

            /// <summary>Lays the cards and the total; returns the total's box width.</summary>
            float Lay(CardDeck deck, List<Card> shown, List<float> faces, List<bool> up, float cardHeight, bool playing, bool soft)
            {
                while (_views.Count < shown.Count) _views.Add(CardView.Make(_cards, deck));
                float width = cardHeight * CardDeck.Aspect;
                var xs = HandFan.Lay(shown.Count, CardsWidth / 2, width, CardsWidth, out _);
                up.Clear();
                for (int i = 0; i < _views.Count; i++)
                {
                    var view = _views[i];
                    bool here = i < shown.Count;
                    if (view.gameObject.activeSelf != here) view.gameObject.SetActive(here);
                    if (!here) continue;
                    var rect = view.rectTransform;
                    rect.anchorMin = rect.anchorMax = new Vector2(0, 0.5f);
                    rect.sizeDelta = new Vector2(width, cardHeight);
                    rect.anchoredPosition = new Vector2(xs[i], 0);
                    var pose = new CardPose(Vector2.zero, 0, true) { Face = faces[i] };
                    if (!view.Card.Equals(shown[i]) || !Mathf.Approximately(view.Pose.Face, pose.Face)) view.Show(shown[i], pose);
                    up.Add(faces[i] >= 0.5f);
                }

                string total = Showing(shown, up, soft, out bool bust);
                _total.text = total;
                _total.color = bust ? CardRed : playing ? Gold : Paper;
                _frame.enabled = playing;
                float box = BoxWidth(total);
                Pin(_box, new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(-box - 18, -32), new Vector2(-18, 32));
                return box;
            }
        }
    }
}
