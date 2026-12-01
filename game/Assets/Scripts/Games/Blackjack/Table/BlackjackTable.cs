using System;
using System.Collections.Generic;
using System.Text;
using Starflare.Cards;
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
    /// drawn to the template swaps in (Mike, 2026-11-30).
    /// </summary>
    public sealed class BlackjackTable : MonoBehaviour, ICoachable
    {
        /// <summary>The controls band along the bottom in portrait, above the safe area's inset.</summary>
        const float PortraitBand = 560;

        /// <summary>The header's width in landscape, in the top-right corner clear of the dealer.</summary>
        const float LandscapeHeaderWidth = 760;

        const float ButtonHeight = 120;
        const float CardAspect = 5f / 7f;
        static readonly Color RailWood = new Color(0.17f, 0.1f, 0.06f);
        static readonly Color ChipRed = new Color(0.72f, 0.12f, 0.12f);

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
        string _message = "";

        GameObject _root;
        RectTransform _canvasRect, _safe, _felt, _dealerCut, _play, _band, _leftColumn, _betPanel, _playPanel;
        Image _roomImage, _dealerImage, _tableDealerImage, _feltImage, _topFade, _leftFade, _rightFade, _messagePanel;

        /// <summary>The dealer's look now, which picks their pose or, painted in, the table's picture.</summary>
        DealerMood _mood;
        CoverFit _roomFit;
        GameObject _plainFelt;
        GameHeader _gameHeader;
        TMP_Text _messageText, _betText, _limitsText;
        GameObject _chipsRow, _dealRow, _actionRow, _insuranceRow;
        Button _dealButton, _hitButton, _standButton, _doubleButton, _splitButton, _getUpButton;
        TMP_Text _insureLabel;
        Button[] _chipButtons;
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
            _message = "Place your bet.";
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
            if (_canvasRect.rect.size != _laidOutFor || _safe.rect != _safeLaidOutFor) LayOut();
        }

        bool Betting => _round == null || _round.Phase == RoundPhase.Settled;
        int MaxAffordableBet => Mathf.Min(_rules.MaxBet, _state.BankrollNow);
        bool Broke => _state.BankrollNow < _rules.MinBet;

        void AddChip(int value)
        {
            _bet = Mathf.Min(_bet + value, MaxAffordableBet);
            Refresh();
        }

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
                _message = "";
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
            _message = _round.InsuranceTooSmall ? $"Dealer shows an ace. Insurance needs a {Money(2)} bet."
                : shuffled ? "The dealer shuffles a fresh shoe." : "";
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
                _message = "Practice hand, so it doesn't count.\n" + DescribeResult(_round);
            }
            else if (_round.Phase == RoundPhase.Settled)
            {
                _state.ApplyRoundResult(_round.Net, _sitting.TakeMinutes());
                _message = DescribeResult(_round);
                _bet = Mathf.Min(_bet, MaxAffordableBet);
            }
            else if (_round.CanInsure)
            {
                _message = "Dealer shows an ace. Insurance?";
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

            ClearChildren(_play);
            if (_round != null)
            {
                var dealer = _round.Dealer;
                var faceUp = new bool[dealer.Cards.Count];
                for (int i = 0; i < faceUp.Length; i++) faceUp[i] = i == 0 || _round.DealerHoleRevealed;
                float right = DealRow(dealer.Cards, faceUp, _spots.DealerCards, _spots.DealerCardHeight);
                string shows = _round.DealerHoleRevealed ? dealer.Total.ToString() : Hand.CountOf(dealer.Cards[0]).ToString();
                MakeBadge(new Vector2(right, _spots.DealerCards.y), shows, active: false, bust: dealer.IsBust);

                int hands = _round.Hands.Count;
                for (int i = 0; i < hands; i++)
                {
                    var hand = _round.Hands[i];
                    float x = _spots.PlayerCards.x + (hands == 1 ? 0 : (i - (hands - 1) / 2f) * 2 * _spots.SplitOffset);
                    var spot = new Vector2(x, _spots.PlayerCards.y);
                    var up = new bool[hand.Cards.Count];
                    for (int c = 0; c < up.Length; c++) up[c] = true;
                    right = DealRow(hand.Cards, up, spot, _spots.PlayerCardHeight);
                    string total = hand.IsSoft && !hand.IsBust && hand.Total < 21 ? $"soft {hand.Total}" : hand.Total.ToString();
                    if (hands > 1 || hand.Doubled) total += $"\n{Money(hand.Bet)}";
                    bool active = _round.Phase == RoundPhase.PlayerTurn && hands > 1 && i == _round.ActiveHandIndex;
                    MakeBadge(new Vector2(right, spot.y), total, active, hand.IsBust);
                }
            }

            int? lastNet = _round != null && _round.Phase == RoundPhase.Settled ? _round.Net : null;
            _mood = DealerMoods.For(_lock != null, Betting, lastNet);
            if (_look.DealerAtTable != null) _tableDealerImage.sprite = _look.DealerFor(_mood);
            if (_look.Scene != null) _feltImage.sprite = _look.SceneFor(_mood);

            int stake = _practice != null ? _practice.Bet : Betting ? (Broke ? 0 : _bet) : _round.TotalStake;
            if (stake > 0) MakeStake(stake);

            if (Broke && Betting && _practice == null)
                _message = "You're broke. Get up and find another way back in.";
            _messageText.text = _message;
            _messagePanel.gameObject.SetActive(!string.IsNullOrEmpty(_message));

            _betText.text = _practice != null ? $"Practice hand · {Money(_practice.Bet)} on the house"
                : _practicing ? $"Practice hand · {Money(_round.TotalStake)}, doesn't count"
                : Betting ? $"Bet {Money(_bet)}" : $"In play {Money(_round.TotalStake)}";
            _betText.color = _practice != null || _practicing ? Gold : Color.white;

            bool betting = Betting;
            bool insuring = !betting && _round.CanInsure;
            _chipsRow.SetActive(betting);
            _dealRow.SetActive(betting);
            _actionRow.SetActive(!betting && !insuring);
            _insuranceRow.SetActive(insuring);
            if (insuring) _insureLabel.text = $"Insurance {Money(_round.InsuranceCost)}";
            // Every control starts each redraw usable, then the rules and any coach's lock narrow it.
            foreach (var control in _controls.Values) control.interactable = true;
            _dealButton.interactable = betting && (!Broke || _practice != null);
            foreach (var chip in _chipButtons) chip.interactable = betting && !Broke && _practice == null && _bet < MaxAffordableBet;
            _getUpButton.interactable = betting && _practice == null;

            if (!betting && !insuring)
            {
                _hitButton.interactable = _round.CanHit;
                _standButton.interactable = _round.CanStand;
                _doubleButton.interactable = _round.CanDouble;
                _splitButton.interactable = _round.CanSplit;
            }

            // While a teacher coaches, only the control they point at works.
            if (_lock != null)
                foreach (var control in _controls)
                    if (control.Key != _lock) control.Value.interactable = false;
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

        /// <summary>
        /// Deals a row of cards onto the felt, centred on a spot: side by side while they fit,
        /// then fanned closer. Returns the row's right edge, for the total beside it.
        /// </summary>
        float DealRow(IReadOnlyList<Card> cards, bool[] faceUp, Vector2 spot, float cardHeight)
        {
            float cardWidth = cardHeight * CardAspect / _spots.Aspect;
            float step = cards.Count <= 3 ? cardWidth * 1.06f : cardWidth * 2.2f / (cards.Count - 1);
            float first = spot.x - (cards.Count - 1) * step / 2;
            for (int i = 0; i < cards.Count; i++)
                MakeCard(cards[i], faceUp[i], new Vector2(first + i * step, spot.y), new Vector2(cardWidth, cardHeight));
            return first + (cards.Count - 1) * step + cardWidth / 2;
        }

        void MakeCard(Card card, bool faceUp, Vector2 spot, Vector2 size)
        {
            var image = MakeImage(_play, faceUp ? card.ToString() : "Hole card", faceUp ? Color.white : _look.CardBack);
            image.sprite = Rounded;
            image.type = Image.Type.Sliced;
            image.raycastTarget = false;
            OnFelt(image.rectTransform, spot, size);
            if (!faceUp) return;

            var text = MakeText(image.transform, card.RankLabel + "\n" + card.SuitSymbol, 56, TextAnchor.MiddleCenter, 0);
            Stretch(text.rectTransform);
            text.rectTransform.offsetMin = new Vector2(4, 4);
            text.rectTransform.offsetMax = new Vector2(-4, -4);
            FitText(text, 72);
            text.color = card.IsRed ? CardRed : CardBlack;
        }

        /// <summary>A hand's total in a dark box just right of its cards; gold for the hand you're playing.</summary>
        void MakeBadge(Vector2 leftMiddle, string label, bool active, bool bust)
        {
            bool twoLines = label.Contains("\n");
            var size = new Vector2(twoLines ? 0.075f : 0.06f, twoLines ? 0.1f : 0.06f);
            var panel = MakeImage(_play, "Total", Panel);
            panel.sprite = Rounded;
            panel.type = Image.Type.Sliced;
            panel.raycastTarget = false;
            OnFelt(panel.rectTransform, new Vector2(leftMiddle.x + 0.008f + size.x / 2, leftMiddle.y), size);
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

        /// <summary>Your stake in the betting circle: a chip, and the amount under it.</summary>
        void MakeStake(int stake)
        {
            float chip = _spots.BetRadius * 1.1f;
            var disc = MakeImage(_play, "Chip", ChipRed);
            disc.sprite = Circle;
            disc.raycastTarget = false;
            OnFelt(disc.rectTransform, _spots.Bet, new Vector2(chip / _spots.Aspect, chip));
            var inner = MakeImage(disc.transform, "Inlay", new Color(1, 1, 1, 0.85f));
            inner.sprite = Circle;
            inner.raycastTarget = false;
            Pin(inner.rectTransform, new Vector2(0.22f, 0.22f), new Vector2(0.78f, 0.78f), Vector2.zero, Vector2.zero);
            var core = MakeImage(disc.transform, "Core", ChipRed);
            core.sprite = Circle;
            core.raycastTarget = false;
            Pin(core.rectTransform, new Vector2(0.3f, 0.3f), new Vector2(0.7f, 0.7f), Vector2.zero, Vector2.zero);

            var pill = MakeImage(_play, "Stake", Panel);
            pill.sprite = Rounded;
            pill.type = Image.Type.Sliced;
            pill.raycastTarget = false;
            OnFelt(pill.rectTransform, _spots.Bet + new Vector2(0, _spots.BetRadius * 0.95f), new Vector2(0.075f, 0.05f));
            var text = MakeText(pill.transform, Money(stake), 36, TextAnchor.MiddleCenter, 0);
            Stretch(text.rectTransform);
            text.rectTransform.offsetMin = new Vector2(6, 2);
            text.rectTransform.offsetMax = new Vector2(-6, -2);
            FitText(text, 40);
            text.color = Gold;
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

            BuildMessage();

            var header = new GameObject("Header Holder", typeof(RectTransform));
            header.transform.SetParent(_safe, false);
            AddVertical(header, 0, new RectOffset());
            _gameHeader = GameHeader.Make(header.transform, () => Press(BlackjackControls.GetUp, GetUp));
            _getUpButton = _gameHeader.Leave;
            _controls[BlackjackControls.GetUp] = _getUpButton;

            BuildControls();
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

            var play = new GameObject("Cards", typeof(RectTransform));
            play.transform.SetParent(_felt, false);
            _play = (RectTransform)play.transform;
            Stretch(_play);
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

        /// <summary>
        /// What just happened, in a box over your bet: the bottom-left column in landscape, the top
        /// of the controls band in portrait. It used to stand on the far rail, over the dealer's
        /// chest (Mike, 2026-11-30).
        /// </summary>
        void BuildMessage()
        {
            _messagePanel = MakeImage(_safe, "Message", Panel);
            _messagePanel.sprite = Rounded;
            _messagePanel.type = Image.Type.Sliced;
            _messagePanel.raycastTarget = false;
            AddVertical(_messagePanel.gameObject, 0, new RectOffset(24, 24, 12, 12));
            _messageText = MakeText(_messagePanel.transform, "", 38, TextAnchor.MiddleCenter, 0);
            _messageText.color = Gold;

            var left = new GameObject("Left Column", typeof(RectTransform), typeof(ContentSizeFitter));
            left.transform.SetParent(_safe, false);
            _leftColumn = (RectTransform)left.transform;
            _leftColumn.anchorMin = _leftColumn.anchorMax = _leftColumn.pivot = Vector2.zero;
            _leftColumn.anchoredPosition = new Vector2(24, 24);
            _leftColumn.sizeDelta = new Vector2(560, 0);
            AddVertical(left, 12, new RectOffset()).GetComponent<VerticalLayoutGroup>().childAlignment = TextAnchor.LowerCenter;
            left.GetComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        }

        /// <summary>
        /// The controls in two panels: your bet and the chips, and the play (Deal, the actions,
        /// insurance). Landscape puts them in the felt's bottom corners, as in the reference
        /// (Mike, 2026-11-30); portrait stacks them in a band along the bottom.
        /// </summary>
        void BuildControls()
        {
            var band = new GameObject("Controls", typeof(RectTransform), typeof(Image));
            band.transform.SetParent(_safe, false);
            _band = (RectTransform)band.transform;
            var bandFill = band.GetComponent<Image>();
            bandFill.color = new Color(Panel.r, Panel.g, Panel.b, 0.9f);
            bandFill.raycastTarget = false;
            var bandColumn = AddVertical(band, 12, new RectOffset(24, 24, 20, 20)).GetComponent<VerticalLayoutGroup>();
            bandColumn.childAlignment = TextAnchor.LowerCenter;

            _betPanel = Group("Bet", Panel);
            _betText = MakeText(_betPanel, "", 44, TextAnchor.MiddleCenter, 56);
            _limitsText = MakeText(_betPanel, "", 28, TextAnchor.MiddleCenter, 0);
            _limitsText.color = new Color(1, 1, 1, 0.7f);
            _limitsText.text = $"{Money(_rules.MinBet)} to {Money(_rules.MaxBet)}" + (_look.Printed ? ""
                : $" · dealer {(_rules.DealerHitsSoft17 ? "hits" : "stands on")} soft 17 · blackjack pays {_rules.BlackjackPayNumerator} to {_rules.BlackjackPayDenominator}");

            var chips = MakeRow(_betPanel, "Chips");
            _chipsRow = chips.gameObject;
            _chipButtons = new Button[_chipValues.Length];
            for (int i = 0; i < _chipValues.Length; i++)
            {
                int value = _chipValues[i];
                _chipButtons[i] = Control(chips, BlackjackControls.Chip(value), "+" + Money(value), () => AddChip(value));
            }
            Control(chips, BlackjackControls.Clear, "Clear", ClearBet);

            _playPanel = Group("Play", Color.clear);
            var deal = MakeRow(_playPanel, "Deal");
            _dealRow = deal.gameObject;
            _dealButton = Control(deal, BlackjackControls.Deal, "Deal", Deal);
            _dealButton.GetComponent<Image>().color = Gold;
            _dealButton.GetComponentInChildren<TMP_Text>().color = CardBlack;

            var actions = MakeRow(_playPanel, "Actions");
            _actionRow = actions.gameObject;
            _hitButton = Control(actions, BlackjackControls.Hit, "Hit", () => Act(_round.Hit));
            _standButton = Control(actions, BlackjackControls.Stand, "Stand", () => Act(_round.Stand));
            _doubleButton = Control(actions, BlackjackControls.Double, "Double", () => Act(_round.Double));
            _splitButton = Control(actions, BlackjackControls.Split, "Split", () => Act(_round.Split));

            var insurance = MakeRow(_playPanel, "Insurance");
            _insuranceRow = insurance.gameObject;
            _insureLabel = Control(insurance, BlackjackControls.Insurance, "Insurance", () => Act(_round.TakeInsurance))
                .GetComponentInChildren<TMP_Text>();
            Control(insurance, BlackjackControls.NoInsurance, "No insurance", () => Act(_round.DeclineInsurance));
        }

        /// <summary>A column of controls that sizes to what's showing in it.</summary>
        RectTransform Group(string name, Color fill)
        {
            var panel = MakeImage(_safe, name, fill);
            panel.sprite = Rounded;
            panel.type = Image.Type.Sliced;
            panel.raycastTarget = false;
            var column = AddVertical(panel.gameObject, 12, new RectOffset(20, 20, 14, 14));
            column.GetComponent<VerticalLayoutGroup>().childAlignment = TextAnchor.LowerCenter;
            // On in landscape, where the panel stands alone in a corner; off in portrait's band, which lays it out.
            panel.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            return column;
        }

        /// <summary>
        /// Portrait: the header across the top, the felt's centre column above a band of controls.
        /// Landscape: the felt's whole width, the header in the top-right corner, the bet panel in
        /// the bottom-left and the play panel in the bottom-right.
        /// </summary>
        void Rearrange(bool landscape)
        {
            _landscape = landscape;
            var header = (RectTransform)_gameHeader.transform.parent;
            if (landscape)
            {
                Pin(header, Vector2.one, Vector2.one, new Vector2(-LandscapeHeaderWidth - 24, -GameHeader.Height - 20), new Vector2(-24, -20));
                _band.gameObject.SetActive(false);
                _leftColumn.gameObject.SetActive(true);
                Arrange(_leftColumn, _messagePanel, _betPanel);
                _betPanel.GetComponent<Image>().enabled = true;
                _betPanel.GetComponent<ContentSizeFitter>().enabled = false;
                Corner(_playPanel, new Vector2(1, 0), 820);
            }
            else
            {
                Pin(header, new Vector2(0, 1), Vector2.one, new Vector2(0, -GameHeader.Height), Vector2.zero);
                _band.gameObject.SetActive(true);
                Pin(_band, Vector2.zero, new Vector2(1, 0), Vector2.zero, new Vector2(0, PortraitBand));
                _leftColumn.gameObject.SetActive(false);
                Arrange(_band, _messagePanel, _betPanel, _playPanel);
                foreach (var panel in new[] { _betPanel, _playPanel })
                {
                    panel.GetComponent<Image>().enabled = false;
                    panel.GetComponent<ContentSizeFitter>().enabled = false;
                }
            }
            LayOut();
        }

        /// <summary>Stands a panel in a corner of the safe area, as wide as given and as tall as what's in it.</summary>
        void Corner(RectTransform panel, Vector2 corner, float width)
        {
            panel.SetParent(_safe, false);
            panel.anchorMin = panel.anchorMax = panel.pivot = corner;
            panel.anchoredPosition = new Vector2(corner.x == 0 ? 24 : -24, 24);
            panel.sizeDelta = new Vector2(width, 0);
            panel.GetComponent<Image>().enabled = false;
            panel.GetComponent<ContentSizeFitter>().enabled = true;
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
            float band = _landscape ? 0 : PortraitBand + bottomInset;
            float top = screen.y - topInset - (_landscape ? 0 : GameHeader.Height);

            var felt = TableLayout.Felt(screen, _landscape, band, top, _spots);
            Place(_felt, felt);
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

        static void BottomLeft(RectTransform rect) => rect.anchorMin = rect.anchorMax = rect.pivot = Vector2.zero;

        static void Place(RectTransform rect, Rect at)
        {
            rect.anchoredPosition = at.position;
            rect.sizeDelta = at.size;
        }

        /// <summary>A button a coach can point at by <paramref name="id"/>.</summary>
        Button Control(Transform parent, string id, string label, Action onClick)
        {
            var button = MakeButton(parent, label, () => Press(id, onClick));
            button.GetComponent<LayoutElement>().preferredHeight = ButtonHeight;
            // One line, shrinking to fit: four actions share a corner in landscape ("Double").
            var text = button.GetComponentInChildren<TMP_Text>();
            text.rectTransform.offsetMin = new Vector2(12, 0);
            text.rectTransform.offsetMax = new Vector2(-12, 0);
            FitText(text, 44);
            _controls[id] = button;
            return button;
        }
    }
}
