using System;
using Starflare.Cards;
using Starflare.State;
using Starflare.Ui;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static Starflare.Ui.UiKit;

namespace Starflare.VideoPoker
{
    /// <summary>
    /// A Jacks or Better machine, as the slots are (Mike, 2026-12-09): you stand at it in the
    /// venue, its plate behind, the cabinet's picture in front with the machine's own screen in
    /// its window (the paytable printed on the glass over the five cards, as on a real machine),
    /// the game header across the top and the kit's glass bar along the bottom. Every machine is
    /// the same screen; only its cabinet picture swaps. Until a venue's picture is drawn the
    /// machine paints a plain cabinet round the screen. UI built in code, portrait or landscape.
    /// Like the blackjack table it reports each settled hand to the player state, raises a break
    /// point when you get up, and never reads story state or saves: the state's owner does that
    /// on its Changed event.
    /// </summary>
    public sealed class VideoPokerMachine : MonoBehaviour
    {
        static readonly PokerHandRank[] PaytableRows =
        {
            PokerHandRank.RoyalFlush, PokerHandRank.StraightFlush, PokerHandRank.FourOfAKind,
            PokerHandRank.FullHouse, PokerHandRank.Flush, PokerHandRank.Straight,
            PokerHandRank.ThreeOfAKind, PokerHandRank.TwoPair, PokerHandRank.JacksOrBetter,
        };

        /// <summary>
        /// The screen's contents are laid out this wide, in their own units, then scaled whole to
        /// the cabinet's window, so any picture's screen shows the same glass.
        /// </summary>
        public const float ScreenUnits = 1000;

        /// <summary>A screen at least this much wider than tall has the paytable beside the cards, not over them.</summary>
        public const float SideBySide = 2f;

        /// <summary>A card's width over its height.</summary>
        const float CardShape = 0.72f;

        /// <summary>The share of a card's place kept over it for HELD.</summary>
        const float HeldShare = 0.16f;

        /// <summary>
        /// A settled hand that pays blinks its cards' gold edges and its paytable row: lit this
        /// long, then dark as long again, as a machine's glass does.
        /// </summary>
        const float BlinkSeconds = 0.4f;

        /// <summary>How grey a card goes once the hand is over and it isn't part of a win.</summary>
        static readonly Color SpentCard = new Color(0.62f, 0.62f, 0.62f);

        /// <summary>A losing hand's word on the glass: the amber of the paytable, dimmed.</summary>
        const float NoWinShade = 0.7f;

        /// <summary>How long the screen takes to come out of the cabinet or go back, and how dark the room goes behind it.</summary>
        const float ZoomSeconds = 0.3f, ZoomShade = 0.6f;

        /// <summary>
        /// The narrowest screen (canvas units, inside the safe area) that lays the bar's bet and
        /// play in one row; narrower, they stack, as at the slots.
        /// </summary>
        const float RowWidth = 1500;

        /// <summary>The header's width in the top-right corner of a wide screen, as at blackjack.</summary>
        const float LandscapeHeaderWidth = 760;

        /// <summary>The gap between the screen's edges, the header, the cabinet and the bar.</summary>
        const float Margin = GlassBar.Margin;

        /// <summary>The caption's line over the bar's buttons, and the gap between stacked rows for a thumb.</summary>
        const float CaptionHeight = 44, StackGap = 16;

        /// <summary>The bar's height: its padding, the caption, the rule and one row of buttons, or two stacked.</summary>
        const float RowBarHeight = 8 + CaptionHeight + 4 + GlassBar.RuleThickness + 4 + GlassBar.ButtonHeight + 12;
        const float StackBarHeight = RowBarHeight + 4 + StackGap + 4 + GlassBar.ButtonHeight;

        /// <summary>
        /// The painted cabinet's screen, as shares of the cabinet from its bottom-left, while the
        /// machine has no picture; the marquee is above it. The screen is an old 4:3 tube on a
        /// tall phone and a wide one on a phone on its side, so the cards stay big either way.
        /// </summary>
        static readonly Rect PaintedWindow = new Rect(0.06f, 0.06f, 0.88f, 0.74f);
        const float PaintedTallScreen = 4f / 3, PaintedWideScreen = 1.75f;

        /// <summary>Raised at a break point, where story beats and seed reveals may fire.</summary>
        public event Action<BreakPoint> BreakPointReached;

        public VideoPokerRules Rules { get; private set; } = new VideoPokerRules();
        public VideoPokerLook Look { get; private set; } = VideoPokerLook.Classic;

        /// <summary>This sitting so far; still readable at the break point after you get up.</summary>
        public int SittingNet => _state == null ? 0 : _state.BankrollNow - _sittingStartBankroll;
        public int SittingRounds { get; private set; }

        /// <summary>The bet, in credits.</summary>
        public int Credits => _credits;

        /// <summary>The hand on the glass: being held, or settled; null before the first deal.</summary>
        public VideoPokerRound Round => _round;

        /// <summary>The settled hand's gold edges are lit now: steady if the phone asks for less motion, else blinking.</summary>
        public bool WinShowing => Won && (!_blinking || BlinkLit);

        /// <summary>The screen is zoomed: out of the cabinet and as big as fits between the header and the bar.</summary>
        public bool Zoomed => _zoomed;

        /// <summary>The cabinet picture on screen now: the wide one on a wide screen, if the machine has one.</summary>
        public CabinetArt ShownArt => _shownArt;

        PlayerState _state;
        Sitting _sitting;
        Shoe _deck;
        VideoPokerRound _round;
        int _credits = 1;
        int _sittingStartBankroll;

        GameObject _root;
        RectTransform _safe, _headerHolder, _machineArea, _bar, _barRow, _betPart, _playPart, _stackGap;
        Vector2 _laidOutFor, _screenFor;
        GameHeader _gameHeader;
        TMP_Text _statusText, _betText, _dealLabel, _zoomLabel;
        Button _betDownButton, _betUpButton, _maxButton, _dealButton, _getUpButton;

