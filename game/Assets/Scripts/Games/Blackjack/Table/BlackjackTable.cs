using System;
using System.Collections.Generic;
using System.Text;
using Starflare.Cards;
using Starflare.Cards.View;
using Starflare.State;
using Starflare.Ui;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static Starflare.Ui.UiKit;

namespace Starflare.Blackjack
{
    /// <summary>
    /// The blackjack table: UI built in code, portrait or landscape, one round at a time. It reports each
    /// settled round to the player state, with the story minutes the sitting has played (real
    /// time at the city's <see cref="ClockPace"/>; not while a teacher talks), and raises a break
    /// point when you get up. It never
    /// reads story state or saves; whoever owns the state (the city) hands it in through <see cref="SitDown"/> and saves on its Changed event. A venue can
    /// hand it one <see cref="PracticeHand"/> to deal first, which doesn't count, and a teacher
    /// can coach over it (<see cref="ICoachable"/>, by the ids in <see cref="BlackjackControls"/>).
    ///
    /// You're in the seat: the table's picture (the room and the table from where you sit), its
    /// dealer cut off at the far rail as if standing behind it (<see cref="BlackjackLook"/>), and
    /// the cards dealt onto the felt's fixed spots (<see cref="TableSpots"/>), so any picture
    /// drawn to the template swaps in (Mike, 2026-11-30). The cards lie on the felt in its
    /// perspective and the room's light, slid from the shoe and swept to the tray
    /// (<see cref="CardLayer"/>, Mike, 2026-12-01).
    /// </summary>
    public sealed class BlackjackTable : MonoBehaviour, ICoachable
    {
        /// <summary>The header's width in landscape, in the top-right corner clear of the dealer.</summary>
        const float LandscapeHeaderWidth = 760;

        /// <summary>Portrait's gap around the hands' windows: from the bar, from each other, from your cards.</summary>
        const float WindowGap = 16;

        /// <summary>The gap between a hand's cards and its total, as a fraction of the picture's width.</summary>
        const float BadgeGap = 0.008f;

        static readonly Color RailWood = new Color(0.17f, 0.1f, 0.06f);

        /// <summary>Raised at a break point, where story beats and seed reveals may fire.</summary>
        public event Action<BreakPoint> BreakPointReached;

        public event Action<string> ActionTaken;

        public BlackjackRules Rules => _rules;

        /// <summary>This sitting so far; still readable at the break point after you get up.</summary>
        public int SittingNet => _state == null ? 0 : _state.BankrollNow - _sittingStartBankroll;

        BlackjackRules _rules;
        BlackjackLook _look;
        TableSpots _spots;
        int[] _chipValues;
        PracticeHand _practice;
        bool _practicing;
        readonly Dictionary<string, Button> _controls = new Dictionary<string, Button>();
        string _lock;
        PlayerState _state;
        ClockPace _pace;
        Sitting _sitting;
        Shoe _shoe;
        BlackjackRound _round;
        int _bet;
        int _sittingStartBankroll;

        GameObject _root;
        RectTransform _canvasRect, _safe, _felt, _dealerCut, _totals;
        CardLayer _cards;
        readonly List<float> _handRights = new List<float>();
        Image _roomImage, _dealerImage, _tableDealerImage, _feltImage, _topFade, _leftFade, _rightFade;

        /// <summary>The dealer's look now, which picks their pose or, painted in, the table's picture.</summary>
        DealerMood _mood;
        CoverFit _roomFit;
        GameObject _plainFelt;
        GameHeader _gameHeader;
        TableBar _bar;
        HandWindow _dealerWindow, _yourWindow;
        static readonly string[] DealerRow = { "d" };
        readonly List<string> _yourRows = new List<string>();
        Button _getUpButton;

        /// <summary>The chip − and + take off and put on: the last one you tapped.</summary>
        bool _landscape;
        Vector2 _laidOutFor;
        Rect _safeLaidOutFor;

