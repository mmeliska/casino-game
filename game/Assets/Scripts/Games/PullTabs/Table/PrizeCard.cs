using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static Starflare.Ui.UiKit;

namespace Starflare.PullTabs
{
    /// <summary>
    /// The flare: the prize card taped up behind the bar for the box in play. One plain line a
    /// prize, in big type: what it pays, its symbol (three of it wins), and how many are still in
    /// the box. Tap it and the counter shows it bigger still. A line
    /// with none left is struck through in marker. The tickets left are at the foot, so you can
    /// see when a light box still has the hundred in it. A line flashes as its prize comes out of
    /// your hand. (Named for the card, so it isn't confused with the Starflare.)
    /// </summary>
    public sealed class PrizeCard
    {
        const float FlashSeconds = 1.2f;

        /// <summary>Type and row sizes at a scale of 1, the card on the counter's screen.</summary>
        const float TitleSize = 46, TitleHeight = 62, LineSize = 40, LineHeight = 64, TicketsLeftSize = 34, TicketsLeftHeight = 54;

        readonly float _scale;

        readonly PullTabGame _game;
        readonly PullTabLook _look;
        readonly TMP_Text _title, _ticketsLeft;
        readonly List<TMP_Text> _left = new List<TMP_Text>();
        readonly List<GameObject> _strikes = new List<GameObject>();
        readonly List<CanvasGroup> _lines = new List<CanvasGroup>();
        readonly List<Image> _glows = new List<Image>();
        readonly float[] _flash;

        /// <param name="scale">How big its type is: 1 on the counter's screen, more when it's shown up close.</param>
        public PrizeCard(Transform parent, PullTabGame game, PullTabLook look, float scale = 1)
        {
            _game = game;
            _scale = scale;
            _look = look ?? new PullTabLook();
            _flash = new float[game.Prizes.Count];

            bool drawn = _look.Card != null;
            var board = MakeImage(parent, "Prize Card", drawn ? Color.white : _look.CardBoard);
            board.sprite = drawn ? _look.Card : Rounded;
            board.type = Image.Type.Sliced;
            // The drawn card is nine-sliced (ArtImporter) and shown at a third of its pixels, so
            // its tape and ring stay card-sized; the lines keep inside its red border.
            if (drawn) board.pixelsPerUnitMultiplier = 3;
            Rect = AddVertical(board.gameObject, 2, drawn ? new RectOffset(56, 56, 34, 34) : new RectOffset(28, 28, 18, 18));
            var tap = board.gameObject.AddComponent<Button>();
            tap.transition = Selectable.Transition.None;
            tap.onClick.AddListener(() => Tapped?.Invoke());

            _title = Line(Rect, "Card Title", TitleSize, TitleHeight);
            _title.fontStyle = FontStyles.Bold;
            _title.color = _look.Band;

            foreach (var prize in game.Prizes) PrintLine(prize);

            _ticketsLeft = Line(Rect, "Tickets Left", TicketsLeftSize, TicketsLeftHeight);
        }

        public RectTransform Rect { get; }

        /// <summary>Told when the card's tapped, for a closer look.</summary>
        public event System.Action Tapped;

        /// <summary>
        /// The card's height, lines and all. Set on its layout element, so the card's picture
        /// (4:5, nine-sliced) never claims its own height and squeezes the ticket out.
        /// </summary>
        public float PreferredHeight
        {
            get
            {
                var group = Rect.GetComponent<VerticalLayoutGroup>();
                return group.padding.vertical + (TitleHeight + _game.Prizes.Count * LineHeight + TicketsLeftHeight) * _scale
                    + group.spacing * (_game.Prizes.Count + 1);
            }
        }

        /// <summary>
        /// Fills the card in for the box as it stands, with <paramref name="notShown"/> prizes (by
        /// line) still counted in it: they're sold, but their tabs aren't pulled yet, and the card
        /// doesn't give a ticket away before its tab does.
        /// </summary>
        public void Show(PullTabDeal deal, IReadOnlyList<int> notShown = null)
        {
            _title.text = $"{_game.Name}  ·  BOX {deal.Number}";
            for (int line = 0; line < _game.Prizes.Count; line++)
            {
                int count = _game.Prizes[line].Count;
                int left = deal.WinnersLeft[line] + (notShown == null ? 0 : notShown[line]);
                _left[line].text = count == 1
                    ? (left > 0 ? "still in" : "won")
                    : left == count ? $"all {count} left" : $"{left} of {count} left";
                _strikes[line].SetActive(left == 0);
                _lines[line].alpha = left == 0 ? 0.55f : 1;
            }
            _ticketsLeft.text = $"{deal.TicketsLeft} of {_game.BoxSize} tickets left";
        }