        TMP_Text[,] _paytableCells;
        Image[] _paytableRows, _paytableColumns;
        Image[] _cardFaces;
        TMP_Text[] _cardRanks, _cardSuits, _heldLabels;
        Image[] _winEdges;
        TMP_Text _resultText;
        bool _blinking;
        float _blinkAge;
        GameObject[] _cardBacks;
        Button[] _cardButtons;
        RectTransform _screen, _paytable, _paytablePane, _playPane;
        GameObject _stackedGap;

        RectTransform _scene, _cabinetRect, _windowFrame, _windowGlass, _zoomLayer;
        Image _zoomShade;
        bool _zoomed;
        Tween _zoom = new Tween(0);
        AspectRatioFitter _cabinetFit;
        Image _cabinetPicture;
        CabinetArt _shownArt;

        Sprite _plate;
        float _plateFocus;
        Image _plateImage;
        CoverFit _plateFit;

        bool Drawn => Look.Art != null || Look.WideArt != null;

        /// <summary>
        /// Sets the machine up over the venue's plate, framed at this focus on a portrait screen.
        /// It stays hidden until you sit down. The venue's paytable and look come with it (Kasia's
        /// 9/6 and the classic blue glass if none is given). A seeded random is for tests; play
        /// uses a fresh one.
        /// </summary>
        public void Init(Sprite plate, float plateFocus, VideoPokerRules rules = null, VideoPokerLook look = null,
            System.Random random = null)
        {
            if (look != null) Look = look;
            if (rules != null) Rules = rules;
            _plate = plate;
            _plateFocus = plateFocus;
            _deck = new Shoe(1, 1.0, random ?? new System.Random());
            BuildUi();
            _root.SetActive(false);
        }

        /// <summary>
        /// Puts the machine over another plate, for a venue whose machine you play by day and by
        /// night (Bridgehead's store).
        /// </summary>
        public void SetBackdrop(Sprite plate, float plateFocus)
        {
            _plate = plate;
            _plateFocus = plateFocus;
            _plateFit.Show(_plateImage, plate, plateFocus);
        }

        /// <summary>Sits you down with this state, the clock moving at this pace while you play.</summary>
        public void SitDown(PlayerState state, ClockPace pace)
        {
            _state = state;
            _sitting = new Sitting(pace);
            _round = null;
            _sittingStartBankroll = state.BankrollNow;
            SittingRounds = 0;
            _credits = Mathf.Clamp(_credits, 1, Math.Max(1, MaxAffordableCredits));
            _root.SetActive(true);
            LayOut();
            Refresh();
        }

        /// <summary>Counts real time played, while the machine is up and the app is in front.</summary>
        void Update()
        {
            if (_sitting == null || !_root.activeSelf) return;
            if (_safe.rect.size != _laidOutFor) LayOut();
            FitScreen();
            float seconds = Mathf.Min(Time.unscaledDeltaTime, Sitting.MaxFrameSeconds);
            _sitting.Play(seconds);
            if (_zoom.Step(seconds)) PlaceGlass();
            if (_blinking && Won)
            {
                bool wasLit = BlinkLit;
                _blinkAge += seconds;
                if (BlinkLit != wasLit) ShowWin();
            }
        }

        bool Betting => _round == null || _round.Phase == VideoPokerPhase.Settled;
        int MaxAffordableCredits => Mathf.Min(Rules.MaxCredits, _state.BankrollNow / Rules.CreditValue);
        bool Broke => MaxAffordableCredits < 1;

        /// <summary>The hand on the glass is over and paid something.</summary>
        bool Won => _round != null && _round.Phase == VideoPokerPhase.Settled && _round.Rank != PokerHandRank.Nothing;

        bool BlinkLit => Mathf.Repeat(_blinkAge, BlinkSeconds * 2) < BlinkSeconds;

        // ---- Play ----

        void BetDown()
        {
            if (!Betting || Broke || _credits <= 1) return;
            _credits--;
            Refresh();
        }

        void BetUp()
        {
            if (!Betting || Broke || _credits >= MaxAffordableCredits) return;
            _credits++;
            Refresh();
        }

        /// <summary>
        /// The top bet you can cover, without dealing: you still press Deal, as at the slots
        /// (Mike, 2026-12-08). Five credits is what earns the royal's bonus.
        /// </summary>
        void BetMax()
        {
            if (!Betting || Broke) return;
            _credits = MaxAffordableCredits;
            Refresh();
        }

        void DealOrDraw()
        {
            if (Betting) Deal();
            else Draw();
        }

        void Deal()
        {
            if (!Betting || Broke) return;
            _credits = Mathf.Clamp(_credits, 1, MaxAffordableCredits);
            _deck.Shuffle();
            _round = new VideoPokerRound(Rules, _deck, _credits, _state.BankrollNow);
            Refresh();
        }

        void Draw()
        {
            _round.Draw();
            // Asked once a hand, not every frame: on Android it's a call into the system.
            _blinking = !ReducedMotion.Asked();
            _blinkAge = 0;
            _state.ApplyRoundResult(_round.Net, _sitting.TakeMinutes());
            SittingRounds++;
            _credits = Mathf.Clamp(_credits, 1, Math.Max(1, MaxAffordableCredits));
            Refresh();
        }

        void ToggleHold(int index)
        {
            if (Betting) return;
            _round.ToggleHold(index);
            Refresh();
        }

        void GetUp()
        {
            if (!Betting) return;
            _state.PassTime(_sitting.TakeMinutes());
            _root.SetActive(false);
            BreakPointReached?.Invoke(BreakPoint.GotUpFromTable);
        }

        /// <summary>
        /// The screen comes out of the cabinet and grows to fill the space between the header and
        /// the bar, the room dimming behind it, for bigger cards; again, it goes back. Only the
        /// view changes, so it works mid-hand, and it stays as you left it the next time you sit.
        /// </summary>
        void ToggleZoom()
        {
            _zoomed = !_zoomed;
            _zoom.To(_zoomed ? 1 : 0, ReducedMotion.Asked() ? 0 : ZoomSeconds);
            PlaceGlass();
            Refresh();
        }

