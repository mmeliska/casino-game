using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Starflare.Game;
using Starflare.State;
using Starflare.Ui;
using UnityEngine.Events;

namespace Starflare.Tests
{
    /// <summary>
    /// Your room at the Slack Water: Sleep asks how long, 1 to 8 hours, and the hours buy back hours
    /// awake, two an hour for six or more and one for a nap (Mike, 2026-12-14).
    /// </summary>
    public class MotelRoomTests
    {
        static string _json;

        [OneTimeSetUp]
        public void CompileTheStory() => _json = StoryContractTests.CompileTheGamesStory();

        /// <summary>Checked in, met Kasia and taught waiting, in your room on day 3 at <paramref name="minuteOfDay"/>.</summary>
        static FakeHost InTheRoom(int minuteOfDay, int hoursAwake = 0)
        {
            var host = new FakeHost();
            host.State.SignRegister("Lou", RegisterBox.Ms);
            host.Story.Set(StoryContract.CheckedIn, true);
            host.Story.Set(StoryContract.TaughtWaiting, true);
            host.Story.SetMet(StoryContract.People.Dot);
            host.Story.SetMet(StoryContract.People.Kasia);
            host.State.Clock.Day = 3;
            host.State.Clock.MinuteOfDay = minuteOfDay;
            host.State.SetHoursAwake(hoursAwake);
            new SlackWaterMotel(host, null).Arrive();
            host.Press("Go to your room");
            return host;
        }

        [Test]
        public void Sleep_AsksHowLong()
        {
            var host = InTheRoom(23 * 60);
            host.Press("Sleep");
            Assert.That(host.Labels, Is.EqualTo(new[]
                { "Sleep, 1 hour", "Sleep, 2 hours", "Sleep, 4 hours", "Sleep, 6 hours", "Sleep, 8 hours", "Never mind" }));
        }

        [Test]
        public void EightHours_FromMidnight_WakesAtEight_Rested_BackInTheRoom()
        {
            var host = InTheRoom(0, hoursAwake: 16);
            host.Press("Sleep");
            host.Press("Sleep, 8 hours");
            Assert.That(host.State.Clock.TimeLabel, Is.EqualTo("8:00 AM"));
            Assert.That(host.State.HoursAwake, Is.EqualTo(0));
            Assert.That(host.View, Is.EqualTo("motel_room"));
            Assert.That(host.Labels, Has.Member("Sleep"));
        }

        [Test]
        public void ANap_InTheAfternoon_TakesAnHourOffAnHour()
        {
            var host = InTheRoom(15 * 60, hoursAwake: 19);
            host.Press("Sleep");
            host.Press("Sleep, 2 hours");
            Assert.That(host.State.Clock.TimeLabel, Is.EqualTo("5:00 PM"));
            Assert.That(host.State.HoursAwake, Is.EqualTo(17));
        }

        [Test]
        public void NeverMind_MovesNoTime()
        {
            var host = InTheRoom(21 * 60);
            host.Press("Sleep");
            host.Press("Never mind");
            Assert.That(host.State.Clock.TimeLabel, Is.EqualTo("9:00 PM"));
            Assert.That(host.Labels, Has.Member("Sleep"));
        }

        /// <summary>The city, stood in for: scenes end at once, and the place screen keeps its actions to press.</summary>
        sealed class FakeHost : IPlaceHost
        {
            public FakeHost()
            {
                State = new PlayerState();
                Story = new StoryBridge(_json, null, State);
            }

            public PlayerState State { get; }
            public StoryBridge Story { get; }
            public ClockPace Pace { get; } = new ClockPace();
            public RoomVisit Visit { get; } = new RoomVisit(1);
            public string View;
            (string label, UnityAction action)[] _actions = new (string, UnityAction)[0];

            public IEnumerable<string> Labels => _actions.Select(a => Starflare.Ui.UiKit.Unmarked(a.label));

            public void Press(string label) => _actions.First(a => Starflare.Ui.UiKit.Unmarked(a.label) == label).action();

            public void PlayScene(string knot, Action then) => then();
            public void PlaySceneAway(string knot, Action away, Action then) { away(); then(); }
            public void PlaySceneOver(string knot, ICoachable game, Action then) => then();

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
            public void ShowWait(string view, string how, int price, string pool, Action then) => then();
            public string NextOpening => null;
            public void OpenMap() { }
            public void PointAtPhone(bool on) { }
            public void StartOver() { }
        }
    }
}