        /// <summary>
        /// Sets the table up with its rules, chips and look (a plain green felt if none). It stays
        /// hidden until you sit down; the venue shows its own screens around it.
        /// </summary>
        public void Init(BlackjackRules rules, int[] chips, BlackjackLook look = null)
        {
            _rules = rules ?? throw new ArgumentNullException(nameof(rules));
            _chipValues = chips;
            _look = look ?? BlackjackLook.Plain;
            _spots = _look.Spots ?? TableSpots.Template;
            _shoe = new Shoe(_rules.Decks, _rules.Penetration, new System.Random());
            BuildUi();
            _root.SetActive(false);
        }

        /// <summary>The table's picture, for a venue whose table changes (the Flare's decline); null for the plain felt.</summary>
        public void SetScene(Sprite scene)
        {
            _look.Scene = scene;
            ShowScene();
            LayOut();
        }

        /// <summary>The place's plate behind the plain felt, for a table with no picture yet, by the hour and weather.</summary>
        public void SetBackdrop(Sprite room, float focus)
        {
            _look.Room = room;
            _look.RoomFocus = focus;
            ShowScene();
        }

        /// <summary>
        /// Sits you down with this state, the clock moving at this pace; the same shoe carries on
        /// between sittings. A practice hand, if given, is the next hand dealt.
        /// </summary>
        public void SitDown(PlayerState state, ClockPace pace, PracticeHand practice = null)
        {
            _state = state;
            _pace = pace ?? throw new ArgumentNullException(nameof(pace));
            _practice = practice;
            SitDown();
        }

        public RectTransform Control(string id) => _controls.TryGetValue(id, out var button) ? (RectTransform)button.transform : null;

        public void Lock(string id)
        {
            _lock = id;
            if (_state != null) Refresh();
        }

        void SitDown()
        {
            _root.SetActive(true);
            _round = null;
            _sittingStartBankroll = _state.BankrollNow;
            _sitting = new Sitting(_pace);
            _bet = Mathf.Min(_rules.MinBet, _state.BankrollNow);
            _bar.Say(null);
            _cards.Instant = ReducedMotion.Asked();
            _cards.Clear();
            LayOut();
            Refresh();
        }

        /// <summary>Counts real time played. Not while a teacher talks over the table (it's locked) or the app is away.</summary>
        void Update()
        {
            if (_sitting == null || !_root.activeSelf || _lock != null) return;
            _sitting.Play(Math.Min(Time.unscaledDeltaTime, Sitting.MaxFrameSeconds));
        }

        /// <summary>Lays the felt and the dealer out again when the screen or its safe area changes shape.</summary>
        void LateUpdate()
        {
            if (_root == null || !_root.activeSelf) return;
            _bar.Tick(Time.unscaledDeltaTime);
            _dealerWindow.Mirror(_cards, DealerRow, -1, soft: false);
            int playing = _round != null && _round.Phase == RoundPhase.PlayerTurn && _round.Hands.Count > 1 ? _round.ActiveHandIndex : -1;
            _yourWindow.Mirror(_cards, _yourRows, playing, soft: true);
            if (_canvasRect.rect.size != _laidOutFor || _safe.rect != _safeLaidOutFor) LayOut();
        }

        bool Betting => _round == null || _round.Phase == RoundPhase.Settled;
        int MaxAffordableBet => Mathf.Min(_rules.MaxBet, _state.BankrollNow);
        bool Broke => _state.BankrollNow < _rules.MinBet;

        /// <summary>A chip tapped: on your bet, and the one − and + use from now.</summary>
        void AddChip(int value)
        {
            _bet = Mathf.Min(_bet + value, MaxAffordableBet);
            Refresh();
        }

        /// <summary>Back to the table's minimum.</summary>
        void ClearBet()
        {
            _bet = Mathf.Min(_rules.MinBet, _state.BankrollNow);
            Refresh();
        }

        void Deal()
        {
            if (!Betting) return;
            if (_practice != null)
            {
                // Played for show: the bankroll it's checked against is the practice bet's own.
                _round = new BlackjackRound(_rules, Shoe.Stacked(_practice.Cards), _practice.Bet, _practice.Bet * 4);
                _practice = null;
                _practicing = true;
                _bar.Say(null);
                AfterAction();
                return;
            }
            if (Broke) return;
            _bet = Mathf.Clamp(_bet, _rules.MinBet, MaxAffordableBet);

            bool shuffled = false;
            if (_shoe.PastCutCard)
            {
                _shoe.Shuffle();
                shuffled = true;
            }

            _round = new BlackjackRound(_rules, _shoe, _bet, _state.BankrollNow);
            _bar.Say(_round.InsuranceTooSmall ? $"Dealer shows an ace. Insurance needs a {Money(2)} bet."
                : shuffled ? "The dealer shuffles a fresh shoe." : null);
            AfterAction();
        }

