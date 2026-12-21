using System;
using System.Linq;
using Starflare.State;
using Starflare.Ui;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static Starflare.Ui.UiKit;

namespace Starflare.Slots
{
    /// <summary>
    /// A slot machine: any reel set, any number of reels and rows, any paylines, in the venue's
    /// look. You stand at the machine in the venue: its plate behind, the cabinet's picture in
    /// front with the reels turning in its window, the game header across the top and the kit's
    /// glass bar along the bottom (Mike, 2026-12-08, from the proof-of-concept screens). Every
    /// machine is the same screen; only its picture and symbols swap. UI built in code, portrait
    /// or landscape. Each pull settles into the player state the moment it's made
    /// (<see cref="SlotSpin"/>); the reels, the bulbs and the win meter only show it. Like the
    /// poker machine it raises a break point when you get up, and never reads story state or
    /// saves: the state's owner does that on its Changed event.
    /// </summary>
    public sealed class SlotMachine : MonoBehaviour
    {
        /// <summary>When the first reel lands, and how long each after it waits (seconds of spin).</summary>
        public const float FirstStop = 0.55f, NextStop = 0.38f;

        /// <summary>How long the caption shows each pay before the next, while you're between pulls.</summary>
        public const float CaptionSeconds = 2.6f;

        /// <summary>How far apart the reels land when you tap to stop them.</summary>
        const float QuickStop = 0.12f;

        /// <summary>How long the bulbs celebrate a win before going back to the slow chase.</summary>
        const float WinLights = 3f, JackpotLights = 8f;

        /// <summary>The win meter's slowest count, in dollars a second, and its longest.</summary>
        const float CountRate = 12f, LongestCount = 1.6f;

        const int BulbsPerRow = 11;

        /// <summary>How long the live lines stay drawn after you change how many you play, and how long they take to fade.</summary>
        const float LineChangeSeconds = 2f, LineFade = 0.4f;

        /// <summary>How thick a drawn line is, and its dark edge, in canvas units.</summary>
        const float LineThickness = 8, LineEdge = 4;

        /// <summary>How long the reels take to come out of the cabinet or go back, and how dark the room goes behind them.</summary>
        const float ZoomSeconds = 0.3f, ZoomShade = 0.6f;

        /// <summary>Each line's colour, on its tabs and when it's drawn; round again after the fifth.</summary>
        static readonly Color[] LineColours =
        {
            new Color(0.98f, 0.8f, 0.28f), new Color(0.95f, 0.38f, 0.38f), new Color(0.36f, 0.79f, 0.82f),
            new Color(0.5f, 0.86f, 0.45f), new Color(0.98f, 0.58f, 0.22f),
        };

        static readonly Color DimTab = new Color(0.3f, 0.3f, 0.32f, 0.85f);

        static Color LineColour(int line) => LineColours[line % LineColours.Length];

        /// <summary>
        /// The narrowest screen (canvas units, inside the safe area) that lays the bar's bet and
        /// play in one row; narrower, they stack, as blackjack's bar does.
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
        /// The painted cabinet's window and marquee, as shares of the cabinet from its
        /// bottom-left, while the machine has no picture.
        /// </summary>
        static readonly Rect PaintedWindow = new Rect(0.09f, 0.15f, 0.82f, 0.55f);

        /// <summary>Raised at a break point, where story beats and seed reveals may fire.</summary>
        public event Action<BreakPoint> BreakPointReached;

        public SlotRules Rules { get; private set; }
        public SlotLook Look { get; private set; }

        /// <summary>This sitting so far; still readable at the break point after you get up.</summary>
        public int SittingNet => _state == null ? 0 : _state.BankrollNow - _sittingStartBankroll;
        public int SittingRounds { get; private set; }

        /// <summary>The last pull, settled; its reels may still be turning.</summary>
        public SlotSpin LastSpin => _spin;

        /// <summary>Any reel still turning.</summary>
        public bool Spinning => _reels != null && _reels.Any(r => r.Turning);

        /// <summary>The bulbs' pattern right now.</summary>
        public LightPattern Lights => _pattern;

        /// <summary>The paytable's sheet is open over the machine.</summary>
        public bool PaysShowing => _paysSheet != null && _paysSheet.activeSelf;

        /// <summary>The cabinet picture on screen now: the wide one on a wide screen, if the machine has one.</summary>
        public CabinetArt ShownArt => _shownArt;

        /// <summary>The reels are zoomed: out of the cabinet and as big as fits between the header and the bar.</summary>
        public bool Zoomed => _zoomed;

        /// <summary>The bet per line, in credits.</summary>
        public int Credits => _credits;

        /// <summary>How many lines you're playing, the machine's first ones (Mike, 2026-12-08).</summary>
        public int LinesPlayed => _lines;

        /// <summary>Lines are drawn across the reels just now: after you change how many you play, or a win.</summary>
        public bool LinesShowing => _lineFlash != null && _lineFlash.gameObject.activeSelf;

        PlayerState _state;
        Sitting _sitting;
        System.Random _random;
        SlotSpin _spin;
        int _credits = 1;
        int _lines = 1;
        int _sittingStartBankroll;
        float _shownWin;
        bool _counting;
        float _captionTime;
        int _captionPay;

        ReelMotion[] _reels;
        SymbolView[,] _cells;
        Image[,] _winFrames;
        Image[] _bulbs = new Image[0], _glows = new Image[0];
        LightPattern _pattern = LightPattern.Idle;
        float _patternTime;

        GameObject _root;
        RectTransform _safe, _headerHolder, _machineArea, _bar, _barRow, _betPart, _playPart, _stackGap;
        Vector2 _laidOutFor;
        GameHeader _gameHeader;
        TMP_Text _statusText, _betText;
        Button _betDownButton, _betUpButton, _maxButton, _paysButton, _spinButton, _getUpButton;
        TMP_Text _spinLabel;

        GameObject _paysSheet;

        RectTransform _lineFlash;
        CanvasGroup _lineFlashFade;
        float _lineFlashLeft;
        RectTransform[] _reelRects;
        Image[][] _lineTabs = new Image[0][];
        Button _linesButton;
        TMP_Text _linesLabel;
        Image[] _paytableRows, _paytableColumns;
        SlotPay[][] _rowPays;
        (TMP_Text cell, SlotPay pay)[] _atYourBet = new (TMP_Text, SlotPay)[0];

