using System;
using Starflare.Blackjack;
using Starflare.Cards;
using Starflare.Cards.View;
using Starflare.State;
using Starflare.Ui;
using UnityEngine;

namespace Starflare.Game
{
    /// <summary>
    /// Kasia's back room (A1.3): one lamp over Rosa's blackjack table, a dollar to fifty. Kasia
    /// lets you in once you've done her two jobs. Your first hand at Rosa's table is a practice
    /// hand on the house: your eighteen against her ace. She coaches it over the table, and you
    /// press the real buttons she points at: deal, insurance, stand. From then on the table is
    /// the shoe's, and always fair. The table never sees the
    /// story; this room plays the scenes around it. Rosa deals Wednesday to Sunday evenings
    /// (<see cref="Hours.RosasTable"/>): the back door is there only then, and when she's done
    /// you're back out at the bar at the next break point.
    /// </summary>
    public sealed class KasiasBackRoom : MonoBehaviour
    {
        /// <summary>Rosa's table: the back room's limits, otherwise the house rules.</summary>
        static readonly BlackjackRules RosasRules = new BlackjackRules { MinBet = 1, MaxBet = 50 };

        static readonly int[] RosasChips = { 1, 5, 25 };

        const string Room = "kasia_backroom";

        /// <summary>
        /// Rosa behind her card table, the back room around her, painted into the table's picture
        /// with an expression for each moment: watching you bet, reading the cards, explaining
        /// the practice hand, the faintest nod when you win (Mike, 2026-11-30). Until the picture
        /// exists, her scene pose stands behind a plain felt. A home game, so her felt has no
        /// printing; the rules are under your bet instead.
        /// </summary>
        static BlackjackLook RosasLook()
        {
            var table = Art.Table("table_rosa");
            return new BlackjackLook
            {
                Scene = table,
                SceneReading = Art.Table("table_rosa_cards"),
                SceneTeaching = Art.Table("table_rosa_teaching"),
                ScenePleased = Art.Table("table_rosa_nod"),
                Dealer = table == null ? Art.Pose("rosa_neutral") : null,
                FeltColour = new Color(0.12f, 0.29f, 0.19f),
                Printed = false,
                Spots = table == null ? TableSpots.Template : RosasSpots(),
                Deck = Art.Deck(),
                CardLight = table == null ? CardLighting.Neutral : RosasLamp(),
            };
        }

        /// <summary>
        /// The one lamp over her table: warm, brightest on the felt between her hands and falling
        /// off towards the edges, the cards' shadows falling a little towards you (Mike, 2026-12-01).
        /// </summary>
        static CardLighting RosasLamp() => new CardLighting
        {
            Tint = new Color(1f, 0.86f, 0.68f),
            Brightness = 0.84f,
            Pool = new Vector2(0.5f, 0.68f),
            PoolRadius = 1.1f,
            Falloff = 0.4f,
            ShadowOffset = new Vector2(0.01f, 0.06f),
            ShadowSoftness = 0.07f,
            ShadowOpacity = 0.6f,
            ContactOpacity = 0.55f,
        };

        /// <summary>
        /// Measured on her wide picture (2.25:1, Mike, 2026-12-01), so a wide phone shows all of
        /// her at full width: the far edge, her cards between her hands, yours below them, the
        /// worn ring in front (under the bar in landscape). Portrait shows the column round her,
        /// her teaching hand included. Her hair reaches the top, which portrait never cuts.
        /// The cards are bigger than a real card at that distance, to read on a phone; they lie
        /// in the felt's perspective, read off the worn ring (a third as tall as it's wide), with
        /// a little over half its squash. Her shoe's mouth and her glass tray, on the far rail,
        /// are where cards come from and go (Mike, 2026-12-01).
        /// </summary>
        static TableSpots RosasSpots() => new TableSpots
        {
            Aspect = 1882f / 836f,
            RailY = 0.62f,
            DealerCards = new Vector2(0.5f, 0.72f),
            PlayerCards = new Vector2(0.5f, 0.84f),
            Bet = new Vector2(0.5f, 0.92f),
            BetRadius = 0.045f,
            // Both totals in a column just past her left hand, on your right (Mike, 2026-12-01).
            TotalsFrom = 0.645f,
            DealerCardHeight = 0.13f,
            PlayerCardHeight = 0.155f,
            FeltSquash = 0.34f,
            Tilt = 0.55f,
            Shoe = new Vector2(0.77f, 0.69f),
            ShoeTurn = -20,
            Tray = new Vector2(0.19f, 0.62f),
            ColumnLeft = 0.325f,
            ColumnRight = 0.675f,
            HeadTop = 0.02f,
        };