        /// <summary>
        /// Puts the glass where the zoom has it: in its window in the cabinet, under the bezel;
        /// or out over the cabinet, part or all of the way to as big as fits in the machine's
        /// space, kept to its shape. It scales whole, cards and paytable with it.
        /// </summary>
        void PlaceGlass()
        {
            float t = _zoom.Value;
            bool outside = _zoomed || t > 0;
            _zoomLayer.gameObject.SetActive(outside);
            if (!outside)
            {
                if (_windowGlass.parent != _windowFrame) _windowGlass.SetParent(_windowFrame, false);
                _windowGlass.pivot = new Vector2(0.5f, 0.5f);
                Stretch(_windowGlass);
                _windowGlass.localScale = Vector3.one;
                return;
            }

            if (_windowGlass.parent != _zoomLayer) _windowGlass.SetParent(_zoomLayer, false);
            var home = RectIn(_zoomLayer, _windowFrame);
            var space = RectIn(_zoomLayer, _machineArea);
            float fit = home.width > 0 && home.height > 0 ? Mathf.Min(space.width / home.width, space.height / home.height) : 1;
            _windowGlass.anchorMin = _windowGlass.anchorMax = _windowGlass.pivot = new Vector2(0.5f, 0.5f);
            _windowGlass.sizeDelta = home.size;
            _windowGlass.anchoredPosition = Vector2.Lerp(home.center, space.center, t) - _zoomLayer.rect.center;
            float scale = Mathf.Lerp(1, fit, t);
            _windowGlass.localScale = new Vector3(scale, scale, 1);
            _zoomShade.color = new Color(0, 0, 0, ZoomShade * t);
        }

        /// <summary>Where one rect lies, in another's own space.</summary>
        static Rect RectIn(RectTransform space, RectTransform rect)
        {
            var corners = new Vector3[4];
            rect.GetWorldCorners(corners);
            Vector2 low = space.InverseTransformPoint(corners[0]), high = space.InverseTransformPoint(corners[2]);
            return Rect.MinMaxRect(low.x, low.y, high.x, high.y);
        }

        // ---- Display ----

        void Refresh()
        {
            _gameHeader.Show(_state.BankrollNow, _state.Debts, _state.Clock, _sitting.ClockStopped ? " (late)" : "");

            bool betting = Betting;
            int column = (_round?.Credits ?? _credits) - 1;
            var showing = _round?.Rank;
            bool settled = _round != null && _round.Phase == VideoPokerPhase.Settled;
            bool won = Won;

            for (int r = 0; r < PaytableRows.Length; r++)
            {
                bool lit = showing == PaytableRows[r];
                for (int c = 0; c <= Rules.MaxCredits; c++)
                    _paytableCells[r, c].color = lit ? Color.white : Look.PaytableText;
            }
            for (int c = 0; c < Rules.MaxCredits; c++)
                _paytableColumns[c].color = c == column ? Look.LitColumn : Color.clear;

            for (int i = 0; i < 5; i++)
            {
                bool faceUp = _round != null;
                _cardBacks[i].SetActive(!faceUp);
                _cardRanks[i].enabled = _cardSuits[i].enabled = faceUp;
                _heldLabels[i].enabled = faceUp && !betting && _round.IsHeld(i);
                _cardButtons[i].interactable = !betting;
                if (!faceUp) continue;

                var card = _round.Cards[i];
                var ink = card.IsRed ? CardRed : CardBlack;
                _cardRanks[i].text = card.RankLabel;
                _cardRanks[i].color = ink;
                _cardSuits[i].text = card.SuitSymbol;
                _cardSuits[i].color = ink;
                bool spent = settled && !_round.Scores(i);
                _cardFaces[i].color = spent ? SpentCard : !betting && !_round.IsHeld(i) ? new Color(0.86f, 0.86f, 0.86f) : Color.white;
                _cardRanks[i].alpha = _cardSuits[i].alpha = spent ? 0.6f : 1;
            }

            _resultText.enabled = settled;
            if (settled)
            {
                _resultText.text = won ? $"WIN {Money(_round.Payout)}" : "NO WIN";
                var amber = Look.PaytableText;
                _resultText.color = won ? Gold : new Color(amber.r * NoWinShade, amber.g * NoWinShade, amber.b * NoWinShade);
            }
            ShowWin();

            _statusText.text = Caption();
            _statusText.color = won ? Gold : GlassBar.Label;
            _betText.text = Money(_credits * Rules.CreditValue);

            _dealLabel.text = betting ? "Deal" : "Draw";
            _dealButton.interactable = !betting || !Broke;
            _betDownButton.interactable = betting && !Broke && _credits > 1;
            _betUpButton.interactable = betting && !Broke && _credits < MaxAffordableCredits;
            _maxButton.interactable = betting && !Broke && _credits < MaxAffordableCredits;
            _zoomLabel.text = _zoomed ? "Zoom out" : "Zoom";
            _getUpButton.interactable = betting;
        }

        /// <summary>
        /// Lights the settled win: a gold edge round each card that makes the hand, and the
        /// paytable row it pays from, both blinking together. The row stays lit while you hold,
        /// steady, to read what the cards make so far.
        /// </summary>
        void ShowWin()
        {
            bool won = Won, lit = WinShowing;
            var showing = _round?.Rank;
            for (int i = 0; i < 5; i++)
                _winEdges[i].enabled = lit && _round.Scores(i);
            for (int r = 0; r < PaytableRows.Length; r++)
            {
                bool row = showing == PaytableRows[r];
                float glow = !row ? 0 : !won ? 0.16f : lit ? 0.3f : 0.06f;
                _paytableRows[r].color = new Color(1, 1, 1, glow);
            }
        }

