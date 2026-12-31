using System;
using System.Collections.Generic;
using Starflare.Regulars;
using Starflare.State;
using Starflare.Ui;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static Starflare.Ui.UiKit;

namespace Starflare.Darts
{
    /// <summary>
    /// The board at Kasia's Tap (darts spec; Mike, 2026-12-31): 301 or Cricket on your own for
    /// nothing, and now and then a regular who comes over between games and names a stake. Each
    /// dart is one touch: hold anywhere and drag to aim, your hand swaying and a ring pulsing for
    /// how hard you'd throw, and let go to throw (<see cref="SteadyHand"/>). The board comes
    /// closer while you aim. Every finished game is a settled round, reported to the player state
    /// with the story minutes played. You can get up any time; a bet you walk out on is lost.
    ///
    /// It never reads story state or saves: the venue hands it who's in tonight
    /// (<see cref="DartsNight"/>), their faces and the bar behind it.
    /// </summary>
    public sealed class DartsTable : MonoBehaviour
    {
        /// <summary>Between games; your dart to throw; one in your hand; one in the air; the turn's over and the darts are coming out; a regular's lining up.</summary>
        public enum Step { Between, Ready, Aiming, Flying, Pulling, Theirs }

        /// <summary>How long a dart's in the air, a finished turn stays up, and a regular takes over each dart, seconds.</summary>
        const float FlightSeconds = 0.2f, PullSeconds = 1.3f, TheirFirst = 1.0f, TheirNext = 0.55f;

        /// <summary>A tap while a regular's up hurries them along by this much.</summary>
        const float Hurry = 4;

        /// <summary>How much closer the board comes while you aim, and how quickly.</summary>
        const float Zoom = 1.7f, ZoomSeconds = 0.25f;

        /// <summary>How far the aim moves for the finger: less than one to one, for a fine hand.</summary>
        const float DragShare = 0.7f;

        /// <summary>How long a dart's name stays over the board.</summary>
        const float CallSeconds = 1.1f;

        const float FootHeight = 330, ButtonHeight = 130, SideWidth = 780;

        public event Action<BreakPoint> BreakPointReached;

        /// <summary>This sitting so far; still readable at the break point after you get up.</summary>
        public int SittingNet => _state == null ? 0 : _state.BankrollNow - _sittingStartBankroll;

        public int GamesPlayed { get; private set; }
        public Step Now { get; private set; }

        /// <summary>The game being played, or the last one finished.</summary>
        public DartsGame Game { get; private set; }

        /// <summary>A regular over by you between games, waiting on your answer.</summary>
        public Offer<DartsPlayer> Offer { get; private set; }

        /// <summary>Where you're aiming on the board, before your hand sways; it stays from dart to dart.</summary>
        public Spot Aim { get; private set; }

        public DartsRules Rules { get; private set; }

        /// <summary>The bar behind the board, for the venue to bring to life.</summary>
        public Image Backdrop { get; private set; }

        PlayerState _state;
        Sitting _sitting;
        DartsNight _night;
        IReadOnlyDictionary<string, Sprite> _faces;
        int _sittingStartBankroll;

        SteadyHand _hand;
        float _held, _wait, _air, _callLeft;
        float _speed = 1;
        Spot _landing;
        DartView _inAir;
        Tween _zoom = new Tween(1);
        string _message = "", _said;
        DartsPlayer _speaker;
        readonly List<DartView> _darts = new List<DartView>();

        /// <summary>Where each of them landed.</summary>
        readonly List<Spot> _stuck = new List<Spot>();

        GameObject _root;
        RectTransform _column, _body, _side, _stage, _window, _boardRoot, _callPill, _foot, _buttons;
        GameHeader _header;
        ScoreView _scores;
        BoardView _board;
        AimRing _ring;
        HoldPad _pad;
        TalkPanel _talk;
        TMP_Text _turnText, _messageText, _callText, _hintText;
        Button _play301, _playCricket, _waveOff;