        RectTransform _scene, _cabinetRect, _windowFrame, _windowGlass, _zoomLayer;
        Image _zoomShade;
        TMP_Text _zoomLabel;
        bool _zoomed;
        Tween _zoom = new Tween(0);
        AspectRatioFitter _cabinetFit;
        Image _cabinetPicture;
        CabinetArt _shownArt;

        Sprite _plate;
        float _plateFocus;
        Image _plateImage;
        CoverFit _plateFit;

        /// <summary>
        /// Sets the machine up over the venue's plate, framed at this focus on a portrait screen,
        /// with the venue's reels and look. It stays hidden until you sit down. A seeded random
        /// is for tests; play uses a fresh one.
        /// </summary>
        public void Init(SlotRules rules, Sprite plate, float plateFocus, SlotLook look = null, System.Random random = null)
        {
            Rules = rules ?? throw new ArgumentNullException(nameof(rules));
            Look = look ?? new SlotLook();
            _plate = plate;
            _plateFocus = plateFocus;
            _random = random ?? new System.Random();
            _reels = Rules.Reels.Select((reel, c) => new ReelMotion(reel.Count, _random.Next(reel.Count))).ToArray();
            BuildUi();
            DrawReels();
            _root.SetActive(false);
        }

        /// <summary>Puts the machine over another plate, for a venue you play by day and by night.</summary>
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
            _sittingStartBankroll = state.BankrollNow;
            SittingRounds = 0;
            _counting = false;
            // Every sitting starts on the cheapest bet, one credit on one line, as an old reel
            // machine waits for your first coin; more is your choice (Mike, 2026-12-08).
            _lines = 1;
            _credits = 1;
            _captionTime = 0;
            _captionPay = 0;
            SetPattern(LightPattern.Idle);
            _paysSheet.SetActive(false);
            _root.SetActive(true);
            LayOut();
            Refresh();
        }

        /// <summary>Counts real time played and turns the reels, while the machine is up and the app is in front.</summary>
        void Update()
        {
            if (_sitting == null || !_root.activeSelf) return;
            if (_safe.rect.size != _laidOutFor) LayOut();
            float seconds = Mathf.Min(Time.unscaledDeltaTime, Sitting.MaxFrameSeconds);
            _sitting.Play(seconds);
            Animate(seconds);
        }

        /// <summary>The most credits a line you can cover on the lines you're playing.</summary>
        int MaxAffordableCredits
        {
            get
            {
                int credits = Rules.MaxCredits;
                while (credits > 0 && Rules.BetFor(credits, _lines) > _state.BankrollNow) credits--;
                return credits;
            }
        }

        /// <summary>The most lines you can cover at a credit each.</summary>
        int MostLines
        {
            get
            {
                int lines = Rules.Lines.Count;
                while (lines > 0 && Rules.BetFor(1, lines) > _state.BankrollNow) lines--;
                return lines;
            }
        }

        bool Broke => MostLines < 1;

        /// <summary>Brings the bet within what you have: fewer credits a line first, then fewer lines.</summary>
        void FitBet()
        {
            _lines = Mathf.Clamp(_lines, 1, Math.Max(1, MostLines));
            _credits = Mathf.Clamp(_credits, 1, Math.Max(1, MaxAffordableCredits));
        }

        // ---- Play ----

        void BetDown()
        {
            if (Spinning || Broke || _credits <= 1) return;
            _credits--;
            Refresh();
        }

        void BetUp()
        {
            if (Spinning || Broke || _credits >= MaxAffordableCredits) return;
            _credits++;
            Refresh();
        }

        /// <summary>
        /// The top bet you can cover, without pulling: you still press Spin (Mike, 2026-12-08).
        /// Every line you can cover first, then as many credits on each as you can.
        /// </summary>
        void BetMax()
        {
            if (Spinning || Broke) return;
            bool moreLines = _lines < MostLines;
            _lines = MostLines;
            _credits = MaxAffordableCredits;
            if (moreLines) ShowLines(Enumerable.Range(0, _lines), LineChangeSeconds);
            Refresh();
        }

        bool AtMax => _lines == MostLines && _credits == MaxAffordableCredits;

        /// <summary>
        /// One more line, round to one after the last (Mike, 2026-12-08: any number, 1 to 5), or
        /// back to one if you can't cover the next; the live lines flash across the reels.
        /// </summary>
        void NextLines()
        {
            if (Spinning || Broke || Rules.Lines.Count == 1) return;
            int next = _lines % Rules.Lines.Count + 1;
            if (next > MostLines) next = 1;
            _lines = next;
            _credits = Mathf.Clamp(_credits, 1, Math.Max(1, MaxAffordableCredits));
            ShowLines(Enumerable.Range(0, _lines), LineChangeSeconds);
            Refresh();
        }

        /// <summary>The spin button: a pull, or while the reels turn, a tap that lands them now.</summary>
        void SpinOrStop()
        {
            if (Spinning) StopReels();
            else Pull();
        }

        void Pull()
        {
            if (Spinning || Broke) return;
            FinishCount();
            _paysSheet.SetActive(false);
            FitBet();
            HideLines();
            _spin = SlotSpin.Pull(Rules, _credits, _lines, _state.BankrollNow, _random);
            _state.ApplyRoundResult(_spin.Net, _sitting.TakeMinutes());
            SittingRounds++;
            _shownWin = 0;
            for (int c = 0; c < _reels.Length; c++)
                _reels[c].Spin(_spin.Stops[c], FirstStop + NextStop * c);
            SetPattern(LightPattern.Spinning);
            Refresh();
        }

        void StopReels()
        {
            for (int c = 0; c < _reels.Length; c++) _reels[c].StopWithin(QuickStop * c);
        }

        void GetUp()
        {
            if (Spinning) return;
            FinishCount();
            _paysSheet.SetActive(false);
            _state.PassTime(_sitting.TakeMinutes());
            _root.SetActive(false);
            BreakPointReached?.Invoke(BreakPoint.GotUpFromTable);
        }

        /// <summary>
        /// The reels come out of the cabinet and grow to fill the space between the header and
        /// the bar, the room dimming behind them; again, they go back. Only the view changes, so
        /// it works mid-spin, and it stays as you left it the next time you sit down.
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
        /// space, kept to its shape. It scales whole, so the reels and any lines drawn across
        /// them scale with it.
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

        void ShowPays(bool show)
        {
            _paysSheet.SetActive(show);
            if (show) _paysSheet.transform.SetAsLastSibling();
            Refresh();
        }

        // ---- Animation ----