        /// <summary>The line paying <paramref name="amount"/>, or -1.</summary>
        public int LineOf(int amount)
        {
            for (int i = 0; i < _game.Prizes.Count; i++)
                if (_game.Prizes[i].Amount == amount) return i;
            return -1;
        }

        /// <summary>Lights a line up for a moment: its prize just came out of your hand.</summary>
        public void Flash(int line)
        {
            if (line >= 0) _flash[line] = FlashSeconds;
        }

        /// <summary>Fades the flashes; the counter steps it each frame.</summary>
        public void Step(float seconds)
        {
            for (int i = 0; i < _flash.Length; i++)
            {
                if (_flash[i] <= 0) continue;
                _flash[i] = Mathf.Max(0, _flash[i] - seconds);
                var glow = Gold;
                glow.a = 0.7f * _flash[i] / FlashSeconds;
                _glows[i].color = glow;
            }
        }

        void PrintLine(PullTabPrize prize)
        {
            var row = MakeRow(Rect, $"Line {Money(prize.Amount)}");
            row.GetComponent<LayoutElement>().preferredHeight = LineHeight * _scale;
            var group = row.GetComponent<HorizontalLayoutGroup>();
            group.childForceExpandWidth = false;
            group.childControlHeight = true;
            group.childForceExpandHeight = true;
            group.padding = new RectOffset(10, 10, 0, 0);
            _lines.Add(row.gameObject.AddComponent<CanvasGroup>());

            // Behind the line: the flash as its prize is won.
            var glow = MakeImage(row, "Glow", Color.clear);
            glow.sprite = Rounded;
            glow.type = Image.Type.Sliced;
            glow.raycastTarget = false;
            glow.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            Stretch(glow.rectTransform);
            _glows.Add(glow);

            var amount = Cell(row, "Amount", Money(prize.Amount), 150, 0);
            amount.fontStyle = FontStyles.Bold;
            amount.alignment = TextAlignmentOptions.Left;
            PrintSymbols(row, prize.Symbol);
            var left = Cell(row, $"Left {Money(prize.Amount)}", "", 230, 0);
            left.alignment = TextAlignmentOptions.Right;
            _left.Add(left);

            // The marker line through a prize that's gone.
            var strike = MakeImage(row, "Cashed", _look.Marker);
            strike.raycastTarget = false;
            strike.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            Pin(strike.rectTransform, new Vector2(0, 0.5f), new Vector2(1, 0.5f), new Vector2(0, -3), new Vector2(0, 3));
            strike.rectTransform.localRotation = Quaternion.Euler(0, 0, -1.5f);
            strike.gameObject.SetActive(false);
            _strikes.Add(strike.gameObject);
        }

        /// <summary>The prize's symbol and "×3": its picture once drawn, its word till then.</summary>
        void PrintSymbols(Transform row, string symbol)
        {
            var symbols = new GameObject("Symbols", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            symbols.transform.SetParent(row, false);
            symbols.GetComponent<LayoutElement>().flexibleWidth = 1;
            var group = symbols.GetComponent<HorizontalLayoutGroup>();
            group.spacing = 8 * _scale;
            group.childAlignment = TextAnchor.MiddleLeft;
            group.childControlWidth = group.childControlHeight = true;
            group.childForceExpandWidth = false;
            group.childForceExpandHeight = true;
            if (_look.Symbols.TryGetValue(symbol, out var picture) && picture != null)
            {
                var image = MakeImage(symbols.transform, symbol, Color.white);
                image.sprite = picture;
                image.preserveAspect = true;
                image.raycastTarget = false;
                image.gameObject.AddComponent<LayoutElement>().preferredWidth = 56 * _scale;
                Cell(symbols.transform, "Times", "\u00d73", 0, 1);
                return;
            }
            var words = Cell(symbols.transform, "Words", $"{symbol} \u00d73", 0, 1);
            words.enableAutoSizing = true;
            words.fontSizeMin = 20 * _scale;
            words.fontSizeMax = LineSize * _scale;
        }

        TMP_Text Cell(Transform row, string name, string text, float width, float flexible)
        {
            var cell = MakeText(row, text, Mathf.RoundToInt(LineSize * _scale), TextAnchor.MiddleLeft, 0);
            cell.name = name;
            cell.color = _look.CardInk;
            NoWrap(cell);
            var layout = cell.gameObject.AddComponent<LayoutElement>();
            layout.preferredWidth = width * _scale;
            layout.flexibleWidth = flexible;
            return cell;
        }

        TMP_Text Line(Transform parent, string name, float size, float height)
        {
            var text = MakeText(parent, "", Mathf.RoundToInt(size * _scale), TextAnchor.MiddleCenter, height * _scale);
            text.name = name;
            text.color = _look.CardInk;
            NoWrap(text);
            return text;
        }
    }
}
