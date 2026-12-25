using System;
using System.Collections.Generic;
using System.Linq;
using Starflare.State;
using Starflare.Ui;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static Starflare.Ui.UiKit;

namespace Starflare.PullTabs
{
    /// <summary>
    /// Pull tabs over the bar: buy one, five or ten out of the box and they're in your hand as a
    /// row of tickets, one in front as big as the screen allows and its neighbours peeking in at
    /// the sides. Swipe through them; drag a tab up to tear it off. An opened ticket stays in front
    /// till you move on (a tap on it brings round the next sealed one), and the markers under the
    /// tickets show each one sealed, lost or won (tap one to go to it). The prize card shows what's still in the box. A purchase settles
    /// into the player state the moment it's made, with the box as it stands after it, so the
    /// box carries over from night to night (<see cref="PlayerState.ApplyBoxSale"/>); opening the
    /// tickets only shows them, and the cash and the card wait for each tab. Like the machines it
    /// raises a break point when you get up, and never reads story state or saves. UI built in
    /// code, portrait or landscape.
    /// </summary>
    public sealed class PullTabCounter : MonoBehaviour
    {
        /// <summary>The handfuls you can buy at once, in tickets.</summary>
        public static readonly int[] Handfuls = { 1, 5, 10 };

        const float SlideSeconds = 0.28f, PopSeconds = 1.2f, PopRise = 160;

        /// <summary>A swipe this far (a share of one ticket's step) or this fast (units a second) moves to the next.</summary>
        const float SwipeShare = 0.18f, SwipeSpeed = 900;

        /// <summary>Raised at a break point, where story beats and seed reveals may fire.</summary>
        public event Action<BreakPoint> BreakPointReached;

        public PullTabGame Game { get; private set; }

        /// <summary>The box in play while you're at the bar; null before you've stepped up.</summary>
        public PullTabDeal Deal { get; private set; }

        /// <summary>This sitting so far; still readable at the break point after you get up.</summary>
        public int SittingNet => _state == null ? 0 : _state.BankrollNow - _sittingStartBankroll;
        public int SittingRounds { get; private set; }

        /// <summary>The tickets of the last purchase, in the order they're in your hand.</summary>
        public IReadOnlyList<PullTabTicket> Tickets => _views.Select(v => v.Ticket).ToList();

        /// <summary>Every ticket in your hand, in order.</summary>
        public IReadOnlyList<PullTabView> Hand => _views;

        /// <summary>The ticket in front, or null with none bought.</summary>
        public PullTabView Current => _views.Count == 0 ? null : _views[Index];

        /// <summary>Which ticket is in front, from 0.</summary>
        public int Index { get; private set; }

        /// <summary>Every ticket bought is open (true with none bought).</summary>
        public bool AllOpen => _views.All(v => v.AllOpen);

        PlayerState _state;
        Sitting _sitting;
        System.Random _random;
        PullTabLook _look;
        string _boxId;
        int _sittingStartBankroll;
        int _boxesOpened;
        int _fromThisBox;
        Tween _slide = new Tween(0);
        float _dragTickets;
        float _step = 1;

        readonly List<PullTabView> _views = new List<PullTabView>();
        readonly List<Image> _markers = new List<Image>();
        readonly List<TMP_Text> _markerTexts = new List<TMP_Text>();
        readonly List<Pop> _pops = new List<Pop>();

        GameObject _root;
        RectTransform _column, _body, _play, _stage, _strip, _side, _buttons, _popLayer;
        GameHeader _gameHeader;
        TMP_Text _statusText, _ticketCount;
        PrizeCard _card, _closeUp;
        GameObject _closeUpLayer;
        Button _getUpButton, _openRestButton;
        readonly List<Button> _buyButtons = new List<Button>();

        Sprite _plate;
        float _plateFocus;
        Image _plateImage;
        CoverFit _plateFit;