        void Act(Action action)
        {
            action();
            AfterAction();
        }

        void AfterAction()
        {
            if (_round.Phase == RoundPhase.Settled && _practicing)
            {
                _practicing = false;
                _bar.Say("Practice hand, so it doesn't count.\n" + DescribeResult(_round), outcome: _round.Net);
            }
            else if (_round.Phase == RoundPhase.Settled)
            {
                _state.ApplyRoundResult(_round.Net, _sitting.TakeMinutes());
                _bar.Say(DescribeResult(_round), outcome: _round.Net);
                _bet = Mathf.Min(_bet, MaxAffordableBet);
            }
            else if (_round.CanInsure)
            {
                _bar.Say("Dealer shows an ace. Insurance?");
            }
            Refresh();
        }

        /// <summary>A control's press: ignored while the coach has another one, reported once done.</summary>
        void Press(string id, Action action)
        {
            if (_lock != null && _lock != id) return;
            action();
            ActionTaken?.Invoke(id);
        }

        void GetUp()
        {
            if (!Betting) return;
            _state.PassTime(_sitting.TakeMinutes());
            _root.SetActive(false);
            BreakPointReached?.Invoke(BreakPoint.GotUpFromTable);
        }

        // ---- Display ----

        void Refresh()
        {
            var clock = _state.Clock;
            _gameHeader.Show(Money(_state.BankrollNow), $"Best {Money(_state.BestBankroll)}",
                clock, _sitting.ClockStopped ? " (late)" : "");

            // Each total beside its cards and in its hand's window (HandWindow).
            var slots = DealtCards.Lay(_round, _spots, _cards.CardWidthAt, _handRights, out float dealerRight);
            _cards.Show(_round, slots);
            _yourRows.Clear();
            for (int h = 0; h < (_round?.Hands.Count ?? 0); h++) _yourRows.Add($"h{h}.");
            ClearChildren(_totals);
            if (_round != null)
            {
                var dealer = _round.Dealer;
                string shows = _round.DealerHoleRevealed ? dealer.Total.ToString() : Hand.CountOf(dealer.Cards[0]).ToString();
                MakeBadge(new Vector2(TotalAt(dealerRight, false), _spots.DealerCards.y), shows, active: false, bust: dealer.IsBust);

                int hands = _round.Hands.Count;
                for (int i = 0; i < hands; i++)
                {
                    var hand = _round.Hands[i];
                    string total = hand.IsSoft && !hand.IsBust && hand.Total < 21 ? $"soft {hand.Total}" : hand.Total.ToString();
                    if (hands > 1 || hand.Doubled) total += $"\n{Money(hand.Bet)}";
                    bool active = _round.Phase == RoundPhase.PlayerTurn && hands > 1 && i == _round.ActiveHandIndex;
                    MakeBadge(new Vector2(TotalAt(_handRights[i], hands > 1), _spots.PlayerCards.y), total, active, hand.IsBust);
                }
            }

            int? lastNet = _round != null && _round.Phase == RoundPhase.Settled ? _round.Net : null;
            _mood = DealerMoods.For(_lock != null, Betting, lastNet);
            if (_look.DealerAtTable != null) _tableDealerImage.sprite = _look.DealerFor(_mood);
            if (_look.Scene != null) _feltImage.sprite = _look.SceneFor(_mood);

            if (Broke && Betting && _practice == null)
                _bar.Say("You're broke. Get up and find another way back in.", stays: true);
            ShowBet();

            bool betting = Betting;
            bool insuring = !betting && _round.CanInsure;
            // At a $1 bet the ace's insurance can't be halved in whole dollars: it's shown faded,
            // saying why, until you first act, rather than only told in a popup (Mike, 2026-12-01).
            bool outOfReach = !betting && _round.InsuranceTooSmall && _round.Phase == RoundPhase.PlayerTurn
                && _round.Hands.Count == 1 && _round.Hands[0].Cards.Count == 2;
            string insurance = insuring ? $"Insurance {Money(_round.InsuranceCost)}"
                : outOfReach ? $"Insurance needs {Money(2)} bet" : null;
            _bar.ShowPlay(betting, insuring || outOfReach, insurance, declinable: insuring);
            var controls = _bar.Controls;
            // Every control starts each redraw usable, then the rules and any coach's lock narrow it.
            foreach (var control in _controls.Values) control.interactable = true;
            controls[BlackjackControls.Deal].interactable = betting && (!Broke || _practice != null);
            bool chipsOpen = betting && !Broke && _practice == null;
            foreach (int value in _chipValues)
                controls[BlackjackControls.Chip(value)].interactable = chipsOpen && _bet < MaxAffordableBet;
            controls[BlackjackControls.Clear].interactable = chipsOpen && _bet > _rules.MinBet;
            _getUpButton.interactable = betting && _practice == null;

            controls[BlackjackControls.Insurance].interactable = insuring;
            controls[BlackjackControls.NoInsurance].interactable = insuring;

            bool acting = !betting && !insuring;
            controls[BlackjackControls.Hit].interactable = acting && _round.CanHit;
            controls[BlackjackControls.Stand].interactable = acting && _round.CanStand;
            controls[BlackjackControls.Double].interactable = acting && _round.CanDouble;
            controls[BlackjackControls.Split].interactable = acting && _round.CanSplit;

            // While a teacher coaches, only the control they point at works.
            if (_lock != null)
                foreach (var control in _controls)
                    if (control.Key != _lock) control.Value.interactable = false;
            _bar.Dim();
        }

