using System.Collections.Generic;
using UnityEngine;

namespace Starflare.Cards.View
{
    /// <summary>
    /// The cards lying on a table's felt, and how they get there: dealt sliding from the shoe and
    /// settling on their spot, turned over where they lie, slid along when a hand re-centres or a
    /// split moves a card, and swept to the discard tray when the next round is dealt. The game
    /// says which cards it wants where (<see cref="Show"/>) each time it redraws; the layer works
    /// out what changed (<see cref="DealPlan"/>) and moves only those. Each card lies a little
    /// off true, as a dealer's hand leaves it, and keeps that lie while it stays.
    ///
    /// Its rectangle covers the felt picture. It never reads a game's rules: a game hands it slots.
    /// </summary>
    public sealed class CardLayer : MonoBehaviour
    {
        /// <summary>A card's slide from the shoe to its spot, in seconds.</summary>
        public const float DealSeconds = 0.34f;

        /// <summary>The time between one card dealt and the next.</summary>
        public const float Stagger = 0.2f;

        public const float TurnSeconds = 0.28f;

        /// <summary>A card sliding along the felt to a new spot.</summary>
        public const float MoveSeconds = 0.24f;

        /// <summary>Sweeping the last round's cards to the tray, fading as they go in.</summary>
        public const float DiscardSeconds = 0.42f;

        /// <summary>How far off true a dealt card may lie: across and along the felt in card widths, and turned in degrees.</summary>
        const float Wander = 0.035f;

        const float WanderTurn = 2.2f;

        /// <summary>How high a card rides off the felt mid-slide, in card widths: barely, so its shadow just opens and closes as it lands.</summary>
        const float DealArc = 0.05f;

        const float TurnArc = 0.08f;

        CardDeck _deck;
        FeltPerspective _felt;
        CardLighting _light;
        Vector2 _shoe, _tray;
        float _shoeTurn, _trayTurn;
        object _round;
        bool _restack;
        readonly System.Random _random = new System.Random();
        readonly List<Dealt> _dealt = new List<Dealt>();
        readonly List<DealPlan.Held> _held = new List<DealPlan.Held>();
        readonly List<Dealt> _heldViews = new List<Dealt>();
        readonly List<int> _discards = new List<int>();

        /// <summary>Cards jump to their spots instead of moving: for a phone that asks for less motion.</summary>
        public bool Instant { get; set; }

        /// <summary>Whether any card is still moving.</summary>
        public bool Busy
        {
            get
            {
                foreach (var d in _dealt)
                    if (d.Moving) return true;
                return false;
            }
        }

        /// <summary>The cards on the felt (not counting those on their way to the tray), back to front.</summary>
        public IEnumerable<CardView> Cards
        {
            get
            {
                foreach (var d in _dealt)
                    if (!d.Leaving) yield return d.View;
            }
        }

        public FeltPerspective Felt => _felt;

        /// <summary>
        /// The card in a slot as it is this moment (out of the shoe yet or not, how far turned),
        /// or null: for a readout that shows what's on the felt as it lands.
        /// </summary>
        public CardView Find(string key)
        {
            foreach (var d in _dealt)
                if (!d.Leaving && d.Key == key) return d.View;
            return null;
        }

        /// <param name="shoe">Where cards come from, as a picture point (off the picture is fine: they slide in from outside).</param>
        /// <param name="shoeTurn">How a card lies as it leaves the shoe, in degrees.</param>
        /// <param name="tray">Where the discard tray is.</param>
        public void Init(CardDeck deck, FeltPerspective felt, CardLighting light, Vector2 shoe, float shoeTurn, Vector2 tray, float trayTurn)
        {
            _deck = deck;
            _felt = felt;
            _light = light ?? CardLighting.Neutral;
            _shoe = shoe;
            _shoeTurn = shoeTurn;
            _tray = tray;
            _trayTurn = trayTurn;
        }

        /// <summary>A card's width at this height on the felt, facing you, as a fraction of the picture's width: for laying a hand out.</summary>
        public float CardWidthAt(float y) => _felt.CardWidthAt(y);