        /// <summary>
        /// Sets the counter up over the venue's plate, selling <paramref name="game"/> from the
        /// venue's box (<paramref name="boxId"/>, its place id). It stays hidden until you step up.
        /// A seeded random is for tests.
        /// </summary>
        public void Init(PullTabGame game, string boxId, Sprite plate, float plateFocus, PullTabLook look = null, System.Random random = null)
        {
            if (string.IsNullOrEmpty(boxId)) throw new ArgumentException("A counter sells from a venue's box.", nameof(boxId));
            Game = game ?? throw new ArgumentNullException(nameof(game));
            _boxId = boxId;
            _look = look ?? new PullTabLook();
            _plate = plate;
            _plateFocus = plateFocus;
            _random = random ?? new System.Random();
            BuildUi();
            _root.SetActive(false);
        }

        /// <summary>The venue's plate behind the counter, for the venue to bring to life.</summary>
        public Image Backdrop => _plateImage;

        /// <summary>Steps you up to the bar with this state, the clock moving at this pace while you play.</summary>
        public void SitDown(PlayerState state, ClockPace pace)
        {
            _state = state;
            _sitting = new Sitting(pace);
            _sittingStartBankroll = state.BankrollNow;
            SittingRounds = 0;
            _boxesOpened = 0;
            Deal = DealFrom(state);
            ClearHand();
            _root.SetActive(true);
            Refresh();
        }

        /// <summary>
        /// The venue's box as the save has it: a fresh first box before any sale here, and the
        /// next box if the saved one can't be this game's any more (it was retuned since).
        /// </summary>
        public PullTabDeal DealFrom(PlayerState state)
        {
            var box = state.BoxAt(_boxId);
            if (box == null) return PullTabDeal.Open(Game);
            return PullTabDeal.Resume(Game, box.Number, box.TicketsLeft, box.WinnersLeft) ?? PullTabDeal.Open(Game, box.Number + 1);
        }

        /// <summary>The top prizes cashed at this bar over every box, for the venue's scenes.</summary>
        public int TopPrizesCashed(PlayerState state) => DealFrom(state).TopPrizesCashed;

        void Update()
        {
            if (_sitting == null || !_root.activeSelf) return;
            float seconds = Mathf.Min(Time.unscaledDeltaTime, Sitting.MaxFrameSeconds);
            _sitting.Play(seconds);
            _slide.Step(seconds);
            foreach (var view in _views) view.Step(seconds);
            _card.Step(seconds);
            StepPops(seconds);
            LayOutHand();
            RefreshMeters();
        }

        bool Broke => _state.BankrollNow < Game.Price;

        // ---- Play ----

        /// <summary>Buys a handful out of the box: settled now, the box saved as it stands after.</summary>
        public void Buy(int count)
        {
            if (_state == null || !AllOpen || count * Game.Price > _state.BankrollNow) return;
            var sale = Deal.Sell(count, _random);
            _state.ApplyBoxSale(BoxNow(), sale.Net, _sitting.TakeMinutes());
            SittingRounds++;
            _boxesOpened = sale.BoxesOpened;
            _fromThisBox = sale.FromThisBox;

            ClearHand();
            for (int i = 0; i < sale.Tickets.Count; i++)
                _views.Add(new PullTabView(_stage, sale.Tickets[i], _look, i + 1, OnPulled, OnTapped));
            BuildMarkers();
            // Just stepped up, the screen may not be laid out yet: lay it out now, so the tickets
            // are in place before a tab can come off one.
            if (_stage.rect.width <= 0) LayoutRebuilder.ForceRebuildLayoutImmediate(_column);
            GoTo(0, slide: false);
        }

        /// <summary>Brings a ticket to the front: by swipe, by a tap on it or its marker.</summary>
        public void GoTo(int index) => GoTo(index, slide: true);

        /// <summary>
        /// Once the ticket in front is open, brings round the next sealed one (looking on, then
        /// from the start). Only when you ask: an opened ticket never slides away on its own, so
        /// you can look at it as long as you like (Mike, 2026-12-14).
        /// </summary>
        public void Next()
        {
            if (Current == null || !Current.AllOpen) return;
            for (int step = 1; step < _views.Count; step++)
            {
                int i = (Index + step) % _views.Count;
                if (_views[i].AllOpen) continue;
                GoTo(i);
                return;
            }
        }