        void Animate(float seconds)
        {
            bool wasSpinning = Spinning;
            foreach (var reel in _reels) reel.Advance(seconds);
            DrawReels();
            if (wasSpinning && !Spinning) Landed();

            if (_counting)
            {
                float rate = Mathf.Max(CountRate, _spin.Payout / LongestCount);
                _shownWin = Mathf.MoveTowards(_shownWin, _spin.Payout, rate * seconds);
                if (_shownWin >= _spin.Payout) _counting = false;
                Refresh();
            }

            if (_zoom.Step(seconds)) PlaceGlass();

            if (_lineFlashLeft > 0)
            {
                _lineFlashLeft -= seconds;
                _lineFlashFade.alpha = Mathf.Clamp01(_lineFlashLeft / LineFade);
                if (_lineFlashLeft <= 0) HideLines();
            }

            _patternTime += seconds;
            if ((_pattern == LightPattern.Win && _patternTime > WinLights)
                || (_pattern == LightPattern.Jackpot && _patternTime > JackpotLights))
            {
                SetPattern(LightPattern.Idle);
                Refresh();
            }
            DrawLights();

            // Between pulls the caption reads the glass a line at a time, as in the concepts.
            if (ShowingPays)
            {
                _captionTime += seconds;
                if (_captionTime >= CaptionSeconds)
                {
                    _captionTime = 0;
                    _captionPay = (_captionPay + 1) % Rules.Pays.Count;
                    Refresh();
                }
            }
        }

        /// <summary>The last reel's down: the win, if any, lights up and counts in.</summary>
        void Landed()
        {
            if (_spin.Payout > 0)
            {
                bool top = _spin.Wins.Any(w => w.Pay == Rules.Pays[0]);
                SetPattern(top ? LightPattern.Jackpot : LightPattern.Win);
                _counting = true;
                // On a machine of many lines, the lines that won are drawn while the win lights up.
                if (Rules.Lines.Count > 1) ShowLines(_spin.Wins.Select(w => w.Line).Distinct(), top ? JackpotLights : WinLights);
            }
            else
            {
                SetPattern(LightPattern.Idle);
                _captionTime = 0;
            }
            Refresh();
        }

        void FinishCount()
        {
            if (!_counting) return;
            _shownWin = _spin.Payout;
            _counting = false;
        }

        void SetPattern(LightPattern pattern)
        {
            _pattern = pattern;
            _patternTime = 0;
            if (_paytableRows != null) DrawLights();
        }

        bool Celebrating => _pattern == LightPattern.Win || _pattern == LightPattern.Jackpot;

        void DrawLights()
        {
            int count = _bulbs.Length;
            for (int i = 0; i < count; i++)
            {
                bool lit = LightShow.IsLit(_pattern, i, count, _patternTime);
                _bulbs[i].color = lit ? Look.BulbOn : Look.BulbOff;
                _glows[i].enabled = lit;
            }

            bool flashOn = LightShow.IsLit(LightPattern.Win, 0, 1, _patternTime);
            for (int c = 0; c < Rules.Columns; c++)
            for (int r = 0; r < Rules.Rows; r++)
                _winFrames[c, r].enabled = Celebrating && flashOn && _spin != null && _spin.IsWinningCell(c, r);

            for (int p = 0; p < _paytableRows.Length; p++)
            {
                bool won = _spin != null && !Spinning && _spin.Wins.Any(w => _rowPays[p].Contains(w.Pay));
                _paytableRows[p].color = won && (!Celebrating || flashOn) ? new Color(Gold.r, Gold.g, Gold.b, 0.22f) : Color.clear;
            }
        }

        /// <summary>
        /// Places each reel's cells where its motion has the strip: the cell above the window,
        /// the rows in it, and the one coming in below, by anchors so they fit any size.
        /// </summary>
        void DrawReels()
        {
            int rows = Rules.Rows;
            for (int c = 0; c < _reels.Length; c++)
            {
                var motion = _reels[c];
                var strip = Rules.Reels[c];
                float offset = (float)motion.Offset;
                for (int k = 0; k < rows + 2; k++)
                {
                    var cell = _cells[c, k];
                    int index = ((motion.Top + k - 1) % strip.Count + strip.Count) % strip.Count;
                    cell.Show(Look.For(strip[index]));
                    float top = 1 - (k - 1 - offset) / rows;
                    cell.Rect.anchorMin = new Vector2(0, top - 1f / rows);
                    cell.Rect.anchorMax = new Vector2(1, top);
                    cell.Rect.offsetMin = cell.Rect.offsetMax = Vector2.zero;
                    cell.Alpha = motion.Blurred ? 0.65f : 1f;
                    cell.Rect.localScale = motion.Blurred ? new Vector3(1, 1.25f, 1) : Vector3.one;
                }
            }
        }

        // ---- Display ----

        /// <summary>
        /// The caption is reading the pays: between pulls, with nothing else to say. A pull that
        /// paid says so until its lights die down; being broke says so until you get up.
        /// </summary>
        bool ShowingPays => !Spinning && !Broke && !_counting && !Celebrating;

        void Refresh()
        {
            bool spinning = Spinning;
            int column = (spinning && _spin != null ? _spin.Credits : _credits) - 1;
            for (int c = 0; c < _paytableColumns.Length; c++)
                _paytableColumns[c].color = c == column ? new Color(Teal.r, Teal.g, Teal.b, 0.16f) : Color.clear;
            foreach (var (cell, pay) in _atYourBet)
                cell.text = Money(pay.PayoutCredits(_credits, Rules.MaxCredits) * Rules.CreditValue);

            _statusText.text = Caption(spinning);
            _statusText.color = !spinning && _spin != null && _spin.Payout > 0 && !ShowingPays ? Gold : GlassBar.Label;

            _spinLabel.text = spinning ? "Stop" : "Spin";
            _spinButton.interactable = spinning || !Broke;
            _betDownButton.interactable = !spinning && !Broke && _credits > 1;
            _betUpButton.interactable = !spinning && !Broke && _credits < MaxAffordableCredits;
            _maxButton.interactable = !spinning && !Broke && !AtMax;
            _linesButton.interactable = !spinning && !Broke;
            _linesLabel.text = $"Lines {_lines}";
            int live = spinning && _spin != null ? _spin.Lines : _lines;
            for (int l = 0; l < _lineTabs.Length; l++)
                foreach (var tab in _lineTabs[l])
                    tab.color = l < live ? LineColour(l) : DimTab;
            _paysButton.interactable = !spinning;
            _zoomLabel.text = _zoomed ? "Zoom out" : "Zoom";
            _getUpButton.interactable = !spinning;
            RefreshMeters();
            DrawLights();
        }