        /// <summary>Takes every card off the felt at once, with no sweep: for a fresh sitting.</summary>
        public void Clear()
        {
            foreach (var d in _dealt) Remove(d.View);
            _dealt.Clear();
            _round = null;
        }

        /// <summary>
        /// The cards the game wants now, in the order they're dealt. A different
        /// <paramref name="round"/> from last time sweeps the felt and deals afresh; null for no round.
        /// </summary>
        public void Show(object round, IReadOnlyList<CardSlot> slots)
        {
            bool newRound = !ReferenceEquals(round, _round);
            _round = round;

            _held.Clear();
            _heldViews.Clear();
            foreach (var d in _dealt)
            {
                if (d.Leaving) continue;
                _held.Add(new DealPlan.Held(d.Key, d.Card, d.FaceUp));
                _heldViews.Add(d);
            }
            var steps = DealPlan.Plan(_held, slots, newRound, Instant ? 0 : Stagger, Instant ? 0 : TurnSeconds * 0.7f, _discards);

            for (int i = 0; i < _discards.Count; i++) Discard(_heldViews[_discards[i]], i * 0.04f);
            for (int s = 0; s < slots.Count; s++)
            {
                var slot = slots[s];
                var step = steps[s];
                var d = step.Dealt ? Deal(slot) : _heldViews[step.From];
                d.Key = slot.Key;
                d.Order = s;
                d.Row = slot.Spot.y;
                bool turns = d.FaceUp != slot.FaceUp;
                d.FaceUp = slot.FaceUp;
                var target = Target(d, slot);
                if (step.Dealt)
                {
                    var from = new CardPose(_shoe, _shoeTurn, false);
                    d.Start(from, target, step.Delay, DealSeconds, slot.FaceUp ? 0.45f : 1, DealArc, hidden: true);
                }
                else if (turns)
                {
                    d.Start(d.Now, target, step.Delay, TurnSeconds, 0, TurnArc);
                }
                else if (!d.Target.SameAs(target))
                {
                    d.Start(d.Now, target, 0, MoveSeconds, 0, 0.02f);
                }
                d.View.Show(slot.Card, d.Now);
            }
            _restack = true;
            Tick(0);
        }

        void Update() => Tick(Time.unscaledDeltaTime);

        /// <summary>Moves every card on by this much time; the layer's own clock, so a test can step it.</summary>
        public void Tick(float seconds)
        {
            if (Instant) seconds = 1000;
            for (int i = _dealt.Count - 1; i >= 0; i--)
            {
                var d = _dealt[i];
                bool was = d.Moving;
                d.Step(seconds, _felt);
                if (d.Moving || was) d.View.Show(d.Card, d.Now);
                d.View.Alpha = d.Alpha;
                d.View.enabled = !d.Hidden;
                if (was && !d.Moving)
                {
                    _restack = true;
                    if (d.Leaving)
                    {
                        Remove(d.View);
                        _dealt.RemoveAt(i);
                    }
                }
            }
            if (_restack) Restack();
        }

        static void Remove(CardView view)
        {
            if (Application.isPlaying) Destroy(view.gameObject);
            else DestroyImmediate(view.gameObject);
        }

        Dealt Deal(CardSlot slot)
        {
            var view = CardView.Make(transform, _deck, _felt, _light);
            var d = new Dealt(view, slot.Card)
            {
                Wander = new Vector2(Spread(Wander), Spread(Wander)),
                WanderTurn = Spread(WanderTurn),
            };
            _dealt.Add(d);
            return d;
        }

        void Discard(Dealt d, float delay)
        {
            d.Leaving = true;
            var to = d.Now;
            float width = _felt.CardWidthAt(_tray.y);
            to.Spot = _tray + new Vector2(Spread(0.15f) * width, Spread(0.1f) * width * _felt.Aspect);
            to.Turn = _trayTurn + Spread(6);
            to.Lift = 0;
            d.Start(d.Now, to, Instant ? 0 : delay, DiscardSeconds, 0, 0.06f);
        }