        /// <summary>
        /// The bar's readouts: your bet (a practice hand's in gold), the total of the hand you're
        /// playing, and what the dealer shows.
        /// </summary>
        /// <summary>Your bet while you bet, the stake in play during a hand; gold for the practice hand.</summary>
        void ShowBet()
        {
            int bet = _practice != null ? _practice.Bet : Betting ? _bet : _round.TotalStake;
            _bar.ShowBet(Money(bet), _practice != null || _practicing);
        }

        static string DescribeResult(BlackjackRound round)
        {
            var sb = new StringBuilder();
            for (int i = 0; i < round.Hands.Count; i++)
            {
                var hand = round.Hands[i];
                if (round.Hands.Count > 1) sb.Append($"Hand {i + 1}: ");
                sb.Append(hand.Outcome switch
                {
                    HandOutcome.Blackjack => "Blackjack!",
                    HandOutcome.Win => round.Dealer.IsBust ? "Dealer busts. You win." : "You win.",
                    HandOutcome.Push => "Push.",
                    HandOutcome.Bust => "Bust.",
                    _ => round.Dealer.IsBlackjack ? "Dealer blackjack." : "Dealer wins.",
                });
                sb.Append(' ').Append(Money(hand.Net, true)).Append('\n');
            }
            if (round.Insurance > 0)
                sb.Append("Insurance ").Append(Money(round.InsuranceNet, true)).Append('\n');
            return sb.ToString().TrimEnd();
        }

        /// <summary>The rules as a casino letters them on the felt, from the rules this table plays.</summary>
        static (string, string) PrintedRules(BlackjackRules rules) => (
            $"Blackjack pays {rules.BlackjackPayNumerator} to {rules.BlackjackPayDenominator}",
            rules.DealerHitsSoft17 ? "Dealer must hit soft 17" : "Dealer must stand on soft 17");

        /// <summary>Where a total's box starts: just right of its cards, or for a single hand no further left than the table's <see cref="TableSpots.TotalsFrom"/>.</summary>
        float TotalAt(float cardsRight, bool split) =>
            split || _spots.TotalsFrom is not float least ? cardsRight : Mathf.Max(cardsRight, least - BadgeGap);

