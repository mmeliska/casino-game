using System;
using System.Collections.Generic;
using System.Linq;
using Starflare.Regulars;
using Starflare.State;
using Starflare.Ui;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static Starflare.Ui.UiKit;

namespace Starflare.Bowling
{
    /// <summary>
    /// A lane at Millstone Lanes (bowling spec): open bowling for the lane fee, a regular's
    /// challenge between games when one comes over, or a sub night's three games for a short
    /// team. Each throw is four steps: drag the ball to a board, then stop the aim, hook and speed
    /// sweeps with a tap; the lane, the ball and the pins do the rest, and the trace shows what
    /// the ball did. Every finished game is a settled round, reported to the player state with the
    /// story minutes played. You can get up any time, a game walked out on settling as
    /// <see cref="BowlingGame.WalkOut"/> says; that's the break point.
    ///
    /// It never reads story state, counts heat or saves: the venue hands it tonight's oil, your
    /// ball and shoes, who's on the lanes and a sub night's match (<see cref="LaneSetup"/>), and
    /// turns what it reports at the break point into story. A teacher can coach over it
    /// (<see cref="ICoachable"/>, by the ids in <see cref="BowlingControls"/>) with a
    /// <see cref="PracticeFrame"/> that counts for nothing.
    /// </summary>
    public sealed class BowlingLane : MonoBehaviour, ICoachable
    {
        /// <summary>Where the throw is: lining up, a sweep running, the ball out, or between balls and games.</summary>
        /// <summary>
        /// Where the lane is. Standing, the aim's arrow is already swinging: the throw is three taps
        /// anywhere, aim, hook, speed (Mike, 2026-11-24), and you can drag the ball before the first.
        /// </summary>
        public enum Step { Between, Stand, Hook, Speed, Rolling, Pins, Others, Over }

        /// <summary>Two taps on the lane this close together skip ahead.</summary>
        const float DoubleTap = 0.45f;

        /// <summary>How long the struck pins stay on screen after they settle, seconds.</summary>
        const float PinsLinger = 0.6f;

        /// <summary>A regular's up: his face and "Leon's Turn" this long before his ball goes, seconds (quicker on a sub night).</summary>
        const float TurnBeat = 0.7f, LeagueTurnBeat = 0.3f;

        /// <summary>The meters' block and the between-turns block are the same height, so the lane holds still.</summary>
        const float ThrowAreaHeight = 380;

        /// <summary>Portrait's hook and speed rows (and the aim's unseen one): tall, so the lane sits higher (Mike, 2026-12-07; they were 92).</summary>
        const float PortraitMeterHeight = 112;

        /// <summary>Landscape: the header's width in the top-right corner, as at blackjack, and the gap round the floating parts.</summary>
        const float LandscapeHeaderWidth = 760, Gap = 20;

        /// <summary>
        /// Landscape's glass bar: one row of parts, each a thumb tall, its title line along the
        /// top over its meter (phase 7b; the hook flat, the bar as low as a thumb allows, Mike,
        /// 2026-12-07), and its padding above and below.
        /// </summary>
        const float BarPad = 10, PartHeight = GlassBar.ButtonHeight, BarHeight = BarPad + PartHeight + BarPad;

        /// <summary>
        /// The stand's nudge arrows: small beside the board, and lower than the bar's other parts
        /// (Mike, 2026-12-07; they were a full thumb, 120, tall).
        /// </summary>
        const float NudgeWidth = 160, NudgeHeight = 48, PortraitNudgeHeight = 80;

        /// <summary>
        /// Landscape: the bar sits this far off the safe area's foot, and the foul line this far
        /// above the bar, so the ball waits in plain sight over it (Mike, 2026-12-07; the bar was
        /// 16 up and the foul line on its edge, the ball half behind it).
        /// </summary>
        const float BarFloor = 4, FoulAboveBar = 80;

        /// <summary>Landscape's advice button, when there is one, under the trace at the right.</summary>
        const float AdviceWidth = 300;

        /// <summary>The button that switches your ball: its picture over its name.</summary>
        const float BallButtonWidth = 156, BallButtonHeight = 176;

        /// <summary>The thin rules between the throw's parts in landscape's bar.</summary>
        readonly List<Transform> _barRules = new List<Transform>();

        /// <summary>The landscape bar's top edge, up from the safe area's foot: the lane's frame starts there.</summary>
        float _barTop;


        public event Action<BreakPoint> BreakPointReached;
        public event Action<string> ActionTaken;

        /// <summary>
        /// The advice button (<see cref="LaneSetup.Advice"/>) was pressed as you stepped up. The
        /// venue answers with its teacher's lines over the lane, every control held but Leave.
        /// </summary>
        public event Action AdviceAsked;

        public BowlingRules Rules => _rules;

        /// <summary>This sitting so far; still readable at the break point after you get up.</summary>
        public int SittingNet => _state == null ? 0 : _state.BankrollNow - _sittingStartBankroll;

        /// <summary>Games finished this sitting (open, challenge or league).</summary>
        public int GamesBowled { get; private set; }

        /// <summary>Your best game this sitting.</summary>
        public int BestGame { get; private set; }

        public int ChallengesWon { get; private set; }
        public int ChallengesLost { get; private set; }

        /// <summary>The regular whose challenge you got up from mid-game, if you did, and the stake it cost you.</summary>
        public Bowler WalkedOutOn { get; private set; }
        public int WalkedOutStake { get; private set; }

        /// <summary>A sub night: games your team took.</summary>
        public int GamesWon => _match?.GamesWon ?? 0;

        /// <summary>A sub night: all three games bowled.</summary>
        public bool FinishedNight => _match != null && _match.FinishedNight;

        public bool TeamWonNight => _match != null && _match.TeamWonNight;

        /// <summary>A coached frame is being bowled: none of it counts.</summary>
        public bool Practicing => _practice != null;

        public Step Now => _step;

        /// <summary>The game being bowled, or the last one finished.</summary>
        public BowlingGame Game => _game;

        /// <summary>A regular at your lane between games, waiting on your answer.</summary>
        public Offer<Bowler> Offer => _offer;

        /// <summary>The board the ball sits on, your own count.</summary>
        public int StandBoard => _ball.Board;

        /// <summary>The ball you're bowling with this sitting: the house ball in a coached frame.</summary>
        public BowlingBall Ball => _practice != null || _setup == null ? BowlingBall.House : _inHand;

        /// <summary>The ball you last switched to this sitting, or null if you haven't.</summary>
        public BowlingBall Picked { get; private set; }

        BowlingBall _inHand = BowlingBall.House;

        /// <summary>The last ball rolled, by anyone.</summary>
        public Delivery LastDelivery => _delivery;

        BowlingRules _rules;
        Sprite _plate;
        LaneArt _art;

        /// <summary>Stand-in textures made for art that isn't in yet; destroyed with the lane.</summary>
        Texture2D[] _madeTextures = new Texture2D[0];

        PlayerState _state;
        Sitting _sitting;
        int _sittingStartBankroll;
        LaneSetup _setup;
        LaneState _lane;
        System.Random _rng;
        Challenges<Bowler> _challenges;

        /// <summary>Who's come over and how they've done against you: the venue's for tonight, if it handed any in.</summary>
        public Challenges<Bowler> Challenges => _challenges;

        LeagueMatch _match;
        BowlingGame _game;
        Offer<Bowler> _offer;
        // A challenge just settled: his word stays under the lane until you tap Continue.
        bool _settled;
        PracticeFrame _practice;
        int _practiceBall;
        bool _shoesPaid;
        Step _step = Step.Between;
        string _message = "", _lock;

        /// <summary>Who's talking under the lane, and what he said: a challenger's ask, answer or last word.</summary>
        Bowler _speaker;
        string _said;
        float _turnWait;
        double _aim, _hook, _speed;

        Delivery _delivery;

        /// <summary>How the ball in play is turned along its roll, for the drawn ball.</summary>
        BallSpin _spin;
        float _animTime, _playSpeed = 1, _lastLaneTap = -10;

        readonly Dictionary<string, RectTransform> _controls = new Dictionary<string, RectTransform>();
        readonly Dictionary<string, Button> _buttons = new Dictionary<string, Button>();

        GameObject _root;
        Image _plateImage;
        CoverFit _plateFit;
        RectTransform _frameNumbers, _messagePill, _talkArea;

        /// <summary>
        /// Where Juan's lines go when he talks over the lane: up top under the header, where the
        /// scores are, so the throw's controls stay clear (Mike, 2026-12-07).
        /// </summary>
        public RectTransform TalkArea => _talkArea;
        RectTransform _portraitColumn, _landscape, _landscapeTop, _headerCorner, _bar, _throwRow, _actionRow, _header, _laneArea, _laneFrame, _messageBar, _sheets, _controlsArea, _actions, _answers, _standRow;
        LaneView _laneView;
        DeckView _deckView;
        PathTrace _trace;
        Callout _callout;
        ApproachBall _ball;
        Image _ballPicture;
        TMP_Text _ballName;
        Meter _aimMeter, _hookMeter, _speedMeter;
        ScoreSheetView _yourSheet, _theirSheet;
        GameHeader _gameHeader;
        TalkPanel _talk;
        TMP_Text _messageText, _teamText, _standText, _standTitle, _bowlText, _adviceText;
        Button _standLeft, _standRight;

        // ---- Setting up ----

