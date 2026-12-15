using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static Starflare.Ui.UiKit;

namespace Starflare.PullTabs
{
    /// <summary>
    /// One ticket in your hand, printed the way a break-open is: the name in a band across the
    /// top, a perforated tab over each row of symbols, the price and how to play at the foot.
    /// Drag a tab up and it tears away (<see cref="TabPeel"/>), showing its row; the winning row
    /// lights up in gold with its prize, and pulses. The ticket's already settled, so pulling only
    /// shows it. A tap anywhere else on it is passed on, for the counter to bring it to the front
    /// or move on. Built at
    /// <see cref="Width"/> by <see cref="Height"/>; the counter scales it to fit.
    /// </summary>
    public sealed class PullTabView
    {
        public const float Width = 360, Height = 600;

        const float PulseSeconds = 0.6f;

        readonly PullTabLook _look;
        readonly Action<PullTabView, int> _pulled;
        readonly List<TabPeel> _tabs = new List<TabPeel>();
        readonly List<Image> _frames = new List<Image>();
        readonly List<RectTransform> _rows = new List<RectTransform>();
        readonly bool[] _open;
        float _pulse = -1;
        CanvasGroup _fade;
        bool _focused = true;

        /// <param name="number">Its place in your hand, from 1: the ticket is named for it.</param>
        /// <param name="pulled">Told each time a tab comes away, with the tab.</param>
        /// <param name="tapped">Told when the ticket's tapped anywhere but a tab it can tear.</param>
        public PullTabView(Transform parent, PullTabTicket ticket, PullTabLook look, int number, Action<PullTabView, int> pulled, Action<PullTabView> tapped = null)
        {
            Ticket = ticket;
            _look = look ?? new PullTabLook();
            _pulled = pulled;
            _open = new bool[ticket.Rows.Count];

            var card = MakeImage(parent, $"Ticket {number}", _look.Front != null ? Color.white : _look.Paper);
            Rect = card.rectTransform;
            Rect.sizeDelta = new Vector2(Width, Height);
            if (_look.Front != null) card.sprite = _look.Front;
            else
            {
                card.sprite = Rounded;
                card.type = Image.Type.Sliced;
            }
            var tap = card.gameObject.AddComponent<Button>();
            tap.transition = Selectable.Transition.None;
            tap.onClick.AddListener(() => tapped?.Invoke(this));
            _fade = card.gameObject.AddComponent<CanvasGroup>();

            PrintBand(ticket.Game);
            PrintRows(ticket);
            PrintFoot(ticket.Game);
        }

        public PullTabTicket Ticket { get; }
        public RectTransform Rect { get; }

        public bool AllOpen => _open.All(o => o);

        /// <summary>At least one tab is off.</summary>
        public bool AnyOpen => _open.Any(o => o);

        /// <summary>The prize shows: its tab is pulled (0 for a loser).</summary>
        public int PrizeShowing => Ticket.IsWinner && _open[Ticket.WinningTab] ? Ticket.Prize : 0;

        public bool IsOpen(int tab) => _open[tab];

        /// <summary>How solid the ticket is drawn: the ones either side of the one in front are dimmed.</summary>
        public float Alpha
        {
            get => _fade.alpha;
            set => _fade.alpha = value;
        }

        /// <summary>
        /// Whether it's the ticket in front, whose tabs tear. The ones either side only take a
        /// tap, to bring them to the front, so a stray touch never opens one you aren't looking at.
        /// </summary>
        public bool Focused
        {
            get => _focused;
            set
            {
                _focused = value;
                foreach (var tab in _tabs) tab.GetComponent<Image>().raycastTarget = value;
            }
        }

        /// <summary>A tab's peel, for the finger (and tests) to work.</summary>
        public TabPeel Tab(int tab) => _tabs[tab];

        /// <summary>A row of symbols, where its prize rises from.</summary>
        public RectTransform Row(int tab) => _rows[tab];

        /// <summary>Pulls one tab at once, top first from 0, with no peel.</summary>
        public void Pull(int tab)
        {
            if (_open[tab]) return;
            _tabs[tab].Remove();
            Open(tab);
        }

        public void PullAll()
        {
            for (int i = 0; i < _open.Length; i++) Pull(i);
        }

        /// <summary>Moves the winning row's pulse on; the counter steps it each frame.</summary>
        public void Step(float seconds)
        {
            if (_pulse < 0) return;
            _pulse += seconds;
            float t = Mathf.Clamp01(_pulse / PulseSeconds);
            float scale = 1 + 0.08f * Mathf.Sin(t * Mathf.PI);
            _rows[Ticket.WinningTab].localScale = new Vector3(scale, scale, 1);
            _frames[Ticket.WinningTab].rectTransform.localScale = new Vector3(scale, scale, 1);
            if (t >= 1) _pulse = -1;
        }

        public void Destroy() => UnityEngine.Object.Destroy(Rect.gameObject);

        void Open(int tab)
        {
            if (_open[tab]) return;
            _open[tab] = true;
            if (tab == Ticket.WinningTab)
            {
                _frames[tab].gameObject.SetActive(true);
                if (!Ui.ReducedMotion.Asked()) _pulse = 0;
            }
            _pulled?.Invoke(this, tab);
        }