        /// <summary>A hand's total in a dark box just right of its cards; gold for the hand you're playing.</summary>
        void MakeBadge(Vector2 leftMiddle, string label, bool active, bool bust)
        {
            bool twoLines = label.Contains("\n");
            // "soft 15" gets a wider box, the same room around it as a plain total (Mike, 2026-12-01).
            float width = label.StartsWith("soft") ? 0.1f : twoLines ? 0.075f : 0.06f;
            var size = new Vector2(width, twoLines ? 0.1f : 0.06f);
            var panel = MakeImage(_totals, "Total", Panel);
            panel.sprite = Rounded;
            panel.type = Image.Type.Sliced;
            panel.raycastTarget = false;
            OnFelt(panel.rectTransform, new Vector2(leftMiddle.x + BadgeGap + size.x / 2, leftMiddle.y), size);
            if (active)
            {
                var frame = MakeImage(panel.transform, "Active", Gold);
                frame.sprite = RoundedFrame;
                frame.type = Image.Type.Sliced;
                frame.raycastTarget = false;
                Stretch(frame.rectTransform);
            }

            var text = MakeText(panel.transform, label, 40, TextAnchor.MiddleCenter, 0);
            Stretch(text.rectTransform);
            text.rectTransform.offsetMin = new Vector2(6, 4);
            text.rectTransform.offsetMax = new Vector2(-6, -4);
            FitText(text, 44);
            text.color = bust ? CardRed : active ? Gold : Paper;
        }

        /// <summary>
        /// Pins a box to the felt by its centre and size, as fractions of the felt picture (y down
        /// from the top), so it scales and moves with the felt on every screen.
        /// </summary>
        static void OnFelt(RectTransform rect, Vector2 centre, Vector2 size)
        {
            float y = 1 - centre.y;
            Pin(rect, new Vector2(centre.x - size.x / 2, y - size.y / 2), new Vector2(centre.x + size.x / 2, y + size.y / 2),
                Vector2.zero, Vector2.zero);
        }

        static void FitText(TMP_Text text, float largest)
        {
            text.enableAutoSizing = true;
            text.fontSizeMin = 10;
            text.fontSizeMax = largest;
            text.textWrappingMode = TextWrappingModes.NoWrap;
        }

        // ---- UI construction ----

        void BuildUi()
        {
            var canvas = MakeCanvas(transform, "Table Canvas", 0);
            _root = canvas.gameObject;
            _canvasRect = (RectTransform)canvas.transform;

            // Dark behind it all; the place's plate only while the table has no picture.
            var backdrop = MakeImage(canvas.transform, "Backdrop", InkBlack);
            Stretch(backdrop.rectTransform);
            backdrop.raycastTarget = false;
            _roomImage = MakeImage(backdrop.transform, "Room", Color.white);
            _roomImage.raycastTarget = false;
            _roomFit = _roomImage.gameObject.AddComponent<CoverFit>();

            BuildFelt(canvas.transform);
            ShowScene();

            var safe = new GameObject("Safe Area", typeof(RectTransform), typeof(SafeAreaFitter));
            safe.transform.SetParent(canvas.transform, false);
            _safe = (RectTransform)safe.transform;
            Stretch(_safe);

            var header = new GameObject("Header Holder", typeof(RectTransform));
            header.transform.SetParent(_safe, false);
            AddVertical(header, 0, new RectOffset());
            _gameHeader = GameHeader.Make(header.transform, () => Press(BlackjackControls.GetUp, GetUp));
            _getUpButton = _gameHeader.Leave;
            _controls[BlackjackControls.GetUp] = _getUpButton;
            var deck = new CardDeck(_look.Deck);
            _dealerWindow = new HandWindow(_safe, deck, "Dealer's hand");
            _yourWindow = new HandWindow(_safe, deck, "Your hand", "Your hands");

            BuildBar();
            OnTurn(canvas, Rearrange);
        }