        /// <summary>Opens every tab left on every ticket in your hand.</summary>
        void OpenRest()
        {
            foreach (var view in _views) view.PullAll();
            Refresh();
        }

        void GoTo(int index, bool slide)
        {
            if (_views.Count == 0) return;
            Index = Mathf.Clamp(index, 0, _views.Count - 1);
            if (slide && !ReducedMotion.Asked()) _slide.To(Index, SlideSeconds);
            else _slide.Set(Index);
            for (int i = 0; i < _views.Count; i++) _views[i].Focused = i == Index;
            LayOutHand();
            Refresh();
        }

        void OnPulled(PullTabView view, int tab)
        {
            if (tab == view.Ticket.WinningTab)
            {
                _card.Flash(_card.LineOf(view.Ticket.Prize));
                if (view == Current) PopPrize(view, tab);
            }
            Refresh();
        }

        /// <summary>A ticket off to the side comes to the front; the one in front, once open, moves on.</summary>
        void OnTapped(PullTabView view)
        {
            int index = _views.IndexOf(view);
            if (index != Index) GoTo(index);
            else if (view.AllOpen) Next();
        }

        void OnSwipe(float distance) => _dragTickets = -distance / _step;

        void OnSwipeEnd(float distance, float speed)
        {
            int target = Index;
            if (distance < -_step * SwipeShare || speed < -SwipeSpeed) target++;
            else if (distance > _step * SwipeShare || speed > SwipeSpeed) target--;
            // Carry on from where the finger left it, not from where it started.
            _slide.Set(_slide.Value + _dragTickets);
            _dragTickets = 0;
            GoTo(target);
        }

        TicketBox BoxNow() => new TicketBox
        {
            Id = _boxId,
            Number = Deal.Number,
            TicketsLeft = Deal.TicketsLeft,
            WinnersLeft = Deal.WinnersLeft.ToArray(),
        };

        void ClearHand()
        {
            foreach (var view in _views) view.Destroy();
            _views.Clear();
            foreach (var pop in _pops) Destroy(pop.Text.gameObject);
            _pops.Clear();
            Index = 0;
            _slide.Set(0);
            _dragTickets = 0;
            BuildMarkers();
        }

        void GetUp()
        {
            if (!AllOpen) return;
            HideCloseUp();
            _state.PassTime(_sitting.TakeMinutes());
            ClearHand();
            _root.SetActive(false);
            BreakPointReached?.Invoke(BreakPoint.GotUpFromTable);
        }

        // ---- Display ----

        void Refresh()
        {
            if (_state == null) return;
            int won = _views.Sum(v => v.Ticket.Prize);
            var current = Current;
            if (current == null)
                SetStatus(Broke ? "You're broke. Get up and find another way back in." : "Kasia keeps them under the counter. A dollar a ticket.", Color.white);
            else if (!current.AllOpen) SetStatus("Drag a tab up to tear it off.", Color.white);
            else if (!AllOpen)
                SetStatus(current.Ticket.IsWinner ? $"Winner!  {Money(current.Ticket.Prize)}" : "Not a winner.", current.Ticket.IsWinner ? Gold : new Color(1, 1, 1, 0.8f));
            else if (_boxesOpened > 0) SetStatus($"{(won > 0 ? $"Winners: {Money(won)}. " : "")}That was the last of the box. Kasia opens a new one.", won > 0 ? Gold : Color.white);
            else if (won > 0) SetStatus(_views.Count == 1 ? $"Winner!  {Money(won)}" : $"Winners!  {Money(won)}", Gold);
            else SetStatus(_views.Count == 1 ? "Not a winner." : "No winners.", new Color(1, 1, 1, 0.8f));

            bool opening = !AllOpen;
            _openRestButton.gameObject.SetActive(opening);
            for (int i = 0; i < Handfuls.Length; i++)
            {
                _buyButtons[i].gameObject.SetActive(!opening);
                _buyButtons[i].interactable = Handfuls[i] * Game.Price <= _state.BankrollNow;
            }
            _getUpButton.interactable = !opening;
            RefreshMarkers();
            if (Deal != null)
            {
                _card.Show(Deal, NotShownByLine());
                if (_closeUp != null) _closeUp.Show(Deal, NotShownByLine());
            }
            RefreshMeters();
        }