        /// <summary>
        /// Sets the lane up with its rules over the venue's plate, drawn with the venue's lane
        /// textures (any not in yet are stood in for). It stays hidden until you sit down.
        /// </summary>
        public void Init(BowlingRules rules, Sprite plate, LaneArt art = null)
        {
            _rules = rules ?? throw new ArgumentNullException(nameof(rules));
            _plate = plate;
            _art = LaneArt.Complete(art, out _madeTextures);
            BuildUi();
            _root.SetActive(false);
        }

        /// <summary>
        /// Sits you at the lane with this state, the clock moving at this pace, and what the venue
        /// hands over for tonight. A coached frame, if there is one, comes first; then a sub night's
        /// first game, or an open game.
        /// </summary>
        public void SitDown(PlayerState state, ClockPace pace, LaneSetup setup)
        {
            _state = state ?? throw new ArgumentNullException(nameof(state));
            if (pace == null) throw new ArgumentNullException(nameof(pace));
            _setup = setup ?? new LaneSetup();
            _sitting = new Sitting(pace);
            _sittingStartBankroll = _state.BankrollNow;
            GamesBowled = BestGame = ChallengesWon = ChallengesLost = WalkedOutStake = 0;
            WalkedOutOn = null;
            _lane = new LaneState(_setup.Oil ?? new LaneOil(LanePattern.House), _rules.Hand, _setup.Seed);
            _rng = new System.Random(unchecked(_setup.Seed * 7919 + 1));
            _challenges = _setup.Challenges ?? new Challenges<Bowler>(_rules, _setup.Seed);
            _match = _setup.Match;
            _practice = _setup.Practice;
            _practiceBall = 0;
            _shoesPaid = false;
            _offer = null;
            _settled = false;
            _speaker = null;
            _said = null;
            _game = null;
            _feeHeld = 0;
            _delivery = null;
            _trace.Path = null;
            _trace.Redraw();
            _callout.Clear();
            _laneView.Hand = _ball.Hand = _rules.Hand;
            EyeFt = _setup.EyeFt;
            Look = _setup.Look;
            _inHand = _setup.Ball;
            Picked = null;
            ShowBall(Ball);
            _root.SetActive(true);

            if (_practice != null) BeginPracticeBall();
            else FirstGame();
        }

        /// <summary>A sub night's first game, a friendly game if someone's asked for one, or an open game.</summary>
        void FirstGame()
        {
            if (_match != null) NextLeagueGame();
            else if (_setup.Friendly != null) StartChallenge(new Offer<Bowler>(_setup.Friendly, 0));
            else StartOpenGame();
        }

        /// <summary>
        /// How far behind the foul line the camera's eye is, in feet; the debug panel sets it on
        /// a lane you're sitting at, and the lanes redraw at once.
        /// </summary>
        public double EyeFt
        {
            get => _laneView.EyeFt;
            set
            {
                _laneView.EyeFt = value;
                PlaceFrameAndTrace();
                _laneView.Redraw();
                if (_ball.Showing) _ball.Layout();
            }
        }

        /// <summary>
        /// How the lanes are lit and coloured (phase 7d); the debug panel's "Lane look" rows set it
        /// on a lane you're sitting at, and the lanes redraw at once.
        /// </summary>
        public LaneLook Look
        {
            get => _laneView.Look;
            set => _laneView.Look = value;
        }

        /// <summary>The ball on the approach: the one you're bowling with.</summary>
        void ShowBall(BowlingBall ball)
        {
            _ball.Show(ball, _art.BallSprite(ball));
            var picture = _art.BallSprite(ball);
            _ballPicture.sprite = picture != null ? picture : Circle;
            _ballPicture.color = picture != null ? Color.white : BallLook.ColourOf(ball);
            _ballName.text = ball.Name.Replace(" ball", "");
        }

        /// <summary>Whether you've a ball to switch to, on your own throw; never in a coached frame.</summary>
        bool HasBalls => _setup != null && _setup.Balls.Count > 1 && !Practicing;

        /// <summary>The next ball in your bag, any throw till you stop the aim, spares included (Mike, 2026-12-18).</summary>
        void SwitchBall()
        {
            if (!HasBalls || _step != Step.Stand) return;
            int at = 0;
            for (int i = 0; i < _setup.Balls.Count; i++)
                if (_setup.Balls[i] == _inHand) at = i;
            Picked = _inHand = _setup.Balls[(at + 1) % _setup.Balls.Count];
            ShowBall(_inHand);
            Refresh();
        }

        /// <remarks>
        /// The aim has no part in the bar any more (Mike, 2026-12-07): the chevrons on the lane are
        /// the aim, and a tap anywhere stops them, so a scene pointing at it points at your ball,
        /// where they start.
        /// </remarks>
        public RectTransform Control(string id) =>
            id == BowlingControls.Aim ? Control(BowlingControls.Stand) : _controls.TryGetValue(id, out var rect) ? rect : null;

        public void Lock(string id)
        {
            _lock = id;
            Coaching.KeepAboveTeacher(Control(BowlingControls.GetUp), id != null);
            if (_state != null) Refresh();
        }

        /// <summary>A teacher can hold every control but Leave: you can walk out of a lesson any time.</summary>
        bool Allowed(string id) => _lock == null || _lock == id || id == BowlingControls.GetUp;

        void OnDestroy()
        {
            foreach (var texture in _madeTextures)
                if (texture != null) Destroy(texture);
        }

        void Update()
        {
            if (_root == null || !_root.activeSelf || _state == null) return;
            float dt = Mathf.Min(Time.unscaledDeltaTime, Sitting.MaxFrameSeconds);
            if (_lock == null && !Practicing) _sitting.Play(dt);
            if (_step == Step.Rolling) Roll(dt * _playSpeed);
            else if (_step == Step.Pins) Hit(dt * _playSpeed);
            else if (_step == Step.Others && (_turnWait -= dt) <= 0) BowlRegular();
            else if (_step == Step.Stand && _aimMeter.Running)
            {
                // The arrow swings with the sweep, every frame.
                _laneView.AimBoard = AimFrom(_aimMeter.Value);
                _laneView.RedrawAim();
            }
        }

        // ---- Games ----

        void StartOpenGame()
        {
            int cost = _rules.OpenGameCost(!_setup.OwnShoes, _shoesPaid);
            if (cost > _state.BankrollNow)
            {
                _game = null;
                _step = Step.Between;
                _message = "You can't cover the lane.";
                Refresh();
                return;
            }
            _callout.Clear();
            Hush();
            _game = BowlingGame.Open(cost);
            _feeHeld = cost;
            _message = cost > _rules.LaneFee ? $"{Money(_rules.LaneFee)} a game, {Money(_rules.ShoeRental)} for the shoes." : $"{Money(cost)} a game.";
            _lane.Rack();
            Continue();
        }

        void StartChallenge(Offer<Bowler> offer)
        {
            _callout.Clear();
            _game = BowlingGame.Challenge(offer.Regular, offer.Stake);
            _message = offer.Stake == 0 ? $"A friendly game with {offer.Regular.Name}. You're up first."
                : $"{offer.Regular.Name} for {Money(offer.Stake)}. You're up first.";
            _lane.Rack();
            Continue();
        }

        void NextLeagueGame()
        {
            _callout.Clear();
            Hush();
            _game = _match.Next();
            _message = $"Game {_match.Played.Count} of {_match.Games}. You lead off.";
            _lane.Rack();
            Continue();
        }

        /// <summary>After a ball or a new game: the next rack if it's due, and whose turn it is.</summary>
        void Continue()
        {
            if (_game.IsComplete)
            {
                EndGame();
                return;
            }
            if (_game.Up.Sheet.FreshRack && _lane.Deck.StandingCount < PinDeck.Pins) _lane.Rack();
            if (_game.YourTurn) BeginStand();
            else
            {
                // No button for his ball: his face and "Leon's Turn" come up, and after a beat he bowls.
                _step = Step.Others;
                _turnWait = _match != null ? LeagueTurnBeat : TurnBeat;
                Refresh();
            }
        }

        void EndGame()
        {
            int net = _game.Settle();
            _feeHeld = 0;
            if (_game.Kind == GameKind.Open && !_setup.OwnShoes) _shoesPaid = true;
            _state.ApplyRoundResult(net, _sitting.TakeMinutes());
            GamesBowled++;
            int score = _game.You.Score;
            BestGame = Math.Max(BestGame, score);
            _callout.Score(score, ScoreUnder());

            switch (_game.Kind)
            {
                case GameKind.Open:
                    _message = $"You bowled {score}.";
                    _offer = _challenges.AfterGame(_setup.Regulars, _state.BankrollNow);
                    if (_offer != null) Say(_offer.Regular, ChallengeTalk.Ask(_offer.Stake, GamesBowled));
                    _step = Step.Between;
                    break;
                case GameKind.Challenge:
                    var him = _game.Seats[1];
                    var result = _game.Result;
                    bool friendly = _game.Stake == 0;
                    // A friendly game is for nothing, so it's no challenge won or lost (Juan's standing counts those).
                    if (!friendly)
                    {
                        _challenges.Settled(him.Bowler, result);
                        if (result == Outcome.Won) ChallengesWon++;
                        else if (result == Outcome.Lost) ChallengesLost++;
                    }
                    _message = $"You {score}, {him.Name} {him.Sheet.Score}. " + (friendly ? "Just for fun."
                        : result == Outcome.Won ? $"He pays {Money(_game.Stake)}."
                        : result == Outcome.Lost ? $"You pay {Money(_game.Stake)}." : "A push.");
                    bool done = !friendly && _challenges.IsDone(him.Bowler);
                    if (done) _message += $" {him.Name}'s done for the night.";
                    Say(him.Bowler, friendly ? ChallengeTalk.FriendlySettled(result, GamesBowled)
                        : ChallengeTalk.Settled(result, done, SendTo(him.Bowler), GamesBowled));
                    _offer = _challenges.AfterGame(_setup.Regulars, _state.BankrollNow);
                    if (_offer != null) Say(_offer.Regular, ChallengeTalk.Ask(_offer.Stake, GamesBowled));
                    _settled = _offer == null;
                    _step = Step.Between;
                    break;
                default:
                    int ours = _game.TeamPins(BowlingGame.Yours), theirs = _game.TeamPins(BowlingGame.Theirs);
                    _message = $"{_match.YourTeam} {ours}, {_match.TheirTeam} {theirs}. " + (net > 0 ? $"+{Money(net)} from the pot." : net < 0 ? $"{Money(net)} to the pot." : "Even.");
                    _step = _match.FinishedNight ? Step.Over : Step.Between;
                    break;
            }
            Refresh();
        }