        string Caption()
        {
            if (!Betting) return _round.Rank == PokerHandRank.Nothing ? "Tap cards to hold" : PokerHand.Label(_round.Rank);
            if (Broke) return "You're broke. Get up and find another way back in.";
            if (_round == null) return "Pick a bet and deal";
            return _round.Rank == PokerHandRank.Nothing ? "No win. Deal again" : $"{PokerHand.Label(_round.Rank)}   Win {Money(_round.Payout)}";
        }

        /// <summary>
        /// The header across the top, the bar along the bottom, the cabinet as big as fits
        /// between them, as at the slots. The bar takes the screen's whole width, so its buttons
        /// are as wide as they can be and its outer ones sit under your thumbs (Mike, 2026-12-09).
        /// On a wide screen its bet and play sit in one row; on a narrow one they stack.
        /// </summary>
        void LayOut()
        {
            var size = _safe.rect.size;
            _laidOutFor = size;
            if (size.x <= 0 || size.y <= 0) return;

            bool row = size.x >= RowWidth;
            bool wide = size.x > size.y;
            if (wide)
                Pin(_headerHolder, Vector2.one, Vector2.one, new Vector2(-Margin - LandscapeHeaderWidth, -Margin - GameHeader.Height), new Vector2(-Margin, -Margin));
            else
                Pin(_headerHolder, new Vector2(0, 1), Vector2.one, new Vector2(Margin, -Margin - GameHeader.Height), new Vector2(-Margin, -Margin));

            if (row)
            {
                Place(_betPart, _barRow, 0);
                Place(_playPart, _barRow, 2);
            }
            else
            {
                Place(_betPart, _bar, 3);
                Place(_stackGap, _bar, 4);
                Place(_playPart, _bar, 5);
            }
            _barRow.gameObject.SetActive(row);
            _stackGap.gameObject.SetActive(!row);
            ShareWidth(_betPart.gameObject, row ? 1.35f : 1);
            ShareWidth(_playPart.gameObject, 1);
            float barHeight = row ? RowBarHeight : StackBarHeight;
            Pin(_bar, Vector2.zero, new Vector2(1, 0), new Vector2(Margin, Margin), new Vector2(-Margin, Margin + barHeight));
            LayoutRebuilder.MarkLayoutForRebuild(_bar);

            Pin(_machineArea, Vector2.zero, Vector2.one, new Vector2(Margin, Margin + barHeight + Margin),
                new Vector2(-Margin, -Margin - GameHeader.Height - Margin));
            if (!Drawn) _cabinetFit.aspectRatio = PaintedAspect(wide);
            PlaceCabinet();
            PlaceGlass();
            FitScreen();
        }

        /// <summary>
        /// Puts the cabinet's picture up for the screen's shape: the wide one on a wide screen if
        /// there is one, as big as it can be with its window whole between the header and the bar
        /// (<see cref="CabinetArt.Place"/>), exactly as at the slots.
        /// </summary>
        void PlaceCabinet()
        {
            if (_cabinetPicture == null) return;
            var screen = _scene.rect.size;
            bool sized = screen.x > 0 && screen.y > 0;
            bool wide = sized ? screen.x > screen.y : Screen.width > Screen.height;
            var art = wide && Look.WideArt != null ? Look.WideArt : Look.Art ?? Look.WideArt;
            _shownArt = art;
            _cabinetPicture.sprite = art.Picture;
            var window = art.Window;
            // The glass reaches a little past the window's edge, so no sliver of the room shows
            // between it and the bezel.
            const float bleed = 0.006f;
            Pin(_windowFrame, new Vector2(window.xMin - bleed, window.yMin - bleed), new Vector2(window.xMax + bleed, window.yMax + bleed),
                Vector2.zero, Vector2.zero);

            if (!sized) return;
            _cabinetFit.enabled = false;
            _cabinetRect.SetParent(_scene, false);
            var corners = new Vector3[4];
            _machineArea.GetWorldCorners(corners);
            Vector2 low = (Vector2)_scene.InverseTransformPoint(corners[0]) - _scene.rect.min;
            Vector2 high = (Vector2)_scene.InverseTransformPoint(corners[2]) - _scene.rect.min;
            var placed = CabinetArt.Place(screen, Rect.MinMaxRect(low.x, low.y, high.x, high.y), art.Aspect, window, cover: art.FullScene);
            _cabinetRect.anchorMin = _cabinetRect.anchorMax = _cabinetRect.pivot = Vector2.zero;
            _cabinetRect.anchoredPosition = placed.position;
            _cabinetRect.sizeDelta = placed.size;
        }

        /// <summary>
        /// Sizes the screen's contents to the window's shape, <see cref="ScreenUnits"/> wide, and
        /// scales them to fill it: a tube about as wide as tall stacks the paytable over the
        /// cards; a wide one sets them side by side.
        /// </summary>
        void FitScreen()
        {
            var size = _windowGlass.rect.size;
            if (size == _screenFor || size.x <= 0 || size.y <= 0) return;
            _screenFor = size;
            float aspect = size.x / size.y;
            _screen.sizeDelta = new Vector2(ScreenUnits, ScreenUnits / aspect);
            float scale = size.x / ScreenUnits;
            _screen.localScale = new Vector3(scale, scale, 1);

            bool side = aspect >= SideBySide;
            _paytablePane.gameObject.SetActive(side);
            _paytable.SetParent(side ? _paytablePane : _playPane, false);
            if (!side) _paytable.SetAsFirstSibling();
            _paytable.GetComponent<LayoutElement>().flexibleHeight = side ? 1 : 1.15f;
            _stackedGap.SetActive(!side);
            LayoutRebuilder.ForceRebuildLayoutImmediate(_screen);
            EvenPaytableType();
        }