        /// <summary>The prizes from the box in play still behind their tabs, by prize line.</summary>
        int[] NotShownByLine()
        {
            var notShown = new int[Game.Prizes.Count];
            for (int i = _views.Count - _fromThisBox; i < _views.Count; i++)
            {
                var view = _views[i];
                if (view.Ticket.IsWinner && view.PrizeShowing == 0) notShown[_card.LineOf(view.Ticket.Prize)]++;
            }
            return notShown;
        }

        void SetStatus(string text, Color ink)
        {
            _statusText.text = text;
            _statusText.color = ink;
        }

        /// <summary>
        /// Cash and the clock. The tickets are settled when they're bought, so until a winning tab
        /// is pulled the cash shows what you had less the price, as if that prize were still to claim.
        /// </summary>
        void RefreshMeters()
        {
            int notYetShown = _views.Sum(v => v.Ticket.Prize - v.PrizeShowing);
            _gameHeader.Show(_state.BankrollNow - notYetShown, _state.Debts, _state.Clock, _sitting.ClockStopped ? " (late)" : "");
        }

        /// <summary>
        /// The hand in a row across the stage: the ticket in front as big as fits, leaving room
        /// for its neighbours to peek in at the sides, smaller and dimmed.
        /// </summary>
        void LayOutHand()
        {
            if (_views.Count == 0) return;
            var size = _stage.rect.size;
            if (size.x <= 0 || size.y <= 0) return;
            float room = _views.Count > 1 ? 0.8f : 1;
            float scale = 0.96f * Mathf.Min(size.x * room / PullTabView.Width, size.y / PullTabView.Height);
            _step = PullTabView.Width * scale * 1.04f;
            float at = _slide.Value + _dragTickets;
            PullTabView nearest = null;
            float nearestOff = float.MaxValue;
            for (int i = 0; i < _views.Count; i++)
            {
                var view = _views[i];
                float off = i - at;
                float side = Mathf.Clamp01(Mathf.Abs(off));
                var rect = view.Rect;
                rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
                rect.anchoredPosition = new Vector2(off * _step, 0);
                float s = scale * (1 - 0.12f * side);
                rect.localScale = new Vector3(s, s, 1);
                view.Alpha = Mathf.Abs(off) > 2.2f ? 0 : 1 - 0.45f * side;
                if (Mathf.Abs(off) < nearestOff)
                {
                    nearestOff = Mathf.Abs(off);
                    nearest = view;
                }
            }
            // The one nearest the middle is drawn over its neighbours.
            nearest?.Rect.SetAsLastSibling();
        }

        /// <summary>One marker a ticket, under the hand: sealed, lost, or won with its prize.</summary>
        void BuildMarkers()
        {
            ClearChildren(_strip);
            _markers.Clear();
            _markerTexts.Clear();
            for (int i = 0; i < _views.Count; i++)
            {
                int index = i;
                var marker = MakeImage(_strip, $"Marker {i + 1}", Color.white);
                marker.sprite = Rounded;
                marker.type = Image.Type.Sliced;
                var layout = marker.gameObject.AddComponent<LayoutElement>();
                layout.preferredWidth = 64;
                layout.preferredHeight = 64;
                marker.gameObject.AddComponent<Button>().onClick.AddListener(() => GoTo(index));
                var text = MakeText(marker.transform, "", 24, TextAnchor.MiddleCenter, 0);
                text.name = "Prize";
                text.fontStyle = FontStyles.Bold;
                text.enableAutoSizing = true;
                text.fontSizeMin = 14;
                text.fontSizeMax = 24;
                NoWrap(text);
                Stretch(text.rectTransform);
                _markers.Add(marker);
                _markerTexts.Add(text);
            }
        }