        /// <summary>Under your score in the big call: his, in a challenge; both teams' pins, a league game.</summary>
        string ScoreUnder()
        {
            if (_game.Kind == GameKind.Challenge) return $"{_game.Seats[1].Name} {_game.Seats[1].Sheet.Score}";
            if (_game.Kind == GameKind.League)
                return $"{_match.YourTeam} {_game.TeamPins(BowlingGame.Yours)}, {_match.TheirTeam} {_game.TeamPins(BowlingGame.Theirs)}";
            return null;
        }

        // ---- Your throw ----

        void BeginStand()
        {
            _step = Step.Stand;
            _aimMeter.Clear();
            _hookMeter.Clear();
            _speedMeter.Clear();
            if (Practicing) _ball.Place(_practice.Balls[_practiceBall].Stand);
            _aimMeter.Begin(_rules.AimSweep / (Throw.MaxAim - Throw.MinAim));
            Refresh();
        }

        /// <summary>Advice can be asked whenever you step up to throw in a game, before you've aimed.</summary>
        public bool CanTakeAdvice =>
            _setup?.Advice != null && _step == Step.Stand && !Practicing && _game != null && !_game.IsComplete && _game.YourTurn;

        void AskAdvice()
        {
            if (CanTakeAdvice) AdviceAsked?.Invoke();
        }

        /// <summary>
        /// Steps away from the lane mid-game (to go and ask Juan something): the screen goes, and
        /// nothing moves, sweeps or bills till you're back.
        /// </summary>
        public void StepAway()
        {
            if (_state != null) _root.SetActive(false);
        }

        /// <summary>Back at the lane, everything as you left it.</summary>
        public void StepBack()
        {
            if (_state == null) return;
            _root.SetActive(true);
            Refresh();
        }

        /// <summary>Whether the lane's screen is up: false while you've stepped away or got up.</summary>
        public bool Showing => _root != null && _root.activeSelf;


        void Nudge(int boards)
        {
            if (_step != Step.Stand) return;
            _ball.Place(Practicing ? _practice.Balls[_practiceBall].Stand : _ball.Board + boards);
            Refresh();
        }

        /// <summary>The first tap: stops the aim's arrow where it is and starts the hook.</summary>
        void AimTap()
        {
            if (_step != Step.Stand) return;
            double v = _aimMeter.Stop();
            _aim = Practicing ? _practice.Balls[_practiceBall].Aim : AimFrom(v);
            if (Practicing) _aimMeter.Set(MeterFromAim(_aim));
            _step = Step.Hook;
            // From straight in the middle, swinging first toward your usual hook (Mike, 2026-12-07;
            // it started at the far left).
            _hookMeter.Begin(_rules.HookSweep / (Throw.MaxHook - Throw.MinHook), 0.5, rising: _rules.Hand == Hand.Left);
            Refresh();
            ActionTaken?.Invoke(BowlingControls.Aim);
        }

        void HookTap()
        {
            if (_step != Step.Hook) return;
            double v = _hookMeter.Stop();
            _hook = Practicing ? _practice.Balls[_practiceBall].Hook : HookFrom(v);
            if (Practicing) _hookMeter.Set(MeterFromHook(_hook));
            _step = Step.Speed;
            _speedMeter.Begin(_rules.SpeedSweep / 100);
            Refresh();
        }

        void SpeedTap()
        {
            if (_step != Step.Speed) return;
            double v = _speedMeter.Stop();
            _speed = Practicing ? _practice.Balls[_practiceBall].Speed : Throw.MinSpeed + v * (Throw.MaxSpeed - Throw.MinSpeed);
            if (Practicing) _speedMeter.Set((_speed - Throw.MinSpeed) / (Throw.MaxSpeed - Throw.MinSpeed));
            var t = new Throw(_ball.Board, _aim, _hook, _speed);
            if (!Practicing) t = _rules.Apply(t, _rng);
            StartRoll(_lane.Bowl(t, Ball), 1);
        }

        /// <summary>The aim sweep's reading as a board, your count: 35 at the left end, 5 at the right.</summary>
        double AimFrom(double v) => Throw.MaxAim - v * (Throw.MaxAim - Throw.MinAim);

        double MeterFromAim(double board) => (Throw.MaxAim - board) / (Throw.MaxAim - Throw.MinAim);

        /// <summary>
        /// Where the hook's needle is, from the screen's side: left of the middle hooks left, right
        /// of it hooks right, the middle rolls straight (Mike, 2026-11-24). For a right-hander the
        /// left is the usual hook (a positive <see cref="Throw.Hook"/>); for a left-hander, the right.
        /// </summary>
        double ScreenSide(double v) => (v - 0.5) * 2;

        double HookFrom(double v) => (_rules.Hand == Hand.Right ? -ScreenSide(v) : ScreenSide(v)) * Throw.MaxHook;

        double MeterFromHook(double hook)
        {
            double side = hook / Throw.MaxHook * (_rules.Hand == Hand.Right ? -1 : 1);
            return side / 2 + 0.5;
        }

        string HookReading(double v)
        {
            double side = ScreenSide(v);
            if (Math.Abs(side) < BallSim.StraightBelow) return "Straight";
            return $"{(side < 0 ? "Left" : "Right")} {Math.Abs(side) * 100:0}";
        }

        // ---- The ball out ----

        void StartRoll(Delivery delivery, float playSpeed)
        {
            _delivery = delivery;
            _playSpeed = playSpeed;
            _animTime = 0;
            _laneView.AimBoard = null;
            _laneView.BallColour = BallLook.ColourOf(delivery.Path.Ball);
            _laneView.BallSurface = _art.SurfaceFor(delivery.Path.Ball);
            _spin = new BallSpin(delivery.Path);
            _deckView.BallColour = _laneView.BallColour;
            _deckView.BallSurface = _art.SurfaceFor(delivery.Path.Ball);
            _laneView.Deck = delivery.Before;
            _step = Step.Rolling;
            Refresh();
            Roll(0);
        }

        void Roll(float dt)
        {
            var path = _delivery.Path;
            _animTime += dt;
            if (_animTime >= path.End.Time)
            {
                ToPins();
                return;
            }
            _laneView.Ball = PositionAt(path, _animTime);
            _laneView.BallTurn = _spin.At(_animTime);
            _laneView.Redraw();
        }

        static Vec2 PositionAt(BallPath path, double time)
        {
            var s = path.Samples;
            int i = Math.Min(s.Count - 1, Math.Max(1, (int)(time / (BallSim.Step * BallSim.SampleEvery)) + 1));
            while (i < s.Count - 1 && s[i].Time < time) i++;
            var a = s[i - 1];
            var b = s[i];
            double t = b.Time > a.Time ? Math.Max(0, Math.Min(1, (time - a.Time) / (b.Time - a.Time))) : 1;
            return a.Position + (b.Position - a.Position) * t;
        }

        /// <summary>The ball reaches the deck: the view cuts to the close-up (a gutter ball has nothing to hit).</summary>
        void ToPins()
        {
            _laneView.Ball = null;
            _laneView.Redraw();
            if (_delivery.Path.Gutter || _delivery.Pins.Frames.Count == 0)
            {
                AfterBall();
                return;
            }
            _step = Step.Pins;
            _animTime = 0;
            _deckView.Before = _delivery.Before;
            _deckView.gameObject.SetActive(true);
            Hit(0);
        }

        void Hit(float dt)
        {
            _animTime += dt;
            var frames = _delivery.Pins.Frames;
            int i = 0;
            while (i < frames.Count - 1 && frames[i + 1].Time <= _animTime) i++;
            _deckView.Frame = frames[i];
            _deckView.BallTurn = _spin.At(_delivery.Path.End.Time + frames[i].Time);
            _deckView.Redraw();
            // The same moment on the lane itself, so the hit plays in the main view too (Mike, 2026-12-07).
            _laneView.Hit = frames[i];
            _laneView.Ball = frames[i].BallGone ? (Vec2?)null : frames[i].Ball;
            _laneView.BallTurn = _deckView.BallTurn;
            _laneView.Redraw();
            if (_animTime >= frames[frames.Count - 1].Time + PinsLinger) AfterBall();
        }

