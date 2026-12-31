using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Starflare.Darts;
using Starflare.State;
using Starflare.Ui;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace Starflare.Tests
{
    /// <summary>
    /// The board at Kasia's: both ways up, a dart held and let go, a game thrown out to one settled
    /// round, a regular's bet taken, played and settled, and leaving.
    /// </summary>
    public class DartsTableTests
    {
        readonly List<GameObject> _made = new List<GameObject>();

        [TearDown]
        public void CleanUp()
        {
            foreach (var go in _made) Object.Destroy(go);
            _made.Clear();
        }

        /// <summary>A hand that never sways and always throws true, so a test's dart goes where it points.</summary>
        static DartsRules Steady() => new DartsRules { LooseSway = 0, SteadySway = 0, PowerLift = 0, ChallengeOdds = 2 };

        DartsTable StepUp(PlayerState state, DartsRules rules = null, double spread = DartsPlayer.Easy)
        {
            var go = new GameObject("Darts");
            _made.Add(go);
            var table = go.AddComponent<DartsTable>();
            rules ??= Steady();
            table.Init(rules, null, 0.5f);
            table.SitDown(state, new ClockPace(), new DartsNight(rules, new[] { new DartsPlayer("Leon", "", spread) }, 3));
            Canvas.ForceUpdateCanvases();
            return table;
        }

        static Button Find(DartsTable table, string name) => table.GetComponentsInChildren<Button>(true).Single(b => b.name == name);
        static void Press(DartsTable table, string name)
        {
            var button = Find(table, name);
            Assert.That(button.gameObject.activeInHierarchy, Is.True, name);
            button.onClick.Invoke();
        }

        static void Run(DartsTable table, Func<bool> until)
        {
            for (int i = 0; i < 5000 && !until(); i++) table.Tick(0.1f);
            Assert.That(until(), Is.True, $"stuck at {table.Now}");
        }

        static void Throw(DartsTable table, Bed at)
        {
            Run(table, () => table.Now == DartsTable.Step.Ready);
            table.PointAt(DartBoard.Middle(at));
            table.PickUp();
            table.Tick(0.4f);
            table.LetGo();
            Assert.That(table.Now, Is.EqualTo(DartsTable.Step.Flying));
            table.Tick(0.3f);
        }

        /// <summary>301 out in seven darts.</summary>
        static void ThrowOut301(DartsTable table)
        {
            foreach (var bed in new[] { Bed.Triple(20), Bed.Triple(20), Bed.Triple(20), Bed.Triple(20), Bed.Single(19), Bed.Single(10), Bed.Double(16) })
                Throw(table, bed);
            Run(table, () => table.Now == DartsTable.Step.Between);
        }

        [Test]
        public void TheBoard_BuildsBothWaysUp()
        {
            var table = StepUp(new PlayerState());
            Press(table, "Cricket Button");
            foreach (bool landscape in new[] { true, false })
            {
                table.Layout(landscape);
                Canvas.ForceUpdateCanvases();
                table.Tick(0.01f);
                var board = table.GetComponentInChildren<BoardView>();
                // Only the way the screen really is has the canvas's size to go by.
                if (landscape == OrientationLayout.IsLandscape) Assert.That(board.rectTransform.rect.width, Is.GreaterThan(300), "the board gets room");
                Assert.That(table.GetComponentInChildren<ScoreView>().isActiveAndEnabled, Is.True);
            }
        }

        [Test]
        public void ADart_IsHeldAndLetGo_AndCountsWhereItLands()
        {
            var table = StepUp(new PlayerState());
            Press(table, "301 Button");
            Throw(table, Bed.Triple(20));
            Assert.That(table.Game.Turn.Single(), Is.EqualTo(Bed.Triple(20)));
            Assert.That(((Game301)table.Game).Left(DartsGame.You), Is.EqualTo(241));
            Assert.That(table.GetComponentInChildren<ScoreView>().Reading(DartsGame.You), Is.EqualTo("241"));
            Assert.That(table.GetComponentsInChildren<DartView>().Length, Is.EqualTo(1));
        }

        [Test]
        public void AStrayTap_NeverCostsADart()
        {
            var table = StepUp(new PlayerState());
            Press(table, "301 Button");
            table.PickUp();
            table.Tick(0.1f);
            table.LetGo();
            Assert.That(table.Now, Is.EqualTo(DartsTable.Step.Ready));
            Assert.That(table.Game.Started, Is.False);
        }

        [Test]
        public void Dragging_MovesTheAim_AndNeverOffTheBoard()
        {
            var table = StepUp(new PlayerState());
            Press(table, "301 Button");
            table.MoveAim(new Vector2(50, 0));
            Assert.That(table.Aim.X, Is.EqualTo(0), "nothing in your hand yet");
            table.PickUp();
            table.MoveAim(new Vector2(50, 20));
            Assert.That(table.Aim.X, Is.GreaterThan(0));
            Assert.That(table.Aim.Y, Is.GreaterThan(0));
            table.MoveAim(new Vector2(9000, 0));
            Assert.That(Math.Sqrt(table.Aim.X * table.Aim.X + table.Aim.Y * table.Aim.Y), Is.LessThanOrEqualTo(DartBoard.Edge + 0.01));
        }

        [Test]
        public void AGameOnYourOwn_IsOneSettledRound_ForNothing()
        {
            var state = new PlayerState();
            int cash = state.BankrollNow, rounds = state.RoundsPlayed;
            var table = StepUp(state);
            Press(table, "301 Button");
            ThrowOut301(table);
            Assert.That(table.GamesPlayed, Is.EqualTo(1));
            Assert.That(state.RoundsPlayed, Is.EqualTo(rounds + 1));
            Assert.That(state.BankrollNow, Is.EqualTo(cash));
            Assert.That(table.Offer, Is.Not.Null, "and Leon comes over");
            Assert.That(Find(table, "Wave off Button").gameObject.activeInHierarchy, Is.True);
        }

        [Test]
        public void ABet_TakenAndWon_PaysTheStake_AndTheresNoOfferStraightAfter()
        {
            var state = new PlayerState();
            int cash = state.BankrollNow;
            var table = StepUp(state, spread: 90);
            Press(table, "301 Button");
            ThrowOut301(table);
            int stake = table.Offer.Stake;
            Press(table, "301 Button");
            Assert.That(table.Game.Stake, Is.EqualTo(stake));
            Assert.That(table.GetComponentInChildren<TalkPanel>().Line, Is.Not.Empty, "a word as you step up");
            ThrowOut301(table);
            Assert.That(state.BankrollNow, Is.EqualTo(cash + stake));
            Assert.That(table.SittingNet, Is.EqualTo(stake));
            Assert.That(table.Offer, Is.Null, "never two in a row");
            Assert.That(table.GetComponentInChildren<TalkPanel>().Title, Is.EqualTo("Leon"));
        }

        [Test]
        public void WavingThemOff_CostsNothing_AndTheBoardsYours()
        {
            var state = new PlayerState();
            int cash = state.BankrollNow;
            var table = StepUp(state);
            Press(table, "301 Button");
            ThrowOut301(table);
            Press(table, "Wave off Button");
            Assert.That(table.Offer, Is.Null);
            Press(table, "Cricket Button");
            Assert.That(table.Game.Opponent, Is.Null);
            Assert.That(state.BankrollNow, Is.EqualTo(cash));
        }

        [Test]
        public void TheirTurn_PlaysItself_AndATapHurriesIt()
        {
            var table = StepUp(new PlayerState());
            Press(table, "301 Button");
            ThrowOut301(table);
            Press(table, "Cricket Button");
            for (int i = 0; i < 3; i++) Throw(table, Bed.Single(1));
            Run(table, () => table.Now == DartsTable.Step.Theirs);
            Assert.That(table.GetComponentInChildren<TalkPanel>().Title, Is.EqualTo("Leon's Turn"));
            table.PickUp();
            Assert.That(table.Now, Is.EqualTo(DartsTable.Step.Theirs), "no dart in your hand");
            Run(table, () => table.Now == DartsTable.Step.Ready);
            Assert.That(table.Game.Thrown(DartsGame.Them), Is.EqualTo(3));
            Assert.That(table.Game.Round, Is.EqualTo(2));
        }

        [Test]
        public void LeavingABet_LosesIt_AndLeavingYourOwnGameDoesnt()
        {
            var state = new PlayerState();
            int cash = state.BankrollNow, breaks = 0;
            var table = StepUp(state);
            table.BreakPointReached += _ => breaks++;
            Press(table, "301 Button");
            ThrowOut301(table);
            int stake = table.Offer.Stake;
            Press(table, "Cricket Button");
            Throw(table, Bed.Single(20));
            Press(table, "Leave game Button");
            Assert.That(state.BankrollNow, Is.EqualTo(cash - stake));
            Assert.That(breaks, Is.EqualTo(1));

            var alone = StepUp(state);
            cash = state.BankrollNow;
            Press(alone, "301 Button");
            Throw(alone, Bed.Single(20));
            Press(alone, "Leave game Button");
            Assert.That(state.BankrollNow, Is.EqualTo(cash));
        }
    }
}