        /// <summary>
        /// The table, back to front: its picture (or until there is one a plain felt with wooden
        /// rails and a betting circle), the dealer standing behind the far rail, the rules
        /// lettered along the arc, and the layer the cards are dealt on.
        /// </summary>
        void BuildFelt(Transform canvas)
        {
            var felt = new GameObject("Felt", typeof(RectTransform));
            felt.transform.SetParent(canvas, false);
            _felt = (RectTransform)felt.transform;
            BottomLeft(_felt);

            _plainFelt = new GameObject("Plain Felt", typeof(RectTransform));
            _plainFelt.transform.SetParent(_felt, false);
            Stretch((RectTransform)_plainFelt.transform);
            float rail = 1 - _spots.RailY;
            var cloth = MakeImage(_plainFelt.transform, "Cloth", _look.FeltColour);
            Pin(cloth.rectTransform, Vector2.zero, new Vector2(1, rail), Vector2.zero, Vector2.zero);
            var farRail = MakeImage(_plainFelt.transform, "Far Rail", RailWood);
            Pin(farRail.rectTransform, new Vector2(0, rail - 0.035f), new Vector2(1, rail), Vector2.zero, Vector2.zero);
            var nearRail = MakeImage(_plainFelt.transform, "Near Rail", RailWood);
            Pin(nearRail.rectTransform, Vector2.zero, new Vector2(1, 0.035f), Vector2.zero, Vector2.zero);
            var circle = MakeImage(_plainFelt.transform, "Betting Circle", new Color(_look.PrintColour.r, _look.PrintColour.g, _look.PrintColour.b, 0.22f));
            circle.sprite = Circle;
            float diameter = _spots.BetRadius * 2;
            OnFelt(circle.rectTransform, _spots.Bet, new Vector2(diameter / _spots.Aspect, diameter));
            foreach (var image in _plainFelt.GetComponentsInChildren<Image>()) image.raycastTarget = false;

            // A 3:2 picture stands taller than the felt (TableLayout.PictureTop), its extra room
            // fading to dark at the top edge for the tallest screens.
            _feltImage = MakeImage(_felt, "Picture", Color.white);
            _feltImage.raycastTarget = false;
            _topFade = MakeImage(_feltImage.transform, "Top Fade", InkBlack);
            _topFade.sprite = Fade;
            _topFade.raycastTarget = false;
            Pin(_topFade.rectTransform, new Vector2(0, 0.9f), Vector2.one, Vector2.zero, Vector2.zero);

            // A picture narrower than a wide phone (a dealer painted in, whose head it mustn't
            // cut) fades into the dark at its sides.
            _leftFade = MakeImage(_feltImage.transform, "Left Fade", InkBlack);
            Pin(_leftFade.rectTransform, Vector2.zero, new Vector2(0.06f, 1), Vector2.zero, Vector2.zero);
            _rightFade = MakeImage(_feltImage.transform, "Right Fade", InkBlack);
            Pin(_rightFade.rectTransform, new Vector2(0.94f, 0), Vector2.one, Vector2.zero, Vector2.zero);
            _rightFade.rectTransform.localScale = new Vector3(-1, 1, 1);
            foreach (var side in new[] { _leftFade, _rightFade })
            {
                side.sprite = SideFade;
                side.raycastTarget = false;
                side.enabled = false;
            }

            // The dealer, cut off at the far rail's line so they stand behind the table; as tall
            // above the felt as the screen allows (TableLayout.Dealer).
            var cut = new GameObject("Dealer", typeof(RectTransform), typeof(RectMask2D));
            cut.transform.SetParent(_felt, false);
            _dealerCut = (RectTransform)cut.transform;
            Pin(_dealerCut, new Vector2(0, rail), Vector2.one, Vector2.zero, new Vector2(0, 4000));
            _dealerImage = MakeImage(_dealerCut, "Pose", Color.white);
            _dealerImage.raycastTarget = false;
            _dealerImage.sprite = _look.Dealer;
            _dealerImage.enabled = _look.Dealer != null && _look.DealerAtTable == null;
            BottomLeft(_dealerImage.rectTransform);

            // Or the dealer drawn for the table, over the felt, hands on its edge.
            _tableDealerImage = MakeImage(_felt, "Dealer At Table", Color.white);
            _tableDealerImage.raycastTarget = false;
            _tableDealerImage.sprite = _look.DealerAtTable;
            _tableDealerImage.enabled = _look.DealerAtTable != null;
            BottomLeft(_tableDealerImage.rectTransform);

            if (_look.Printed)
            {
                var (pays, dealer) = PrintedRules(_rules);
                MakePrint(pays, _spots.Print, new Vector2(0.34f, 0.038f), 2.2f);
                MakePrint(dealer, _spots.Print + new Vector2(0, 0.036f), new Vector2(0.27f, 0.026f), 2.0f);
            }

            // The cards lie on the felt in its perspective, under the room's light; the hands' totals over them.
            var cards = new GameObject("Cards", typeof(RectTransform));
            cards.transform.SetParent(_felt, false);
            Stretch((RectTransform)cards.transform);
            _cards = cards.AddComponent<CardLayer>();
            _cards.Init(new CardDeck(_look.Deck), _spots.Perspective(), _look.CardLight, _spots.Shoe, _spots.ShoeTurn, _spots.Tray, 12);

            var totals = new GameObject("Totals", typeof(RectTransform));
            totals.transform.SetParent(_felt, false);
            _totals = (RectTransform)totals.transform;
            Stretch(_totals);
        }