        /// <summary>Two taps on the lane: the ball's run skips to the pins, the pins to what's left.</summary>
        void LaneTap()
        {
            float now = Time.unscaledTime;
            bool second = now - _lastLaneTap <= DoubleTap;
            _lastLaneTap = second ? -10 : now;
            // Between games, a tap clears the score.
            if (_step == Step.Between || _step == Step.Over || _step == Step.Others) _callout.Skip();
            // Throwing, a tap anywhere is the next meter's tap.
            if (_step == Step.Stand) { Press(BowlingControls.Aim, AimTap); return; }
            if (_step == Step.Hook) { Press(BowlingControls.Hook, HookTap); return; }
            if (_step == Step.Speed) { Press(BowlingControls.Speed, SpeedTap); return; }
            // His turn: a tap sends his ball now, and isn't half of a skip.
            if (_step == Step.Others)
            {
                _lastLaneTap = -10;
                BowlRegular();
                return;
            }
            if (!second) return;
            if (_step == Step.Rolling) ToPins();
            else if (_step == Step.Pins) AfterBall();
        }

        void AfterBall()
        {
            if (_step != Step.Rolling && _step != Step.Pins) return;
            _deckView.gameObject.SetActive(false);
            _laneView.Ball = null;
            _laneView.Hit = null;
            _laneView.Deck = _lane.Deck;
            _laneView.Redraw();
            _trace.Path = _delivery.Path;
            _trace.Redraw();

            if (Practicing)
            {
                _message = Describe(_delivery, null);
                _practiceBall++;
                if (_practiceBall < _practice.Balls.Length)
                {
                    _lane.Rack();
                    BeginPracticeBall(keepMessage: true);
                }
                else EndPractice();
                return;
            }

            var seat = _game.Up;
            int frame = seat.Sheet.CurrentFrame;
            _message = Describe(_delivery, seat.IsYou ? null : seat.Name);
            if (!seat.IsYou && seat.Bowler == _speaker) _said = null;
            // The frame's done when the turn passes: its marks go up big, yours, and his in a
            // challenge (a league night's other seven would be a call every few seconds).
            if (_game.Record(_delivery.Count) && (seat.IsYou || _game.Kind == GameKind.Challenge))
                _callout.Frame(seat.IsYou ? null : seat.Name, seat.Sheet.FrameBoxes(frame), seat.Sheet.FrameMarks(frame));
            Continue();
        }

        // ---- The regulars ----

        void BowlRegular()
        {
            if (_step != Step.Others) return;
            var seat = _game.Up;
            if (seat.IsYou) return;
            StartRoll(seat.Bowler.BowlAt(_lane, _rng), _match != null ? 3 : 1.6f);
        }

        /// <summary>He says this, under his face.</summary>
        void Say(Bowler who, string line)
        {
            _speaker = who;
            _said = line;
        }

        void Hush()
        {
            _speaker = null;
            _said = null;
        }

        /// <summary>Who he sends you to when he's done: another regular on the lanes who isn't.</summary>
        string SendTo(Bowler him) => _setup.Regulars.FirstOrDefault(b => b != him && !_challenges.IsDone(b))?.Name;

        Sprite FaceOf(Bowler bowler) =>
            bowler != null && !string.IsNullOrEmpty(bowler.Face) && _setup.Faces != null && _setup.Faces.TryGetValue(bowler.Face, out var face) ? face : null;

        // ---- Between games ----

        void TakeGame()
        {
            if (_step != Step.Between || _offer == null) return;
            var offer = _offer;
            _offer = null;
            StartChallenge(offer);
            // He answers on his first turn, under "Chuy's Turn".
            Say(offer.Regular, ChallengeTalk.Taken(GamesBowled));
            Refresh();
        }

        void WaveOff()
        {
            if (_step != Step.Between || _offer == null) return;
            _message = $"{_offer.Regular.Name} goes back to his lane.";
            Say(_offer.Regular, ChallengeTalk.WavedOff(GamesBowled));
            _offer = null;
            Refresh();
        }

        /// <summary>His word read: he goes back to his lane, and it's your lane again.</summary>
        void BackToYourLane()
        {
            if (_step != Step.Between || !_settled) return;
            _settled = false;
            Hush();
            Refresh();
        }

        void BowlAgain()
        {
            if (!CanBowlAgain) return;
            if (_match != null) NextLeagueGame();
            else StartOpenGame();
        }

        bool CanBowlAgain => _step == Step.Between && _offer == null && !_settled && (_match != null || _rules.OpenGameCost(!_setup.OwnShoes, _shoesPaid) <= _state.BankrollNow);

        /// <summary>
        /// Any time (Mike, 2026-12-01): Juan's frame counts for nothing, and a game you walk out
        /// of after its first ball settles as <see cref="BowlingGame.WalkOut"/> says.
        /// </summary>
        bool CanGetUp => _state != null;

        void GetUp()
        {
            if (!CanGetUp) return;
            if (!Practicing && _game != null && !_game.IsComplete && _game.Started) WalkOut();
            _state.PassTime(_sitting.TakeMinutes());
            _callout.Clear();
            _root.SetActive(false);
            BreakPointReached?.Invoke(BreakPoint.GotUpFromTable);
        }

        /// <summary>Out mid-game: the lane fee's spent, a challenge is his, a league game's left unbowled.</summary>
        void WalkOut()
        {
            int net = _game.WalkOut();
            _feeHeld = 0;
            if (net != 0) _state.ApplyRoundResult(net, _sitting.TakeMinutes());
            if (_game.Kind == GameKind.Challenge)
            {
                _challenges.Settled(_game.Seats[1].Bowler, Outcome.Lost);
                ChallengesLost++;
                WalkedOutOn = _game.Seats[1].Bowler;
                WalkedOutStake = _game.Stake;
            }
            _game = null;
        }

        // ---- The coached frame ----

        void BeginPracticeBall(bool keepMessage = false)
        {
            if (!keepMessage) _message = "Juan's frame. Nothing counts.";
            _laneView.Deck = _lane.Deck;
            BeginStand();
        }

        void EndPractice()
        {
            _practice = null;
            ShowBall(Ball);
            string said = _message;
            FirstGame();
            _message = said + " Your game now.";
            Refresh();
        }

        // ---- Words ----

        /// <summary>What a ball did, in a line: a strike, a spare, or the count and what's left.</summary>
        static string Describe(Delivery d, string who)
        {
            string prefix = who == null ? "" : who + ": ";
            int before = d.Before.StandingCount, count = d.Count;
            if (d.Path.Gutter) return prefix + "Gutter.";
            if (count == before) return prefix + (before == PinDeck.Pins ? "Strike!" : "Spare.");
            var left = d.Before.After(d.Pins).StandingPins();
            string leave = left.Count == 1 ? $"the {left[0]} left" : string.Join("-", left) + " left";
            return prefix + (count == 0 ? $"Nothing. {char.ToUpper(leave[0])}{leave.Substring(1)}." : $"{count} down, {leave}.");
        }

        // ---- The screen ----

        void Refresh()
        {
            if (_state == null) return;
            // Again here, on screen: a hidden canvas ignores the change Lock made while you were up.
            Coaching.KeepAboveTeacher(Control(BowlingControls.GetUp), _lock != null);
            _gameHeader.Show(_state.BankrollNow - _feeHeld, _state.Debts, _state.Clock);
            ShowMessage();

            bool throwing = _step == Step.Stand || _step == Step.Hook || _step == Step.Speed;
            _ball.Showing = throwing;
            _ball.Layout();
            _standText.text = $"Board {_ball.Board}";
            _laneView.StandBoard = _ball.Board;
            _laneView.AimBoard = _step == Step.Stand ? AimFrom(_aimMeter.Value) : _step == Step.Hook || _step == Step.Speed ? _aim : (double?)null;
            if (_step != Step.Rolling && _step != Step.Pins) _laneView.Deck = _lane?.Deck;
            _laneView.Redraw();

            ShowSheets();

            // The meters stay up while your ball is out, so the lane doesn't jump; the actions take
            // their place between turns, at the same height.
            bool yours = throwing || ((_step == Step.Rolling || _step == Step.Pins) && (Practicing || _game == null || _game.YourTurn));
            _controlsArea.gameObject.SetActive(yours);
            _actions.gameObject.SetActive(!yours);
            _answers.gameObject.SetActive(_step == Step.Between && _offer != null);
            ShowTalk();
            _buttons[BowlingControls.Continue].gameObject.SetActive(_step == Step.Between && _settled);
            _buttons[BowlingControls.Bowl].gameObject.SetActive(_step == Step.Between && _offer == null && !_settled && (_match != null || !Practicing));
            _bowlText.text = _match != null ? "Next game" : $"Bowl a game, {Money(_rules.OpenGameCost(!_setup.OwnShoes, _shoesPaid))}";

            Enable(BowlingControls.StandLeft, _step == Step.Stand);
            Enable(BowlingControls.StandRight, _step == Step.Stand);
            Enable(BowlingControls.Aim, _step == Step.Stand);
            Enable(BowlingControls.Hook, _step == Step.Hook);
            Enable(BowlingControls.Speed, _step == Step.Speed);
            Enable(BowlingControls.TakeGame, _step == Step.Between && _offer != null);
            Enable(BowlingControls.WaveOff, _step == Step.Between && _offer != null);
            Enable(BowlingControls.Continue, _step == Step.Between && _settled);
            Enable(BowlingControls.Bowl, CanBowlAgain);
            Enable(BowlingControls.GetUp, CanGetUp);
            // There all through your throws while the venue has someone to ask, so the meters don't jump.
            // With the throw: in landscape it's out of the bar, so it hides with the bar's controls itself.
            _buttons[BowlingControls.Advice].gameObject.SetActive(_setup?.Advice != null && !Practicing && _controlsArea.gameObject.activeSelf);
            _adviceText.text = _setup?.Advice ?? "";
            Enable(BowlingControls.Advice, CanTakeAdvice);
            _buttons[BowlingControls.Ball].gameObject.SetActive(HasBalls && throwing);
            Enable(BowlingControls.Ball, _step == Step.Stand);
        }