        void RefreshMarkers()
        {
            bool hand = _views.Count > 1;
            _strip.gameObject.SetActive(hand);
            _ticketCount.gameObject.SetActive(hand);
            if (!hand) return;
            int shown = _views.Sum(v => v.PrizeShowing);
            _ticketCount.text = $"Ticket {Index + 1} of {_views.Count}" + (shown > 0 ? $"   ·   won {Money(shown)}" : "");
            for (int i = 0; i < _views.Count; i++)
            {
                var view = _views[i];
                bool open = view.AllOpen;
                _markers[i].color = !open ? new Color(_look.Paper.r, _look.Paper.g, _look.Paper.b, view.AnyOpen ? 0.75f : 0.4f)
                    : view.Ticket.IsWinner ? Gold : new Color(0.35f, 0.33f, 0.32f, 0.9f);
                _markerTexts[i].text = open && view.Ticket.IsWinner ? Money(view.Ticket.Prize) : open ? "–" : "";
                _markerTexts[i].color = view.Ticket.IsWinner ? InkBlack : new Color(1, 1, 1, 0.7f);
                float s = i == Index ? 1.25f : 1;
                _markers[i].rectTransform.localScale = new Vector3(s, s, 1);
            }
        }

        sealed class Pop
        {
            public TMP_Text Text;
            public Vector2 From;
            public float Time;
        }

        /// <summary>The prize rising off its row, gold, and fading as it goes into your cash.</summary>
        void PopPrize(PullTabView view, int tab)
        {
            var text = MakeText(_popLayer, $"+{Money(view.Ticket.Prize)}", 84, TextAnchor.MiddleCenter, 0);
            text.name = "Prize Pop";
            text.color = Gold;
            text.fontStyle = FontStyles.Bold;
            NoWrap(text);
            Shadowed(text);
            var rect = text.rectTransform;
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = new Vector2(400, 120);
            Vector2 from = _popLayer.InverseTransformPoint(view.Row(tab).position);
            rect.anchoredPosition = from;
            _pops.Add(new Pop { Text = text, From = from });
        }

        void StepPops(float seconds)
        {
            bool still = ReducedMotion.Asked();
            for (int i = _pops.Count - 1; i >= 0; i--)
            {
                var pop = _pops[i];
                pop.Time += seconds;
                float t = Mathf.Clamp01(pop.Time / PopSeconds);
                if (!still) pop.Text.rectTransform.anchoredPosition = pop.From + new Vector2(0, PopRise * Tween.EaseOut(t));
                pop.Text.alpha = t < 0.5f ? 1 : 1 - (t - 0.5f) * 2;
                if (t < 1) continue;
                Destroy(pop.Text.gameObject);
                _pops.RemoveAt(i);
            }
        }

        // ---- UI construction ----