        // ---- Setting up ----

        /// <summary>Hangs the board over the venue's plate. It stays hidden until you step up.</summary>
        public void Init(DartsRules rules, Sprite plate, float plateFocus)
        {
            Rules = rules ?? throw new ArgumentNullException(nameof(rules));
            BuildUi(plate, plateFocus);
            _root.SetActive(false);
        }

        /// <summary>Steps you up to the board, with tonight's players and their faces by <see cref="DartsPlayer.Face"/>.</summary>
        public void SitDown(PlayerState state, ClockPace pace, DartsNight night, IReadOnlyDictionary<string, Sprite> faces = null)
        {
            _state = state ?? throw new ArgumentNullException(nameof(state));
            _night = night ?? throw new ArgumentNullException(nameof(night));
            _faces = faces;
            _sitting = new Sitting(pace);
            _sittingStartBankroll = state.BankrollNow;
            GamesPlayed = 0;
            Game = null;
            Offer = null;
            Aim = new Spot(0, 0);
            Hush();
            PullDarts();
            _scores.Clear();
            Call("");
            _zoom.Set(1);
            _message = "Pick a game. The board's free.";
            Now = Step.Between;
            _root.SetActive(true);
            Refresh();
        }

        // ---- The clock ----

        void Update()
        {
            if (_state == null || !_root.activeSelf) return;
            Tick(Mathf.Min(Time.unscaledDeltaTime, Sitting.MaxFrameSeconds));
        }

        /// <summary>Moves the board on by this many seconds: once a frame, or by a test.</summary>
        public void Tick(float seconds)
        {
            _sitting.Play(seconds);
            _zoom.Step(seconds);
            if (_callLeft > 0 && (_callLeft -= seconds) <= 0) Call("");
            switch (Now)
            {
                case Step.Aiming:
                    _held += seconds;
                    break;
                case Step.Flying:
                    _air += seconds * _speed;
                    if (_air >= FlightSeconds) Land();
                    break;
                case Step.Pulling:
                    if ((_wait -= seconds * _speed) <= 0) TurnDone();
                    break;
                case Step.Theirs:
                    if ((_wait -= seconds * _speed) <= 0) Fly(Game.Opponent.Throw(Game, _night.Rng));
                    break;
            }
            Draw();
            ShowMeters();
        }

        // ---- Games ----

        /// <summary>A game on your own: free, and nothing on it.</summary>
        void PlayAlone(bool cricket)
        {
            if (Now != Step.Between || Offer != null) return;
            Hush();
            Begin(cricket ? new CricketGame() : (DartsGame)new Game301());
            _message = cricket ? "Close 20 to 15 and the bull. Three hits each." : "Down to nothing, and finish on a double.";
            Refresh();
        }

        /// <summary>Their stake, your game (Mike, 2026-12-31: challenges, like the Lanes).</summary>
        void Take(bool cricket)
        {
            if (Now != Step.Between || Offer == null) return;
            var (them, stake) = (Offer.Regular, Offer.Stake);
            Offer = null;
            Begin(cricket ? new CricketGame(them, stake, Rules.MaxRounds) : (DartsGame)new Game301(them, stake, Rules.MaxRounds));
            Say(them, DartsTalk.Taken(GamesPlayed));
            _message = $"{them.Name} for {Money(stake)}. Leave early and it's lost.";
            Refresh();
        }

        void WaveOff()
        {
            if (Now != Step.Between || Offer == null) return;
            var them = Offer.Regular;
            Offer = null;
            Say(them, DartsTalk.WavedOff(GamesPlayed));
            _message = "Pick a game. The board's free.";
            Refresh();
        }

        void Begin(DartsGame game)
        {
            Game = game;
            PullDarts();
            NextUp();
        }

        void NextUp()
        {
            _speed = 1;
            Now = Game.YourTurn ? Step.Ready : Step.Theirs;
            _wait = TheirFirst;
        }