        /// <summary>
        /// Under the lane when it isn't your throw: a regular's face with what he says between
        /// games (the ask, his answer, his last word), and while he's up "Leon's Turn".
        /// </summary>
        void ShowTalk()
        {
            bool theirTurn = _game != null && !Practicing && !_game.IsComplete && !_game.YourTurn
                && (_step == Step.Others || _step == Step.Rolling || _step == Step.Pins);
            if (theirTurn)
            {
                var up = _game.Up;
                _talk.Show(up.Name, FaceOf(up.Bowler), $"{up.Name}'s Turn", up.Bowler == _speaker ? _said : null);
            }
            else if (_step == Step.Between && _speaker != null && !string.IsNullOrEmpty(_said))
                _talk.Show(_speaker.Name, FaceOf(_speaker), _speaker.Name, _said);
            else _talk.Hide();
        }

        void Enable(string id, bool usable) => _buttons[id].interactable = usable && Allowed(id);

        bool CanDrag() => _step == Step.Stand && Allowed(BowlingControls.Stand);

        /// <summary>You've let go of the ball. In a coached frame it goes back to the teacher's board.</summary>
        void Placed()
        {
            if (Practicing) _ball.Place(_practice.Balls[_practiceBall].Stand);
            Refresh();
            ActionTaken?.Invoke(BowlingControls.Stand);
        }

        void ShowSheets()
        {
            // In a coached frame there's nothing to score, and Juan's lines go up here instead (Mike, 2026-12-07).
            _sheets.gameObject.SetActive(_game != null && !Practicing);
            if (_game == null || Practicing)
            {
                _yourSheet.Hide();
                _theirSheet.Hide();
                _frameNumbers.gameObject.SetActive(false);
                _teamText.gameObject.SetActive(false);
                return;
            }
            var you = _game.Seats.First(s => s.IsYou);
            _frameNumbers.gameObject.SetActive(true);
            _yourSheet.Show("You", you.Sheet, _game.Up == you && !_game.IsComplete);
            // The pins standing now: the rack the ball was rolled at while it's out, else the lane's.
            _yourSheet.ShowPins((_step == Step.Rolling || _step == Step.Pins) && _delivery != null ? _delivery.Before : _lane?.Deck);
            Seat other = null;
            if (_game.Kind == GameKind.Challenge) other = _game.Seats[1];
            else if (_game.Kind == GameKind.League) other = !_game.Up.IsYou && !_game.IsComplete ? _game.Up : null;
            if (other != null) _theirSheet.Show(other.Name, other.Sheet, _game.Up == other && !_game.IsComplete);
            else _theirSheet.Hide();
            _teamText.gameObject.SetActive(_game.Kind == GameKind.League);
            if (_game.Kind == GameKind.League)
                _teamText.text = $"{_match.YourTeam} {_game.TeamPins(BowlingGame.Yours)}   {_match.TheirTeam} {_game.TeamPins(BowlingGame.Theirs)}";
        }

        void Press(string id, Action action)
        {
            if (!Allowed(id)) return;
            action();
            if (id != BowlingControls.Aim) ActionTaken?.Invoke(id);
        }

        /// <summary>
        /// Lays the screen out for a way up, over the lanes. Portrait: the scores at the top, the
        /// lane's frame, the meters at the foot. Landscape, like the mock-up (the look pass,
        /// phase 6; Mike, 2026-12-06): the lane's frame the whole width over a glass bar along the
        /// foot that holds the throw, or between turns the answers and Bowl at the same height, so
        /// the lane holds still; the scores, the message and whoever's talking float at the top
        /// left, the header in the top-right corner, as at blackjack.
        /// </summary>
        public void Layout(bool landscape)
        {
            _portraitColumn.gameObject.SetActive(!landscape);
            _landscape.gameObject.SetActive(landscape);
            var advice = _buttons[BowlingControls.Advice];
            var next = _buttons[BowlingControls.Continue];
            var bowl = _buttons[BowlingControls.Bowl];
            if (landscape)
            {
                Arrange(_headerCorner, _header);
                Arrange(_landscapeTop, _sheets, _messageBar, _talk);
                _laneFrame.SetParent(_landscape, false);
                _laneFrame.SetAsFirstSibling();
                Arrange(_bar, _controlsArea, _actions);
                Arrange(_throwRow, _standRow, _barRules[0], _hookMeter, _barRules[1], _speedMeter);
                // Advice stands under the trace at the right, not in the bar (Mike, 2026-12-07).
                advice.transform.SetParent(_landscape, false);
                Arrange(_actionRow, _answers, next, bowl);
            }
            else
            {
                Arrange(_controlsArea, _standRow, _hookMeter, _speedMeter, advice, _throwRow);
                Arrange(_actions, _talk, _answers, next, bowl, _actionRow);
                Arrange(_portraitColumn, _header, _sheets, _messageBar, _laneFrame, _controlsArea, _actions);
            }
            _throwRow.gameObject.SetActive(landscape);
            _actionRow.gameObject.SetActive(landscape);
            foreach (var row in new[] { _throwRow, _actionRow }) row.GetComponent<LayoutElement>().preferredHeight = PartHeight;
            foreach (var meter in new[] { _hookMeter, _speedMeter }) meter.Layout(landscape);
            LayOutStand(landscape);
            foreach (var area in new[] { _controlsArea, _actions })
            {
                // In the bar the glass is the bar's; in portrait each block is its own panel.
                area.GetComponent<Image>().enabled = !landscape;
                area.Find("Edge").gameObject.SetActive(!landscape);
                var element = area.GetComponent<LayoutElement>();
                element.minHeight = element.preferredHeight = landscape ? PartHeight : ThrowAreaHeight;
                area.GetComponent<VerticalLayoutGroup>().padding = landscape ? new RectOffset() : new RectOffset(16, 16, 12, 12);
            }
            _isLandscape = landscape;
            ShowMessage();
            Canvas.ForceUpdateCanvases();
            PlaceFrameAndTrace();
            _ball.Layout();
            _laneView.Redraw();
        }

        bool _isLandscape;

        /// <summary>
        /// The open game's lane fee (and shoes), shown off your money from the moment you start
        /// (Mike, 2026-12-07): it's still settled with the game, one round and one save, at its
        /// end or when you get up; until then the header shows what you'll have.
        /// </summary>
        int _feeHeld;

        /// <summary>Where the trace ends in landscape, as a share of the screen's height up from its foot: about 57% down.</summary>
        const float TraceFoot = 0.43f;

        float _messageFor;

        /// <summary>The message's line: slim.</summary>
        const float MessageHeight = 50, MessageSize = 30, MessageLeast = 20;

        /// <summary>
        /// The message in its pill, sized to its words (a long one set smaller to fit the line),
        /// centred in portrait, under the scores at the left in landscape; with nothing to say,
        /// no pill, and in landscape no line either.
        /// </summary>
        void ShowMessage()
        {
            bool saying = !string.IsNullOrEmpty(_message);
            _messageText.text = _message;
            _messagePill.gameObject.SetActive(saying);
            if (_isLandscape) _messageBar.gameObject.SetActive(saying);
            else _messageBar.gameObject.SetActive(true);
            _messageFor = _messageBar.rect.width;
            float room = _messageFor - 60;
            _messageText.fontSize = MessageSize;
            if (saying && room > 0)
            {
                float wide = _messageText.GetPreferredValues(_message).x;
                if (wide > room) _messageText.fontSize = Mathf.Max(MessageLeast, MessageSize * room / wide);
            }
            var side = _isLandscape ? 0 : 0.5f;
            _messagePill.anchorMin = new Vector2(side, 0);
            _messagePill.anchorMax = new Vector2(side, 1);
            _messagePill.pivot = new Vector2(side, 0.5f);
            _messagePill.anchoredPosition = Vector2.zero;
            _messagePill.sizeDelta = new Vector2(_messagePill.sizeDelta.x, 0);
        }

        /// <summary>
        /// The stand, either way up: the board between its two nudge arrows on one line. In
        /// landscape's bar (phase 7b) a title line over it, the arrows small glass buttons beside
        /// the number; in portrait a row of its own, the arrows wide but low.
        /// </summary>
        void LayOutStand(bool landscape)
        {
            _standTitle.gameObject.SetActive(landscape);
            // Sized by its share of the bar like the meters, not by what it holds.
            _standRow.GetComponent<LayoutElement>().preferredWidth = landscape ? 0 : -1;
            var group = _standRow.GetComponent<HorizontalLayoutGroup>();
            group.padding = landscape ? new RectOffset(12, 12, 0, 0) : new RectOffset();
            group.childForceExpandWidth = !landscape;
            group.childForceExpandHeight = false;
            // In the bar, the arrows and the board along the part's foot, its title line over them.
            group.childAlignment = landscape ? TextAnchor.LowerCenter : TextAnchor.MiddleCenter;
            group.padding = landscape ? new RectOffset(12, 12, 0, 14) : new RectOffset();
            // A little air between the arrows and the board (Mike, 2026-12-07; it was 8).
            group.spacing = landscape ? 20 : 16;
            foreach (var arrow in new[] { _standLeft, _standRight })
            {
                var size = arrow.GetComponent<LayoutElement>();
                size.preferredWidth = size.minWidth = landscape ? NudgeWidth : -1;
                size.flexibleWidth = landscape ? 0 : 1;
                size.preferredHeight = size.minHeight = landscape ? NudgeHeight : PortraitNudgeHeight;
            }
            // In the bar the arrows hug the board ("‹ Board 11 ›"), the three centred in the part.
            _standText.GetComponent<LayoutElement>().flexibleWidth = landscape ? 0 : 2;
            var board = _standText.GetComponent<LayoutElement>();
            board.preferredHeight = board.minHeight = landscape ? NudgeHeight : -1;
            _standText.fontSize = landscape ? 34 : 38;
            // In the bar the board sits low, under its title line.
            _standText.alignment = TextAlignmentOptions.Center;
            _standText.margin = Vector4.zero;
        }
        Vector2 _placedFor;