        /// <summary>The back room is an illegal game: a heat point the nights you sit down (Mike, 2026-11-20).</summary>
        const int HeatPerNight = 1;

        /// <summary>Your 10 and 8 against her ace with a 6 under it, at $10 on the house; then cards for any hits.</summary>
        static PracticeHand RosasFirstHand() => new PracticeHand(10,
            new Card(Rank.Ten, Suit.Spades), new Card(Rank.Ace, Suit.Hearts),
            new Card(Rank.Eight, Suit.Diamonds), new Card(Rank.Six, Suit.Clubs),
            new Card(Rank.Four, Suit.Clubs), new Card(Rank.Nine, Suit.Hearts), new Card(Rank.Two, Suit.Spades),
            new Card(Rank.King, Suit.Diamonds), new Card(Rank.Three, Suit.Hearts), new Card(Rank.Five, Suit.Spades),
            new Card(Rank.Seven, Suit.Diamonds), new Card(Rank.Queen, Suit.Clubs), new Card(Rank.Two, Suit.Hearts),
            new Card(Rank.Three, Suit.Spades), new Card(Rank.Four, Suit.Diamonds), new Card(Rank.Five, Suit.Hearts),
            new Card(Rank.Six, Suit.Spades), new Card(Rank.Seven, Suit.Clubs), new Card(Rank.Eight, Suit.Hearts),
            new Card(Rank.Nine, Suit.Spades));

        IPlaceHost _host;
        BlackjackTable _table;
        Action _backToBar;

        public void Init(IPlaceHost host, Action backToBar)
        {
            _host = host;
            _backToBar = backToBar;
            _table = gameObject.AddComponent<BlackjackTable>();
            _table.Init(RosasRules, RosasChips, RosasLook());
            _table.BreakPointReached += OnBreakPoint;
        }

        /// <summary>Through the back door: Rosa says hello (the first time, you meet her).</summary>
        public void Enter() => PlayScene(StoryContract.Knots.BackRoom, Show);

        /// <summary>The back room, between hands; once Rosa's done for the night, back out to the bar.</summary>
        void Show()
        {
            if (!Hours.RosasTable.IsOn(_host.State.Clock))
            {
                _backToBar();
                return;
            }
            _host.ShowPlace(Room,
                ("Sit down at Rosa's table", SitDown),
                (UiKit.WayOut("Back out to the bar"), () => _backToBar()));
        }

        /// <summary>Sitting down. The first time, Rosa deals you a practice hand and coaches it.</summary>
        void SitDown() => _host.LeavePlaceScreen(SitDownNow);

        void SitDownNow()
        {
            _host.State.PlayIllegalGame(KasiasTap.PlaceId, HeatPerNight);
            string plate = Art.PlateAt(Room, _host.State.Clock);
            _table.SetBackdrop(Art.Plate(plate), Art.Focus(plate));
            if (_host.Story.Flag(StoryContract.SatWithRosa))
            {
                _table.SitDown(_host.State, _host.Pace);
                return;
            }
            _table.SitDown(_host.State, _host.Pace, RosasFirstHand());
            _host.PlaySceneOver(StoryContract.Knots.RosaFirstHand, _table, () => { });
        }

        void OnBreakPoint(BreakPoint point) => PlayScene(StoryContract.Knots.RosaGetUp, Show);

        void PlayScene(string knot, Action then)
        {
            _host.Story.Set(StoryContract.Broke, _host.State.BankrollNow < _table.Rules.MinBet);
            _host.Story.Set(StoryContract.SittingNet, _table.SittingNet);
            _host.PlayScene(knot, then);
        }
    }
}