        /// <summary>
        /// Every cell of the paytable in one size, the biggest at which the longest label and
        /// the biggest pay still fit their cells, as a machine's glass is printed.
        /// </summary>
        void EvenPaytableType()
        {
            float size = PaytableMaxSize;
            foreach (var cell in _paytableCells)
            {
                cell.enableAutoSizing = true;
                cell.fontSizeMax = PaytableMaxSize;
                cell.ForceMeshUpdate();
                size = Mathf.Min(size, cell.fontSize);
            }
            foreach (var cell in _paytableCells)
            {
                cell.enableAutoSizing = false;
                cell.fontSize = size;
            }
        }

        static void Place(Transform child, Transform parent, int index)
        {
            child.SetParent(parent, false);
            child.SetSiblingIndex(Mathf.Min(index, parent.childCount - 1));
        }

        // ---- UI construction ----

        void BuildUi()
        {
            var canvas = MakeCanvas(transform, "Machine Canvas", 0);
            _root = canvas.gameObject;

            // The venue behind the machine: you're standing at it in the room.
            var backdrop = MakeImage(canvas.transform, "Backdrop", Color.black);
            Stretch(backdrop.rectTransform);
            _plateImage = MakeImage(backdrop.transform, "Plate", Color.white);
            _plateImage.raycastTarget = false;
            _plateFit = _plateImage.gameObject.AddComponent<CoverFit>();
            _plateFit.Show(_plateImage, _plate, _plateFocus);

            // Where a full-scene cabinet hangs: the whole screen, over the plate, under the controls.
            _scene = (RectTransform)new GameObject("Scene", typeof(RectTransform)).transform;
            _scene.SetParent(canvas.transform, false);
            Stretch(_scene);

            var safe = new GameObject("Safe Area", typeof(RectTransform), typeof(SafeAreaFitter));
            safe.transform.SetParent(canvas.transform, false);
            _safe = (RectTransform)safe.transform;
            Stretch(_safe);

            _machineArea = (RectTransform)new GameObject("Machine", typeof(RectTransform)).transform;
            _machineArea.SetParent(_safe, false);
            BuildCabinet(_machineArea);

            // Where the screen comes when zoomed: over the cabinet, the room dimmed behind it,
            // under the header and the bar. The shade reaches past the safe area so the whole
            // screen dims.
            _zoomLayer = (RectTransform)new GameObject("Zoom", typeof(RectTransform)).transform;
            _zoomLayer.SetParent(_safe, false);
            Stretch(_zoomLayer);
            _zoomShade = MakeImage(_zoomLayer, "Zoom Shade", Color.clear);
            _zoomShade.raycastTarget = false;
            Stretch(_zoomShade.rectTransform);
            _zoomShade.rectTransform.offsetMin = new Vector2(-4000, -4000);
            _zoomShade.rectTransform.offsetMax = new Vector2(4000, 4000);
            _zoomLayer.gameObject.SetActive(false);

            var header = new GameObject("Header Holder", typeof(RectTransform));
            header.transform.SetParent(_safe, false);
            _headerHolder = (RectTransform)header.transform;
            AddVertical(header, 0, new RectOffset());
            _gameHeader = GameHeader.Make(header.transform, GetUp);
            _getUpButton = _gameHeader.Leave;

            BuildBar(_safe);
            OnTurn(canvas, _ => LayOut());
        }

        /// <summary>
        /// The cabinet: the screen in the window, and the picture over it so its bezel overlaps
        /// the glass's edges; <see cref="PlaceCabinet"/> sizes it for the screen. With no picture
        /// yet, a painted cabinet in the look's colours, kept to its shape and as big as fits: a
        /// body with trim, the game's name on the marquee and the screen under it.
        /// </summary>
        void BuildCabinet(Transform area)
        {
            bool drawn = Drawn;
            var cabinet = new GameObject("Cabinet", typeof(RectTransform), typeof(AspectRatioFitter));
            cabinet.transform.SetParent(area, false);
            _cabinetRect = (RectTransform)cabinet.transform;
            Stretch(_cabinetRect);
            _cabinetFit = cabinet.GetComponent<AspectRatioFitter>();
            _cabinetFit.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
            _cabinetFit.aspectRatio = drawn ? (Look.Art ?? Look.WideArt).Aspect : PaintedAspect(Screen.width > Screen.height);

            if (!drawn) PaintBody(_cabinetRect);
            // The window is the screen's place in the cabinet; the glass sits in it, and leaves
            // it for the zoom layer when you zoom.
            _windowFrame = (RectTransform)new GameObject("Window", typeof(RectTransform)).transform;
            _windowFrame.SetParent(_cabinetRect, false);
            var glass = MakeImage(_windowFrame, "Window Glass", Look.Screen);
            glass.raycastTarget = false;
            _windowGlass = glass.rectTransform;
            Stretch(_windowGlass);
            if (!drawn)
            {
                glass.sprite = Rounded;
                glass.type = Image.Type.Sliced;
                Pin(_windowFrame, PaintedWindow.min, PaintedWindow.max, Vector2.zero, Vector2.zero);
            }
            BuildScreen(glass.transform);

            if (drawn)
            {
                _cabinetPicture = MakeImage(_cabinetRect, "Cabinet Picture", Color.white);
                _cabinetPicture.raycastTarget = false;
                Stretch(_cabinetPicture.rectTransform);
                PlaceCabinet();
            }
        }

        /// <summary>The painted cabinet's shape: its screen 4:3 on a tall phone or wide on a phone on its side, in a body round it.</summary>
        static float PaintedAspect(bool wide) =>
            (wide ? PaintedWideScreen : PaintedTallScreen) * PaintedWindow.height / PaintedWindow.width;