        /// <summary>The ball button, in the bottom-left corner over the lanes: above the bar in landscape.</summary>
        void PlaceBallButton()
        {
            var button = (RectTransform)_buttons[BowlingControls.Ball].transform;
            button.SetParent(_isLandscape ? _landscape : _laneFrame, false);
            float foot = _isLandscape ? _barTop + Gap : Gap;
            Pin(button, Vector2.zero, Vector2.zero, new Vector2(Gap, foot), new Vector2(Gap + BallButtonWidth, foot + BallButtonHeight));
        }


        /// <summary>
        /// Landscape (phase 7a): the lane's frame runs on down behind the bar, by just enough that
        /// the foul line sits on the bar's top edge, the ball half over it, and the boards run on
        /// under the glass, as in the mock-up; and the trace stays on the right but shorter, from
        /// under the header's corner to about halfway down (Mike, 2026-12-07; it ended over the
        /// ball return, since dropped). Portrait keeps the frame its column gives it and the
        /// trace down its side.
        /// </summary>
        void PlaceFrameAndTrace()
        {
            PlaceTalkArea();
            PlaceBallButton();
            var trace = _trace.rectTransform;
            if (!_isLandscape)
            {
                Pin(trace, new Vector2(1, 0.06f), new Vector2(1, 0.94f), new Vector2(-104, 0), new Vector2(-8, 0));
                Pin(_deckView.rectTransform, new Vector2(0.06f, 0.45f), new Vector2(0.86f, 1), Vector2.zero, Vector2.zero);
                // The bar's fixed widths don't carry over to portrait's column.
                foreach (Component part in new Component[] { _standRow, _hookMeter, _speedMeter, _buttons[BowlingControls.Advice] })
                {
                    var size = part.GetComponent<LayoutElement>();
                    size.preferredWidth = size.minWidth = -1;
                }
                _buttons[BowlingControls.Advice].GetComponentInChildren<TMP_Text>().fontSize = 44;
                return;
            }
            // The frame's foot placed so the foul line lands FoulAboveBar over the bar's top.
            float height = _landscape.rect.height, foul = LaneProjection.FoulShare(_laneView.EyeFt);
            float foot = (_barTop + FoulAboveBar - foul * height) / (1 - foul);
            Pin(_laneFrame, Vector2.zero, Vector2.one, new Vector2(0, foot), Vector2.zero);
            Canvas.ForceUpdateCanvases();
            LineUpTheHook();
            PlaceDeck();

            // The trace's top under the header's corner, its foot about halfway down the screen.
            float top = LocalY(_headerCorner, _headerCorner.rect.yMin) - Gap;
            var screen = _laneView.rectTransform.rect;
            float traceFoot = LocalY(_laneView.rectTransform, screen.yMin + TraceFoot * screen.height);
            var r = _laneFrame.rect;
            Pin(trace, new Vector2(1, 0), new Vector2(1, 1), new Vector2(-104, traceFoot - r.yMin), new Vector2(-8, top - r.yMax));

            // Advice under the trace, its right edge with the trace's, clear of the bar.
            var advice = (RectTransform)_buttons[BowlingControls.Advice].transform;
            float adviceTop = _landscape.InverseTransformPoint(_laneFrame.TransformPoint(new Vector2(0, traceFoot))).y - Gap;
            float adviceBottom = Mathf.Max(_landscape.rect.yMin + _barTop + Gap, adviceTop - GlassBar.ButtonHeight);
            Pin(advice, new Vector2(1, 0), new Vector2(1, 0), new Vector2(-8 - AdviceWidth, adviceBottom - _landscape.rect.yMin), new Vector2(-8, adviceTop - _landscape.rect.yMin));
            var adviceText = advice.GetComponentInChildren<TMP_Text>();
            adviceText.fontSize = 30;
        }

        /// <summary>
        /// Landscape's bar (Mike, 2026-12-07): the hook's bar as wide as the lane at the foul line
        /// and right under it, the stand and the speed sharing what's left either side, so the
        /// hook's straight band sits under the lane's middle.
        /// </summary>
        void LineUpTheHook()
        {
            float lane = _laneView.Projection.Px(2 * LaneGeometry.HalfWidth, 0);
            float hook = lane + 2 * Meter.TrackInset;
            var group = _throwRow.GetComponent<HorizontalLayoutGroup>();
            const int parts = 5;
            // The room inside the bar (the row's own width can still be last layout's).
            float room = _bar.rect.width - _bar.GetComponent<VerticalLayoutGroup>().padding.horizontal;
            float free = room - group.padding.horizontal - group.spacing * (parts - 1) - 2 * GlassBar.RuleThickness - hook;
            float side = Mathf.Max(0, free / 2);
            void Width(Component part, float width)
            {
                var size = part.GetComponent<LayoutElement>();
                size.preferredWidth = size.minWidth = width;
                size.flexibleWidth = 0;
            }
            Width(_standRow, side);
            Width(_hookMeter, hook);
            Width(_speedMeter, side);
            LayoutRebuilder.ForceRebuildLayoutImmediate(_throwRow);
        }

        /// <summary>
        /// Landscape: the deck close-up for the hit at the left, centred between the scores and
        /// the bar, so it isn't behind the score sheet (Mike, 2026-12-07).
        /// </summary>
        void PlaceDeck()
        {
            float top = LocalY(_sheets, _sheets.rect.yMin) - Gap;
            float bottom = LocalY(_landscape, _landscape.rect.yMin + _barTop) + Gap;
            float size = Mathf.Max(100, top - bottom);
            var r = _laneFrame.rect;
            float mid = (top + bottom) / 2;
            Pin(_deckView.rectTransform, Vector2.zero, Vector2.zero,
                new Vector2(Gap, mid - size / 2 - r.yMin), new Vector2(Gap + size * 0.8f, mid + size / 2 - r.yMin));
        }

        /// <summary>
        /// The talk area: under the header, across the column in portrait; in landscape the
        /// top-left, beside the header's corner, where the scores float.
        /// </summary>
        void PlaceTalkArea()
        {
            var safe = (RectTransform)_talkArea.parent;
            float SafeY(RectTransform from, float y) => safe.InverseTransformPoint(from.TransformPoint(new Vector2(0, y))).y;
            float top = _isLandscape ? SafeY(_landscapeTop, _landscapeTop.rect.yMax) : SafeY(_header, _header.rect.yMin) - 14;
            float left = _isLandscape ? Gap : 24, right = _isLandscape ? LandscapeHeaderWidth + 2 * Gap : 24;
            float below = top - safe.rect.yMax;
            Pin(_talkArea, new Vector2(0, 1), Vector2.one, new Vector2(left, below - 10), new Vector2(-right, below));
        }

        /// <summary>A height in another rect's space, in the lane frame's.</summary>
        float LocalY(RectTransform from, float y) => _laneFrame.InverseTransformPoint(from.TransformPoint(new Vector2(0, y))).y;

        void LateUpdate()
        {
            if (_root == null || !_root.activeSelf) return;
            // The frame's run-on and the trace are worked out from sizes, so they follow the
            // safe area (and the canvas's scale settling after Init).
            var size = _landscape.rect.size;
            if (size != _placedFor)
            {
                _placedFor = size;
                PlaceFrameAndTrace();
            }
            // The message is fitted to its line's width, which only settles after layout.
            if (!Mathf.Approximately(_messageBar.rect.width, _messageFor)) ShowMessage();
            _laneView.FollowFrame();
            if (_ball.Showing) _ball.Layout();
        }