        /// <summary>The turn's been looked at: the darts come out for the next player, or the game's done.</summary>
        void TurnDone()
        {
            PullDarts();
            if (Game.IsComplete)
            {
                Now = Step.Between;
                Offer = _night.Challenges.AfterGame(_night.Present, _state.BankrollNow);
                if (Offer != null) Say(Offer.Regular, DartsTalk.Ask(Offer.Stake, GamesPlayed));
            }
            else
            {
                Game.NextTurn();
                if (!Game.YourTurn) _said = null;
                NextUp();
                _message = Hint();
            }
            Refresh();
        }

        /// <summary>
        /// The game settles as its last dart lands, not when the darts come out, so what's won or
        /// lost is saved before anything else is shown.
        /// </summary>
        void Settle()
        {
            _state.ApplyRoundResult(Game.Settle(), _sitting.TakeMinutes());
            GamesPlayed++;
            int darts = Game.Thrown(DartsGame.You);
            if (Game.Opponent == null)
            {
                _message = Game is Game301 ? $"Out in {darts} darts." : $"All closed in {darts} darts.";
                return;
            }
            var them = Game.Opponent;
            var result = Game.Result;
            _night.Challenges.Settled(them, result);
            _message = result == Outcome.Won ? $"You win. {them.Name} pays {Money(Game.Stake)}."
                : result == Outcome.Lost ? $"{them.Name} wins. You pay {Money(Game.Stake)}." : "Dead level. Nobody pays.";
            Say(them, DartsTalk.Settled(result, _night.Challenges.IsDone(them), GamesPlayed));
        }

        /// <summary>What's worth knowing as you step up: the double that finishes it.</summary>
        string Hint()
        {
            if (!Game.YourTurn || !(Game is Game301 down)) return "";
            int left = down.Left(DartsGame.You);
            return DartsSense.Finish(left) is Bed finish ? $"{left} left. {finish.Name} finishes it." : "";
        }

        // ---- A dart ----

        /// <summary>A finger down anywhere: the dart comes up, and the board closer. While a regular's up it hurries them.</summary>
        public void PickUp()
        {
            if (Now == Step.Theirs || Now == Step.Pulling || (Now == Step.Flying && !Game.YourTurn)) _speed = Hurry;
            if (Now != Step.Ready) return;
            _hand = new SteadyHand(Rules, _night.Rng);
            _held = 0;
            Call("");
            Now = Step.Aiming;
            ZoomTo(Zoom);
            Refresh();
        }

        /// <summary>The finger's moved this far, in canvas units: the aim goes with it, as far as the board's edge.</summary>
        public void MoveAim(Vector2 by)
        {
            if (Now != Step.Aiming) return;
            float mm = DragShare / _board.Scale;
            double x = Aim.X + by.x * mm, y = Aim.Y + by.y * mm;
            double far = Math.Sqrt(x * x + y * y) / DartBoard.Edge;
            Aim = far > 1 ? new Spot(x / far, y / far) : new Spot(x, y);
        }

        /// <summary>Points straight at a spot: for tests.</summary>
        public void PointAt(Spot spot) => Aim = spot;

        /// <summary>The finger's up: the dart goes where the hand is, as hard as the ring says. Too short a touch and it stays in your hand.</summary>
        public void LetGo()
        {
            if (Now != Step.Aiming) return;
            if (_held < Rules.ShortestHold)
            {
                PutDown();
                return;
            }
            var spot = _hand.Land(Aim, _held);
            ZoomTo(1);
            Fly(spot);
        }

        /// <summary>The dart comes down unthrown: too short a touch, or the app's gone to the back.</summary>
        void PutDown()
        {
            if (Now != Step.Aiming) return;
            _pad.Drop();
            Now = Step.Ready;
            ZoomTo(1);
            Refresh();
        }

        void OnApplicationFocus(bool focused)
        {
            if (!focused) PutDown();
        }