        /// <summary>Where a slot's card lies: its spot, a little off true by the card's own wander.</summary>
        CardPose Target(Dealt d, CardSlot slot)
        {
            float width = _felt.CardWidthAt(slot.Spot.y);
            var spot = slot.Spot + new Vector2(d.Wander.x * width, d.Wander.y * width * _felt.Aspect);
            return new CardPose(spot, slot.Turn + d.WanderTurn, slot.FaceUp);
        }

        float Spread(float most) => ((float)_random.NextDouble() * 2 - 1) * most;

        /// <summary>
        /// Stacks the cards as they lie: those going to the tray underneath, then back to front
        /// down the felt, each hand in the order it was dealt, and any card still in the air on top.
        /// </summary>
        void Restack()
        {
            _restack = false;
            _dealt.Sort((a, b) =>
            {
                int byGroup = a.Layer.CompareTo(b.Layer);
                if (byGroup != 0) return byGroup;
                int byRow = a.Row.CompareTo(b.Row);
                return byRow != 0 ? byRow : a.Order.CompareTo(b.Order);
            });
            for (int i = 0; i < _dealt.Count; i++) _dealt[i].View.transform.SetSiblingIndex(i);
        }

        /// <summary>A card on the felt and its motion, the layer's view state.</summary>
        sealed class Dealt
        {
            public readonly CardView View;
            public Card Card;
            public string Key;
            public int Order;

            /// <summary>The height of its slot's row on the felt: nearer rows stack over further ones.</summary>
            public float Row;
            public bool FaceUp;
            public bool Leaving;
            public Vector2 Wander;
            public float WanderTurn;

            public CardPose Now;
            public CardPose Target;
            CardPose _from;
            float _time, _delay, _seconds, _faceFrom, _arc;
            bool _hiddenUntilStart;

            public Dealt(CardView view, Card card)
            {
                View = view;
                Card = card;
            }

            public bool Moving => _time < _delay + _seconds;

            /// <summary>Waiting in the shoe for its turn to be dealt.</summary>
            public bool Hidden => _hiddenUntilStart && _time < _delay;

            public float Alpha => Leaving ? 1 - Smooth(0.55f, 1, Progress) : 1;

            /// <summary>0 the tray-bound, 1 on the felt, 2 in the air.</summary>
            public int Layer => Leaving ? 0 : Moving && _hiddenUntilStart ? 2 : 1;

            float Progress => _seconds <= 0 ? (_time >= _delay ? 1 : 0) : Mathf.Clamp01((_time - _delay) / _seconds);

            /// <param name="faceFrom">How far through the move the card starts turning over, if it turns.</param>
            /// <param name="arc">How high it rides mid-move, in card widths.</param>
            public void Start(CardPose from, CardPose to, float delay, float seconds, float faceFrom, float arc, bool hidden = false)
            {
                _from = from;
                Target = to;
                Now = from;
                _time = 0;
                _delay = delay;
                _seconds = seconds;
                _faceFrom = faceFrom;
                _arc = arc;
                _hiddenUntilStart = hidden;
            }

            public void Step(float seconds, FeltPerspective felt)
            {
                if (!Moving) return;
                _time += seconds;
                float t = Progress;
                // Eased out: quick off the mark, settling gently onto the spot, no bounce.
                float e = 1 - (1 - t) * (1 - t) * (1 - t);
                Now.Spot = felt.Lerp(_from.Spot, Target.Spot, e);
                Now.Turn = Mathf.LerpAngle(_from.Turn, Target.Turn, e);
                Now.Scale = Mathf.Lerp(_from.Scale, Target.Scale, e);
                Now.Lift = Mathf.Lerp(_from.Lift, Target.Lift, e) + _arc * Mathf.Sin(Mathf.PI * t);
                Now.Face = Mathf.Approximately(_from.Face, Target.Face) ? Target.Face
                    : Mathf.Lerp(_from.Face, Target.Face, Smooth(_faceFrom, 1, t));
                if (!Moving) Now = Target;
            }

            static float Smooth(float from, float to, float t)
            {
                if (to <= from) return t >= to ? 1 : 0;
                float x = Mathf.Clamp01((t - from) / (to - from));
                return x * x * (3 - 2 * x);
            }
        }
    }
}