        /// <summary>The table's picture if it has one; else the place's plate behind the plain felt.</summary>
        void ShowScene()
        {
            var scene = _look.SceneFor(_mood);
            _feltImage.sprite = scene;
            // The fade is for a 3:2 picture's extra room; a dealer painted in has her hair up there.
            _topFade.enabled = _spots.HeadTop == null;
            _feltImage.enabled = scene != null;
            _plainFelt.SetActive(scene == null);
            if (scene != null)
                Pin(_feltImage.rectTransform, Vector2.zero, new Vector2(1, TableLayout.PictureTop(scene.rect.size, _spots)),
                    Vector2.zero, Vector2.zero);
            _roomFit.Show(_roomImage, scene == null ? _look.Room : null, _look.RoomFocus);
        }

        void MakePrint(string line, Vector2 centre, Vector2 size, float radius)
        {
            var text = MakeText(_felt, line, 40, TextAnchor.MiddleCenter, 0);
            text.name = "Print";
            text.fontStyle = FontStyles.UpperCase;
            text.characterSpacing = 6;
            text.color = _look.PrintColour;
            FitText(text, 60);
            OnFelt(text.rectTransform, centre, size);
            text.gameObject.AddComponent<FeltPrint>().Radius = radius;
        }

        /// <summary>The bar along the bottom (<see cref="TableBar"/>), its controls the coach's to point at.</summary>
        void BuildBar()
        {
            UnityEngine.Events.UnityAction Pressing(string id, Action action) => () => Press(id, action);
            _bar = new TableBar(_canvasRect, _chipValues, Pressing, AddChip, ClearBet, Deal,
                () => Act(_round.Hit), () => Act(_round.Stand), () => Act(_round.Double), () => Act(_round.Split),
                () => Act(_round.TakeInsurance), () => Act(_round.DeclineInsurance));
            foreach (var control in _bar.Controls) _controls[control.Key] = control.Value;
            _bar.ShowLimits(Limits());
        }

        /// <summary>
        /// The table's limits, and for a felt with no printing (Rosa's) its rules after them, since
        /// they aren't on the felt.
        /// </summary>
        string Limits()
        {
            string limits = $"{Money(_rules.MinBet)} to {Money(_rules.MaxBet)}";
            if (_look.Printed) return limits;
            string soft17 = _rules.DealerHitsSoft17 ? "hits" : "stands on";
            return $"{limits} · {soft17} soft 17 · pays {_rules.BlackjackPayNumerator} to {_rules.BlackjackPayDenominator}";
        }

        /// <summary>
        /// Portrait: the header across the top, the felt's centre column under it, the hands'
        /// windows side by side below the picture, the bar along the bottom (Mike, 2026-12-01).
        /// Landscape: the felt's whole width, the header in the top-right corner, the hands'
        /// windows down the left, the bar along the bottom (Mike, 2026-11-30).
        /// </summary>
        void Rearrange(bool landscape)
        {
            _landscape = landscape;
            var header = (RectTransform)_gameHeader.transform.parent;
            if (landscape)
                Pin(header, Vector2.one, Vector2.one, new Vector2(-LandscapeHeaderWidth - 24, -GameHeader.Height - 20), new Vector2(-24, -20));
            else
                Pin(header, new Vector2(0, 1), Vector2.one, new Vector2(0, -GameHeader.Height), Vector2.zero);
            // Portrait's windows under the picture already give each total, and the felt's would
            // stand outside the column, off screen (Rosa's, at TotalsFrom): only landscape shows them (Mike, 2026-12-01).
            _totals.gameObject.SetActive(landscape);
            // Landscape: the dealer's hand in the top-left corner, yours below it. Portrait's go under the picture (LayOut).
            if (landscape)
            {
                _dealerWindow.Place(HandWindow.Margin);
                _yourWindow.Place(HandWindow.Margin + HandWindow.OneRow + HandWindow.Gap);
            }
            LayOut();
        }