        void BuildUi()
        {
            var canvas = MakeCanvas(transform, "Pull Tab Canvas", 0);
            _root = canvas.gameObject;

            var backdrop = MakeImage(canvas.transform, "Backdrop", Color.black);
            Stretch(backdrop.rectTransform);
            _plateImage = MakeImage(backdrop.transform, "Plate", Color.white);
            _plateImage.raycastTarget = false;
            _plateFit = _plateImage.gameObject.AddComponent<CoverFit>();
            _plateFit.Show(_plateImage, _plate, _plateFocus);
            // The bar goes dim behind the tickets, so they read.
            var shade = MakeImage(canvas.transform, "Shade", new Color(0, 0, 0, 0.62f));
            Stretch(shade.rectTransform);

            var safe = new GameObject("Safe Area", typeof(RectTransform), typeof(SafeAreaFitter));
            safe.transform.SetParent(canvas.transform, false);
            Stretch((RectTransform)safe.transform);
            _column = AddVertical(safe, 16, new RectOffset(36, 36, 28, 28));

            _gameHeader = GameHeader.Make(_column, GetUp);
            _getUpButton = _gameHeader.Leave;

            _card = new PrizeCard(_column, Game, _look);
            _card.Tapped += ShowCloseUp;
            // The card's height is its lines', never its picture's (PrizeCard.PreferredHeight).
            var cardLayout = _card.Rect.gameObject.AddComponent<LayoutElement>();
            cardLayout.layoutPriority = 2;
            cardLayout.minHeight = cardLayout.preferredHeight = _card.PreferredHeight;
            cardLayout.flexibleHeight = 0;

            _body = MakeRow(_column, "Body");
            _body.GetComponent<LayoutElement>().flexibleHeight = 1;
            var bodyGroup = _body.GetComponent<HorizontalLayoutGroup>();
            bodyGroup.spacing = 32;
            bodyGroup.childForceExpandWidth = false;
            bodyGroup.childForceExpandHeight = true;

            // The hand: the tickets on a stage you swipe across, which one is up, and the markers.
            var play = new GameObject("Play", typeof(RectTransform), typeof(LayoutElement));
            play.transform.SetParent(_body, false);
            _play = AddVertical(play, 8, new RectOffset());
            var playLayout = play.GetComponent<LayoutElement>();
            playLayout.flexibleWidth = 1;
            playLayout.minWidth = playLayout.preferredWidth = 0;

            var stage = MakeImage(_play, "Stage", Color.clear);
            _stage = stage.rectTransform;
            var stageLayout = stage.gameObject.AddComponent<LayoutElement>();
            stageLayout.flexibleHeight = 1;
            stageLayout.minHeight = stageLayout.preferredHeight = 0;
            var swipe = stage.gameObject.AddComponent<TicketSwipe>();
            swipe.Dragged = OnSwipe;
            swipe.Released = OnSwipeEnd;
            // The neighbours peek in from the sides; they stay inside the stage.
            stage.gameObject.AddComponent<RectMask2D>();

            _ticketCount = MakeText(_play, "", 32, TextAnchor.MiddleCenter, 44);
            _ticketCount.name = "Ticket Count";
            _ticketCount.color = new Color(1, 1, 1, 0.85f);
            NoWrap(_ticketCount);

            _strip = MakeRow(_play, "Markers");
            _strip.GetComponent<LayoutElement>().preferredHeight = 84;
            var stripGroup = _strip.GetComponent<HorizontalLayoutGroup>();
            stripGroup.spacing = 14;
            stripGroup.childAlignment = TextAnchor.MiddleCenter;
            stripGroup.childControlWidth = stripGroup.childControlHeight = true;
            stripGroup.childForceExpandWidth = stripGroup.childForceExpandHeight = false;

            var side = new GameObject("Side", typeof(RectTransform), typeof(LayoutElement));
            side.transform.SetParent(_body, false);
            _side = AddVertical(side, 20, new RectOffset());
            _side.GetComponent<VerticalLayoutGroup>().childAlignment = TextAnchor.MiddleCenter;
            var sideLayout = side.GetComponent<LayoutElement>();
            sideLayout.preferredWidth = 700;
            sideLayout.flexibleWidth = 0;

            _statusText = MakeText(_column, "", 44, TextAnchor.MiddleCenter, 70);
            _statusText.name = "Status";
            _statusText.fontStyle = FontStyles.Bold;

            _buttons = MakeRow(_column, "Buttons");
            // Most used at the edges, where thumbs rest: one ticket at the right, five at the left.
            foreach (int count in new[] { 5, 10, 1 })
            {
                int handful = count;
                var button = CounterButton($"{count} for {Money(count * Game.Price)}", () => Buy(handful));
                _buyButtons.Add(button);
            }
            // Kept in Handfuls order, whatever order they stand in.
            _buyButtons.Sort((a, b) => ButtonCount(a).CompareTo(ButtonCount(b)));
            _openRestButton = CounterButton("Open the rest", OpenRest);

            // Above everything: prizes rising off their rows.
            var pops = new GameObject("Pop Layer", typeof(RectTransform));
            pops.transform.SetParent(canvas.transform, false);
            _popLayer = (RectTransform)pops.transform;
            Stretch(_popLayer);

            OnTurn(canvas, Rearrange);
        }