        void PaintBody(RectTransform cabinet)
        {
            var body = MakeImage(cabinet, "Body", Look.Cabinet);
            body.sprite = Rounded;
            body.type = Image.Type.Sliced;
            body.raycastTarget = false;
            Stretch(body.rectTransform);
            var trim = MakeImage(body.transform, "Trim", Look.Trim);
            trim.sprite = RoundedFrame;
            trim.type = Image.Type.Sliced;
            trim.raycastTarget = false;
            Stretch(trim.rectTransform);

            var title = MakeText(cabinet, Look.Title, 60, TextAnchor.MiddleCenter, 0);
            title.name = "Title";
            title.color = Look.PaytableText;
            title.fontStyle = FontStyles.Bold | FontStyles.Italic;
            title.characterSpacing = 4;
            title.enableAutoSizing = true;
            title.fontSizeMin = 20;
            title.fontSizeMax = 72;
            NoWrap(title);
            Pin(title.rectTransform, new Vector2(0.08f, PaintedWindow.yMax + 0.03f), new Vector2(0.92f, 0.97f), Vector2.zero, Vector2.zero);
        }

        /// <summary>
        /// The machine's own screen, laid out <see cref="ScreenUnits"/> wide and scaled to the
        /// window by <see cref="FitScreen"/>: the paytable, then HELD over the five cards. The
        /// paytable gets its own pane beside the cards on a wide screen.
        /// </summary>
        void BuildScreen(Transform glass)
        {
            _screen = (RectTransform)new GameObject("Screen", typeof(RectTransform)).transform;
            _screen.SetParent(glass, false);
            _screen.anchorMin = _screen.anchorMax = _screen.pivot = new Vector2(0.5f, 0.5f);
            _screen.sizeDelta = new Vector2(ScreenUnits, ScreenUnits * 3 / 4);

            var panes = _screen.gameObject.AddComponent<HorizontalLayoutGroup>();
            panes.spacing = 40;
            panes.padding = new RectOffset(24, 24, 22, 24);
            panes.childControlWidth = panes.childControlHeight = true;
            panes.childForceExpandWidth = false;
            panes.childForceExpandHeight = true;
            _paytablePane = MakePane(_screen, "Paytable Pane", 1f);
            _playPane = MakePane(_screen, "Play Pane", 1.3f);
            _paytable = BuildPaytable(_playPane);
            _stackedGap = new GameObject("Gap", typeof(RectTransform), typeof(LayoutElement));
            _stackedGap.transform.SetParent(_playPane, false);
            var gap = _stackedGap.GetComponent<LayoutElement>();
            gap.preferredHeight = gap.minHeight = 8;

            var cards = MakeRow(_playPane, "Cards");
            var cardsLayout = cards.GetComponent<LayoutElement>();
            cardsLayout.preferredHeight = cardsLayout.minHeight = 0;
            cardsLayout.flexibleHeight = 1;
            var cardsGroup = cards.GetComponent<HorizontalLayoutGroup>();
            cardsGroup.spacing = 14;
            cardsGroup.childForceExpandHeight = true;

            _cardFaces = new Image[5];
            _cardRanks = new TMP_Text[5];
            _cardSuits = new TMP_Text[5];
            _cardBacks = new GameObject[5];
            _cardButtons = new Button[5];
            _heldLabels = new TMP_Text[5];
            _winEdges = new Image[5];
            for (int i = 0; i < 5; i++) BuildCard(cards, i);

            // The hand's end, said on the glass across the HELD line once the draw is in: the
            // win in gold, or NO WIN.
            _resultText = MakeText(cards, "", 40, TextAnchor.MiddleCenter, 0);
            _resultText.name = "Result";
            _resultText.fontStyle = FontStyles.Bold;
            _resultText.characterSpacing = 6;
            _resultText.enableAutoSizing = true;
            _resultText.fontSizeMin = 12;
            _resultText.fontSizeMax = 44;
            _resultText.raycastTarget = false;
            NoWrap(_resultText);
            _resultText.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            Pin(_resultText.rectTransform, new Vector2(0, 1 - HeldShare), Vector2.one, Vector2.zero, Vector2.zero);
            _resultText.enabled = false;
        }

        /// <summary>
        /// A pane sized by its share of the screen alone, never by its contents, so the paytable
        /// beside the cards can't squeeze or stretch them.
        /// </summary>
        static RectTransform MakePane(Transform parent, string name, float width)
        {
            var pane = new GameObject(name, typeof(RectTransform), typeof(LayoutElement));
            pane.transform.SetParent(parent, false);
            ShareWidth(pane, width);
            var column = AddVertical(pane, 12, new RectOffset());
            var group = column.GetComponent<VerticalLayoutGroup>();
            group.childAlignment = TextAnchor.MiddleCenter;
            group.childForceExpandHeight = false;
            return column;
        }

        RectTransform BuildPaytable(Transform parent)
        {
            var table = new GameObject("Paytable", typeof(RectTransform), typeof(LayoutElement));
            table.transform.SetParent(parent, false);
            var tableLayout = table.GetComponent<LayoutElement>();
            tableLayout.preferredHeight = tableLayout.minHeight = 0;
            tableLayout.flexibleHeight = 1.15f;
            var rows = AddVertical(table, 0, new RectOffset()).GetComponent<VerticalLayoutGroup>();
            rows.childForceExpandHeight = true;

            // Column highlights sit behind the rows, so the current bet reads as a lit stripe.
            var stripes = MakeRow(table.transform, "Bet Columns");
            stripes.GetComponent<LayoutElement>().ignoreLayout = true;
            Stretch(stripes);
            stripes.GetComponent<HorizontalLayoutGroup>().spacing = 0;
            stripes.GetComponent<HorizontalLayoutGroup>().childForceExpandHeight = true;
            var labelGap = MakeImage(stripes, "Label Column", Color.clear);
            ShareWidth(labelGap.gameObject, LabelColumnWidth);
            _paytableColumns = new Image[Rules.MaxCredits];
            for (int c = 0; c < Rules.MaxCredits; c++)
            {
                _paytableColumns[c] = MakeImage(stripes, $"Column {c + 1}", Color.clear);
                ShareWidth(_paytableColumns[c].gameObject, 1);
                _paytableColumns[c].raycastTarget = false;
            }

            _paytableRows = new Image[PaytableRows.Length];
            _paytableCells = new TMP_Text[PaytableRows.Length, Rules.MaxCredits + 1];
            for (int r = 0; r < PaytableRows.Length; r++)
            {
                var rank = PaytableRows[r];
                _paytableRows[r] = MakeImage(table.transform, PokerHand.Label(rank), Color.clear);
                _paytableRows[r].raycastTarget = false;
                var rowLayout = _paytableRows[r].gameObject.AddComponent<LayoutElement>();
                rowLayout.preferredHeight = rowLayout.minHeight = 0;
                rowLayout.flexibleHeight = 1;
                var row = _paytableRows[r].gameObject.AddComponent<HorizontalLayoutGroup>();
                row.spacing = 0;
                row.childControlWidth = row.childControlHeight = true;
                row.childForceExpandWidth = false;
                row.childForceExpandHeight = true;

                var label = PaytableText(row.transform, PokerHand.Label(rank).ToUpperInvariant(), TextAnchor.MiddleLeft);
                label.margin = new Vector4(12, 0, 0, 0);
                ShareWidth(label.gameObject, LabelColumnWidth);
                _paytableCells[r, 0] = label;
                for (int c = 1; c <= Rules.MaxCredits; c++)
                {
                    var cell = PaytableText(row.transform, Rules.PayoutCredits(rank, c).ToString(), TextAnchor.MiddleRight);
                    cell.margin = new Vector4(0, 0, 14, 0);
                    ShareWidth(cell.gameObject, 1);
                    _paytableCells[r, c] = cell;
                }
            }
            return (RectTransform)table.transform;
        }