        string Caption(bool spinning)
        {
            if (spinning) return "Good luck";
            if (Broke) return "You're broke. Get up and find another way back in.";
            if (!ShowingPays && _spin != null && _spin.Wins.Count == 1) return $"{_spin.Wins[0].Pay.Label}   Win {Money(ShownWin)}";
            if (!ShowingPays && _spin != null && _spin.Wins.Count > 1) return $"{_spin.Wins.Count} lines   Win {Money(ShownWin)}";
            var pay = Rules.Pays[_captionPay % Rules.Pays.Count];
            return $"{pay.Label} pays {Money(pay.PayoutCredits(_credits, Rules.MaxCredits) * Rules.CreditValue)}";
        }

        /// <summary>
        /// Cash and the bet. The pull is already settled, so until the reels are down and the
        /// win has counted in, the cash shows what you had less the bet, as a real meter would.
        /// </summary>
        void RefreshMeters()
        {
            int notYetShown = _spin == null ? 0 : _spin.Payout - (Spinning ? 0 : ShownWin);
            int cash = _state.BankrollNow - notYetShown;
            _gameHeader.Show(cash, _state.Debts, _state.Clock, _sitting.ClockStopped ? " (late)" : "");
            // The whole bet: credits a line times the lines you play (shown on the Lines button).
            _betText.text = Money(Rules.BetFor(_credits, _lines));
        }

        /// <summary>The win meter's count so far, the whole win once it's done.</summary>
        int ShownWin => _counting ? Mathf.FloorToInt(_shownWin) : _spin.Payout;

        /// <summary>
        /// The header across the top, the bar along the bottom, the cabinet as big as fits
        /// between them. The bar takes the screen's whole width, so its buttons are as wide as
        /// they can be and its outer ones sit under your thumbs (Mike, 2026-12-09). On a wide
        /// screen its bet and play sit in one row; on a narrow one they stack.
        /// </summary>
        void LayOut()
        {
            var size = _safe.rect.size;
            _laidOutFor = size;
            if (size.x <= 0 || size.y <= 0) return;

            bool row = size.x >= RowWidth;
            const float side = Margin;
            // A wide screen has the header in its top-right corner, as at blackjack, over the
            // machine's topper; a tall one has it across the top (Mike, 2026-12-08, the mock-ups).
            if (size.x > size.y)
                Pin(_headerHolder, Vector2.one, Vector2.one, new Vector2(-Margin - LandscapeHeaderWidth, -Margin - GameHeader.Height), new Vector2(-Margin, -Margin));
            else
                Pin(_headerHolder, new Vector2(0, 1), Vector2.one, new Vector2(side, -Margin - GameHeader.Height), new Vector2(-side, -Margin));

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
            Share(_betPart.gameObject, row ? 1.35f : 1);
            Share(_playPart.gameObject, 1);
            float barHeight = row ? RowBarHeight : StackBarHeight;
            Pin(_bar, Vector2.zero, new Vector2(1, 0), new Vector2(side, Margin), new Vector2(-side, Margin + barHeight));
            LayoutRebuilder.MarkLayoutForRebuild(_bar);

            Pin(_machineArea, Vector2.zero, Vector2.one, new Vector2(Margin, Margin + barHeight + Margin),
                new Vector2(-Margin, -Margin - GameHeader.Height - Margin));
            PlaceCabinet();
            PlaceGlass();
        }

        /// <summary>
        /// Puts the cabinet's picture up for the screen's shape: the wide one on a wide screen if
        /// there is one, as big as it can be with its window whole between the header and the bar
        /// (<see cref="CabinetArt.Place"/>): a cutout as big as fits on the screen, over the plate;
        /// a full scene covering the screen in the plate's place. The bars may overlap its topper
        /// and base, as in Mike's mock-ups (2026-12-08).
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
            // The reels reach a little past the window's edge, so no sliver of the room shows
            // between them and the bezel.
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

        static void Place(Transform child, Transform parent, int index)
        {
            child.SetParent(parent, false);
            child.SetSiblingIndex(Mathf.Min(index, parent.childCount - 1));
        }

        // ---- UI construction ----

        void BuildUi()
        {
            var canvas = MakeCanvas(transform, "Slot Machine Canvas", 0);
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

            // Where the reels come when zoomed: over the cabinet, painted or a picture, the room
            // dimmed behind them, under the header and the bar. The shade reaches past the safe
            // area so the whole screen dims.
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
            // Over the whole screen, so its shade reaches past the safe area to the edges.
            BuildPaysSheet(canvas.transform);
            OnTurn(canvas, _ => LayOut());
        }

        /// <summary>
        /// The cabinet: the reels in the window, and the picture over them so its bezel overlaps
        /// their edges like glass; <see cref="PlaceCabinet"/> sizes it for the screen. With no
        /// picture yet, a painted cabinet in the look's colours, kept to its shape and as big as
        /// fits: a body with chrome trim, the machine's name on the marquee, and a row of bulbs
        /// over and under the window.
        /// </summary>
        void BuildCabinet(Transform area)
        {
            bool drawn = Look.Art != null || Look.WideArt != null;
            var cabinet = new GameObject("Cabinet", typeof(RectTransform), typeof(AspectRatioFitter));
            cabinet.transform.SetParent(area, false);
            _cabinetRect = (RectTransform)cabinet.transform;
            Stretch(_cabinetRect);
            _cabinetFit = cabinet.GetComponent<AspectRatioFitter>();
            _cabinetFit.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
            _cabinetFit.aspectRatio = drawn ? (Look.Art ?? Look.WideArt).Aspect : PaintedAspect;

            if (!drawn) PaintBody(_cabinetRect, PaintedWindow);
            // The window is the reels' place in the cabinet; the glass, the reels in their frame,
            // sits in it, and leaves it for the zoom layer when you zoom.
            _windowFrame = (RectTransform)new GameObject("Window", typeof(RectTransform)).transform;
            _windowFrame.SetParent(_cabinetRect, false);
            var glass = MakeImage(_windowFrame, "Window Glass", drawn ? InkBlack : Look.Trim);
            glass.raycastTarget = false;
            _windowGlass = glass.rectTransform;
            Stretch(_windowGlass);
            if (!drawn)
            {
                glass.sprite = Rounded;
                glass.type = Image.Type.Sliced;
                Pin(_windowFrame, PaintedWindow.min, PaintedWindow.max, Vector2.zero, Vector2.zero);
            }
            BuildReels(glass.transform, drawn ? 6 : 14);

            if (drawn)
            {
                _cabinetPicture = MakeImage(_cabinetRect, "Cabinet Picture", Color.white);
                _cabinetPicture.raycastTarget = false;
                Stretch(_cabinetPicture.rectTransform);
                PlaceCabinet();
            }
        }