        void OnApplicationPause(bool paused)
        {
            if (paused) PutDown();
        }

        void Fly(Spot to)
        {
            _landing = to;
            _air = 0;
            _inAir = DartView.Make(_boardRoot, Game.YourTurn);
            _ring.transform.SetAsLastSibling();
            Now = Step.Flying;
            Refresh();
        }

        void Land()
        {
            _inAir.rectTransform.localScale = Vector3.one;
            _darts.Add(_inAir);
            _stuck.Add(_landing);
            _inAir = null;
            var bed = DartBoard.At(_landing);
            var call = Game.Throw(bed);
            _board.Lit = bed.IsMiss ? (Bed?)null : bed;
            Call(call == DartsCall.Bust ? "Bust" : bed.Name);
            if (Game.IsComplete) Settle();
            else if (call == DartsCall.Bust) _message = $"Bust. Back to {((Game301)Game).Left(Game.Up)}.";
            else if (!Game.TurnOver) _message = Hint();
            else _message = "";
            if (Game.TurnOver)
            {
                Now = Step.Pulling;
                _wait = PullSeconds;
            }
            else
            {
                Now = Game.YourTurn ? Step.Ready : Step.Theirs;
                _wait = TheirNext;
            }
            Refresh();
        }

        void PullDarts()
        {
            foreach (var dart in _darts) Destroy(dart.gameObject);
            _darts.Clear();
            _stuck.Clear();
            if (_inAir != null) Destroy(_inAir.gameObject);
            _inAir = null;
            _board.Lit = null;
        }

        void ZoomTo(float zoom)
        {
            if (ReducedMotion.Asked()) _zoom.Set(zoom);
            else _zoom.To(zoom, ZoomSeconds);
        }

        // ---- Getting up ----

        /// <summary>Any time. A bet you've thrown at is lost if you leave it, as at the Lanes.</summary>
        void GetUp()
        {
            if (_state == null) return;
            if (Game != null && !Game.IsComplete)
            {
                int net = Game.WalkOut();
                if (net != 0)
                {
                    _state.ApplyRoundResult(net, _sitting.TakeMinutes());
                    _night.Challenges.Settled(Game.Opponent, Outcome.Lost);
                }
            }
            _state.PassTime(_sitting.TakeMinutes());
            _pad.Drop();
            Game = null;
            Offer = null;
            Now = Step.Between;
            PullDarts();
            _root.SetActive(false);
            BreakPointReached?.Invoke(BreakPoint.GotUpFromTable);
        }

        // ---- Display ----

        void Say(DartsPlayer who, string line)
        {
            _speaker = who;
            _said = line;
        }

        void Hush()
        {
            _speaker = null;
            _said = null;
        }

        void Call(string what)
        {
            _callText.text = what;
            _callLeft = what.Length > 0 ? CallSeconds : 0;
            _callPill.gameObject.SetActive(what.Length > 0);
            _callPill.sizeDelta = new Vector2(_callText.GetPreferredValues(what).x + 70, 92);
        }

        void Refresh()
        {
            if (_state == null) return;
            if (Game != null) _scores.Show(Game);
            _turnText.text = TurnLine();
            _messageText.text = _message;

            bool between = Now == Step.Between;
            _buttons.gameObject.SetActive(between);
            _waveOff.gameObject.SetActive(Offer != null);
            string stake = Offer != null ? $" for {Money(Offer.Stake)}" : "";
            Label(_play301, "301" + stake);
            Label(_playCricket, "Cricket" + stake);

            bool theirs = !between && Game != null && !Game.YourTurn && !Game.IsComplete;
            // Their answer to your yes stays up through your first turn's start; after that it's only their turn.
            if (theirs) ShowTalk(Game.Opponent, $"{Game.Opponent.Name}'s Turn", null);
            else if (_speaker != null && !string.IsNullOrEmpty(_said) && (between || Now == Step.Pulling || (Now == Step.Ready && !Game.Started)))
                ShowTalk(_speaker, _speaker.Name, _said);
            else _talk.Hide();

            bool yours = Now == Step.Ready || Now == Step.Aiming;
            _hintText.gameObject.SetActive(yours && !_talk.gameObject.activeSelf);
            if (yours) _hintText.text = Now == Step.Aiming ? "Let go as the ring turns gold." : "Hold anywhere and drag to aim.";
            ShowMeters();
            Draw();
        }

