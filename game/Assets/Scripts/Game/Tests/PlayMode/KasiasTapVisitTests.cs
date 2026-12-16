using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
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
            Assert.That(host.Labels, Has.Member("Buy pull tabs"));
            var counter = _made.Last().GetComponent<PullTabCounter>();

            host.Press("Buy pull tabs");
            Assert.That(counter.Deal, Is.Not.Null, "stepped up to the counter");
            Button("1 for $1 Button", counter).onClick.Invoke();
            Button("Open the rest Button", counter).onClick.Invoke();
            Assert.That(host.State.BoxAt(KasiasTap.PlaceId).TicketsLeft, Is.EqualTo(PullTabGame.LastCall().BoxSize - 1));

            int scenes = host.Scenes.Count;
            host.View = null;
            Button("Leave game Button", counter).onClick.Invoke();
            Assert.That(host.View, Is.EqualTo("kasia_bar"));
            Assert.That(host.Scenes.Count, Is.EqualTo(scenes), "she doesn't talk on get-up");
        }

        /// <summary>A button on the counter's own screen: the machine shares Kasia's object, and has a Leave button too.</summary>
        static Button Button(string name, Component on) =>
            on.transform.Find("Pull Tab Canvas").GetComponentsInChildren<Button>(true).First(b => b.name == name);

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

            public readonly List<string> Scenes = new List<string>();
            public string View;
            (string label, UnityAction action)[] _actions = new (string, UnityAction)[0];

            public IEnumerable<string> Labels => _actions.Select(a => Starflare.Ui.UiKit.Unmarked(a.label));

            public void Press(string label) => _actions.First(a => Starflare.Ui.UiKit.Unmarked(a.label) == label).action();

            public void PlayScene(string knot, Action then)
            {
                Scenes.Add(knot);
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
            public void LeavePlaceScreen(Action then) => then();
            public void ShowWait(string view, string how, int price, string pool, Action then) => then();
            public string NextOpening => null;
            public void OpenMap() { }
            public void PointAtPhone(bool on) { }
            public void StartOver() { }
        }
    }
}