        void BuildUi()
        {
            var canvas = MakeCanvas(transform, "Bowling Canvas", 0);
            _root = canvas.gameObject;

            var backdrop = MakeImage(canvas.transform, "Backdrop", Color.black);
            Stretch(backdrop.rectTransform);
            _plateImage = MakeImage(backdrop.transform, "Plate", Color.white);
            _plateImage.raycastTarget = false;
            _plateFit = _plateImage.gameObject.AddComponent<CoverFit>();
            _plateFit.Show(_plateImage, _plate, 0.5f);
            var shade = MakeImage(backdrop.transform, "Shade", new Color(0, 0, 0, 0.55f));
            Stretch(shade.rectTransform);

            // The lanes take the whole screen, under everything (Mike, 2026-11-24): the layout
            // only leaves them a frame that places them.
            var laneArea = new GameObject("Lane Area", typeof(RectTransform), typeof(RectMask2D));
            laneArea.transform.SetParent(canvas.transform, false);
            _laneArea = (RectTransform)laneArea.transform;
            Stretch(_laneArea);

            var safe = new GameObject("Safe Area", typeof(RectTransform), typeof(SafeAreaFitter));
            safe.transform.SetParent(canvas.transform, false);
            Stretch((RectTransform)safe.transform);

            _talkArea = (RectTransform)new GameObject("Talk Area", typeof(RectTransform)).transform;
            _talkArea.SetParent(safe.transform, false);
            _portraitColumn = MakeColumn(safe.transform, "Portrait", 24);
            BuildLandscape(safe.transform);

            BuildHeader();
            BuildSheets();
            // The message: a slim line of glass sized to its words, under the scores, there only
            // when there's something to say (phase 7c; it was a full-width bar, mostly empty). Its
            // slot holds its place in portrait, so the lane doesn't jump when it comes and goes.
            _messageBar = (RectTransform)new GameObject("Message Slot", typeof(RectTransform), typeof(LayoutElement)).transform;
            _messageBar.SetParent(_portraitColumn, false);
            _messageBar.GetComponent<LayoutElement>().preferredHeight = MessageHeight;
            _messagePill = (RectTransform)new GameObject("Message Bar", typeof(RectTransform)).transform;
            _messagePill.SetParent(_messageBar, false);
            Panel(_messagePill);
            var pillLayout = _messagePill.gameObject.AddComponent<HorizontalLayoutGroup>();
            pillLayout.padding = new RectOffset(28, 28, 2, 2);
            pillLayout.childControlWidth = pillLayout.childControlHeight = true;
            pillLayout.childForceExpandWidth = pillLayout.childForceExpandHeight = true;
            _messagePill.gameObject.AddComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            _messageText = MakeText(_messagePill, "", 30, TextAnchor.MiddleCenter, 0);
            _messageText.name = "Message";
            _messageText.color = Gold;
            NoWrap(_messageText);
            Shadowed(_messageText);
            BuildLane();
            BuildMeters();
            BuildActions();

            foreach (var section in new Component[] { _header, _messageBar, _sheets, _controlsArea, _actions })
            {
                var element = section.GetComponent<LayoutElement>() ?? section.gameObject.AddComponent<LayoutElement>();
                element.flexibleHeight = 0;
            }
            foreach (var area in new[] { _controlsArea, _actions })
            {
                var element = area.GetComponent<LayoutElement>();
                element.minHeight = element.preferredHeight = ThrowAreaHeight;
            }
            OnTurn(canvas, Layout);
        }

        /// <summary>
        /// Landscape's parts that portrait doesn't have: the top-left corner the scores float in,
        /// the header's corner at the top right, and the glass bar along the foot (<see cref="GlassBar"/>,
        /// blackjack's too). The sections themselves move in when the screen turns (<see cref="Layout"/>).
        /// </summary>
        void BuildLandscape(Transform safe)
        {
            _landscape = (RectTransform)new GameObject("Landscape", typeof(RectTransform)).transform;
            _landscape.SetParent(safe, false);
            Stretch(_landscape);

            _landscapeTop = (RectTransform)new GameObject("Top Left", typeof(RectTransform)).transform;
            _landscapeTop.SetParent(_landscape, false);
            AddVertical(_landscapeTop.gameObject, 10, new RectOffset());
            _landscapeTop.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            _landscapeTop.anchorMin = new Vector2(0, 1);
            _landscapeTop.anchorMax = new Vector2(1, 1);
            _landscapeTop.pivot = new Vector2(0.5f, 1);
            _landscapeTop.offsetMin = new Vector2(Gap, -Gap);
            _landscapeTop.offsetMax = new Vector2(-LandscapeHeaderWidth - 2 * Gap, -Gap);

            _headerCorner = (RectTransform)new GameObject("Header Corner", typeof(RectTransform)).transform;
            _headerCorner.SetParent(_landscape, false);
            AddVertical(_headerCorner.gameObject, 0, new RectOffset());
            Pin(_headerCorner, Vector2.one, Vector2.one, new Vector2(-LandscapeHeaderWidth - Gap, -GameHeader.Height - Gap), new Vector2(-Gap, -Gap));

            _bar = GlassBar.Make(_landscape, "Bar", new RectOffset(24, 24, (int)BarPad, (int)BarPad));
            _barTop = GlassBar.PinAlongBottom(_bar, 0, 0, BarFloor, BarHeight);
        }

        void BuildHeader()
        {
            _gameHeader = GameHeader.Make(_portraitColumn, null);
            Register(BowlingControls.GetUp, _gameHeader.Leave, GetUp);
            _header = _gameHeader.Rect;
        }

        /// <summary>
        /// The lanes over the whole screen, and the frame in the layout that places them: the
        /// deck close-up and the ball's path sit in the frame.
        /// </summary>
        void BuildLane()
        {
            _laneFrame = (RectTransform)new GameObject("Lane Frame", typeof(RectTransform), typeof(LayoutElement)).transform;
            _laneFrame.SetParent(_portraitColumn, false);
            var layout = _laneFrame.GetComponent<LayoutElement>();
            layout.flexibleHeight = 1;
            layout.minHeight = 420;

            var surfaces = new List<LaneSurface>();
            foreach (var kind in new[] { LaneSurfaceKind.Wall, LaneSurfaceKind.Masking, LaneSurfaceKind.Approach, LaneSurfaceKind.Gutters, LaneSurfaceKind.Boards })
            {
                var surfaceGo = new GameObject(kind.ToString(), typeof(RectTransform), typeof(CanvasRenderer), typeof(LaneSurface));
                surfaceGo.transform.SetParent(_laneArea, false);
                var surface = surfaceGo.GetComponent<LaneSurface>();
                surface.raycastTarget = false;
                Stretch(surface.rectTransform);
                surfaces.Add(surface);
            }

            var laneGo = new GameObject("Lane", typeof(RectTransform), typeof(CanvasRenderer), typeof(LaneView));
            laneGo.transform.SetParent(_laneArea, false);
            _laneView = laneGo.GetComponent<LaneView>();
            Stretch(_laneView.rectTransform);
            _laneView.Frame = _laneFrame;
            var tap = laneGo.AddComponent<Button>();
            tap.transition = Selectable.Transition.None;
            tap.onClick.AddListener(LaneTap);
            foreach (var surface in surfaces)
            {
                var kind = (LaneSurfaceKind)Enum.Parse(typeof(LaneSurfaceKind), surface.name);
                surface.Show(kind, TextureFor(kind), _laneView);
                _laneView.AddUnder(surface);
            }

            // The ball's path: an upright strip down the frame's right side.
            var traceGo = new GameObject("Trace", typeof(RectTransform), typeof(CanvasRenderer), typeof(PathTrace));
            traceGo.transform.SetParent(_laneFrame, false);
            _trace = traceGo.GetComponent<PathTrace>();
            _trace.raycastTarget = false;
            Pin(_trace.rectTransform, new Vector2(1, 0.06f), new Vector2(1, 0.94f), new Vector2(-104, 0), new Vector2(-8, 0));

            var deckGo = new GameObject("Deck", typeof(RectTransform), typeof(CanvasRenderer), typeof(DeckView));
            deckGo.transform.SetParent(_laneFrame, false);
            _deckView = deckGo.GetComponent<DeckView>();
            _deckView.raycastTarget = false;
            _deckView.Init(_art.Deck, _art.PinTop, _art.PinDown);
            Pin(_deckView.rectTransform, new Vector2(0.06f, 0.45f), new Vector2(0.86f, 1), Vector2.zero, Vector2.zero);
            deckGo.SetActive(false);

            // Last in the frame, so it's over the deck and the trace.
            _callout = Callout.Make(_laneFrame);

            _laneView.AddLayers(_art.PinUp);
            _ball = ApproachBall.Make(_laneView, CanDrag, _ => Refresh(), Placed);
            _controls[BowlingControls.Stand] = (RectTransform)_ball.transform;
        }

        /// <summary>A near-solid dark panel behind a block of the screen, so it reads over the lane (Mike, 2026-11-24).</summary>
        /// <summary>
        /// A block of the screen on the kit's glass: rounded, dark, a thin teal edge, as the
        /// header and blackjack's bar are (the look pass, phase 6; it was a flat 94% dark block).
        /// </summary>
        static void Panel(RectTransform block)
        {
            var glass = block.gameObject.AddComponent<Image>();
            glass.sprite = Rounded;
            glass.type = Image.Type.Sliced;
            glass.color = new Color(UiKit.Panel.r, UiKit.Panel.g, UiKit.Panel.b, 0.92f);
            glass.raycastTarget = false;
            var edge = MakeImage(block, "Edge", Edge);
            edge.sprite = RoundedFrame;
            edge.type = Image.Type.Sliced;
            edge.raycastTarget = false;
            Stretch(edge.rectTransform);
            edge.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
        }

        Texture TextureFor(LaneSurfaceKind kind) =>
            kind == LaneSurfaceKind.Wall ? _art.Wall : kind == LaneSurfaceKind.Masking ? _art.Masking : kind == LaneSurfaceKind.Approach ? _art.Approach
            : kind == LaneSurfaceKind.Gutters ? _art.Gutter : _art.Boards;

        void BuildSheets()
        {
            _sheets = (RectTransform)new GameObject("Sheets", typeof(RectTransform), typeof(LayoutElement)).transform;
            _sheets.SetParent(_portraitColumn, false);
            AddVertical(_sheets.gameObject, 4, new RectOffset(12, 12, 8, 8));
            Panel(_sheets);
            _frameNumbers = ScoreSheetView.Numbers(_sheets);
            _frameNumbers.gameObject.SetActive(false);
            _yourSheet = ScoreSheetView.Make(_sheets, "You Sheet", pins: true);
            _theirSheet = ScoreSheetView.Make(_sheets, "Their Sheet");
            _teamText = MakeText(_sheets, "", 28, TextAnchor.MiddleCenter, 36);
            _teamText.name = "Teams";
            _yourSheet.Hide();
            _theirSheet.Hide();
            _teamText.gameObject.SetActive(false);
        }