        void ShowTalk(DartsPlayer who, string title, string line)
        {
            Sprite face = null;
            if (_faces != null && !string.IsNullOrEmpty(who.Face)) _faces.TryGetValue(who.Face, out face);
            _talk.Show(who.Name, face, title, line);
        }

        /// <summary>The turn's darts as they're chalked, and what they come to: "T20   5   –      65".</summary>
        string TurnLine()
        {
            if (Game == null || Now == Step.Between) return "";
            var line = new System.Text.StringBuilder();
            int total = 0;
            foreach (var bed in Game.Turn)
            {
                line.Append(line.Length > 0 ? "    " : "").Append(bed.Short);
                total += bed.Score;
            }
            for (int i = Game.Turn.Count; i < DartsGame.DartsATurn; i++) line.Append(line.Length > 0 ? "    " : "").Append("·");
            if (Game is Game301 && Game.Turn.Count > 0) line.Append($"    =  {total}");
            return line.ToString();
        }

        static void Label(Button button, string text) => button.GetComponentInChildren<TMP_Text>().text = text;

        void ShowMeters() => _header.Show(_state.BankrollNow, _state.Debts, _state.Clock, _sitting.ClockStopped ? " (late)" : "");

        /// <summary>
        /// Places the board and what's on it for this frame. Zoomed in, the board slides so your
        /// aim stays where it would be on the whole board: the ring never leaves the screen.
        /// </summary>
        void Draw()
        {
            float zoom = _zoom.Value;
            _boardRoot.localScale = new Vector3(zoom, zoom, 1);
            PlaceBoard();
            float scale = _board.Scale;
            for (int i = 0; i < _darts.Count; i++) _darts[i].Place(_board.At(_stuck[i]), scale);

            bool aiming = Now == Step.Aiming;
            if (_ring.gameObject.activeSelf != aiming) _ring.gameObject.SetActive(aiming);
            if (aiming)
            {
                _ring.rectTransform.anchoredPosition = _board.At(Aim + _hand.Sway(_held));
                // The ring keeps its size on the screen as the board comes closer.
                _ring.rectTransform.localScale = new Vector3(1 / zoom, 1 / zoom, 1);
                _ring.Power = (float)_hand.Power(_held);
            }
            if (_inAir != null)
            {
                float t = Mathf.Clamp01(_air / FlightSeconds);
                // From the hand, below and nearer, to the board.
                _inAir.Place(_board.At(_landing) + new Vector2(0, -90 * (1 - t) * scale), scale);
                float near = Mathf.Lerp(2.6f, 1, t);
                _inAir.rectTransform.localScale = new Vector3(near, near, 1);
            }
        }

        // ---- UI construction ----