        /// <summary>
        /// The prize card up close: over the dimmed bar, as wide as the screen allows and its type
        /// bigger, till a tap anywhere puts it back. Nothing else is touched while it's up.
        /// </summary>
        public void ShowCloseUp()
        {
            HideCloseUp();
            var canvas = _root.GetComponent<RectTransform>();
            _closeUpLayer = MakeImage(canvas, "Card Close Up", new Color(0, 0, 0, 0.8f)).gameObject;
            var layer = (RectTransform)_closeUpLayer.transform;
            Stretch(layer);
            _closeUpLayer.AddComponent<Button>().onClick.AddListener(HideCloseUp);

            _closeUp = new PrizeCard(layer, Game, _look, CloseUpScale);
            _closeUp.Tapped += HideCloseUp;
            var card = (RectTransform)_closeUp.Rect.transform;
            card.anchorMin = card.anchorMax = new Vector2(0.5f, 0.5f);
            float width = Mathf.Min(canvas.rect.width - 60, 1300);
            float height = Mathf.Min(_closeUp.PreferredHeight, canvas.rect.height - 140);
            card.sizeDelta = new Vector2(width, height);
            card.anchoredPosition = new Vector2(0, 30);

            var hint = MakeText(layer, "Tap anywhere to close.", 34, TextAnchor.MiddleCenter, 0);
            hint.name = "Close Hint";
            hint.color = new Color(1, 1, 1, 0.75f);
            NoWrap(hint);
            hint.rectTransform.anchorMin = hint.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            hint.rectTransform.sizeDelta = new Vector2(width, 60);
            hint.rectTransform.anchoredPosition = new Vector2(0, 30 - height / 2 - 50);
            if (Deal != null) _closeUp.Show(Deal, NotShownByLine());
        }

        public bool ShowingCloseUp => _closeUpLayer != null;

        public void HideCloseUp()
        {
            if (_closeUpLayer != null) Destroy(_closeUpLayer);
            _closeUpLayer = null;
            _closeUp = null;
        }

        /// <summary>The card shown up close is a size again bigger than on the counter.</summary>
        const float CloseUpScale = 1.4f;

        int ButtonCount(Button button) => int.Parse(button.name.Split(' ')[0]);

        /// <summary>
        /// Portrait stacks the prize card, the hand, the status and the buttons, the hand taking
        /// what height is left. Landscape is too short for that: the card, status and buttons
        /// stand to the right of the hand.
        /// </summary>
        void Rearrange(bool landscape)
        {
            _column.GetComponent<VerticalLayoutGroup>().padding =
                landscape ? new RectOffset(48, 48, 16, 16) : new RectOffset(36, 36, 28, 28);
            var header = _gameHeader.transform;
            var card = _card.Rect.GetComponent<LayoutElement>();
            if (landscape)
            {
                Arrange(_column, header, _body);
                Arrange(_side, card, _statusText, _buttons);
                _statusText.GetComponent<LayoutElement>().preferredHeight = 130;
            }
            else
            {
                Arrange(_column, header, card, _body, _statusText, _buttons);
                _statusText.GetComponent<LayoutElement>().preferredHeight = 70;
            }
            _side.gameObject.SetActive(landscape);
            _buttons.GetComponent<LayoutElement>().preferredHeight = landscape ? 130 : 140;
            foreach (var button in _buyButtons.Append(_openRestButton))
                button.GetComponent<LayoutElement>().preferredHeight = landscape ? 130 : 140;
            if (_state != null) Refresh();
        }

        Button CounterButton(string label, UnityEngine.Events.UnityAction onClick)
        {
            var button = MakeButton(_buttons, label, onClick);
            button.GetComponent<Image>().color = new Color(0.93f, 0.91f, 0.86f);
            var text = button.GetComponentInChildren<TMP_Text>();
            text.color = new Color(0.1f, 0.08f, 0.08f);
            text.fontStyle = FontStyles.Bold;
            text.enableAutoSizing = true;
            text.fontSizeMin = 24;
            text.fontSizeMax = 44;
            NoWrap(text);
            return button;
        }
    }
}