        /// <summary>Sets the felt and the dealer for the screen's shape now (<see cref="TableLayout"/>).</summary>
        void LayOut()
        {
            var screen = _canvasRect.rect.size;
            _laidOutFor = screen;
            _safeLaidOutFor = _safe.rect;
            if (screen.x <= 0 || screen.y <= 0) return;

            float bottomInset = _safe.anchorMin.y * screen.y;
            float topInset = (1 - _safe.anchorMax.y) * screen.y;
            _bar.Fit(screen.x, _safe.anchorMin.x * screen.x, (1 - _safe.anchorMax.x) * screen.x, bottomInset);
            float barTop = _bar.Taken + bottomInset;
            float top = screen.y - topInset - (_landscape ? 0 : GameHeader.Height);
            // Portrait keeps your cards above the hands' windows too.
            float band = _landscape ? barTop : barTop + WindowGap + HandWindow.CompactHeight + WindowGap;
            var scene = _feltImage.enabled ? _feltImage.sprite : null;
            float pictureTop = scene != null ? TableLayout.PictureTop(scene.rect.size, _spots) : 1;

            var felt = TableLayout.Felt(screen, _landscape, band, top, _spots, pictureTop);
            Place(_felt, felt);
            if (!_landscape) PlaceWindows(screen, felt, barTop);
            // The result in the middle of the table, between the dealer's cards and yours, either way up (Mike, 2026-12-01).
            float between = (_spots.DealerCards.y + _spots.PlayerCards.y) / 2;
            _bar.PopupAt(new Vector2(screen.x / 2, felt.y + felt.height * (1 - between)));
            bool narrow = felt.width < screen.x - 1;
            _leftFade.enabled = _rightFade.enabled = narrow;
            if (_look.DealerAtTable != null)
            {
                var size = _look.DealerAtTable.rect.size;
                var dealer = TableLayout.DealerAtTable(felt, size.x / size.y, top, _spots);
                dealer.position -= felt.position;
                Place(_tableDealerImage.rectTransform, dealer);
            }
            else if (_look.Dealer != null)
            {
                // Placed inside the cut, whose corner is the felt's left edge at the far rail.
                var size = _look.Dealer.rect.size;
                var dealer = TableLayout.Dealer(felt, size.x / size.y, top, _spots);
                dealer.position -= new Vector2(felt.x, TableLayout.Rail(felt, _spots));
                Place(_dealerImage.rectTransform, dealer);
            }
        }

        /// <summary>
        /// Portrait: the dealer's window and yours side by side just under the picture, never over
        /// your cards and never down on the bar.
        /// </summary>
        void PlaceWindows(Vector2 screen, Rect felt, float barTop)
        {
            float cardsBottom = felt.y + felt.height * (1 - TableLayout.CardsBottom(_spots));
            float windowsTop = Mathf.Clamp(felt.y, barTop + WindowGap + HandWindow.CompactHeight, Mathf.Max(barTop + WindowGap + HandWindow.CompactHeight, cardsBottom - WindowGap));
            float safeLeft = _safe.anchorMin.x * screen.x, safeRight = (1 - _safe.anchorMax.x) * screen.x;
            float half = (screen.x - safeLeft - safeRight - 2 * HandWindow.Margin - WindowGap) / 2;
            // In the safe area's own units, from its bottom-left.
            float bottom = windowsTop - HandWindow.CompactHeight - _safe.anchorMin.y * screen.y;
            _dealerWindow.PlaceCompact(HandWindow.Margin, bottom, half);
            _yourWindow.PlaceCompact(HandWindow.Margin + half + WindowGap, bottom, half);
        }

        static void BottomLeft(RectTransform rect) => rect.anchorMin = rect.anchorMax = rect.pivot = Vector2.zero;

        static void Place(RectTransform rect, Rect at)
        {
            rect.anchoredPosition = at.position;
            rect.sizeDelta = at.size;
        }
    }
}
