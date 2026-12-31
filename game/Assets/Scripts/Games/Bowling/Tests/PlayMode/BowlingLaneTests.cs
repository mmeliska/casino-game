using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Starflare.Bowling;
using Starflare.Regulars;
using Starflare.Ui;
using Starflare.State;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Starflare.Tests
{
    /// <summary>
    /// A lane at Millstone Lanes: built both ways up, a whole open game tapped through to one
    /// settled round, the ball dragged along the foul line, Juan's coached frame counting for
    /// nothing, a regular's challenge taken and settled, his face and line under the lane, and getting up between games.
    /// </summary>
    public class BowlingLaneTests
    {
        readonly List<GameObject> _made = new List<GameObject>();

        [TearDown]
        public void CleanUp()
        {
            foreach (var go in _made) Object.Destroy(go);
            _made.Clear();
        }

        BowlingLane MakeLane(PlayerState state, LaneSetup setup = null, BowlingRules rules = null)
        {
            var go = new GameObject("Bowling");
            _made.Add(go);
            var lane = go.AddComponent<BowlingLane>();
            lane.Init(rules ?? new BowlingRules(), null);
            lane.SitDown(state, new ClockPace(), setup ?? new LaneSetup { Seed = 3 });
            Canvas.ForceUpdateCanvases();
            return lane;
        }

        /// <summary>
        /// Advice is there whenever you step up to throw in a game: the lane only says it was
        /// asked, and the game goes on as it was (Juan answers; Mike 2026-12-02). Never in a
        /// coached frame.
        /// </summary>
        [Test]
        public void Advice_AskedAsYouStepUp_TheGameGoesOnAsItWas()
        {
            var state = new PlayerState();
            var lane = MakeLane(state, new LaneSetup { Seed = 3, Advice = "Ask Juan for advice" });
            int asked = 0;
            lane.AdviceAsked += () => asked++;
            Assert.That(lane.CanTakeAdvice, Is.True);
            Click(lane, "Advice Button");
            Assert.That(asked, Is.EqualTo(1));
            Assert.That(lane.Now, Is.EqualTo(BowlingLane.Step.Stand));
            Assert.That(lane.Game.You.CurrentFrame, Is.EqualTo(1));

            lane.StepAway();
            Assert.That(lane.Showing, Is.False);
            int balls = lane.Game.You.Balls.Count;
            lane.StepBack();
            Assert.That(lane.Showing, Is.True);
            Assert.That(lane.Now, Is.EqualTo(BowlingLane.Step.Stand), "Back as you left it.");
            Assert.That(lane.Game.You.Balls.Count, Is.EqualTo(balls));

            BowlOne(lane);
            if (lane.Now == BowlingLane.Step.Stand) Assert.That(lane.CanTakeAdvice, Is.True, "Any ball, not just a frame's first.");

            var coached = MakeLane(new PlayerState(), new LaneSetup { Seed = 3, Advice = "Ask Juan for advice", Practice = PracticeFrame.Juans() });
            Assert.That(coached.CanTakeAdvice, Is.False, "Not in a coached frame.");
            Assert.That(Find(coached, "Advice Button").gameObject.activeSelf, Is.False);
        }

        /// <summary>With more than one ball you can switch before any throw, till the aim stops (Mike, 2026-12-18).</summary>
        [Test]
        public void SwitchingBalls_ThrowsTheOneInYourHand_AndNotOnceTheAimStops()
        {
            var lane = MakeLane(new PlayerState(), new LaneSetup
            {
                Seed = 3, Ball = BowlingBall.Reactive,
                Balls = new[] { BowlingBall.House, BowlingBall.Urethane, BowlingBall.Reactive },
            });
            var button = Find(lane, "Ball Button").GetComponent<UnityEngine.UI.Button>();
            Assert.That(button.gameObject.activeInHierarchy, Is.True);
            Assert.That(lane.Ball, Is.SameAs(BowlingBall.Reactive), "The one you started with.");
            Assert.That(lane.Picked, Is.Null);
            Click(lane, "Ball Button");
            Assert.That(lane.Ball, Is.SameAs(BowlingBall.House), "Round to the first.");
            Click(lane, "Ball Button");
            Assert.That(lane.Ball, Is.SameAs(BowlingBall.Urethane));
            Assert.That(lane.Picked, Is.SameAs(BowlingBall.Urethane));
            Assert.That(lane.Now, Is.EqualTo(BowlingLane.Step.Stand), "Switching doesn't stop the aim.");

            Click(lane, "Lane");
            Assert.That(lane.Now, Is.EqualTo(BowlingLane.Step.Hook));
            Assert.That(button.interactable, Is.False);
            Click(lane, "Ball Button");
            Assert.That(lane.Ball, Is.SameAs(BowlingBall.Urethane), "Too late to switch.");
            Click(lane, "Lane");
            Click(lane, "Lane");
            Assert.That(lane.LastDelivery.Path.Ball, Is.SameAs(BowlingBall.Urethane), "The ball that rolls.");
        }

        [Test]
        public void NoBallButton_WithOnlyTheHouseBall_OrInJuansFrame()
        {
            Assert.That(Find(MakeLane(new PlayerState()), "Ball Button").gameObject.activeSelf, Is.False);
            var coached = MakeLane(new PlayerState(), new LaneSetup
            {
                Seed = 3, Ball = BowlingBall.Urethane, Practice = PracticeFrame.Juans(),
                Balls = new[] { BowlingBall.House, BowlingBall.Urethane },
            });
            Assert.That(Find(coached, "Ball Button").gameObject.activeSelf, Is.False);
            Assert.That(coached.Ball, Is.SameAs(BowlingBall.House));
        }

        [Test]
        public void Advice_NoButton_WithNobodyToAsk()
        {
            var lane = MakeLane(new PlayerState());
            Assert.That(Find(lane, "Advice Button").gameObject.activeSelf, Is.False);
            Assert.That(lane.CanTakeAdvice, Is.False);
        }

        [Test]
        public void TheLane_BuildsBothWaysUp()
        {
            var lane = MakeLane(new PlayerState());
            foreach (bool landscape in new[] { false, true, false })
            {
                lane.Layout(landscape);
                var view = lane.GetComponentsInChildren<LaneView>(true).Single();
                Assert.That(view.gameObject.activeInHierarchy, Is.True);
                Assert.That(Find(lane, "Hook Button").gameObject.activeInHierarchy, Is.True);
                Assert.That(view.rectTransform.rect.height, Is.GreaterThan(200), "The lane gets room.");
                var frame = (RectTransform)lane.GetComponentsInChildren<Transform>(true).Single(t => t.name == "Lane Frame");
                var aim = (RectTransform)Find(lane, "Hook Button").transform;
                var corners = new Vector3[4];
                frame.GetWorldCorners(corners);
                float frameFoot = corners[0].y, frameMid = (corners[0].x + corners[2].x) / 2;
                aim.GetWorldCorners(corners);
                float aimTop = corners[1].y;
                view.rectTransform.GetWorldCorners(corners);
                float screenMid = (corners[0].x + corners[2].x) / 2;
                if (!landscape) Assert.That(aimTop, Is.LessThanOrEqualTo(frameFoot + 1), "The throw under the lane's frame.");
                if (landscape)
                {
                    // The ball waits over the bar (Mike, 2026-12-07): the throw is under the foul line.
                    float foul = view.rectTransform.TransformPoint(view.Projection.Project(0, 0)).y;
                    Assert.That(aimTop, Is.LessThanOrEqualTo(foul + 1), "The throw under the foul line.");
                    // Like the mock-up (Mike, 2026-12-06): the lane the whole width, the throw in a bar along the foot.
                    Assert.That(frameMid, Is.EqualTo(screenMid).Within(2f), "The lane centred.");
                    Assert.That(aim.rect.height, Is.GreaterThanOrEqualTo(Starflare.Ui.GlassBar.ButtonHeight - 1), "Thumb-sized.");
                    Assert.That(aim.parent.name, Is.EqualTo("Throw Row"), "In the bar's row.");
                }
            }
        }

        /// <summary>The look pass, phase 2: the light goes on over the lane's ink and under the pins, added on.</summary>
        [Test]
        public void TheGlow_IsOverTheInk_UnderThePins_AndAddedOn()
        {
            var lane = MakeLane(new PlayerState());
            var view = lane.GetComponentsInChildren<LaneView>(true).Single();
            var glow = lane.GetComponentsInChildren<LaneGlow>(true).Single(g => g.name == "Glow");
            Assert.That(glow.transform.parent, Is.SameAs(view.transform), "Drawn after the ink.");
            Assert.That(glow.Additive, Is.True, "Light, not paint.");
            Assert.That(glow.transform.GetSiblingIndex(), Is.LessThan(view.transform.Find("Pins").GetSiblingIndex()), "Under the pins.");
        }

        [Test]
        public void AFullOpenGame_ReportsOneRound_AndChargesTheFeeAndShoes()
        {
            var state = new PlayerState();
            var lane = MakeLane(state);
            int start = state.BankrollNow;
            Assert.That(lane.Now, Is.EqualTo(BowlingLane.Step.Stand));

            Assert.That(lane.GetComponentsInChildren<TMPro.TMP_Text>(true).First(t => t.name == "Cash").text, Does.Contain((start - 4).ToString()),
                "The fee's off the money shown from the start (Mike, 2026-12-07),");
            Assert.That(state.BankrollNow, Is.EqualTo(start), "though it's settled with the game.");
            int balls = 0;
            while (state.RoundsPlayed == 0 && balls < 30)
            {
                Assert.That(Find(lane, "Leave game Button").IsInteractable(), Is.True, "You can get up any time.");
                BowlOne(lane);
                balls++;
            }
            Assert.That(state.RoundsPlayed, Is.EqualTo(1));
            Assert.That(balls, Is.InRange(11, 21));
            Assert.That(state.BankrollNow, Is.EqualTo(start - 4), "$2 a game and $2 for the shoes.");
            Assert.That(lane.GamesBowled, Is.EqualTo(1));
            Assert.That(lane.Game.IsComplete, Is.True);
            Assert.That(lane.Now, Is.EqualTo(BowlingLane.Step.Between));
            Assert.That(Find(lane, "Bowl Button").GetComponentInChildren<TMP_Text>().text, Does.Contain("$2"), "The shoes are paid for the visit.");
            Assert.That(lane.GetComponentsInChildren<PathTrace>(true).Single().Path, Is.Not.Null, "The trace shows the last ball.");
        }

        [Test]
        public void EachFrame_IsCalledBig_ThenTheScoreAtTheEnd()
        {
            var state = new PlayerState();
            var lane = MakeLane(state);
            var callout = lane.GetComponentsInChildren<Callout>(true).Single();
            Assert.That(callout.Showing, Is.False);
            var sheet = lane.Game.You;
            while (sheet.CurrentFrame == 1) BowlOne(lane);
            Assert.That(callout.Showing, Is.True, "The first frame's marks go up.");
            Assert.That(callout.Big, Is.EqualTo(sheet.FrameMarks(1)));
            var rules = callout.GetComponentsInChildren<Transform>(true).Where(t => t.name == "Rules").ToList();
            Assert.That(rules[0].gameObject.activeSelf, Is.False, "The first mark stands plain.");
            Assert.That(rules[1].gameObject.activeSelf, Is.True, "The second is boxed.");
            Assert.That(lane.Now, Is.EqualTo(BowlingLane.Step.Stand), "It doesn't hold up the next throw.");

            while (state.RoundsPlayed == 0) BowlOne(lane);
            Assert.That(callout.Big, Is.EqualTo(sheet.FrameMarks(10)), "The tenth's marks first.");
            Click(lane, "Lane");
            Assert.That(callout.Big, Is.EqualTo(sheet.Score.ToString()), "Then the score, big.");
            Click(lane, "Lane");
            Assert.That(callout.Showing, Is.False, "A tap clears it.");
        }

        [Test]
        public void GettingUp_BetweenGames_RaisesTheBreakPointOnce()
        {
            var state = new PlayerState();
            var lane = MakeLane(state);
            int points = 0;
            lane.BreakPointReached += p => { Assert.That(p, Is.EqualTo(BreakPoint.GotUpFromTable)); points++; };
            while (state.RoundsPlayed == 0) BowlOne(lane);
            Click(lane, "Leave game Button");
            Click(lane, "Leave game Button");
            Assert.That(points, Is.EqualTo(1));
            Assert.That(lane.GetComponentInChildren<Canvas>(true).gameObject.activeSelf, Is.False, "The lane hides.");
            Assert.That(lane.SittingNet, Is.EqualTo(-4), "Still readable after you get up.");
        }

        /// <summary>
        /// The lane is centred on its frame, not on the screen: in landscape the frame is the
        /// left of the screen, so the middle dot is under the frame's middle, both ways up.
        /// </summary>
        [Test]
        public void DraggingTheBall_SnapsToABoard_AndStopsAtTheGutters()
        {
            var lane = MakeLane(new PlayerState());
            var view = lane.GetComponentsInChildren<LaneView>(true).Single();
            var frame = (RectTransform)lane.GetComponentsInChildren<Transform>(true).Single(t => t.name == "Lane Frame");
            var ball = lane.GetComponentsInChildren<ApproachBall>(true).Single();
            foreach (bool landscape in new[] { false, true })
            {
                lane.Layout(landscape);
                var rect = view.rectTransform.rect;
                var low = view.rectTransform.TransformPoint(rect.min);
                var high = view.rectTransform.TransformPoint(rect.max);
                float y = low.y + (high.y - low.y) * 0.05f;
                float mid = frame.TransformPoint(frame.rect.center).x;
                string way = landscape ? "landscape" : "portrait";

                ball.DragTo(new Vector2(mid + 3, y));
                Assert.That(lane.StandBoard, Is.InRange(18, 22), $"About the middle dot ({way}).");

                ball.DragTo(new Vector2(low.x - 500, y));
                Assert.That(lane.StandBoard, Is.EqualTo(39), $"Past the left gutter: board 39 for a right-hander ({way}).");
                ball.DragTo(new Vector2(high.x + 500, y));
                Assert.That(lane.StandBoard, Is.EqualTo(1), way);

                Click(lane, "Stand Left Button");
                Assert.That(lane.StandBoard, Is.EqualTo(2), $"The left arrow nudges a board toward 39 ({way}).");
            }
        }

        /// <summary>The hook's sweep starts at straight, in the middle, swinging first toward your usual hook (Mike, 2026-12-07).</summary>
        [Test]
        public void TheHook_StartsStraight_InTheMiddle()
        {
            var lane = MakeLane(new PlayerState());
            Click(lane, "Aim Button");
            Click(lane, "Aim Button");
            Assert.That(lane.Now, Is.EqualTo(BowlingLane.Step.Hook));
            var hook = Find(lane, "Hook Button").GetComponent<Meter>();
            Assert.That(hook.Running, Is.True);
            Assert.That(hook.Value, Is.EqualTo(0.5).Within(1e-9), "Straight, in the middle.");
        }

        /// <summary>The hit plays on the lane itself, not only in the close-up (Mike, 2026-12-07).</summary>
        [Test]
        public void TheHit_PlaysOnTheLane_AsWellAsInTheCloseUp()
        {
            var lane = MakeLane(new PlayerState(), new LaneSetup { Seed = 3, Practice = PracticeFrame.Juans() });
            var view = lane.GetComponentsInChildren<LaneView>(true).Single();
            Click(lane, "Aim Button");
            Click(lane, "Aim Button");
            Click(lane, "Hook Button");
            Click(lane, "Speed Button");
            Click(lane, "Lane");
            Click(lane, "Lane");
            Assert.That(lane.Now, Is.EqualTo(BowlingLane.Step.Pins), "Juan's ball reaches the pins.");
            Assert.That(view.Hit.HasValue, Is.True, "The lane shows the hit's moment.");
            Assert.That(view.Ball.HasValue, Is.True, "The ball rolls on into the rack on the lane.");
            Assert.That(lane.GetComponentsInChildren<DeckView>(true).Single().gameObject.activeSelf, Is.True, "The close-up too.");
            Click(lane, "Lane");
            Click(lane, "Lane");
            Assert.That(view.Hit.HasValue, Is.False, "At rest again after the hit.");
        }

        /// <summary>
        /// A friendly game (Raffy, the night you meet; Mike, 2026-12-14): your first game, him and
        /// you, for nothing, after Juan's frame if it's your first time.
        /// </summary>
        [Test]
        public void AFriendlyGame_IsTheFirstGame_ForNothing()
        {
            var raffy = Bowler.WithAverage("Raffy", "raffy", 150);
            var lane = MakeLane(new PlayerState(), new LaneSetup { Seed = 3, Friendly = raffy });
            Assert.That(lane.Game.Kind, Is.EqualTo(GameKind.Challenge));
            Assert.That(lane.Game.Stake, Is.EqualTo(0));
            Assert.That(lane.Game.Seats[1].Bowler, Is.SameAs(raffy));
            Assert.That(Message(lane), Does.Contain("A friendly game with Raffy"));
            Assert.That(lane.Now, Is.EqualTo(BowlingLane.Step.Stand), "You're up first.");
        }

        [Test]
        public void AFriendlyGame_AfterJuansFrame()
        {
            var state = new PlayerState();
            var raffy = Bowler.WithAverage("Raffy", "raffy", 150);
            var lane = MakeLane(state, new LaneSetup { Seed = 3, Practice = PracticeFrame.Juans(), Friendly = raffy });
            Assert.That(lane.Practicing, Is.True, "Juan's frame comes first");
            for (int ball = 0; ball < 2; ball++)
            {
                Click(lane, "Aim Button");
                Click(lane, "Aim Button");
                Click(lane, "Hook Button");
                Click(lane, "Speed Button");
                Skip(lane);
            }
            Assert.That(lane.Practicing, Is.False);
            Assert.That(lane.Game.Kind, Is.EqualTo(GameKind.Challenge));
            Assert.That(lane.Game.Stake, Is.EqualTo(0));
            Assert.That(Message(lane), Does.Contain("Your game now"));
        }

        [Test]
        public void JuansFrame_LocksAndUnlocksTheRightControls_AndCountsForNothing()
        {
            var state = new PlayerState();
            var lane = MakeLane(state, new LaneSetup { Seed = 3, Practice = PracticeFrame.Juans() });
            var taken = new List<string>();
            lane.ActionTaken += taken.Add;
            Assert.That(lane.Practicing, Is.True);
            Assert.That(lane.StandBoard, Is.EqualTo(7), "Juan's board.");

            for (int ball = 0; ball < 2; ball++)
            {
                lane.Lock("");
                lane.Lock(BowlingControls.Aim);
                foreach (var other in new[] { BowlingControls.StandLeft, BowlingControls.Hook, BowlingControls.Speed })
                    Assert.That(lane.Control(other).GetComponent<Button>().IsInteractable(), Is.False, $"{other} is locked while Juan points at the aim");
                Assert.That(lane.Control(BowlingControls.GetUp).GetComponent<Button>().IsInteractable(), Is.True, "Leave never locks");
                Click(lane, "Aim Button");
                Click(lane, "Aim Button");
                lane.Lock(BowlingControls.Hook);
                Assert.That(Find(lane, "Hook Button").IsInteractable(), Is.True);
                Click(lane, "Hook Button");
                lane.Lock(BowlingControls.Speed);
                Click(lane, "Speed Button");
                lane.Lock("");
                Assert.That(lane.LastDelivery.Throw, Is.EqualTo(PracticeFrame.Juans().Balls[ball]), "The meters snap to his numbers.");
                Skip(lane);
            }
            lane.Lock(null);

            Assert.That(taken, Is.EqualTo(new[] { BowlingControls.Aim, BowlingControls.Hook, BowlingControls.Speed, BowlingControls.Aim, BowlingControls.Hook, BowlingControls.Speed }));
            Assert.That(lane.Practicing, Is.False);
            Assert.That(Message(lane), Does.Contain("Your game now"));
            Assert.That(state.BankrollNow, Is.EqualTo(PlayerState.StartingBankroll), "No money changes hands.");
            Assert.That(state.RoundsPlayed, Is.EqualTo(0));
            Assert.That(state.Clock.TimeLabel, Is.EqualTo("8:00 PM"), "The clock doesn't move through a coached frame.");
            Assert.That(lane.Now, Is.EqualTo(BowlingLane.Step.Stand), "Then it's your game.");
        }

        [Test]
        public void JuansFrame_LeaveWorksMidThrow_EvenWhileHeTalks()
        {
            var state = new PlayerState();
            var lane = MakeLane(state, new LaneSetup { Seed = 3, Practice = PracticeFrame.Juans() });
            int points = 0;
            lane.BreakPointReached += _ => points++;
            lane.Lock("");
            var leave = lane.Control(BowlingControls.GetUp).GetComponent<Canvas>();
            Assert.That(leave.overrideSorting && leave.sortingOrder > Starflare.Ui.Coaching.TeacherLayer, Is.True, "Leave sits above his shade");
            lane.Lock(BowlingControls.Aim);
            Click(lane, "Aim Button");
            Click(lane, "Leave game Button");
            Assert.That(points, Is.EqualTo(1));
            Assert.That(state.RoundsPlayed, Is.EqualTo(0));
            Assert.That(state.BankrollNow, Is.EqualTo(PlayerState.StartingBankroll));
            lane.Lock(null);
            // A hidden canvas reads as a root one, so look once you're back on the lane.
            lane.SitDown(state, new ClockPace(), new LaneSetup { Seed = 3 });
            Assert.That(leave.overrideSorting, Is.False, "Back in the lane's canvas once the lesson's over");
        }

        [Test]
        public void GettingUpMidGame_TheFeesSpent_AndAChallengeIsConceded()
        {
            var state = new PlayerState();
            var lane = MakeLane(state);
            int start = state.BankrollNow;
            Click(lane, "Leave game Button");
            Assert.That(state.BankrollNow, Is.EqualTo(start), "Up before the first ball: nothing's owed.");

            lane.SitDown(state, new ClockPace(), new LaneSetup { Seed = 3 });
            BowlOne(lane);
            Click(lane, "Leave game Button");
            Assert.That(state.BankrollNow, Is.EqualTo(start - 4), "The lane and the shoes are paid for.");
            Assert.That(state.RoundsPlayed, Is.EqualTo(1));
            Assert.That(lane.GamesBowled, Is.EqualTo(0), "A game walked out on isn't a game bowled.");

            var chuy = Bowler.WithAverage("Chuy", "", 185);
            lane = MakeLane(state, new LaneSetup { Seed = 3, Regulars = new[] { chuy }, OwnShoes = true }, new BowlingRules { ChallengeOdds = 2 });
            int rounds = state.RoundsPlayed;
            while (state.RoundsPlayed == rounds) BowlOne(lane);
            Assert.That(lane.Offer, Is.Not.Null, "He comes over after the first game.");
            int stake = lane.Offer.Stake, before = state.BankrollNow;
            Click(lane, "Take the game Button");
            BowlOne(lane);
            Click(lane, "Leave game Button");
            Assert.That(state.BankrollNow, Is.EqualTo(before - stake), "Walking out concedes his stake.");
            Assert.That(lane.ChallengesLost, Is.EqualTo(1));
            Assert.That(lane.WalkedOutOn, Is.SameAs(chuy), "The venue's line names him.");
            Assert.That(lane.WalkedOutStake, Is.EqualTo(stake));
        }

        /// <summary>Beaten three straight, he stays done when you leave the lane and sit down again that night (Mike, 2026-12-31).</summary>
        [Test]
        public void ARegularDoneForTheNight_StaysDone_WhenYouSitDownAgain()
        {
            var state = new PlayerState();
            var rules = new BowlingRules { ChallengeOdds = 2 }; // an offer after every game that didn't follow one
            Bowler Chuy() => Bowler.WithAverage("Chuy", "", 185); // the venue makes him afresh each time
            LaneSetup Setup(Challenges<Bowler> tonight) =>
                new LaneSetup { Seed = 3, Regulars = new[] { Chuy() }, OwnShoes = true, Challenges = tonight };
            var challenges = new Challenges<Bowler>(rules, 3);
            var lane = MakeLane(state, Setup(challenges), rules);
            for (int i = 0; i < rules.StraightLossesToQuit; i++) challenges.Settled(Chuy(), Outcome.Won);
            Click(lane, "Leave game Button");

            lane.SitDown(state, new ClockPace(), Setup(challenges));
            while (state.RoundsPlayed == 0) BowlOne(lane);
            Assert.That(lane.Offer, Is.Null, "He's done for the night.");
            Click(lane, "Leave game Button");

            lane.SitDown(state, new ClockPace(), Setup(new Challenges<Bowler>(rules, 3)));
            while (state.RoundsPlayed == 1) BowlOne(lane);
            Assert.That(lane.Offer, Is.Not.Null, "Another night, he's back.");
        }

        [Test]
        public void ARegularsChallenge_IsTakenAndSettled_HisFaceUpForHisTurn()
        {
            var state = new PlayerState();
            var chuy = Bowler.WithAverage("Chuy", "", 185);
            var rules = new BowlingRules { ChallengeOdds = 2 }; // an offer after every game that didn't follow one
            var lane = MakeLane(state, new LaneSetup { Seed = 3, Regulars = new[] { chuy }, OwnShoes = true }, rules);
            while (state.RoundsPlayed == 0) BowlOne(lane);
            Assert.That(lane.Offer, Is.Not.Null);
            Assert.That(lane.Offer.Regular, Is.SameAs(chuy));
            int stake = lane.Offer.Stake;
            Assert.That(Text(lane, "Talk Title"), Is.EqualTo("Chuy"), "His face and name with the ask.");
            Assert.That(Text(lane, "Talk Line"), Does.Contain(stake == 5 ? "five" : stake == 10 ? "ten" : "twenty").IgnoreCase);
            int before = state.BankrollNow;

            Click(lane, "Take the game Button");
            Assert.That(lane.Game.Kind, Is.EqualTo(GameKind.Challenge));
            Assert.That(Find(lane, "Next Button"), Is.Null, "No button to start his ball.");
            int guard = 0;
            bool sawHisTurn = false;
            while (state.RoundsPlayed == 1 && guard++ < 80)
            {
                if (lane.Now == BowlingLane.Step.Others)
                {
                    Assert.That(Text(lane, "Talk Title"), Is.EqualTo("Chuy's Turn"));
                    Assert.That(Find(lane, "Aim Button").gameObject.activeInHierarchy, Is.False, "His turn takes the meters' place.");
                    if (!sawHisTurn) Assert.That(Text(lane, "Talk Line"), Is.Not.Empty, "He answers on his first turn.");
                    sawHisTurn = true;
                    Click(lane, "Lane");
                }
                while (lane.Now == BowlingLane.Step.Rolling || lane.Now == BowlingLane.Step.Pins) Skip(lane);
                if (lane.Now == BowlingLane.Step.Stand) BowlOne(lane);
            }
            Assert.That(state.RoundsPlayed, Is.EqualTo(2), "The challenge game is one settled round.");
            Assert.That(lane.Game.Seats[1].Sheet.IsComplete, Is.True, "Chuy bowled his ten.");
            Assert.That(state.BankrollNow - before, Is.EqualTo(lane.Game.Settle()));
            Assert.That(System.Math.Abs(state.BankrollNow - before), Is.EqualTo(stake).Or.EqualTo(0));
            Assert.That(lane.ChallengesWon + lane.ChallengesLost, Is.LessThanOrEqualTo(1));
            Assert.That(lane.Offer, Is.Null, "Never two in a row.");
            Assert.That(sawHisTurn, Is.True);
            Assert.That(Text(lane, "Talk Title"), Is.EqualTo("Chuy"), "His word on the game.");
            Assert.That(Text(lane, "Talk Line"), Is.Not.Empty);
            Assert.That(Find(lane, "Bowl Button").gameObject.activeInHierarchy, Is.False, "Continue first, then your lane.");

            Click(lane, "Continue Button");
            Assert.That(Find(lane, "Continue Button").gameObject.activeInHierarchy, Is.False);
            Assert.That(lane.GetComponentInChildren<TalkPanel>(true).gameObject.activeInHierarchy, Is.False, "He's gone back to his lane.");
            Assert.That(Find(lane, "Bowl Button").IsInteractable() && Find(lane, "Bowl Button").gameObject.activeInHierarchy, Is.True);
        }

        /// <summary>
        /// The look pass, phase 6: every block on the kit's glass with its teal edge, and a dark
        /// score sheet that still reads, light figures on dark boxes at 4.5 to 1 or better, the
        /// frame being bowled edged in gold.
        /// </summary>
        [Test]
        public void ThePanelsAreTheKits_AndTheScoreSheetReadsLightOnDark()
        {
            var lane = MakeLane(new PlayerState());
            foreach (var name in new[] { "Sheets", "Message Bar", "Throw", "Actions" })
            {
                var block = lane.GetComponentsInChildren<Transform>(true).First(t => t.name == name);
                Assert.That(block.GetComponent<Image>().sprite, Is.SameAs(Starflare.Ui.UiKit.Rounded), $"{name} is the kit's glass");
                Assert.That(block.Find("Edge"), Is.Not.Null, $"{name} has the teal edge");
            }
            Assert.That(Contrast(ScoreSheetView.Figures, ScoreSheetView.Box), Is.GreaterThanOrEqualTo(4.5));

            BowlOne(lane);
            var sheet = lane.GetComponentsInChildren<ScoreSheetView>(true).First(v => v.name == "You Sheet");
            Assert.That(sheet.gameObject.activeInHierarchy, Is.True);
            int now = lane.Game.You.CurrentFrame;
            Assert.That(sheet.transform.Find($"Frame {now}/Edge").GetComponent<Image>().color, Is.EqualTo(Starflare.Ui.UiKit.Gold), "The frame being bowled.");
            Assert.That(sheet.transform.Find($"Frame {now + 1}/Edge").GetComponent<Image>().color, Is.EqualTo(Starflare.Ui.UiKit.Edge));
            Assert.That(sheet.transform.Find("Score Box/Score").GetComponent<TMP_Text>().text, Is.EqualTo(lane.Game.You.Score.ToString()), "The score in its own box.");
            Assert.That(Find(lane, "Bowl Button").transform.Find("Edge").GetComponent<Image>().color, Is.EqualTo(Starflare.Ui.GlassBar.Coral), "Bowl is edged in coral, like Deal.");
        }

        /// <summary>WCAG's contrast ratio between two colours.</summary>
        static double Contrast(Color a, Color b)
        {
            double Channel(double v) => v <= 0.03928 ? v / 12.92 : System.Math.Pow((v + 0.055) / 1.055, 2.4);
            double Luminance(Color c) => 0.2126 * Channel(c.r) + 0.7152 * Channel(c.g) + 0.0722 * Channel(c.b);
            double la = Luminance(a), lb = Luminance(b);
            return (System.Math.Max(la, lb) + 0.05) / (System.Math.Min(la, lb) + 0.05);
        }

        /// <summary>One ball: start and stop the aim, stop the hook and speed, then skip to what's left.</summary>
        static void BowlOne(BowlingLane lane)
        {
            Click(lane, "Aim Button");
            Click(lane, "Aim Button");
            Click(lane, "Hook Button");
            Click(lane, "Speed Button");
            Skip(lane);
        }

        /// <summary>Two taps on the lane skip the ball's run, two more the pins.</summary>
        static void Skip(BowlingLane lane)
        {
            for (int i = 0; i < 2 && (lane.Now == BowlingLane.Step.Rolling || lane.Now == BowlingLane.Step.Pins); i++)
            {
                Click(lane, "Lane");
                Click(lane, "Lane");
            }
        }

        static string Message(BowlingLane lane) => Text(lane, "Message");

        static string Text(Component on, string name) =>
            on.GetComponentsInChildren<TMP_Text>(true).First(t => t.name == name).text;

        static Button Find(Component on, string name) => on.GetComponentsInChildren<Button>(true).FirstOrDefault(b => b.name == name);

        /// <summary>A tap: it only lands on a button that's on screen and usable, as on a phone.</summary>
        static void Click(Component on, string name)
        {
            var button = Find(on, name);
            if (button.IsInteractable() && button.gameObject.activeInHierarchy) button.onClick.Invoke();
        }
    }
}