        const float LabelColumnWidth = 4.4f;

        /// <summary>The paytable's biggest type, in the screen's units.</summary>
        const float PaytableMaxSize = 34;

        /// <summary>A paytable cell: as big as its row lets it be, up to a size every row can share.</summary>
        static TMP_Text PaytableText(Transform row, string text, TextAnchor anchor)
        {
            var cell = MakeText(row, text, 30, anchor, 0);
            NoWrap(cell);
            cell.enableAutoSizing = true;
            cell.fontSizeMin = 12;
            cell.fontSizeMax = PaytableMaxSize;
            return cell;
        }

        /// <summary>
        /// Sizes a cell by its share of its row alone, never by its contents, so every row's
        /// numbers sit in the same columns as the lit bet stripe behind them.
        /// </summary>
        static void ShareWidth(GameObject cell, float share)
        {
            if (!cell.TryGetComponent(out LayoutElement layout)) layout = cell.AddComponent<LayoutElement>();
            layout.minWidth = 0;
            layout.preferredWidth = 0;
            layout.flexibleWidth = share;
        }

        /// <summary>
        /// One card's place in the row, the card kept to a card's shape inside it, as big as fits
        /// under a line for HELD: white with its rank and suit on the glass, or the machine's
        /// back before the deal. HELD sits just over the card it holds.
        /// </summary>
        void BuildCard(Transform row, int index)
        {
            var slot = new GameObject($"Card Slot {index + 1}", typeof(RectTransform));
            slot.transform.SetParent(row, false);
            ShareWidth(slot, 1);
            var under = (RectTransform)new GameObject("Under Held", typeof(RectTransform)).transform;
            under.SetParent(slot.transform, false);
            Pin(under, Vector2.zero, new Vector2(1, 1 - HeldShare), Vector2.zero, Vector2.zero);

            var face = MakeImage(under, $"Card {index + 1}", Color.white);
            face.sprite = Rounded;
            face.type = Image.Type.Sliced;
            Stretch(face.rectTransform);
            var shape = face.gameObject.AddComponent<AspectRatioFitter>();
            shape.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
            shape.aspectRatio = CardShape;
            var button = face.gameObject.AddComponent<Button>();
            button.transition = Selectable.Transition.None;
            button.onClick.AddListener(() => ToggleHold(index));

            var rank = MakeText(face.transform, "", 64, TextAnchor.UpperLeft, 0);
            rank.name = "Rank";
            rank.fontStyle = FontStyles.Bold;
            rank.enableAutoSizing = true;
            rank.fontSizeMin = 12;
            rank.fontSizeMax = 90;
            NoWrap(rank);
            Pin(rank.rectTransform, new Vector2(0.1f, 0.62f), new Vector2(0.95f, 0.96f), Vector2.zero, Vector2.zero);

            var suit = MakeText(face.transform, "", 120, TextAnchor.MiddleCenter, 0);
            suit.name = "Suit";
            suit.enableAutoSizing = true;
            suit.fontSizeMin = 16;
            suit.fontSizeMax = 200;
            Pin(suit.rectTransform, new Vector2(0.1f, 0.06f), new Vector2(0.9f, 0.64f), Vector2.zero, Vector2.zero);

            var back = MakeImage(face.transform, "Back", Look.CardBack);
            back.sprite = Rounded;
            back.type = Image.Type.Sliced;
            back.raycastTarget = false;
            Stretch(back.rectTransform);
            var trim = MakeImage(back.transform, "Trim", new Color(Gold.r, Gold.g, Gold.b, 0.55f));
            trim.sprite = Rounded;
            trim.type = Image.Type.Sliced;
            trim.fillCenter = false;
            trim.raycastTarget = false;
            Pin(trim.rectTransform, new Vector2(0.07f, 0.05f), new Vector2(0.93f, 0.95f), Vector2.zero, Vector2.zero);
            var pip = MakeText(back.transform, "♦", 64, TextAnchor.MiddleCenter, 0);
            pip.color = new Color(Gold.r, Gold.g, Gold.b, 0.7f);
            pip.enableAutoSizing = true;
            pip.fontSizeMin = 12;
            pip.fontSizeMax = 96;
            Pin(pip.rectTransform, new Vector2(0.2f, 0.2f), new Vector2(0.8f, 0.8f), Vector2.zero, Vector2.zero);

            var held = MakeText(face.transform, "HELD", 32, TextAnchor.MiddleCenter, 0);
            held.name = $"Held {index + 1}";
            held.color = Gold;
            held.fontStyle = FontStyles.Bold;
            held.enableAutoSizing = true;
            held.fontSizeMin = 10;
            held.fontSizeMax = 34;
            held.raycastTarget = false;
            NoWrap(held);
            Pin(held.rectTransform, new Vector2(0, 1.02f), new Vector2(1, 1 + HeldShare * 0.9f), Vector2.zero, Vector2.zero);

            // The gold edge a paying card blinks once the hand's settled, just outside the card.
            var edge = MakeImage(face.transform, $"Win Edge {index + 1}", Gold);
            edge.sprite = RoundedFrame;
            edge.type = Image.Type.Sliced;
            edge.pixelsPerUnitMultiplier = 0.5f;
            edge.raycastTarget = false;
            Stretch(edge.rectTransform);
            edge.rectTransform.offsetMin = new Vector2(-9, -9);
            edge.rectTransform.offsetMax = new Vector2(9, 9);
            edge.enabled = false;

            _winEdges[index] = edge;
            _heldLabels[index] = held;
            _cardFaces[index] = face;
            _cardRanks[index] = rank;
            _cardSuits[index] = suit;
            _cardBacks[index] = back.gameObject;
            _cardButtons[index] = button;
        }

