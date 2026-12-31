using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Starflare.Bowling;
using Starflare.Game;
using Starflare.State;
using Starflare.Ui;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace Starflare.Tests
{
    /// <summary>
    /// Millstone Lanes' bowling with a stand-in city: you walk in to the clerk on shift, who asks
    /// what they can do for you (a lane, the games, equipment, watching, leaving), and out to the lanes, where Juan comes over once a visit; your first time on a lane is Juan's frame,
    /// coached over it; league night is watch-only unless a short team's asked you; the
    /// counter sells the balls and shoes once each, and the lane gets what you bought; and a sub
    /// night bowled through is three settled rounds and a night Juan counts.
    /// </summary>
    public class LanesVisitTests
    {
        const string Bowl = "Bowl";
        const string Sub = "Bowl for Chuy's team";
        const string ToLanes = "I'm just here to watch the lanes";
        static readonly string Games = GamesMenu.Label;
        static readonly string Shop = UiKit.OpensMenu("I'd like to buy some equipment");
        const string Leave = "Nothing, I'm heading back outside";
        static readonly string Info = UiKit.OpensMenu("I need some information");

        readonly List<GameObject> _made = new List<GameObject>();

        [SetUp]
        public void RightHanded() => BowlingHand.Current = Hand.Right;

        [TearDown]
        public void CleanUp()
        {
            foreach (var go in _made) Object.Destroy(go);
            _made.Clear();
        }

        (MillstoneLanes lanes, BowlingLane lane) Make(FakeHost host)
        {
            host.Story.SetMet(StoryContract.People.Juan);
            var go = new GameObject("Lanes");
            _made.Add(go);
            var lanes = go.AddComponent<MillstoneLanes>();
            var lane = go.AddComponent<BowlingLane>();
            lanes.Init(host, go.AddComponent<MillstoneBackLot>(), lane);
            lanes.Arrive();
            host.Press("Go inside");
            host.Press(ToLanes);
            return (lanes, lane);
        }

        /// <summary>From the lanes, back to the desk for a lane: the only way to one (Mike, 2026-12-03).</summary>
        static void ToALane(FakeHost host)
        {
            host.Press("Go to the counter");
            AskForALane(host);
        }

        static void At(FakeHost host, DayOfWeek weekday, int minute, Func<int, bool> dayOk = null)
        {
            var clock = host.State.Clock;
            int day = clock.Day;
            while ((DayOfWeek)(day % 7) != weekday || (day == clock.Day && clock.MinuteOfDay >= minute) || (dayOk != null && !dayOk(day))) day++;
            host.State.PassTime((day - clock.Day) * GameClock.MinutesPerDay + minute - clock.MinuteOfDay);
        }

        /// <summary>Juan takes someone on from noon till two on his days, out on the lanes.</summary>
        [Test]
        public void TheLaneShift_IsOutOnTheLanes_OnJuansAfternoons()
        {
            var host = new FakeHost();
            Checkpoints.LaneShift.Apply(host.State, host.Story);
            Make(host);
            Assert.That(host.Labels, Has.Member("Work the lane shift"));
            host.Press("Work the lane shift");
            Assert.That(host.Scenes.Last(), Is.EqualTo(StoryContract.Knots.LaneShift));
            Assert.That(host.Story.Int(StoryContract.ShiftHours), Is.EqualTo(Hours.LaneShiftHours));

            var later = new FakeHost();
            Checkpoints.LaneShift.Apply(later.State, later.Story);
            later.State.PassTime(90);
            Make(later);
            Assert.That(later.Labels, Has.No.Member("Work the lane shift"), "two o'clock: he's managed");
        }

        /// <summary>
        /// Places keep hours (time redesign): at 7:00 a.m. the Lanes are shut, so arriving shows the
        /// front, when they open, and no way in; round the back is still there, to the empty lot.
        /// </summary>
        [Test]
        public void ArrivingBeforeNine_TheLanesAreShut()
        {
            var host = new FakeHost();
            host.Story.SetMet(StoryContract.People.Juan);
            At(host, DayOfWeek.Wednesday, 7 * 60);
            var go = new GameObject("Lanes");
            _made.Add(go);
            var lanes = go.AddComponent<MillstoneLanes>();
            lanes.Init(host, go.AddComponent<MillstoneBackLot>(), go.AddComponent<BowlingLane>());

            lanes.Arrive();

            Assert.That(host.Closed, Is.True);
            Assert.That(host.View, Is.EqualTo("lanes_front"));
            Assert.That(Hours.OpensLine(lanes.OpenHours, host.State.Clock), Is.EqualTo("Opens at 9:00 AM"));
            Assert.That(host.Labels, Does.Not.Contain("Go inside"));
            Assert.That(host.Labels, Does.Contain("Go around back"));
        }

        /// <summary>
        /// Closing while you're in: watching the lanes past midnight, at the next break point the
        /// clerk on shift comes to tell you it's closing time (Mike, 2026-12-13), and you're out in
        /// the lot, shut, with round the back the way to Juan's late game.
        /// </summary>
        [Test]
        public void WaitingPastMidnight_PutsYouOutInTheLot()
        {
            var host = new FakeHost();
            At(host, DayOfWeek.Wednesday, 23 * 60 + 30);
            Make(host);
            Assert.That(host.Closed, Is.False);

            host.Press("Watch the lanes");

            Assert.That(host.Scenes.Last(), Is.EqualTo(MillstoneLanes.ClosingKnot(MillstoneLanes.ClerkOn(host.State.Clock))),
                "whoever's on the desk tells you");
            Assert.That(host.Closed, Is.True, "half past twelve: the Lanes are shut");
            Assert.That(host.View, Is.EqualTo("lanes_front"));
            Assert.That(host.Labels, Is.EqualTo(new[] { "Go around back" }));
        }

        /// <summary>
        /// In the front door, the clerk on shift greets you at the counter; out on the lanes Juan
        /// leaves you be, and you call him over when you want him (Mike, 2026-12-17).
        /// </summary>
        [Test]
        public void WalkingIn_TheClerkGreetsYou_AndOnTheLanesYouCallJuanOver()
        {
            var host = new FakeHost();
            At(host, DayOfWeek.Wednesday, 20 * 60);
            host.Story.SetMet(StoryContract.People.Juan);
            var go = new GameObject("Lanes");
            _made.Add(go);
            var lanes = go.AddComponent<MillstoneLanes>();
            lanes.Init(host, go.AddComponent<MillstoneBackLot>(), go.AddComponent<BowlingLane>());
            lanes.Arrive();
            host.Press("Go inside");
            string desk = MillstoneLanes.DeskKnot(MillstoneLanes.ClerkOn(host.State.Clock));
            Assert.That(host.Scenes, Is.EqualTo(new[] { desk }));
            Assert.That(host.View, Is.EqualTo("lanes_counter"));
            Assert.That(host.Labels, Is.EqualTo(new[] { Info, Games, Shop, ToLanes, Leave }));
            string clerk = MillstoneLanes.ClerkOn(host.State.Clock);
            Assert.That(host.Figure, Is.EqualTo(MillstoneLanes.DeskPose(clerk)), "The clerk stays at the desk while you choose.");
            host.Press(Shop);
            Assert.That(host.Figure, Is.EqualTo(MillstoneLanes.DeskPose(clerk)), "And while you shop.");
            host.Press("That's all, thanks");
            Assert.That(host.Labels, Has.No.Member("Find and talk to Juan"), "Juan's not behind the counter.");

            host.Press(ToLanes);
            Assert.That(host.Scenes, Is.EqualTo(new[] { desk }), "Juan doesn't come over on his own.");
            Assert.That(host.Labels, Has.Member("Find and talk to Juan"));
            Assert.That(host.Labels, Has.No.Member(Bowl), "A lane comes from the desk (Mike, 2026-12-03).");
            Assert.That(host.Figure, Is.Null, "Nobody standing on the lanes screen.");

            host.Press("Go to the counter");
            Assert.That(host.Scenes.Count, Is.EqualTo(1), "Back to the desk from the lanes: no second greeting.");
            host.Press(ToLanes);
            Assert.That(host.Scenes, Has.No.Member(StoryContract.Knots.Juan), "Nor coming back out.");

            StepOutside(host);
            lanes.Arrive();
            host.Press("Go inside");
            host.Press(ToLanes);
            Assert.That(host.Scenes, Has.No.Member(StoryContract.Knots.Juan), "Nor on a new visit.");

            host.Press("Find and talk to Juan");
            Assert.That(host.Scenes.Last(), Is.EqualTo(StoryContract.Knots.Juan));
        }

        /// <summary>
        /// After Kasia's wedding Juan has news, the Starflare (A1.6), so he comes over on his own,
        /// once; told, he leaves you be again (Mike, 2026-12-17).
        /// </summary>
        [Test]
        public void AfterTheWedding_JuanComesOverWithTheStarflare_Once()
        {
            var host = new FakeHost();
            At(host, DayOfWeek.Wednesday, 20 * 60);
            host.Story.Set(StoryContract.WeddingOver, true);
            var (lanes, _) = AtTheDesk(host);
            Assert.That(MillstoneLanes.JuanHasNews(host.Story), Is.True);
            host.Press(ToLanes);
            Assert.That(host.Scenes.Last(), Is.EqualTo(StoryContract.Knots.Juan), "He comes over with it.");

            host.Story.Set(StoryContract.JuanToldFlare, true);
            StepOutside(host);
            lanes.Arrive();
            host.Press("Go inside");
            int before = host.Scenes.Count(s => s == StoryContract.Knots.Juan);
            host.Press(ToLanes);
            Assert.That(host.Scenes.Count(s => s == StoryContract.Knots.Juan), Is.EqualTo(before), "Told, he leaves you be.");
        }

        /// <summary>
        /// The shift changes at 4 while you're watching the lanes: back at the desk, the new clerk
        /// introduces themselves if you've never met, once; one you've met just asks what you need
        /// (Mike, 2026-12-02).
        /// </summary>
        [TestCase(false)]
        [TestCase(true)]
        public void AShiftChange_TheNewClerkIntroducesThemselves_IfYouveNeverMet(bool metBefore)
        {
            var host = new FakeHost();
            At(host, DayOfWeek.Wednesday, Hours.DeskShiftChange - 30);
            AtTheDesk(host);
            string first = MillstoneLanes.ClerkOn(host.State.Clock);
            host.Press(ToLanes);
            host.Press("Watch the lanes");
            string next = MillstoneLanes.ClerkOn(host.State.Clock);
            Assert.That(next, Is.Not.EqualTo(first), "The shift's changed.");
            host.Story.SetMet(next, metBefore);
            int before = host.Scenes.Count;

            host.Press("Go to the counter");
            if (metBefore) Assert.That(host.Scenes.Count, Is.EqualTo(before), "Met before: straight to the desk.");
            else Assert.That(host.Scenes.Skip(before), Is.EqualTo(new[] { MillstoneLanes.DeskKnot(next) }));
            Assert.That(host.Labels, Has.Member(Games));
            Assert.That(host.Figure, Is.EqualTo(MillstoneLanes.DeskPose(next)));

            host.Press(ToLanes);
            host.Press("Go to the counter");
            Assert.That(host.Scenes.Count(k => k == MillstoneLanes.DeskKnot(next)), Is.EqualTo(metBefore ? 0 : 1), "Once.");
        }

        /// <summary>
        /// The coupons night (Mike, 2026-12-03): the clerk still greets you, and sends you out to
        /// Juan with the box; after him you're watching the lanes, and the counter is the menu,
        /// with no second greeting.
        /// </summary>
        [Test]
        public void TheCouponsNight_TheClerkGreetsYou_ThenJuanOnTheLanes()
        {
            var host = new FakeHost();
            host.Story.SetHas(StoryContract.Items.CouponBox);
            host.OnScene = knot =>
            {
                if (knot == StoryContract.Knots.Coupons) host.Story.SetMet(StoryContract.People.Juan);
            };
            var go = new GameObject("Lanes");
            _made.Add(go);
            var lanes = go.AddComponent<MillstoneLanes>();
            lanes.Init(host, go.AddComponent<MillstoneBackLot>(), go.AddComponent<BowlingLane>());
            lanes.Arrive();
            string clerk = MillstoneLanes.ClerkOn(host.State.Clock);

            host.Press("Go inside");
            Assert.That(host.Scenes, Is.EqualTo(new[] { MillstoneLanes.DeskKnot(clerk), StoryContract.Knots.Coupons }));
            Assert.That(host.Labels, Has.Member("Go to the counter"), "Out on the lanes after Juan.");
            Assert.That(host.Labels, Has.Member("Find and talk to Juan"));

            host.Press("Go to the counter");
            Assert.That(host.Scenes.Count, Is.EqualTo(2), "Already greeted tonight.");
            Assert.That(host.Labels, Has.Member(Games));
        }

        /// <summary>
        /// A short Tuesday that's also your coupons night: Chuy's team doesn't ask you to sub
        /// (Mike, 2026-12-03). The next short Tuesday, they do.
        /// </summary>
        [Test]
        public void TheCouponsNight_NoSubAsk_EvenOnAShortTuesday()
        {
            var host = new FakeHost();
            At(host, DayOfWeek.Tuesday, MillstoneLanes.SubAskFrom + 15, MillstoneLanes.ShortTuesday);
            host.Story.SetHas(StoryContract.Items.CouponBox);
            host.OnScene = knot =>
            {
                if (knot != StoryContract.Knots.Coupons) return;
                host.Story.SetMet(StoryContract.People.Juan);
                host.Story.Set(StoryContract.CouponsDay, host.State.Clock.Day);
            };
            var go = new GameObject("Lanes");
            _made.Add(go);
            var lanes = go.AddComponent<MillstoneLanes>();
            lanes.Init(host, go.AddComponent<MillstoneBackLot>(), go.AddComponent<BowlingLane>());
            lanes.Arrive();
            Assert.That(MillstoneLanes.ShortTonight(host.State.Clock), Is.True, "A team's short tonight.");

            host.Press("Go inside");
            Assert.That(host.Scenes, Has.No.Member(StoryContract.Knots.LeagueSubAsk));
            Assert.That(host.Labels, Has.No.Member(Sub));
            host.Press("Go to the counter");
            host.Press(ToLanes);
            Assert.That(host.Scenes, Has.No.Member(StoryContract.Knots.LeagueSubAsk), "Not later that night either.");

            At(host, DayOfWeek.Tuesday, MillstoneLanes.SubAskFrom + 15, MillstoneLanes.ShortTuesday);
            Assert.That(MillstoneLanes.SubAskDue(host.Story, host.State.Clock), Is.True, "The next short Tuesday, they ask.");
        }

        /// <summary>
        /// From midnight Juan's out back running the late game, after the Lanes close: the doors
        /// are shut, and round the back is where he is.
        /// </summary>
        [Test]
        public void DuringTheLateGame_TheLanesAreShut_AndJuansOutBack()
        {
            var host = new FakeHost();
            host.Story.SetMet(StoryContract.People.Juan);
            At(host, DayOfWeek.Thursday, 30); // Wednesday's late night
            var go = new GameObject("Lanes");
            _made.Add(go);
            var lanes = go.AddComponent<MillstoneLanes>();
            lanes.Init(host, go.AddComponent<MillstoneBackLot>(), go.AddComponent<BowlingLane>());

            lanes.Arrive();
            Assert.That(host.Closed, Is.True);
            Assert.That(host.Labels, Does.Not.Contain("Go inside"));

            host.Press("Go around back");
            Assert.That(host.Scenes, Is.EqualTo(new[] { StoryContract.Knots.BackLot }), "Juan's out with the chalk");
            Assert.That(host.Labels, Does.Contain("Step into the circle"));
        }

        /// <summary>
        /// Your first game ever: getting your lane, the clerk fetches Juan and says he'll walk you
        /// through a shot; then his coached frame, over the lane (Mike, 2026-12-02).
        /// </summary>
        [Test]
        public void FirstTimeBowling_TheClerkFetchesJuan_AndHeWalksYouThroughAShot()
        {
            var host = new FakeHost();
            At(host, DayOfWeek.Wednesday, 20 * 60);
            var (_, lane) = AtTheDesk(host);
            host.Story.Set(StoryContract.BowledAtLanes, false);
            string clerk = MillstoneLanes.ClerkOn(host.State.Clock);
            AskForALane(host);
            Assert.That(host.Story.Flag(StoryContract.FirstFrameWithJuan), Is.True, "The clerk's lines fetch Juan.");
            Assert.That(host.Scenes.Skip(host.Scenes.Count - 3), Is.EqualTo(new[]
            {
                MillstoneLanes.LaneCostKnot(clerk), MillstoneLanes.YourLaneKnot(clerk), StoryContract.Knots.JuanFirstFrame,
            }));
            Assert.That(host.Coached, Is.SameAs(lane));
            Assert.That(lane.Practicing, Is.True);
            Assert.That(lane.Ball, Is.SameAs(BowlingBall.House));
        }

        /// <summary>
        /// Raffy (A1.3, moved from night one; Mike, 2026-12-14): your first time out on the lanes after
        /// the coupons, he's on the next lane; say yes to his friendly game and you're on his lane,
        /// Juan's frame first if you've never bowled, for nothing.
        /// </summary>
        [Test]
        public void FirstTimeOnTheLanes_RaffyMeetsYou_AndHisFriendlyGameCostsNothing()
        {
            var host = NoRaffyYet();
            At(host, DayOfWeek.Wednesday, 20 * 60);
            host.OnScene = knot =>
            {
                if (knot != StoryContract.Knots.RaffyMeets) return;
                host.Story.SetMet(StoryContract.People.Raffy);
                host.Story.Set(StoryContract.MetRaffyDay, host.State.Clock.Day);
                host.Story.Set(StoryContract.RaffyBowls, true);
            };
            int cash = host.State.BankrollNow;
            var (_, lane) = Make(host);
            Assert.That(host.Scenes, Has.Member(StoryContract.Knots.RaffyMeets));
            Assert.That(host.Scenes, Has.No.Member(StoryContract.Knots.Juan), "Raffy's scene is Juan's for the visit.");
            Assert.That(host.Scenes.Last(), Is.EqualTo(StoryContract.Knots.JuanFirstFrame));
            Assert.That(lane.Practicing, Is.True);
            Assert.That(host.Story.Flag(StoryContract.RaffyBowls), Is.False);
            Assert.That(host.State.BankrollNow, Is.EqualTo(cash), "No lane fee: it's his lane.");
        }

        /// <summary>Tell him another time: you're left watching, and he doesn't ask again.</summary>
        [Test]
        public void RaffyMeetsYou_AnotherTime_LeavesYouWatching()
        {
            var host = NoRaffyYet();
            At(host, DayOfWeek.Wednesday, 20 * 60);
            host.OnScene = knot =>
            {
                if (knot != StoryContract.Knots.RaffyMeets) return;
                host.Story.SetMet(StoryContract.People.Raffy);
                host.Story.Set(StoryContract.MetRaffyDay, host.State.Clock.Day);
            };
            Make(host);
            Assert.That(host.Scenes.Count(s => s == StoryContract.Knots.RaffyMeets), Is.EqualTo(1));
            Assert.That(host.View, Is.EqualTo(MillstoneLanes.LanesView(host.State.Clock)));
            host.Press("Go to the counter");
            AskForALane(host);
            Assert.That(host.Scenes.Count(s => s == StoryContract.Knots.RaffyMeets), Is.EqualTo(1));
        }

        /// <summary>Not the night you brought the coupons, and not while the league has the lanes.</summary>
        [Test]
        public void Raffy_NotOnTheCouponsNight_NorLeagueNight()
        {
            var host = NoRaffyYet();
            At(host, DayOfWeek.Tuesday, 20 * 60);
            host.Story.SetMet(StoryContract.People.Juan);
            Assert.That(RaffysEnvelope.MeetsRaffyToday(host.Story, host.State.Clock), Is.False, "league night");
            host.State.PassTime(GameClock.MinutesPerDay);
            Assert.That(RaffysEnvelope.MeetsRaffyToday(host.Story, host.State.Clock), Is.True);
            host.Story.Set(StoryContract.CouponsDay, host.State.Clock.Day);
            Assert.That(RaffysEnvelope.MeetsRaffyToday(host.Story, host.State.Clock), Is.False, "coupons night");
        }

        /// <summary>A couple of days after you met, going inside, he's back with the envelope.</summary>
        [Test]
        public void TwoDaysOn_RaffyLeavesYouTheEnvelope()
        {
            var host = NoRaffyYet();
            host.Story.SetMet(StoryContract.People.Raffy);
            At(host, DayOfWeek.Wednesday, 20 * 60);
            host.Story.Set(StoryContract.MetRaffyDay, host.State.Clock.Day - 1);
            host.Story.Set(StoryContract.BowledAtLanes, true);
            host.OnScene = knot =>
            {
                if (knot != StoryContract.Knots.RaffyHandsOff) return;
                host.Story.SetHas(StoryContract.Items.RaffyEnvelope);
                host.Story.Set(StoryContract.EnvelopeDay, host.State.Clock.Day);
            };
            Make(host);
            Assert.That(host.Scenes, Has.No.Member(StoryContract.Knots.RaffyHandsOff), "one day on");

            host.State.PassTime(GameClock.MinutesPerDay);
            StepOutside(host);
            host.Press("Go inside");
            host.Press(ToLanes);
            Assert.That(host.Scenes.Count(s => s == StoryContract.Knots.RaffyHandsOff), Is.EqualTo(1));
        }

        static FakeHost NoRaffyYet()
        {
            var host = new FakeHost();
            host.Story.SetMet(StoryContract.People.Raffy, false);
            host.Story.Set(StoryContract.EnvelopeDay, 0);
            return host;
        }

        /// <summary>After that, no walkthrough: the clerk just gives you your lane.</summary>
        [Test]
        public void AfterYourFirstGame_NoWalkthrough()
        {
            var host = new FakeHost();
            At(host, DayOfWeek.Wednesday, 20 * 60);
            var (_, lane) = AtTheDesk(host);
            AskForALane(host);
            Assert.That(host.Story.Flag(StoryContract.FirstFrameWithJuan), Is.False);
            Assert.That(host.Scenes, Has.No.Member(StoryContract.Knots.JuanFirstFrame));
            Assert.That(lane.Practicing, Is.False);
        }

        /// <summary>
        /// "Ask Juan for advice" mid-game: you step off the lane to Juan and his questions, the
        /// game waiting, and come back to it as you left it (Mike, 2026-12-02).
        /// </summary>
        [Test]
        public void AskJuanForAdvice_YouStepAwayToHisQuestions_AndBackToYourGame()
        {
            var host = new FakeHost();
            At(host, DayOfWeek.Wednesday, 20 * 60);
            host.Story.Set(StoryContract.BowledAtLanes, true);
            var (_, lane) = Make(host);
            ToALane(host);
            Assert.That(lane.CanTakeAdvice, Is.True);
            bool awayDuringScene = false;
            host.OnScene = knot => { if (knot == StoryContract.Knots.JuanAdvice) awayDuringScene = !lane.Showing; };
            Click(lane, "Advice Button");
            Assert.That(host.Scenes.Last(), Is.EqualTo(StoryContract.Knots.JuanAdvice));
            Assert.That(awayDuringScene, Is.True, "The lane's put away while you talk.");
            Assert.That(lane.Showing, Is.True, "And back after.");
            Assert.That(lane.Practicing, Is.False, "No walkthrough, just answers.");
            Assert.That(lane.Now, Is.EqualTo(BowlingLane.Step.Stand));
            Assert.That(lane.Game.You.CurrentFrame, Is.EqualTo(1));
        }

        /// <summary>You can walk out of Juan's first frame any time; it counts for nothing, so he walks you through next time.</summary>
        [Test]
        public void JuansFirstFrame_YouCanGetUpAnyTime_AndHeWalksYouThroughNextTime()
        {
            var host = new FakeHost();
            At(host, DayOfWeek.Wednesday, 20 * 60);
            var (_, lane) = Make(host);
            ToALane(host);
            Assert.That(host.Scenes.Last(), Is.EqualTo(StoryContract.Knots.JuanFirstFrame));
            lane.Lock(""); // Juan's talking
            Click(lane, "Leave game Button");
            Assert.That(host.Scenes.Last(), Is.EqualTo(StoryContract.Knots.BowlGetUp));
            Assert.That(host.Story.Flag(StoryContract.BowledAtLanes), Is.False);
            Assert.That(host.State.RoundsPlayed, Is.EqualTo(0));

            lane.Lock(null);
            ToALane(host);
            Assert.That(host.Scenes.Last(), Is.EqualTo(StoryContract.Knots.JuanFirstFrame));
            Assert.That(lane.Practicing, Is.True);
        }

        [Test]
        public void LeagueNight_IsWatchOnly_UnlessATeamAskedYou()
        {
            var host = new FakeHost();
            At(host, DayOfWeek.Tuesday, 20 * 60, d => !MillstoneLanes.ShortTuesday(d));
            Make(host);
            Assert.That(host.Labels, Has.No.Member(Bowl));
            Assert.That(host.Labels, Has.No.Member(Sub));
            Assert.That(host.Labels, Has.Member("Watch the lanes"));

            host.State.PassTime(2 * 60 + 5);
            StepOutside(host);
            host.Press("Go inside");
            Assert.That(host.Labels, Has.Member(Games), "After the last frame the lanes open again.");
        }

        [Test]
        public void TheCounter_SellsEachThingOnce_AndTheLaneGetsWhatYouBought()
        {
            var host = new FakeHost();
            At(host, DayOfWeek.Wednesday, 20 * 60);
            host.Story.Set(StoryContract.BowledAtLanes, true);
            var (_, lane) = Make(host);
            int cash = host.State.BankrollNow;

            host.Press("Go to the counter");
            host.Press(Shop);
            Assert.That(host.Labels, Has.Member("I'll take the urethane ball, $40"));
            Assert.That(host.Labels, Has.Member("I'll take a pair of shoes, $30"));
            host.Press("I'll take the urethane ball, $40");
            Assert.That(host.State.BankrollNow, Is.EqualTo(cash - 40));
            Assert.That(host.Labels, Has.No.Member("I'll take the urethane ball, $40"), "Gone once bought.");
            Assert.That(host.Labels, Has.Member("I'll take the reactive ball, $120"));
            host.Press("I'll take a pair of shoes, $30");
            Assert.That(host.State.BankrollNow, Is.EqualTo(cash - 70));
            Assert.That(host.Labels.Any(l => l.Contains("shoes")), Is.False);

            host.Press("That's all, thanks");
            AskForALane(host);
            Assert.That(lane.Ball, Is.SameAs(BowlingBall.Urethane), "The ball you own.");
            Assert.That(lane.Game.Fee, Is.EqualTo(2), "Your own shoes: no rental.");
        }

        /// <summary>
        /// What you can't pay for yet stays on the counter, faint, and can't be taken (Mike,
        /// 2026-12-22, #29): the urethane ball leaves you short for the reactive, but it's still there.
        /// </summary>
        [Test]
        public void WhatYouCantAffordYet_IsOnTheCounter_ButCantBeTaken()
        {
            var host = new FakeHost();
            At(host, DayOfWeek.Wednesday, 20 * 60);
            host.Story.Set(StoryContract.BowledAtLanes, true);
            host.State.Spend(host.State.BankrollNow - 60);
            Make(host);
            host.Press("Go to the counter");
            host.Press(Shop);
            Assert.That(host.CanPress("I'll take the urethane ball, $40"), Is.True);
            Assert.That(host.CanPress("I'll take the reactive ball, $120"), Is.False, "Short for it, but it's there.");
            host.Press("I'll take the urethane ball, $40");
            Assert.That(host.Labels, Has.Member("I'll take the reactive ball, $120"), "Still for sale after the urethane.");
            Assert.That(host.CanPress("I'll take the reactive ball, $120"), Is.False);
            Assert.That(host.CanPress("I'll take a pair of shoes, $30"), Is.False, "$20 left.");

            host.State.Earn(200);
            host.Press("That's all, thanks");
            host.Press(Shop);
            Assert.That(host.CanPress("I'll take the reactive ball, $120"), Is.True);
        }

        /// <summary>You keep every ball you buy, and the one you pick stays in your hand for the visit (Mike, 2026-12-18).</summary>
        [Test]
        public void BuyingTheSecondBall_KeepsTheFirst_AndTheLaneHasThemAll()
        {
            var host = new FakeHost();
            At(host, DayOfWeek.Wednesday, 20 * 60);
            host.Story.Set(StoryContract.BowledAtLanes, true);
            host.State.Earn(500);
            var (_, lane) = Make(host);
            host.Press("Go to the counter");
            host.Press(Shop);
            host.Press("I'll take the reactive ball, $120");
            Assert.That(host.Labels, Has.Member("I'll take the urethane ball, $40"), "Still for sale.");
            host.Press("I'll take the urethane ball, $40");
            Assert.That(host.Story.Has(StoryContract.Items.ReactiveBall), Is.True);
            Assert.That(host.Story.Has(StoryContract.Items.UrethaneBall), Is.True);
            host.Press("That's all, thanks");

            AskForALane(host);
            Assert.That(lane.Ball, Is.SameAs(BowlingBall.Urethane), "The one you just bought.");
            Click(lane, "Ball Button");
            Assert.That(lane.Ball, Is.SameAs(BowlingBall.Reactive));
            Click(lane, "Ball Button");
            Assert.That(lane.Ball, Is.SameAs(BowlingBall.House));
            Click(lane, "Leave game Button");
            host.Press("Go to the counter");
            AskForALane(host);
            Assert.That(lane.Ball, Is.SameAs(BowlingBall.House), "The one you last picked, this visit.");
        }

        /// <summary>You said yes to Juan's text: he puts you on his lane, past the desk and for nothing (Mike, 2026-12-18).</summary>
        [Test]
        public void TheGameJuanTextedAbout_PutsYouOnHisLane_Free_AndOnce()
        {
            var host = new FakeHost();
            At(host, Hours.JuanGameDay, Hours.JuanGameAt);
            host.Story.Set(StoryContract.BowledAtLanes, true);
            host.Story.Set(StoryContract.JuanGameDay, host.State.Clock.Day);
            int cash = host.State.BankrollNow;
            host.Story.SetMet(StoryContract.People.Juan);
            var go = new GameObject("Lanes");
            _made.Add(go);
            var lanes = go.AddComponent<MillstoneLanes>();
            var lane = go.AddComponent<BowlingLane>();
            lanes.Init(host, go.AddComponent<MillstoneBackLot>(), lane);
            lanes.Arrive();
            host.Press("Go inside");

            Assert.That(host.Scenes.Count(s => s == StoryContract.Knots.JuanGame), Is.EqualTo(1));
            Assert.That(lane.Game, Is.Not.Null, "you're on a lane");
            Assert.That(host.State.BankrollNow, Is.EqualTo(cash), "no money");
            Assert.That(host.Story.Int(StoryContract.JuanGameDay), Is.Zero, "you showed");
        }

        [Test]
        public void ShortTuesday_TheAskComesOnce_AndASubNightBowledThroughCountsForJuan()
        {
            var host = new FakeHost();
            At(host, DayOfWeek.Tuesday, 18 * 60 + 45, MillstoneLanes.ShortTuesday);
            host.Story.Set(StoryContract.BowledAtLanes, true);
            int day = host.State.Clock.Day;
            host.OnScene = knot =>
            {
                // What the ink does: the ask marks the day, and saying yes marks tonight.
                if (knot == StoryContract.Knots.LeagueSubAsk)
                {
                    host.Story.Set(StoryContract.SubAskedDay, day);
                    host.Story.Set(StoryContract.SubTonightDay, day);
                }
                if (knot == StoryContract.Knots.BowlShirts) host.Story.Set(StoryContract.ShirtsAsked, true);
            };
            var (_, lane) = Make(host);
            Assert.That(host.Scenes.Skip(1), Is.EqualTo(new[] { StoryContract.Knots.LeagueSubAsk }), "The ask is Juan's: he doesn't come over as well.");
            Assert.That(host.Labels, Has.Member(Sub));
            StepOutside(host);
            host.Press("Go inside");
            host.Press(ToLanes);
            Assert.That(host.Scenes.Count(s => s == StoryContract.Knots.LeagueSubAsk), Is.EqualTo(1), "Asked once a night.");

            int cash = host.State.BankrollNow;
            host.Press(Sub);
            Assert.That(lane.Game.Kind, Is.EqualTo(GameKind.League));
            Assert.That(lane.Practicing, Is.False);
            int guard = 0;
            while (lane.Now != BowlingLane.Step.Over && guard++ < 2000)
            {
                if (lane.Now == BowlingLane.Step.Between) Click(lane, "Bowl Button");
                else if (lane.Now == BowlingLane.Step.Others) Click(lane, "Lane");
                else if (lane.Now == BowlingLane.Step.Stand) BowlOne(lane);
                Skip(lane);
            }
            Assert.That(lane.FinishedNight, Is.True);
            Assert.That(host.State.RoundsPlayed, Is.EqualTo(3), "Each game is a settled round.");
            Assert.That(Math.Abs(host.State.BankrollNow - cash) % 5, Is.EqualTo(0), "The pot pays in fives.");

            Click(lane, "Leave game Button");
            Assert.That(host.Scenes.Skip(host.Scenes.Count - 2), Is.EqualTo(new[] { StoryContract.Knots.LeagueSubDone, StoryContract.Knots.BowlShirts }));
            Assert.That(host.Story.Int(StoryContract.SubNights), Is.EqualTo(1));
            Assert.That(host.Story.Flag(StoryContract.SubFinished), Is.True);
            Assert.That(host.Labels, Has.No.Member(Sub), "That's the night.");
        }

        /// <summary>
        /// "I'd like a lane": the clerk says the cost, then out on the lanes the clerk tells you
        /// your lane, 1 to 20, and the game starts; Juan doesn't stop you on the way. On league
        /// night you can still ask, but the clerk says the league has the lanes and there's none
        /// to get unless a team's asked you (Mike, 2026-12-06).
        /// </summary>
        [Test]
        public void GetALane_TheCost_ThenYourLane_AndLeagueNightHasNone()
        {
            var host = new FakeHost();
            At(host, DayOfWeek.Wednesday, 20 * 60);
            host.Story.Set(StoryContract.BowledAtLanes, true);
            var (lanes, lane) = Make(host);
            StepOutside(host);
            lanes.Arrive();
            host.Press("Go inside");
            int before = host.Scenes.Count;
            string clerk = MillstoneLanes.ClerkOn(host.State.Clock);
            AskForALane(host);
            Assert.That(host.Scenes.Skip(before), Is.EqualTo(new[]
            {
                MillstoneLanes.LaneCostKnot(clerk), MillstoneLanes.YourLaneKnot(clerk),
            }));
            Assert.That(host.Story.Int(StoryContract.LaneCost), Is.EqualTo(4), "Two a game and two for rental shoes.");
            Assert.That(host.Story.Int(StoryContract.DeskLane), Is.InRange(1, MillstoneLanes.LaneCount));
            Assert.That(lane.Game, Is.Not.Null, "On the lane.");

            var league = new FakeHost();
            At(league, DayOfWeek.Tuesday, 20 * 60, d => !MillstoneLanes.ShortTuesday(d));
            var (_, leagueLane) = Make(league);
            league.Press("Go to the counter");
            Assert.That(league.Labels, Has.Member(Games), "Still asked for on league night.");
            int asked = league.Scenes.Count;
            string leagueClerk = MillstoneLanes.ClerkOn(league.State.Clock);
            AskForALane(league);
            Assert.That(league.Story.Flag(StoryContract.LeagueHasLanes), Is.True);
            Assert.That(league.Scenes.Skip(asked), Is.EqualTo(new[] { MillstoneLanes.LaneCostKnot(leagueClerk) }),
                "The clerk says the league has them; no lane, even if the scene said yes.");
            Assert.That(league.Labels, Has.Member(Games), "Back at the desk.");
            Assert.That(league.Labels, Has.Member(ToLanes));
            Assert.That(leagueLane.Game, Is.Null, "No game started.");
        }

        /// <summary>A visit's start, at the desk, Juan not yet over.</summary>
        (MillstoneLanes lanes, BowlingLane lane) AtTheDesk(FakeHost host)
        {
            host.Story.SetMet(StoryContract.People.Juan);
            host.Story.Set(StoryContract.BowledAtLanes, true);
            var go = new GameObject("Lanes");
            _made.Add(go);
            var lanes = go.AddComponent<MillstoneLanes>();
            var lane = go.AddComponent<BowlingLane>();
            lanes.Init(host, go.AddComponent<MillstoneBackLot>(), lane);
            lanes.Arrive();
            host.Press("Go inside");
            return (lanes, lane);
        }

        /// <summary>Out to bowl, Juan never comes over mid-game on his own (Mike, 2026-12-02).</summary>
        [Test]
        public void Bowling_JuanNeverInterruptsYourGame()
        {
            var host = new FakeHost();
            At(host, DayOfWeek.Wednesday, 20 * 60);
            var (_, lane) = AtTheDesk(host);
            AskForALane(host);
            int guard = 0;
            while (lane.Now != BowlingLane.Step.Between && guard++ < 200)
            {
                if (lane.Now == BowlingLane.Step.Stand) BowlOne(lane);
                Skip(lane);
            }
            Assert.That(host.Scenes, Has.No.Member(StoryContract.Knots.Juan));
            Assert.That(host.Scenes, Has.No.Member(StoryContract.Knots.JuanAdvice));
        }

        /// <summary>Done bowling, you're watching the lanes, and Juan leaves you be (Mike, 2026-12-17).</summary>
        [Test]
        public void Bowling_GetUp_AndJuanLeavesYouBe()
        {
            var host = new FakeHost();
            At(host, DayOfWeek.Wednesday, 20 * 60);
            var (_, lane) = AtTheDesk(host);
            AskForALane(host);
            BowlOne(lane);
            Skip(lane);
            Click(lane, "Leave game Button");
            Assert.That(host.Scenes.Last(), Is.EqualTo(StoryContract.Knots.BowlGetUp));
            Assert.That(host.Scenes, Has.No.Member(StoryContract.Knots.Juan));
            Assert.That(host.Labels, Has.Member("Find and talk to Juan"));
        }

        /// <summary>
        /// The regulars remember tonight's games against you when you leave the lane, or the
        /// building, and come back; another night starts afresh (Mike, 2026-12-31).
        /// </summary>
        [Test]
        public void Bowling_TheRegularsRememberTonight_ButNotAnotherNight()
        {
            var host = new FakeHost();
            At(host, DayOfWeek.Wednesday, 20 * 60);
            var (lanes, lane) = AtTheDesk(host);
            AskForALane(host);
            var tonight = lane.Challenges;
            Click(lane, "Leave game Button");
            ToALane(host);
            Assert.That(lane.Challenges, Is.SameAs(tonight), "Back on the lane.");

            Click(lane, "Leave game Button");
            StepOutside(host);
            lanes.Arrive();
            host.Press("Go inside");
            AskForALane(host);
            Assert.That(lane.Challenges, Is.SameAs(tonight), "Back in the building.");

            Click(lane, "Leave game Button");
            StepOutside(host);
            At(host, DayOfWeek.Wednesday, 20 * 60);
            lanes.Arrive();
            host.Press("Go inside");
            AskForALane(host);
            Assert.That(lane.Challenges, Is.Not.SameAs(tonight), "Another night.");
        }

        /// <summary>Watching the lanes, you can always go and talk to Juan, unless he's out back running the late game (Mike, 2026-12-02).</summary>
        [Test]
        public void WatchingTheLanes_YouCanAlwaysTalkToJuan()
        {
            var host = new FakeHost();
            At(host, DayOfWeek.Wednesday, 20 * 60);
            AtTheDesk(host);
            host.Press(ToLanes);
            for (int i = 0; i < 2; i++)
            {
                host.Press("Find and talk to Juan");
                Assert.That(host.Scenes.Last(), Is.EqualTo(StoryContract.Knots.Juan));
                Assert.That(host.Labels, Has.Member("Find and talk to Juan"), "Again, as often as you like.");
            }
        }

        /// <summary>Told the cost, you can back out: back at the desk, no lane, nothing spent (Mike, 2026-12-02).</summary>
        [Test]
        public void GetALane_YouCanBackOutAfterTheCost()
        {
            var host = new FakeHost { TakeTheLane = false };
            At(host, DayOfWeek.Wednesday, 20 * 60);
            var (_, lane) = Make(host);
            host.Press("Go to the counter");
            int cash = host.State.BankrollNow;
            AskForALane(host);
            Assert.That(host.Scenes.Last(), Is.EqualTo(MillstoneLanes.LaneCostKnot(MillstoneLanes.ClerkOn(host.State.Clock))));
            Assert.That(host.View, Is.EqualTo("lanes_counter"));
            Assert.That(host.Labels, Has.Member(Games), "Back at the desk.");
            Assert.That(lane.Game, Is.Null);
            Assert.That(host.State.BankrollNow, Is.EqualTo(cash));
        }

        /// <summary>
        /// "I need some information" opens the clerk's talk: bowling, the machines or the gossip,
        /// each by whoever's on and back to the questions, then "That's all, thanks" to the desk (Mike, 2026-12-02).
        /// </summary>
        [Test]
        public void Information_TheClerkOnShiftTalks_UntilThatsAll()
        {
            var host = new FakeHost();
            At(host, DayOfWeek.Wednesday, 20 * 60);
            Make(host);
            host.Press("Go to the counter");
            host.Press(Info);
            string clerk = MillstoneLanes.ClerkOn(host.State.Clock);
            Assert.That(host.Figure, Is.EqualTo(MillstoneLanes.DeskPose(clerk)));
            var talks = new[] { ("Tell me about bowling", MillstoneLanes.DeskTalk.Bowling), ("Tell me about the betting games", MillstoneLanes.DeskTalk.Games), ("Heard any good gossip?", MillstoneLanes.DeskTalk.Gossip) };
            foreach (var (label, talk) in talks)
            {
                host.Press(label);
                Assert.That(host.Scenes.Last(), Is.EqualTo(MillstoneLanes.TalkKnot(clerk, talk)));
                Assert.That(host.Labels, Has.Member("Heard any good gossip?"), "Back to the questions.");
            }
            host.Press("That's all, thanks");
            Assert.That(host.Labels, Has.Member(Info));
            host.Press(Leave);
            Assert.That(host.Labels, Has.Member("Go inside"));
        }

        /// <summary>
        /// The desk's Games (Mike, 2026-12-17), with no one standing there: Bowling, the poker
        /// machine and the slots, each a tile with its icon. Getting up from a machine is a break
        /// point, and back to the desk.
        /// </summary>
        [Test]
        public void TheDesksGames_BowlingAndTheMachines_ThenBackToTheDesk()
        {
            var host = new FakeHost();
            At(host, DayOfWeek.Wednesday, 20 * 60);
            var (lanes, _) = Make(host);
            host.Press("Go to the counter");
            host.Press(Games);
            Assert.That(host.Games.Select(g => g.Name), Is.EqualTo(new[] { "Bowling", "Video Poker", "Slots" }));
            Assert.That(host.Games.Select(g => g.Icon), Has.All.Not.Null, "every game has its icon");
            Assert.That(host.Figure, Is.Null, "the clerk steps out of the picture while you choose");
            host.Press("Slots");
            var slots = lanes.GetComponent<Starflare.Slots.SlotMachine>();
            Assert.That(slots.Rules.Id, Is.EqualTo("luckylanes"));
            var leave = slots.transform.Find("Slot Machine Canvas").GetComponentsInChildren<Button>(true).First(x => x.name == "Leave game Button");
            leave.onClick.Invoke();
            Assert.That(host.Scenes.Last(), Is.EqualTo(StoryContract.Knots.LanesMachineGetUp));
            Assert.That(host.Labels, Has.Member(Games), "Back at the desk.");
            host.Press(Games);
            host.Press("Never mind");
            Assert.That(host.Labels, Has.Member(Info));
        }

        /// <summary>Out of the building from the lanes: the back button is the counter, and the desk has the way out (Mike, 2026-12-17).</summary>
        static void StepOutside(FakeHost host)
        {
            host.Press("Go to the counter");
            host.Press(Leave);
        }

        /// <summary>From the lanes the back button goes to the counter, not outside (Mike, 2026-12-17).</summary>
        [Test]
        public void OnTheLanes_TheWayBack_IsTheCounter()
        {
            var host = new FakeHost();
            At(host, DayOfWeek.Wednesday, 20 * 60);
            Make(host);
            var wayOut = host.WayOut;
            Assert.That(wayOut, Is.EqualTo("Go to the counter"));
            Assert.That(host.Labels.Count(l => l == "Go to the counter"), Is.EqualTo(1), "one way to the counter: the back button");
            host.Press(wayOut);
            Assert.That(host.View, Is.EqualTo("lanes_counter"));
            Assert.That(host.Labels, Has.Member(Leave), "leaving is at the desk");
        }

        /// <summary>Asking for a lane: Bowling, under the desk's Games.</summary>
        static void AskForALane(FakeHost host)
        {
            host.Press(Games);
            host.Press("Bowling");
        }

        /// <summary>Only the choices that open another menu carry the arrow.</summary>
        [Test]
        public void OnlyChoicesThatOpenAMenu_CarryTheArrow()
        {
            var host = new FakeHost();
            At(host, DayOfWeek.Wednesday, 20 * 60);
            Make(host);
            host.Press("Go to the counter");
            var marked = host.Labels.Where(l => l.EndsWith(UiKit.MenuMark)).ToArray();
            Assert.That(marked, Is.EqualTo(new[] { Info, Games, Shop }));
        }

        static void BowlOne(BowlingLane lane)
        {
            Click(lane, "Aim Button");
            Click(lane, "Aim Button");
            Click(lane, "Hook Button");
            Click(lane, "Speed Button");
        }

        static void Skip(BowlingLane lane)
        {
            for (int i = 0; i < 2 && (lane.Now == BowlingLane.Step.Rolling || lane.Now == BowlingLane.Step.Pins); i++)
            {
                Click(lane, "Lane");
                Click(lane, "Lane");
            }
        }

        /// <summary>A tap on the lane's own screen (the back lot's table shares its object).</summary>
        static void Click(BowlingLane lane, string name)
        {
            var screen = lane.transform.Find("Bowling Canvas");
            var button = screen.GetComponentsInChildren<Button>(true).First(b => b.name == name);
            if (button.IsInteractable() && button.gameObject.activeInHierarchy) button.onClick.Invoke();
        }

        sealed class FakeHost : IPlaceHost
        {
            public FakeHost()
            {
                State = new PlayerState();
                Story = StoryBridge.Load(null, State);
                // Raffy's met and his envelope handed over, so his scenes stay out of the way
                // unless a test brings them back (the fake plays no Ink, so nothing would set them).
                Story.SetMet(StoryContract.People.Raffy);
                Story.Set(StoryContract.EnvelopeDay, 1);
            }

            public PlayerState State { get; }
            public StoryBridge Story { get; }
            public ClockPace Pace { get; } = new ClockPace();
            public RoomVisit Visit { get; } = new RoomVisit(1);

            public readonly List<string> Scenes = new List<string>();
            public Action<string> OnScene = _ => { };
            public ICoachable Coached;
            (string label, UnityAction action)[] _actions = new (string, UnityAction)[0];

            public IEnumerable<string> Labels => _actions.Select(a => Starflare.Ui.UiKit.Unmarked(a.label));

            public void Press(string label) => _actions.First(a => Starflare.Ui.UiKit.Unmarked(a.label) == label).action();

            /// <summary>Whether a shown action can be taken: one you can't yet is there, faint, with no action.</summary>
            public bool CanPress(string label) => _actions.First(a => Starflare.Ui.UiKit.Unmarked(a.label) == label).action != null;

            /// <summary>The label the back button takes, or null.</summary>
            public string WayOut => _actions.Where(a => Starflare.Ui.UiKit.IsWayOut(a.label)).Select(a => Starflare.Ui.UiKit.Unmarked(a.label)).FirstOrDefault();

            /// <summary>How you answer the clerk's lane price: "Sounds good." unless a test backs out.</summary>
            public bool TakeTheLane = true;

            public void PlayScene(string knot, Action then)
            {
                Scenes.Add(knot);
                if (knot == StoryContract.Knots.LaneCostJeff || knot == StoryContract.Knots.LaneCostKristi)
                    Story.Set(StoryContract.TookLane, TakeTheLane);
                OnScene(knot);
                then();
            }

            public void PlaySceneAway(string knot, Action away, Action then)
            {
                away();
                PlayScene(knot, then);
            }

            public void PointAtPhone(bool on) { }

            public void PlaySceneOver(string knot, ICoachable game, Action then)
            {
                Scenes.Add(knot);
                Coached = game;
            }

            public string View, Figure;

            public void ShowPlace(string view, params (string label, UnityAction action)[] actions) =>
                ShowPlaceWith(view, null, actions);

            public void ShowPlaceWith(string view, string pose, params (string label, UnityAction action)[] actions)
            {
                View = view;
                Figure = pose;
                _actions = actions;
                Closed = false;
            }

            /// <summary>The last screen was a shut front.</summary>
            public bool Closed;

            public void ShowClosed(string view, Schedule hours, params (string label, UnityAction action)[] actions)
            {
                ShowPlaceWith(view, null, actions);
                Closed = true;
            }

            /// <summary>The last Games menu's tiles; pressing a game's name plays it, "Never mind" goes back.</summary>
            public GameTile[] Games = new GameTile[0];

            public void ShowGames(string view, Action back, params GameTile[] games)
            {
                ShowPlaceWith(view, null, games.Select(g => (g.Name, g.Play))
                    .Append((UiKit.WayOut("Never mind"), (UnityAction)(() => back()))).ToArray());
                Games = games;
            }

            public void LeavePlaceScreen(Action then) => then();

            public void ShowWait(string view, string how, int price, string pool, Action then)
            {
                State.PassTime(60);
                then();
            }

            public string NextOpening => null;
            public void OpenMap() { }
            public void StartOver() { }
        }
    }
}