        /// <summary>The painted cabinet's shape: a window about as wide as its reels' cells are square, in a body round it.</summary>
        float PaintedAspect => Mathf.Clamp(Rules.Columns * 1.15f / Rules.Rows * PaintedWindow.height / PaintedWindow.width, 0.6f, 2.2f);

        void PaintBody(RectTransform cabinet, Rect window)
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

            var title = MakeText(cabinet, Rules.Name, 72, TextAnchor.MiddleCenter, 0);
            title.name = "Title";
            title.color = Look.BulbOn;
            title.fontStyle = FontStyles.Bold | FontStyles.Italic;
            title.characterSpacing = 6;
            title.enableAutoSizing = true;
            title.fontSizeMin = 24;
            title.fontSizeMax = 96;
            NoWrap(title);
            Pin(title.rectTransform, new Vector2(0.08f, window.yMax + 0.08f), new Vector2(0.92f, 0.97f), Vector2.zero, Vector2.zero);

            // Round the marquee: along the top left to right, back along the bottom right to left.
            var top = BulbRow(cabinet, "Bulbs Top", window.yMax + 0.01f, window.yMax + 0.07f, window);
            var bottom = BulbRow(cabinet, "Bulbs Bottom", window.yMin - 0.07f, window.yMin - 0.01f, window);
            _bulbs = new Image[BulbsPerRow * 2];
            _glows = new Image[BulbsPerRow * 2];
            for (int i = 0; i < BulbsPerRow; i++)
            {
                (_bulbs[i], _glows[i]) = Bulb(top, i);
                int back = BulbsPerRow * 2 - 1 - i;
                (_bulbs[back], _glows[back]) = Bulb(bottom, back);
            }
        }

        /// <summary>The reels across the window, this far in from its edge.</summary>
        void BuildReels(Transform window, float inset)
        {
            var reels = new GameObject("Reels", typeof(RectTransform));
            reels.transform.SetParent(window, false);
            var reelsRect = (RectTransform)reels.transform;
            Stretch(reelsRect);
            reelsRect.offsetMin = new Vector2(inset, inset);
            reelsRect.offsetMax = new Vector2(-inset, -inset);
            var row = reels.AddComponent<HorizontalLayoutGroup>();
            row.spacing = 10;
            row.childControlWidth = row.childControlHeight = true;
            row.childForceExpandWidth = row.childForceExpandHeight = true;
            // A machine of many lines keeps a strip of glass each side for its line tabs, so they
            // never cover a symbol.
            if (Rules.Lines.Count > 1) row.padding = new RectOffset(TabGutter, TabGutter, 0, 0);

            int columns = Rules.Columns, rows = Rules.Rows;
            _cells = new SymbolView[columns, rows + 2];
            _reelRects = new RectTransform[columns];
            _winFrames = new Image[columns, rows];
            for (int c = 0; c < columns; c++)
            {
                var strip = MakeImage(reels.transform, $"Reel {c + 1}", Look.ReelFace);
                _reelRects[c] = strip.rectTransform;
                strip.raycastTarget = false;
                strip.gameObject.AddComponent<RectMask2D>();

                // A one-line machine's payline runs behind the symbols, as if painted on the reel
                // glass's backing. A machine of many lines draws none, or they'd strike through
                // every row (Mike's mock-ups have none); its wins show by their cells.
                for (int l = 0; l < (Rules.Lines.Count == 1 ? 1 : 0); l++)
                {
                    var line = Rules.Lines[l];
                    if (line.Any(r => r != line[0])) continue;
                    var bar = MakeImage(strip.transform, $"Payline {l + 1}", Look.Accent);
                    bar.raycastTarget = false;
                    float middle = 1 - (line[0] + 0.5f) / rows;
                    bar.rectTransform.anchorMin = new Vector2(0, middle);
                    bar.rectTransform.anchorMax = new Vector2(1, middle);
                    bar.rectTransform.offsetMin = new Vector2(0, -3);
                    bar.rectTransform.offsetMax = new Vector2(0, 3);
                }

                for (int k = 0; k < rows + 2; k++)
                    _cells[c, k] = new SymbolView(strip.transform, $"Cell {k}");

                // A shade at the top and bottom of each reel, so it reads as a drum.
                Shade(strip.transform, "Shade Top", true);
                Shade(strip.transform, "Shade Bottom", false);

                for (int r = 0; r < rows; r++)
                {
                    var win = MakeImage(strip.transform, $"Win {r + 1}", Gold);
                    win.sprite = RoundedFrame;
                    win.type = Image.Type.Sliced;
                    win.pixelsPerUnitMultiplier = 0.5f;
                    win.raycastTarget = false;
                    win.rectTransform.anchorMin = new Vector2(0, 1 - (r + 1f) / rows);
                    win.rectTransform.anchorMax = new Vector2(1, 1 - (float)r / rows);
                    win.rectTransform.offsetMin = new Vector2(4, 4);
                    win.rectTransform.offsetMax = new Vector2(-4, -4);
                    win.enabled = false;
                    _winFrames[c, r] = win;
                }
            }
            if (Rules.Lines.Count > 1) BuildLineMarks(reelsRect);
        }

        /// <summary>
        /// For a machine of many lines: a numbered tab at each end of each line, at the row it
        /// starts and ends on, lit in its colour while you play it, as on a real cabinet's glass;
        /// and the layer the live lines are drawn on for a moment (Mike, 2026-12-08).
        /// </summary>
        void BuildLineMarks(RectTransform reels)
        {
            // Both lie over the reels' row, outside its layout, which would give each a reel's room.
            var flash = new GameObject("Line Flash", typeof(RectTransform), typeof(CanvasGroup), typeof(LayoutElement));
            flash.GetComponent<LayoutElement>().ignoreLayout = true;
            flash.transform.SetParent(reels, false);
            _lineFlash = (RectTransform)flash.transform;
            Stretch(_lineFlash);
            _lineFlashFade = flash.GetComponent<CanvasGroup>();
            _lineFlashFade.blocksRaycasts = false;
            flash.SetActive(false);

            var tabs = new GameObject("Line Tabs", typeof(RectTransform), typeof(LayoutElement));
            tabs.GetComponent<LayoutElement>().ignoreLayout = true;
            tabs.transform.SetParent(reels, false);
            Stretch((RectTransform)tabs.transform);
            int rows = Rules.Rows, count = Rules.Lines.Count;
            _lineTabs = new Image[count][];
            var total = new System.Collections.Generic.Dictionary<(int side, int row), int>();
            foreach (var line in Rules.Lines)
                foreach (var end in new[] { (0, line[0]), (1, line[line.Count - 1]) })
                    total[end] = total.TryGetValue(end, out int n) ? n + 1 : 1;
            var used = new System.Collections.Generic.Dictionary<(int side, int row), int>();
            for (int l = 0; l < count; l++)
            {
                var line = Rules.Lines[l];
                _lineTabs[l] = new[]
                {
                    Tab(tabs.transform, l, 0, line[0], used, total, rows),
                    Tab(tabs.transform, l, 1, line[line.Count - 1], used, total, rows),
                };
            }
        }

        /// <summary>The strip of glass each side of the reels that holds the line tabs.</summary>
        const int TabGutter = 40;

        /// <summary>
        /// A line's numbered tab in the strip at one side of the reels, stacked top to bottom with
        /// any others ending on that row, the stack centred on the row.
        /// </summary>
        static Image Tab(Transform parent, int line, int side, int row,
            System.Collections.Generic.Dictionary<(int, int), int> used,
            System.Collections.Generic.Dictionary<(int, int), int> total, int rows)
        {
            used.TryGetValue((side, row), out int before);
            used[(side, row)] = before + 1;
            const float size = 34, gap = 4;
            var tab = MakeImage(parent, $"Line {line + 1} Tab", DimTab);
            tab.sprite = Circle;
            tab.raycastTarget = false;
            var rect = tab.rectTransform;
            float y = 1 - (row + 0.5f) / rows;
            rect.anchorMin = rect.anchorMax = new Vector2(side, y);
            rect.sizeDelta = new Vector2(size, size);
            float down = (before - (total[(side, row)] - 1) / 2f) * (size + gap);
            rect.anchoredPosition = new Vector2(side == 0 ? TabGutter / 2f : -TabGutter / 2f, -down);
            var number = MakeText(rect, (line + 1).ToString(), 21, TextAnchor.MiddleCenter, 0);
            number.color = InkBlack;
            number.fontStyle = FontStyles.Bold;
            Stretch(number.rectTransform);
            return tab;
        }

        /// <summary>
        /// Draws these lines across the reels, from the line's tab on the left to its tab on the right, through
        /// the middle of each reel's row, each in its colour on a dark edge, for this long.
        /// </summary>
        void ShowLines(System.Collections.Generic.IEnumerable<int> lines, float seconds)
        {
            if (_lineFlash == null) return;
            ClearChildren(_lineFlash);
            Canvas.ForceUpdateCanvases();
            int rows = Rules.Rows;
            var corners = new Vector3[4];
            foreach (int l in lines)
            {
                var line = Rules.Lines[l];
                var points = new Vector2[_reelRects.Length + 2];
                for (int c = 0; c < _reelRects.Length; c++)
                {
                    _reelRects[c].GetWorldCorners(corners);
                    Vector2 low = _lineFlash.InverseTransformPoint(corners[0]), high = _lineFlash.InverseTransformPoint(corners[2]);
                    float y = high.y - (line[c] + 0.5f) / rows * (high.y - low.y);
                    points[c + 1] = new Vector2((low.x + high.x) / 2, y);
                    if (c == 0) points[0] = new Vector2(low.x, y);
                    if (c == _reelRects.Length - 1) points[c + 2] = new Vector2(high.x, y);
                }
                // Out across the strip to its own tab at each end, so each line reads from its number.
                if (l < _lineTabs.Length)
                {
                    points[0] = _lineFlash.InverseTransformPoint(_lineTabs[l][0].rectTransform.position);
                    points[^1] = _lineFlash.InverseTransformPoint(_lineTabs[l][1].rectTransform.position);
                }
                var holder = new GameObject($"Line {l + 1}", typeof(RectTransform));
                holder.transform.SetParent(_lineFlash, false);
                Stretch((RectTransform)holder.transform);
                for (int pass = 0; pass < 2; pass++)
                for (int i = 0; i + 1 < points.Length; i++)
                    Segment(holder.transform, points[i], points[i + 1],
                        pass == 0 ? LineThickness + 2 * LineEdge : LineThickness, pass == 0 ? new Color(0, 0, 0, 0.6f) : LineColour(l));
            }
            _lineFlash.gameObject.SetActive(true);
            _lineFlashFade.alpha = 1;
            _lineFlashLeft = seconds;
        }

        void HideLines()
        {
            _lineFlashLeft = 0;
            if (_lineFlash != null) _lineFlash.gameObject.SetActive(false);
        }

        /// <summary>One straight piece of a drawn line, between two points in the layer's own space.</summary>
        static void Segment(Transform parent, Vector2 from, Vector2 to, float thickness, Color colour)
        {
            var piece = MakeImage(parent, "Segment", colour);
            piece.raycastTarget = false;
            var rect = piece.rectTransform;
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
            var along = to - from;
            rect.anchoredPosition = (from + to) / 2;
            rect.sizeDelta = new Vector2(along.magnitude + thickness, thickness);
            rect.localRotation = Quaternion.Euler(0, 0, Mathf.Atan2(along.y, along.x) * Mathf.Rad2Deg);
        }

        static void Shade(Transform window, string name, bool top)
        {
            var shade = MakeImage(window, name, new Color(0, 0, 0, 0.3f));
            shade.sprite = Fade;
            shade.raycastTarget = false;
            shade.rectTransform.anchorMin = new Vector2(0, top ? 0.78f : 0);
            shade.rectTransform.anchorMax = new Vector2(1, top ? 1 : 0.22f);
            shade.rectTransform.offsetMin = shade.rectTransform.offsetMax = Vector2.zero;
            if (!top) shade.rectTransform.localScale = new Vector3(1, -1, 1);
        }

        static RectTransform BulbRow(Transform cabinet, string name, float bottom, float top, Rect window)
        {
            var row = MakeRow(cabinet, name);
            Pin(row, new Vector2(window.xMin, bottom), new Vector2(window.xMax, top), Vector2.zero, Vector2.zero);
            var group = row.GetComponent<HorizontalLayoutGroup>();
            group.spacing = 0;
            group.childForceExpandHeight = true;
            return row;
        }

        (Image bulb, Image glow) Bulb(Transform row, int index)
        {
            var slot = new GameObject($"Bulb {index + 1}", typeof(RectTransform), typeof(LayoutElement));
            slot.transform.SetParent(row, false);
            slot.GetComponent<LayoutElement>().flexibleWidth = 1;
            var glow = MakeImage(slot.transform, "Glow", new Color(Look.BulbOn.r, Look.BulbOn.g, Look.BulbOn.b, 0.55f));
            glow.sprite = SlotGlyphs.Glow;
            glow.raycastTarget = false;
            glow.rectTransform.sizeDelta = new Vector2(76, 76);
            var bulb = MakeImage(slot.transform, "Bulb", Look.BulbOff);
            bulb.sprite = Circle;
            bulb.raycastTarget = false;
            bulb.rectTransform.sizeDelta = new Vector2(24, 24);
            return (bulb, glow);
        }

        /// <summary>
        /// The kit's glass bar along the bottom, as at the tables (Mike, 2026-12-08, from the
        /// concepts): over it the caption, which reads the pays between pulls and the win after
        /// one; under that the bet (Lines on a machine of many, Max, −, the bet, +) and the play
        /// (Zoom, Pays, Spin in coral). The buttons you press most sit at the bar's outer
        /// ends, where a thumb rests with the phone on its side; the ones you seldom need sit in
        /// the middle (Mike, 2026-12-09). Every button grows to share the width.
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

            // Lines at the far left, the left thumb's, as the bet's other half (Mike, 2026-12-09).
            _linesButton = GlassBar.Button(_betPart, "Lines", "Lines", null, 200, NextLines, out _linesLabel, out _);
            _linesButton.gameObject.SetActive(Rules.Lines.Count > 1);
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
            _paysButton = GlassBar.Button(_playPart, "Pays", "Pays", null, 180, () => ShowPays(true), out _, out _);
            _spinButton = GlassBar.Button(_playPart, "Spin", "Spin", null, 320, SpinOrStop, out _spinLabel, out _);
            _spinButton.GetComponent<LayoutElement>().flexibleWidth = 2;
            _spinLabel.fontSize = 44;
            _spinLabel.fontStyle = FontStyles.Bold;
            GlassBar.MakePrimary(_spinButton);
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
            var layout = button.GetComponent<LayoutElement>();
            layout.minWidth = 120;
            text.fontSize = 52;
            text.fontStyle = FontStyles.Bold;
            return button;
        }

        /// <summary>
        /// The machine's glass, one tap away (Mike, 2026-12-08): every pay at every bet, the
        /// column for your bet lit and the pay you just won glowing, so the odds you play are
        /// always the odds you can read. A tap outside it, or Close, puts it away.
        /// </summary>
        void BuildPaysSheet(Transform parent)
        {
            var sheet = new GameObject("Pays Sheet", typeof(RectTransform));
            sheet.transform.SetParent(parent, false);
            _paysSheet = sheet;
            Stretch((RectTransform)sheet.transform);

            var scrim = MakeImage(sheet.transform, "Scrim", new Color(0, 0, 0, 0.6f));
            Stretch(scrim.rectTransform);
            var close = scrim.gameObject.AddComponent<Button>();
            close.transition = Selectable.Transition.None;
            close.onClick.AddListener(() => ShowPays(false));

            var card = MakePanel(sheet.transform, "Pays Card", new Color(UiKit.Panel.r, UiKit.Panel.g, UiKit.Panel.b, 0.97f));
            card.rectTransform.Find("Edge").gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            var rect = card.rectTransform;
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = new Vector2(940, 0);
            AddVertical(card.gameObject, 8, new RectOffset(32, 32, 24, 24));
            var fit = card.gameObject.AddComponent<ContentSizeFitter>();
            fit.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            var title = MakeText(card.transform, "Pays", 44, TextAnchor.MiddleCenter, 60);
            title.color = Paper;
            title.fontStyle = FontStyles.Bold;
            var per = Look.PaytableByCount
                ? Rules.Lines.Count > 1 ? $"In a row from the left, on each line, at your bet. {Rules.Lines.Count} lines." : "In a row from the left, at your bet."
                : Rules.Lines.Count > 1 ? $"Each line, by your bet on it. {Rules.Lines.Count} lines." : "By your bet.";
            var note = MakeText(card.transform, per, 28, TextAnchor.MiddleCenter, 40);
            note.color = GlassBar.Label;

            if (Look.PaytableByCount) BuildPaytableByCount(card.transform);
            else BuildPaytable(card.transform);

            var shut = GlassBar.Button(card.transform, "Close Pays", "Close", null, 300, () => ShowPays(false), out _, out _);
            shut.GetComponent<LayoutElement>().flexibleWidth = 0;
            sheet.SetActive(false);
        }

        void BuildPaytable(Transform parent)
        {
            var table = new GameObject("Paytable", typeof(RectTransform), typeof(LayoutElement));
            table.transform.SetParent(parent, false);
            AddVertical(table, 0, new RectOffset());
            var tableRect = (RectTransform)table.transform;

            // Column stripes sit behind the rows, so the current bet reads as a lit stripe.
            var stripes = MakeRow(tableRect, "Bet Columns");
            stripes.GetComponent<LayoutElement>().ignoreLayout = true;
            Stretch(stripes);
            var stripeGroup = stripes.GetComponent<HorizontalLayoutGroup>();
            stripeGroup.spacing = 0;
            stripeGroup.childForceExpandHeight = true;
            Share(MakeImage(stripes, "Label Column", Color.clear).gameObject, LabelShare);
            _paytableColumns = new Image[Rules.MaxCredits];
            for (int c = 0; c < Rules.MaxCredits; c++)
            {
                _paytableColumns[c] = MakeImage(stripes, $"Column {c + 1}", Color.clear);
                _paytableColumns[c].raycastTarget = false;
                Share(_paytableColumns[c].gameObject, 1);
            }

            // Over the columns, what each one bets.
            var heads = TableRow(tableRect, "Bets", 48);
            var betLabel = MakeText(heads, "Bet", 26, TextAnchor.MiddleLeft, 0);
            betLabel.color = GlassBar.Label;
            betLabel.margin = new Vector4(12, 0, 0, 0);
            Share(betLabel.gameObject, LabelShare);
            for (int c = 1; c <= Rules.MaxCredits; c++)
            {
                var head = MakeText(heads, Money(c * Rules.CreditValue), 26, TextAnchor.MiddleRight, 0);
                head.color = GlassBar.Label;
                head.margin = new Vector4(0, 0, 14, 0);
                NoWrap(head);
                Share(head.gameObject, 1);
            }

            _paytableRows = new Image[Rules.Pays.Count];
            _rowPays = new SlotPay[Rules.Pays.Count][];
            for (int p = 0; p < Rules.Pays.Count; p++)
            {
                var pay = Rules.Pays[p];
                var row = TableRow(tableRect, pay.Label, 60);
                _paytableRows[p] = row.GetComponent<Image>();
                _rowPays[p] = new[] { pay };
                PayPicture(row, pay);
                for (int c = 1; c <= Rules.MaxCredits; c++)
                {
                    var cell = MakeText(row, Money(pay.PayoutCredits(c, Rules.MaxCredits) * Rules.CreditValue), 32, TextAnchor.MiddleRight, 0);
                    cell.color = Paper;
                    cell.margin = new Vector4(0, 0, 14, 0);
                    NoWrap(cell);
                    Share(cell.gameObject, 1);
                }
            }
        }

        /// <summary>
        /// The paytable a row a symbol (or set, ANY BALL), its first pay's order kept, with a
        /// column for each count in a row, five first, each at your bet on a line: five reels
        /// paying three, four and five of a kind would be too many rows a pay to fit on a phone.
        /// </summary>
        void BuildPaytableByCount(Transform parent)
        {
            var table = new GameObject("Paytable", typeof(RectTransform), typeof(LayoutElement));
            table.transform.SetParent(parent, false);
            AddVertical(table, 0, new RectOffset());
            var tableRect = (RectTransform)table.transform;
            _paytableColumns = new Image[0];

            var groups = Rules.Pays.GroupBy(p => string.Join(" ", p.Symbols)).Select(g => g.ToArray()).ToArray();
            var counts = Rules.Pays.Select(p => p.Count).Distinct().OrderByDescending(n => n).ToArray();

            var heads = TableRow(tableRect, "Counts", 48);
            var inARow = MakeText(heads, "In a row", 26, TextAnchor.MiddleLeft, 0);
            inARow.color = GlassBar.Label;
            inARow.margin = new Vector4(12, 0, 0, 0);
            Share(inARow.gameObject, LabelShare);
            foreach (int count in counts)
            {
                var head = MakeText(heads, count.ToString(), 26, TextAnchor.MiddleRight, 0);
                head.color = GlassBar.Label;
                head.margin = new Vector4(0, 0, 14, 0);
                NoWrap(head);
                Share(head.gameObject, 1);
            }

            _paytableRows = new Image[groups.Length];
            _rowPays = groups;
            var atYourBet = new System.Collections.Generic.List<(TMP_Text, SlotPay)>();
            for (int g = 0; g < groups.Length; g++)
            {
                var first = groups[g][0];
                var row = TableRow(tableRect, first.Label, 60);
                _paytableRows[g] = row.GetComponent<Image>();
                PayPicture(row, first, 1, first.Label.Split(' ')[0] == "ANY" ? first.Label.Substring(0, first.Label.LastIndexOf(' ')) : null);
                foreach (int count in counts)
                {
                    var pay = groups[g].FirstOrDefault(p => p.Count == count);
                    var cell = MakeText(row, pay == null ? "" : Money(pay.PayoutCredits(1, Rules.MaxCredits) * Rules.CreditValue), 32, TextAnchor.MiddleRight, 0);
                    cell.color = Paper;
                    cell.margin = new Vector4(0, 0, 14, 0);
                    NoWrap(cell);
                    Share(cell.gameObject, 1);
                    if (pay != null) atYourBet.Add((cell, pay));
                }
            }
            _atYourBet = atYourBet.ToArray();
        }

        static RectTransform TableRow(Transform table, string name, float height)
        {
            var image = MakeImage(table, name, Color.clear);
            image.raycastTarget = false;
            var layout = image.gameObject.AddComponent<LayoutElement>();
            layout.preferredHeight = height;
            var row = image.gameObject.AddComponent<HorizontalLayoutGroup>();
            row.spacing = 0;
            row.childControlWidth = row.childControlHeight = true;
            row.childForceExpandWidth = false;
            row.childForceExpandHeight = true;
            return image.rectTransform;
        }

        const float LabelShare = 2.6f;

        /// <summary>
        /// A pay's picture on the glass: its symbol as many times as it counts (or this many), on
        /// little reel tiles, or its label (or this caption) when it takes more than one symbol
        /// ("ANY BAR").
        /// </summary>
        void PayPicture(Transform row, SlotPay pay, int times = 0, string caption = null)
        {
            var holder = new GameObject("Picture", typeof(RectTransform));
            holder.transform.SetParent(row, false);
            Share(holder, LabelShare);
            var look = pay.IsOneSymbol ? Look.For(pay.Symbols[0]) : null;
            if (look == null || look.Drawing == SymbolDrawing.Blank && look.Art == null)
            {
                var label = MakeText(holder.transform, caption ?? pay.Label, 28, TextAnchor.MiddleLeft, 0);
                label.color = Paper;
                label.fontStyle = FontStyles.Bold;
                label.enableAutoSizing = true;
                label.fontSizeMin = 14;
                label.fontSizeMax = 30;
                Stretch(label.rectTransform);
                label.margin = new Vector4(12, 0, 0, 0);
                return;
            }

            var tiles = holder.AddComponent<HorizontalLayoutGroup>();
            tiles.spacing = 6;
            tiles.padding = new RectOffset(10, 0, 4, 4);
            tiles.childAlignment = TextAnchor.MiddleLeft;
            tiles.childControlWidth = tiles.childControlHeight = true;
            tiles.childForceExpandWidth = false;
            tiles.childForceExpandHeight = true;
            for (int i = 0; i < (times > 0 ? times : pay.Count); i++)
            {
                var tile = MakeImage(holder.transform, $"Tile {i + 1}", Look.ReelFace);
                tile.sprite = Rounded;
                tile.type = Image.Type.Sliced;
                tile.pixelsPerUnitMultiplier = 3;
                tile.raycastTarget = false;
                var tileLayout = tile.gameObject.AddComponent<LayoutElement>();
                tileLayout.preferredWidth = 64;
                tileLayout.flexibleWidth = 0;
                new SymbolView(tile.transform, "Symbol").Show(look);
            }
        }

        /// <summary>Sizes a cell by its share of the row alone, never by its contents, so the columns line up with their stripes.</summary>
        static void Share(GameObject cell, float share)
        {
            if (!cell.TryGetComponent(out LayoutElement layout)) layout = cell.AddComponent<LayoutElement>();
            layout.minWidth = 0;
            layout.preferredWidth = 0;
            layout.flexibleWidth = share;
        }
    }
}