        void BuildMeters()
        {
            _controlsArea = (RectTransform)new GameObject("Throw", typeof(RectTransform), typeof(LayoutElement)).transform;
            _controlsArea.SetParent(_portraitColumn, false);
            AddVertical(_controlsArea.gameObject, 10, new RectOffset(16, 16, 12, 12));
            Panel(_controlsArea);

            _standRow = MakeRow(_controlsArea, "Stand");
            _standRow.GetComponent<LayoutElement>().preferredHeight = 92;
            _standLeft = Control(_standRow, BowlingControls.StandLeft, "", () => Nudge(_rules.Hand == Hand.Right ? 1 : -1));
            _standLeft.name = "Stand Left Button";
            Chevron(_standLeft, Glyphs.ChevronLeft);
            _standText = MakeText(_standRow, "", 38, TextAnchor.MiddleCenter, 0);
            _standText.name = "Stand Board";
            NoWrap(_standText);
            _standText.gameObject.AddComponent<LayoutElement>().flexibleWidth = 2;
            _standRight = Control(_standRow, BowlingControls.StandRight, "", () => Nudge(_rules.Hand == Hand.Right ? -1 : 1));
            _standRight.name = "Stand Right Button";
            Chevron(_standRight, Glyphs.ChevronRight);
            // Landscape's title line over the stand, as over each meter.
            _standTitle = MakeText(_standRow, "Stand", 28, TextAnchor.MiddleLeft, 0);
            _standTitle.name = "Title";
            _standTitle.color = GlassBar.Label;
            NoWrap(_standTitle);
            _standTitle.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            // Between the arrows, over the board: the arrows keep the part's whole thumb height.
            _standTitle.alignment = TextAlignmentOptions.Center;
            Pin(_standTitle.rectTransform, new Vector2(0, 1), Vector2.one, new Vector2(20, -Meter.TitleHeight - 4), new Vector2(-20, -4));

            // The aim's sweep, unseen: it swings the chevrons on the lane, which are the aim (Mike,
            // 2026-12-07; it had a part in the bar reading "Board 13", which said too little about
            // where that board was: at the dots, the arrows or the foul line).
            _aimMeter = Meter.Make(_controlsArea, "Aim", MeterStyle.OnTheLane, v => "", PortraitMeterHeight);
            Unseen(_aimMeter);
            Register(BowlingControls.Aim, _aimMeter.Button, AimTap);
            _hookMeter = Meter.Make(_controlsArea, "Hook", MeterStyle.Hook, HookReading, PortraitMeterHeight);
            Register(BowlingControls.Hook, _hookMeter.Button, HookTap);
            _speedMeter = Meter.Make(_controlsArea, "Speed", MeterStyle.Power, v => $"{Throw.MinSpeed + v * (Throw.MaxSpeed - Throw.MinSpeed):0.0} mph", PortraitMeterHeight);
            Register(BowlingControls.Speed, _speedMeter.Button, SpeedTap);

            var advice = Control(_controlsArea, BowlingControls.Advice, "", AskAdvice);
            advice.name = "Advice Button";
            advice.GetComponent<LayoutElement>().preferredHeight = 80;
            _adviceText = advice.GetComponentInChildren<TMP_Text>();

            // The ball in your hand, at the foul line's left end over the lane: a tap switches it.
            var ball = Control(_laneFrame, BowlingControls.Ball, "", SwitchBall);
            ball.name = "Ball Button";
            _ballPicture = MakeImage(ball.transform, "Picture", Color.white);
            _ballPicture.raycastTarget = false;
            _ballPicture.preserveAspect = true;
            Pin(_ballPicture.rectTransform, Vector2.zero, Vector2.one, new Vector2(16, 44), new Vector2(-16, -10));
            _ballName = ball.GetComponentInChildren<TMP_Text>();
            _ballName.fontSize = 28;
            NoWrap(_ballName);
            Pin(_ballName.rectTransform, Vector2.zero, new Vector2(1, 0), new Vector2(4, 6), new Vector2(-4, 44));

            // Landscape's bar holds them in a row, each part as wide as it needs, a rule between.
            _throwRow = BarRow(_controlsArea, "Throw Row");
            for (int i = 0; i < 2; i++) _barRules.Add(GlassBar.Rule(_throwRow).transform);
            Share(_standRow, 0.45f);
            Share(_hookMeter, 1.2f);
            Share(_speedMeter, 1.2f);
            Share(advice, 1f);
        }

        /// <summary>A nudge arrow's chevron, small in the middle of its glass button.</summary>
        static void Chevron(Button button, Sprite glyph)
        {
            var icon = MakeImage(button.transform, "Chevron", Paper);
            icon.sprite = glyph;
            icon.preserveAspect = true;
            icon.raycastTarget = false;
            Pin(icon.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-22, -22), new Vector2(22, 22));
        }

        /// <summary>Keeps a part running but out of sight and out of the layout, taking no taps.</summary>
        static void Unseen(Component part)
        {
            var layout = part.GetComponent<LayoutElement>() ?? part.gameObject.AddComponent<LayoutElement>();
            layout.ignoreLayout = true;
            var group = part.gameObject.AddComponent<CanvasGroup>();
            group.alpha = 0;
            // No taps reach it (the lane's own tap stops the aim); it stays interactable, so the
            // lane and its tests still treat its control as live.
            group.blocksRaycasts = false;
        }

        /// <summary>A row in landscape's bar: thumb-tall, its parts as wide as their share.</summary>
        static RectTransform BarRow(Transform parent, string name)
        {
            var row = MakeRow(parent, name);
            var group = row.GetComponent<HorizontalLayoutGroup>();
            group.childForceExpandWidth = false;
            group.childForceExpandHeight = true;
            group.childAlignment = TextAnchor.MiddleCenter;
            row.GetComponent<LayoutElement>().preferredHeight = GlassBar.ButtonHeight;
            row.gameObject.SetActive(false);
            return row;
        }

        static void Share(Component part, float share)
        {
            var layout = part.GetComponent<LayoutElement>() ?? part.gameObject.AddComponent<LayoutElement>();
            layout.flexibleWidth = share;
        }

        void BuildActions()
        {
            _actions = (RectTransform)new GameObject("Actions", typeof(RectTransform), typeof(LayoutElement)).transform;
            _actions.SetParent(_portraitColumn, false);
            AddVertical(_actions.gameObject, 12, new RectOffset(16, 16, 12, 12));
            Panel(_actions);

            _talk = TalkPanel.Make(_actions);
            _talk.Hide();

            _answers = MakeRow(_actions, "Answers");
            _answers.GetComponent<LayoutElement>().preferredHeight = 120;
            Control(_answers, BowlingControls.TakeGame, "Take the game", TakeGame);
            Control(_answers, BowlingControls.WaveOff, "Wave him off", WaveOff);

            var next = Control(_actions, BowlingControls.Continue, "Continue", BackToYourLane);
            next.GetComponent<LayoutElement>().preferredHeight = 120;

            var bowl = Control(_actions, BowlingControls.Bowl, "Bowl", BowlAgain);
            bowl.name = "Bowl Button";
            _bowlText = bowl.GetComponentInChildren<TMP_Text>();
            bowl.GetComponent<LayoutElement>().preferredHeight = 120;
            Coral(bowl);

            _actionRow = BarRow(_actions, "Action Row");
            _actionRow.GetComponent<HorizontalLayoutGroup>().childForceExpandWidth = true;
        }

        Button Control(Transform parent, string id, string label, Action onClick)
        {
            var button = MakeButton(parent, label, () => Press(id, onClick));
            Register(id, button, null);
            return button;
        }

        void Register(string id, Button button, Action onClick)
        {
            if (onClick != null) button.onClick.AddListener(() => Press(id, onClick));
            // The header's Leave is the header's own.
            if (id != BowlingControls.GetUp) Glass(button);
            var colors = button.colors;
            colors.disabledColor = new Color(1, 1, 1, 0.45f);
            button.colors = colors;
            _controls[id] = (RectTransform)button.transform;
            _buttons[id] = button;
        }

        /// <summary>
        /// A bowling button on the kit's glass: the dark choice fill and a thin teal edge, as
        /// blackjack's bar buttons are (the look pass, phase 6).
        /// </summary>
        static void Glass(Button button)
        {
            button.GetComponent<Image>().color = ChoiceFill;
            var edge = MakeImage(button.transform, "Edge", Edge);
            edge.sprite = RoundedFrame;
            edge.type = Image.Type.Sliced;
            edge.raycastTarget = false;
            Stretch(edge.rectTransform);
            edge.transform.SetAsFirstSibling();
        }

        /// <summary>Edges a button in coral: the one you'll press most, as Deal is at blackjack.</summary>
        static void Coral(Button button)
        {
            button.GetComponent<Image>().color = GlassBar.CoralFill;
            button.transform.Find("Edge").GetComponent<Image>().color = GlassBar.Coral;
            foreach (var text in button.GetComponentsInChildren<TMP_Text>(true)) text.color = new Color(1f, 0.72f, 0.7f);
        }

        static RectTransform MakeColumn(Transform parent, string name, int padding)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            Stretch((RectTransform)go.transform);
            return AddVertical(go, 14, new RectOffset(padding, padding, padding, padding));
        }
    }
}
