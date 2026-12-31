using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Starflare.Darts;
using Starflare.Game;
using Starflare.PullTabs;
using Starflare.State;
using Starflare.Ui;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace Starflare.Tests
{
    /// <summary>
    /// Kasia's Tap with a stand-in city: whenever she's open you can take a stool at the bar,
    /// where she comes over and talks (Mike, 2026-12-14), and you're back at the bar after, with
    /// no time gone.
    /// </summary>
    public class KasiasTapVisitTests
    {
        const string Stool = "Take a stool at the bar";

        readonly List<GameObject> _made = new List<GameObject>();

        [TearDown]
        public void CleanUp()
        {
            foreach (var go in _made) Object.Destroy(go);
            _made.Clear();
        }

        /// <summary>Past night one and her jobs, at the bar on day 3 at <paramref name="minuteOfDay"/>.</summary>
        FakeHost AtTheBar(int minuteOfDay, Action<StoryBridge> setUp = null)
        {
            var host = new FakeHost();
            host.State.Clock.Day = 3;
            host.State.Clock.MinuteOfDay = minuteOfDay;
            foreach (string who in new[] { StoryContract.People.Kasia, StoryContract.People.Raffy })
                host.Story.SetMet(who);
            setUp?.Invoke(host.Story);
            var go = new GameObject("Kasia's Tap");
            _made.Add(go);
            var tap = go.AddComponent<KasiasTap>();
            tap.Init(host);
            tap.Arrive();
            host.Press("Go inside");
            return host;
        }

        [TestCase(14 * 60)]
        [TestCase(21 * 60)]
        public void TheStool_IsAlwaysThere_AndKasiaTalks(int minuteOfDay)
        {
            var host = AtTheBar(minuteOfDay, s =>
            {
                s.SetMet(StoryContract.People.Juan);
                s.Set(StoryContract.DidBarBack, true);
                s.Set(StoryContract.BackRoomOpen, true);
            });
            Assert.That(host.View, Is.EqualTo("kasia_bar"));
            Assert.That(host.Labels, Has.Member(Stool));

            int before = host.State.Clock.Stamp;
            host.Press(Stool);
            Assert.That(host.Scenes.Last(), Is.EqualTo(StoryContract.Knots.Stool));
            Assert.That(host.View, Is.EqualTo("kasia_bar"), "back at the bar after");
            Assert.That(host.Labels, Has.Member(Stool));
            Assert.That(host.State.Clock.Stamp, Is.EqualTo(before), "talking moves no time");
        }

        /// <summary>Even while one of her jobs is waiting: the stool doesn't depend on the story.</summary>
        [Test]
        public void TheStool_IsThere_BeforeHerJobsAreDone()
        {
            var host = AtTheBar(14 * 60);
            Assert.That(host.Labels, Has.Member(Stool));
        }

        /// <summary>
        /// Her pull tabs are at the bar from night one: buying is a sitting at the counter, and
        /// getting up is straight back to the bar with no word from her (Mike, 2026-12-14).
        /// </summary>
        [Test]
        public void PullTabs_AreAtTheBar_AndGettingUpIsBackToItQuietly()
        {
            var host = AtTheBar(21 * 60);
            host.Press(GamesMenu.Label);
            var counter = _made.Last().GetComponent<PullTabCounter>();

            host.Press("Pull Tabs");
            Assert.That(counter.Deal, Is.Not.Null, "stepped up to the counter");
            Assert.That(counter.GetComponentInChildren<RoomView>(true), Is.Not.Null, "the bar behind it has its crowd in");
            Button("1 for $1 Button", counter).onClick.Invoke();
            Button("Open the rest Button", counter).onClick.Invoke();
            Assert.That(host.State.BoxAt(KasiasTap.PlaceId).TicketsLeft, Is.EqualTo(PullTabGame.LastCall().BoxSize - 1));

            int scenes = host.Scenes.Count;
            host.View = null;
            Button("Leave game Button", counter).onClick.Invoke();
            Assert.That(host.View, Is.EqualTo("kasia_bar"));
            Assert.That(host.Scenes.Count, Is.EqualTo(scenes), "she doesn't talk on get-up");
        }

        /// <summary>The dartboard (Mike, 2026-12-31): free from night one, and leaving it is straight back to the bar.</summary>
        [Test]
        public void Darts_AreAtTheBar_FreeToPlay_AndGettingUpIsBackToItQuietly()
        {
            var host = AtTheBar(21 * 60);
            int cash = host.State.BankrollNow;
            host.Press(GamesMenu.Label);
            host.Press("Darts");
            var board = _made.Last().GetComponent<DartsTable>();
            Assert.That(board.transform.Find("Darts Canvas").GetComponentInChildren<RoomView>(true), Is.Not.Null, "the bar behind it has its crowd in");
            Button("301 Button", board, "Darts Canvas").onClick.Invoke();
            Assert.That(board.Game, Is.InstanceOf<Game301>());

            int scenes = host.Scenes.Count;
            host.View = null;
            Button("Leave game Button", board, "Darts Canvas").onClick.Invoke();
            Assert.That(host.View, Is.EqualTo("kasia_bar"));
            Assert.That(host.Scenes.Count, Is.EqualTo(scenes), "nobody talks on get-up");
            Assert.That(host.State.BankrollNow, Is.EqualTo(cash));
        }

        /// <summary>
        /// Her games are one item at the bar, "Games", opening Video Poker, Pull Tabs and Darts; "Nurse
        /// a beer" has moved onto her stool (Mike, 2026-12-17).
        /// </summary>
        [Test]
        public void TheGames_AreOneItem_AtTheBar()
        {
            var host = AtTheBar(21 * 60);
            Assert.That(host.Labels, Is.EqualTo(new[] { GamesMenu.Label, Stool, "Step back outside" }));

            host.Press(GamesMenu.Label);
            Assert.That(host.View, Is.EqualTo("kasia_bar"));
            Assert.That(host.Labels, Is.EqualTo(new[] { "Video Poker", "Pull Tabs", "Darts", "Never mind" }));
            host.Press("Never mind");
            Assert.That(host.Labels, Has.Member(Stool), "back to the bar");
        }

        /// <summary>"Nurse a beer" on her stool ends the scene and passes the time, three dollars a beer (Mike, 2026-12-17).</summary>
        [Test]
        public void NursingABeer_FromTheStool_PassesTheTime()
        {
            var host = AtTheBar(21 * 60);
            host.DuringScene = knot => { if (knot == StoryContract.Knots.Stool) host.Story.Set(StoryContract.NursingBeer, true); };
            host.Press(Stool);
            Assert.That(host.Waits, Is.EqualTo(new[] { ("kasia_bar", "Nurse a beer", 3, StoryContract.WaitPools.Kasias) }));
            Assert.That(host.Labels, Has.Member(Stool), "back at the bar after");

            host.DuringScene = null;
            host.Press(Stool);
            Assert.That(host.Waits.Count, Is.EqualTo(1), "only when you chose it: the flag's cleared for every stool");
        }

        /// <summary>Past her jobs and offers, at the bar on this day with no scene waiting.</summary>
        FakeHost NothingWaiting(int day, int minuteOfDay, Action<StoryBridge> setUp = null, Func<bool> kasiaGreets = null)
        {
            var host = new FakeHost();
            host.State.Clock.Day = day;
            host.State.Clock.MinuteOfDay = minuteOfDay;
            host.Story.SetMet(StoryContract.People.Kasia);
            host.Story.SetMet(StoryContract.People.Juan);
            foreach (string flag in new[] { StoryContract.OfferedCoupons, StoryContract.DidBarBack, StoryContract.BackRoomOpen, StoryContract.WeddingOver, StoryContract.OfferedMornings })
                host.Story.Set(flag, true);
            setUp?.Invoke(host.Story);
            var go = new GameObject("Kasia's Tap");
            _made.Add(go);
            var tap = go.AddComponent<KasiasTap>();
            tap.KasiaGreets = kasiaGreets;
            tap.Init(host);
            tap.Arrive();
            host.Press("Go inside");
            return host;
        }

        /// <summary>Friday night, Kasia and Chris: whoever greets you has the stool and sees you out, and the toss is fresh each visit (Mike, 2026-12-19).</summary>
        [Test]
        public void OnABusyNight_EitherGreetsYou_AndLooksAfterYou()
        {
            bool kasia = false;
            var host = NothingWaiting(12, 20 * 60, kasiaGreets: () => kasia);
            host.Press(Stool);
            kasia = true;
            host.Press("Step back outside");
            host.Press("Go inside");
            host.Press(Stool);
            Assert.That(host.Scenes, Is.EqualTo(new[]
            {
                StoryContract.Knots.ChrisWalkIn, StoryContract.Knots.ChrisStool, StoryContract.Knots.ChrisGoodbye,
                StoryContract.Knots.WalkIn, StoryContract.Knots.Stool,
            }));
        }

        /// <summary>Ask for the other one and they're who you're with for the rest of the visit.</summary>
        [Test]
        public void OnABusyNight_WhoYouAskedFor_StaysWithYou()
        {
            var host = NothingWaiting(13, 20 * 60, kasiaGreets: () => true);
            host.DuringScene = knot => { if (knot == StoryContract.Knots.Stool) host.Story.Set(StoryContract.TalkingTo, Rosters.Sam); };
            host.Press(Stool);
            host.DuringScene = null;
            host.Press(Stool);
            host.Press("Step back outside");
            Assert.That(host.Scenes, Is.EqualTo(new[] { StoryContract.Knots.WalkIn, StoryContract.Knots.Stool, StoryContract.Knots.SamStool, StoryContract.Knots.SamGoodbye }));
        }

        /// <summary>A scene of Kasia's never goes to a coin toss, and she's who you're with after it.</summary>
        [Test]
        public void OnABusyNight_AStoryScene_IsAlwaysKasias()
        {
            var host = NothingWaiting(12, 20 * 60, s => s.Set(StoryContract.OfferedMornings, false), () => false);
            host.Press(Stool);
            Assert.That(host.Scenes, Is.EqualTo(new[] { StoryContract.Knots.MorningsOffer, StoryContract.Knots.Stool }));
        }

        /// <summary>Wednesday is her day off: in the afternoon Chris says hello, has the stool and sees you out (Mike, 2026-12-19).</summary>
        [Test]
        public void OnKasiasDayOff_ChrisHasTheAfternoon()
        {
            var host = NothingWaiting(10, 14 * 60);
            host.Press(Stool);
            host.Press("Step back outside");
            Assert.That(host.Scenes, Is.EqualTo(new[] { StoryContract.Knots.ChrisWalkIn, StoryContract.Knots.ChrisStool, StoryContract.Knots.ChrisGoodbye }));
        }

        /// <summary>And at six Sam takes over from him, while you're there.</summary>
        [Test]
        public void OnKasiasDayOff_SamTakesOverFromChris_AtSix()
        {
            var host = NothingWaiting(10, 17 * 60 + 30);
            host.State.PassTime(60);
            host.Press(Stool);
            host.Press("Step back outside");
            Assert.That(host.Scenes, Is.EqualTo(new[] { StoryContract.Knots.ChrisWalkIn, StoryContract.Knots.SamStool, StoryContract.Knots.SamGoodbye }));
        }

        /// <summary>Tuesday: Sam has the afternoon, and at six Kasia takes over while you're there.</summary>
        [Test]
        public void TheShiftChanges_WhileYoureInside()
        {
            var host = NothingWaiting(9, 17 * 60 + 30);
            host.Press(Stool);
            host.State.PassTime(60);
            host.Press(Stool);
            Assert.That(host.Scenes, Is.EqualTo(new[] { StoryContract.Knots.SamWalkIn, StoryContract.Knots.SamStool, StoryContract.Knots.Stool }));
        }

        /// <summary>A scene of hers brings her in on her day off, and she stays to closing.</summary>
        [Test]
        public void AScene_BringsKasiaIn_AndSheStaysTillYouLeave()
        {
            var host = NothingWaiting(10, 20 * 60, s => s.Set(StoryContract.OfferedMornings, false));
            host.Story.Set(StoryContract.OfferedMornings, true);
            host.State.PassTime(4 * 60 + 10);
            host.Press(Stool);
            Assert.That(host.Scenes.First(), Is.EqualTo(StoryContract.Knots.MorningsOffer));
            Assert.That(host.Scenes[1], Is.EqualTo(StoryContract.Knots.Stool));
            Assert.That(host.Scenes.Last(), Is.EqualTo(StoryContract.Knots.KasiaCloses));
        }

        /// <summary>Night one is a Monday, not her night: step out and back in, and it's still Kasia who closes.</summary>
        [Test]
        public void OnNightOne_KasiaCloses_EvenIfYouSteppedOut()
        {
            var host = NothingWaiting(1, 23 * 60);
            host.Press("Step back outside");
            host.Press("Go inside");
            host.DuringScene = knot => { if (knot == StoryContract.Knots.Stool) host.State.PassTime(75); };
            host.Press(Stool);
            Assert.That(host.Scenes.Last(), Is.EqualTo(StoryContract.Knots.KasiaCloses));
        }

        [TestCase(10, StoryContract.Knots.SamStool, StoryContract.Knots.SamCloses)]
        [TestCase(11, StoryContract.Knots.ChrisStool, StoryContract.Knots.ChrisCloses)]
        public void AtClosingTime_WhoeverHasTheBar_PutsYouOut(int day, string stool, string closes)
        {
            var host = NothingWaiting(day, 23 * 60 + 30);
            host.DuringScene = knot => { if (knot == stool) host.State.PassTime(45); };
            host.Press(Stool);
            Assert.That(host.Scenes.Last(), Is.EqualTo(closes));
        }

        /// <summary>One of your mornings: shut, but you can knock, and you finish at the open bar (Mike, 2026-12-13).</summary>
        [Test]
        public void OnYourMorning_YouKnock_AndFinishAtTheBar()
        {
            var host = new FakeHost();
            Checkpoints.FirstMorning.Apply(host.State, host.Story);
            var go = new GameObject("Kasia's Tap");
            _made.Add(go);
            var tap = go.AddComponent<KasiasTap>();
            tap.Init(host);
            tap.Arrive();
            Assert.That(host.Labels, Is.EqualTo(new[] { "Knock on the door" }));

            host.DuringScene = knot => host.State.WorkMinutes(Wages.Morning, host.Story.Int(StoryContract.ShiftMinutes));
            host.Press("Knock on the door");
            Assert.That(host.Scenes, Is.EqualTo(new[] { StoryContract.Knots.MorningShift }));
            Assert.That(host.State.Clock.TimeLabel, Is.EqualTo("12:00 PM"), "from 7:30, and no later");
            Assert.That(host.View, Is.EqualTo("kasia_bar"));
            Assert.That(host.Labels, Has.Member(Stool));
        }

        /// <summary>A button on the counter's own screen: the machine shares Kasia's object, and has a Leave button too.</summary>
        static Button Button(string name, Component on, string canvas = "Pull Tab Canvas") =>
            on.transform.Find(canvas).GetComponentsInChildren<Button>(true).First(b => b.name == name);

        /// <summary>The city, stood in for: scenes are only noted (and end at once), and the place screen keeps its actions to press.</summary>
        sealed class FakeHost : IPlaceHost
        {
            public FakeHost()
            {
                State = new PlayerState();
                Story = StoryBridge.Load(null, State);
            }

            public PlayerState State { get; }
            public StoryBridge Story { get; }
            public ClockPace Pace { get; } = new ClockPace();
            public RoomVisit Visit { get; } = new RoomVisit(1);

            public readonly List<string> Scenes = new List<string>();
            public readonly List<(string view, string how, int price, string pool)> Waits = new List<(string, string, int, string)>();
            /// <summary>Stands in for the player's choices in a scene: sets what the Ink would.</summary>
            public Action<string> DuringScene;
            public string View;
            (string label, UnityAction action)[] _actions = new (string, UnityAction)[0];

            public IEnumerable<string> Labels => _actions.Select(a => Starflare.Ui.UiKit.Unmarked(a.label));

            public void Press(string label) => _actions.First(a => Starflare.Ui.UiKit.Unmarked(a.label) == label).action();

            public void PlayScene(string knot, Action then)
            {
                Scenes.Add(knot);
                DuringScene?.Invoke(knot);
                then();
            }

            public void PlaySceneAway(string knot, Action away, Action then)
            {
                away();
                PlayScene(knot, then);
            }

            public void PlaySceneOver(string knot, ICoachable game, Action then) => PlayScene(knot, then);

            public void ShowPlace(string view, params (string label, UnityAction action)[] actions)
            {
                View = view;
                _actions = actions;
            }

            public void ShowPlaceWith(string view, string pose, params (string label, UnityAction action)[] actions) => ShowPlace(view, actions);
            public void ShowClosed(string view, Schedule hours, params (string label, UnityAction action)[] actions) => ShowPlace(view, actions);
            public void ShowGames(string view, Action back, params GameTile[] games) =>
                ShowPlace(view, games.Select(g => (g.Name, g.Play))
                    .Append((Starflare.Ui.UiKit.WayOut("Never mind"), (UnityAction)(() => back()))).ToArray());
            public void LeavePlaceScreen(Action then) => then();
            public void ShowWait(string view, string how, int price, string pool, Action then)
            {
                Waits.Add((view, how, price, pool));
                then();
            }
            public string NextOpening => null;
            public void OpenMap() { }
            public void PointAtPhone(bool on) { }
            public void StartOver() { }
        }
    }
}