        void BuildUi(Sprite plate, float focus)
        {
            var canvas = MakeCanvas(transform, "Darts Canvas", 0);
            _root = canvas.gameObject;

            var backdrop = MakeImage(canvas.transform, "Backdrop", Color.black);
            Stretch(backdrop.rectTransform);
            backdrop.raycastTarget = false;
            Backdrop = MakeImage(backdrop.transform, "Plate", Color.white);
            Backdrop.raycastTarget = false;
            Backdrop.gameObject.AddComponent<CoverFit>().Show(Backdrop, plate, focus);
            var shade = MakeImage(canvas.transform, "Shade", new Color(0, 0, 0, 0.66f));
            shade.raycastTarget = false;
            Stretch(shade.rectTransform);

            // Under everything you can press, over the whole screen.
            var pad = MakeImage(canvas.transform, "Hold Pad", Color.clear);
            Stretch(pad.rectTransform);
            _pad = pad.gameObject.AddComponent<HoldPad>();
            _pad.Held = PickUp;
            _pad.Moved = MoveAim;
            _pad.LetGo = LetGo;

            // The board's own window, the size of the stage: close up it never runs behind the words.
            _window = (RectTransform)new GameObject("Board Window", typeof(RectTransform), typeof(RectMask2D)).transform;
            _window.SetParent(canvas.transform, false);
            _window.anchorMin = _window.anchorMax = new Vector2(0.5f, 0.5f);
            _window.GetComponent<RectMask2D>().softness = new Vector2Int(24, 24);

            var safe = new GameObject("Safe Area", typeof(RectTransform), typeof(SafeAreaFitter));
            safe.transform.SetParent(canvas.transform, false);
            Stretch((RectTransform)safe.transform);
            _column = AddVertical(safe, 14, new RectOffset(28, 28, 24, 24));

            _header = GameHeader.Make(_column, GetUp);
            _scores = ScoreView.Make(_column);

            _body = MakeRow(_column, "Body");
            _body.GetComponent<LayoutElement>().flexibleHeight = 1;
            var bodyGroup = _body.GetComponent<HorizontalLayoutGroup>();
            bodyGroup.spacing = 28;
            bodyGroup.childForceExpandWidth = false;
            bodyGroup.childForceExpandHeight = true;
            _stage = (RectTransform)new GameObject("Stage", typeof(RectTransform), typeof(LayoutElement)).transform;
            _stage.SetParent(_body, false);
            var stage = _stage.GetComponent<LayoutElement>();
            stage.flexibleWidth = 1;
            stage.minWidth = stage.preferredWidth = 0;

            var side = new GameObject("Side", typeof(RectTransform), typeof(LayoutElement));
            side.transform.SetParent(_body, false);
            _side = AddVertical(side, 14, new RectOffset());
            var sideSize = side.GetComponent<LayoutElement>();
            sideSize.preferredWidth = sideSize.minWidth = SideWidth;
            sideSize.flexibleWidth = 0;

            _boardRoot = (RectTransform)new GameObject("Board Root", typeof(RectTransform)).transform;
            _boardRoot.SetParent(_window, false);
            _boardRoot.anchorMin = _boardRoot.anchorMax = new Vector2(0.5f, 0.5f);
            _board = BoardView.Make(_boardRoot);
            Stretch(_board.rectTransform);
            _ring = AimRing.Make(_boardRoot);

            var pill = MakePanel(_stage, "Call Pill", new Color(Panel.r, Panel.g, Panel.b, 0.95f));
            pill.raycastTarget = false;
            _callPill = pill.rectTransform;
            _callPill.anchorMin = _callPill.anchorMax = new Vector2(0.5f, 0);
            _callPill.pivot = new Vector2(0.5f, 0);
            _callPill.anchoredPosition = new Vector2(0, 12);
            _callText = MakeText(_callPill, "", 60, TextAnchor.MiddleCenter, 0);
            _callText.name = "Call";
            _callText.fontStyle = FontStyles.Bold;
            _callText.color = Gold;
            NoWrap(_callText);
            Stretch(_callText.rectTransform);
            Call("");

            _turnText = MakeText(_column, "", 52, TextAnchor.MiddleCenter, 68);
            _turnText.name = "Turn";
            _turnText.fontStyle = FontStyles.Bold;
            NoWrap(_turnText);
            Shadowed(_turnText);
            _messageText = MakeText(_column, "", 36, TextAnchor.MiddleCenter, 50);
            _messageText.name = "Message";
            _messageText.color = Gold;
            Shadowed(_messageText);

            BuildFoot();
            OnTurn(canvas, Layout);
        }