        /// <summary>
        /// The kit's glass bar along the bottom, as at the slots and the tables: over it the
        /// caption, which says what to do and reads the hand; under that the bet (Max, −, the bet,
        /// +) and the play (Zoom, Deal or Draw in coral). The buttons you press most sit at the
        /// bar's outer ends, under your thumbs (Mike, 2026-12-09). No Pays button: the paytable is
        /// on the machine's glass the whole time.
        /// </summary>
        void BuildBar(Transform parent)
        {
            _bar = GlassBar.Make(parent, "Bar", new RectOffset(24, 24, 8, 12));

            _statusText = MakeText(_bar, "", 32, TextAnchor.MiddleCenter, CaptionHeight);
            _statusText.name = "Status";
            _statusText.fontStyle = FontStyles.Bold;
            _statusText.enableAutoSizing = true;
            _statusText.fontSizeMin = 20;
            _statusText.fontSizeMax = 32;
            NoWrap(_statusText);
            GlassBar.Across(_bar, "Under Status");

            _barRow = Part(_bar, "Row", 24);
            _betPart = Part(_barRow, "Bet Part", 12);
            GlassBar.Rule(_barRow);
            _playPart = Part(_barRow, "Play Part", 12);
            _stackGap = (RectTransform)new GameObject("Stack Gap", typeof(RectTransform), typeof(LayoutElement)).transform;
            _stackGap.SetParent(_bar, false);
            _stackGap.GetComponent<LayoutElement>().preferredHeight = StackGap;

            _maxButton = GlassBar.Button(_betPart, "Max", "Max", null, 150, BetMax, out _, out _);
            _betDownButton = StepButton(_betPart, "Bet down", "−", BetDown);
            var bet = new GameObject("Bet Display", typeof(RectTransform), typeof(LayoutElement));
            bet.transform.SetParent(_betPart, false);
            var betLayout = bet.GetComponent<LayoutElement>();
            betLayout.flexibleWidth = 0.5f;
            betLayout.minWidth = 220;
            var betRow = bet.AddComponent<HorizontalLayoutGroup>();
            betRow.spacing = 12;
            betRow.childAlignment = TextAnchor.MiddleCenter;
            betRow.childControlWidth = betRow.childControlHeight = true;
            betRow.childForceExpandWidth = betRow.childForceExpandHeight = false;
            var title = MakeText(bet.transform, "Bet", 32, TextAnchor.MiddleCenter, 0);
            title.color = GlassBar.Label;
            NoWrap(title);
            var stack = MakeImage(bet.transform, "Icon", GlassBar.Coral);
            stack.sprite = Glyphs.ChipStack;
            stack.raycastTarget = false;
            var stackLayout = stack.gameObject.AddComponent<LayoutElement>();
            stackLayout.preferredWidth = stackLayout.preferredHeight = 40;
            _betText = MakeText(bet.transform, "", 46, TextAnchor.MiddleCenter, 0);
            _betText.name = "Bet";
            _betText.color = Paper;
            _betText.fontStyle = FontStyles.Bold;
            NoWrap(_betText);
            _betUpButton = StepButton(_betPart, "Bet up", "+", BetUp);

            GlassBar.Button(_playPart, "Zoom", "Zoom", null, 180, ToggleZoom, out _zoomLabel, out _);
            _dealButton = GlassBar.Button(_playPart, "Deal", "Deal", null, 320, DealOrDraw, out _dealLabel, out _);
            _dealButton.GetComponent<LayoutElement>().flexibleWidth = 2;
            _dealLabel.fontSize = 44;
            _dealLabel.fontStyle = FontStyles.Bold;
            GlassBar.MakePrimary(_dealButton);
        }

        /// <summary>A part of the bar, laying its children in a row, as tall as a button.</summary>
        static RectTransform Part(Transform parent, string name, float spacing)
        {
            var part = MakeRow(parent, name);
            var layout = part.GetComponent<LayoutElement>();
            layout.preferredHeight = layout.minHeight = GlassBar.ButtonHeight;
            var group = part.GetComponent<HorizontalLayoutGroup>();
            group.spacing = spacing;
            group.childAlignment = TextAnchor.MiddleCenter;
            group.childForceExpandWidth = false;
            group.childForceExpandHeight = false;
            return part;
        }

        static Button StepButton(Transform parent, string name, string label, UnityEngine.Events.UnityAction onClick)
        {
            var button = GlassBar.Button(parent, name, label, null, 120, onClick, out var text, out _);
            button.GetComponent<LayoutElement>().minWidth = 120;
            text.fontSize = 52;
            text.fontStyle = FontStyles.Bold;
            return button;
        }
    }
}