        void PrintBand(PullTabGame game)
        {
            // On the drawn face the band is printed already, a bell and a mug at its ends: the
            // name goes between them, in the art's band, and nothing covers it.
            bool drawn = _look.Front != null;
            var band = MakeImage(Rect, "Band", drawn ? Color.clear : _look.Band);
            band.raycastTarget = false;
            if (drawn) Pin(band.rectTransform, new Vector2(0.27f, 0.81f), new Vector2(0.73f, 0.98f), Vector2.zero, Vector2.zero);
            else Pin(band.rectTransform, new Vector2(0, 0.83f), new Vector2(1, 0.96f), new Vector2(10, 0), new Vector2(-10, 0));
            var name = MakeText(band.transform, game.Name, 52, TextAnchor.MiddleCenter, 0);
            name.name = "Name";
            name.color = _look.BandInk;
            name.fontStyle = FontStyles.Bold | FontStyles.Italic;
            name.enableAutoSizing = true;
            name.fontSizeMin = 20;
            name.fontSizeMax = 52;
            NoWrap(name);
            Stretch(name.rectTransform);
        }

        /// <summary>The rows share the middle of the ticket, each under its own tab.</summary>
        void PrintRows(PullTabTicket ticket)
        {
            const float top = 0.8f, bottom = 0.15f, gap = 0.025f;
            int count = ticket.Rows.Count;
            float share = (top - bottom - gap * (count - 1)) / count;
            for (int tab = 0; tab < count; tab++)
            {
                float rowTop = top - tab * (share + gap);
                var min = new Vector2(0, rowTop - share);
                var max = new Vector2(1, rowTop);
                bool wins = tab == ticket.WinningTab;

                var frame = MakeImage(Rect, $"Win {tab + 1}", Gold);
                frame.sprite = Rounded;
                frame.type = Image.Type.Sliced;
                frame.raycastTarget = false;
                Pin(frame.rectTransform, min, max, new Vector2(12, -6), new Vector2(-12, 6));
                frame.gameObject.SetActive(false);
                _frames.Add(frame);

                var window = MakeImage(Rect, $"Row {tab + 1}", _look.Window);
                window.raycastTarget = false;
                _rows.Add(window.rectTransform);
                Pin(window.rectTransform, min, max, new Vector2(22, 0), new Vector2(-22, 0));
                var cells = window.gameObject.AddComponent<HorizontalLayoutGroup>();
                cells.padding = new RectOffset(6, 6, 6, wins ? 30 : 6);
                cells.spacing = 12;
                cells.childControlWidth = cells.childControlHeight = true;
                cells.childForceExpandWidth = cells.childForceExpandHeight = true;
                foreach (string symbol in ticket.Rows[tab]) PrintSymbol(window.transform, symbol);
                if (wins)
                {
                    var prize = MakeText(window.transform, $"WIN {Money(ticket.Prize)}", 24, TextAnchor.MiddleCenter, 0);
                    prize.name = "Prize";
                    prize.color = _look.Band;
                    prize.fontStyle = FontStyles.Bold;
                    prize.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
                    Pin(prize.rectTransform, Vector2.zero, new Vector2(1, 0), Vector2.zero, new Vector2(0, 30));
                }

                _tabs.Add(MakeTab(min, max, tab));
            }
        }

        void PrintSymbol(Transform row, string symbol)
        {
            if (_look.Symbols.TryGetValue(symbol, out var picture) && picture != null)
            {
                var image = MakeImage(row, symbol, Color.white);
                image.sprite = picture;
                image.preserveAspect = true;
                image.raycastTarget = false;
                return;
            }
            var word = MakeText(row, symbol, 30, TextAnchor.MiddleCenter, 0);
            word.name = symbol;
            word.color = _look.Ink;
            word.fontStyle = FontStyles.Bold;
            word.enableAutoSizing = true;
            word.fontSizeMin = 14;
            word.fontSizeMax = 30;
            NoWrap(word);
        }

        /// <summary>The tab over a row: a peel the size of the row, PULL printed on it and a perforated edge.</summary>
        TabPeel MakeTab(Vector2 min, Vector2 max, int tab)
        {
            var cover = MakeImage(Rect, $"Tab {tab + 1}", _look.Tab != null ? Color.white : _look.Cover);
            cover.sprite = _look.Tab != null ? _look.Tab : Rounded;
            Pin(cover.rectTransform, min, max, new Vector2(16, -4), new Vector2(-16, 4));
            if (_look.Tab == null)
            {
                // The perforations along the tab's top edge, where it tears away.
                for (int i = 0; i < 14; i++)
                {
                    var hole = MakeImage(cover.transform, "Perforation", _look.Paper);
                    hole.sprite = Circle;
                    hole.raycastTarget = false;
                    float x = (i + 0.5f) / 14;
                    Pin(hole.rectTransform, new Vector2(x, 1), new Vector2(x, 1), new Vector2(-4, -12), new Vector2(4, -4));
                }
            }
            // PULL in the middle, with an arrow up the way it tears; the drawn tab leaves it
            // plain between its mug and dartboard.
            var pull = MakeText(cover.transform, "PULL \u2191", 40, TextAnchor.MiddleCenter, 0);
            pull.name = "Pull";
            pull.color = _look.CoverInk;
            pull.fontStyle = FontStyles.Bold;
            pull.characterSpacing = 8;
            pull.raycastTarget = false;
            Stretch(pull.rectTransform);

            var peel = cover.gameObject.AddComponent<TabPeel>();
            peel.Init(cover, _look.TabBack, pull, () => Open(tab));
            return peel;
        }

        void PrintFoot(PullTabGame game)
        {
            var price = MakeText(Rect, $"{Money(game.Price)}   {game.HowToPlay}", 20, TextAnchor.MiddleCenter, 0);
            price.name = "Foot";
            price.color = _look.Ink;
            price.enableAutoSizing = true;
            price.fontSizeMin = 10;
            price.fontSizeMax = 20;
            // The drawn face has a dart in each bottom corner: the line keeps between them.
            float side = _look.Front != null ? 0.22f : 0;
            Pin(price.rectTransform, new Vector2(side, 0.02f), new Vector2(1 - side, 0.13f), new Vector2(18, 0), new Vector2(-18, 0));
        }
    }
}