        /// <summary>The foot: whoever's talking, and the games between games. It keeps its height, so the board never jumps.</summary>
        void BuildFoot()
        {
            var foot = new GameObject("Foot", typeof(RectTransform), typeof(LayoutElement));
            foot.transform.SetParent(_column, false);
            _foot = AddVertical(foot, 14, new RectOffset());
            _foot.GetComponent<VerticalLayoutGroup>().childAlignment = TextAnchor.LowerCenter;
            var size = foot.GetComponent<LayoutElement>();
            size.minHeight = size.preferredHeight = FootHeight;
            size.flexibleHeight = 0;

            _talk = TalkPanel.Make(_foot);
            _hintText = MakeText(_foot, "", 38, TextAnchor.MiddleCenter, 180);
            _hintText.name = "Hint";
            Shadowed(_hintText);

            _buttons = MakeRow(_foot, "Buttons");
            // The games at the edges, where thumbs rest; waving them off in the middle.
            _play301 = MakeGameButton("301", () => { if (Offer != null) Take(false); else PlayAlone(false); });
            _waveOff = MakeGameButton("Wave off", WaveOff);
            _playCricket = MakeGameButton("Cricket", () => { if (Offer != null) Take(true); else PlayAlone(true); });
        }

        Button MakeGameButton(string label, UnityEngine.Events.UnityAction onClick)
        {
            var button = GlassBar.Button(_buttons, label, label, null, 0, onClick, out var text, out _);
            text.fontSize = 40;
            text.fontStyle = FontStyles.Bold;
            text.enableAutoSizing = true;
            text.fontSizeMin = 24;
            text.fontSizeMax = 40;
            var size = button.GetComponent<LayoutElement>();
            size.preferredHeight = size.minHeight = ButtonHeight;
            return button;
        }

        /// <summary>
        /// Portrait stacks the scores, the board, the turn and the foot. Landscape gives the board
        /// the screen's height at the left and stands the rest beside it.
        /// </summary>
        public void Layout(bool landscape)
        {
            _side.gameObject.SetActive(landscape);
            if (landscape)
            {
                Arrange(_column, _body);
                Arrange(_side, _header, _scores, _turnText, _messageText, _foot);
                _column.GetComponent<VerticalLayoutGroup>().padding = new RectOffset(28, 28, 20, 20);
                _messageText.GetComponent<LayoutElement>().preferredHeight = 100;
                _foot.GetComponent<LayoutElement>().flexibleHeight = 1;
            }
            else
            {
                Arrange(_column, _header, _scores, _body, _turnText, _messageText, _foot);
                _column.GetComponent<VerticalLayoutGroup>().padding = new RectOffset(28, 28, 24, 24);
                _messageText.GetComponent<LayoutElement>().preferredHeight = 50;
                _foot.GetComponent<LayoutElement>().flexibleHeight = 0;
            }
            LayoutRebuilder.ForceRebuildLayoutImmediate(_column);
            PlaceBoard();
            if (_state != null) Refresh();
        }

        void LateUpdate()
        {
            if (_root != null && _root.activeSelf) PlaceBoard();
        }

        /// <summary>The board fills the stage the layout leaves it, wherever that's settled.</summary>
        void PlaceBoard()
        {
            var r = _stage.rect;
            float size = Mathf.Max(100, Mathf.Min(r.width, r.height));
            var canvas = (RectTransform)_window.parent;
            _window.anchoredPosition = (Vector2)canvas.InverseTransformPoint(_stage.TransformPoint(r.center)) - canvas.rect.center;
            if (_window.sizeDelta != r.size) _window.sizeDelta = r.size;
            // The zoom's slide is kept: only the hanging point follows the layout.
            var slide = _board.At(Aim) * (1 - _zoom.Value);
            if (_boardRoot.sizeDelta != new Vector2(size, size)) _boardRoot.sizeDelta = new Vector2(size, size);
            _boardRoot.anchoredPosition = slide;
        }
    }
}
