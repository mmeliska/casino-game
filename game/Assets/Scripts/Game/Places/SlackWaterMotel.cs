using System.Collections.Generic;
using Starflare.Phone;
using Starflare.State;
using Starflare.Ui;
using UnityEngine.Events;

namespace Starflare.Game
{
    /// <summary>
    /// The Slack Water Motel, where you live: the lot, with Dot's office and your room off it.
    /// A new game opens here on the arrival and check-in (A1.1): the arrival scene, Dot's
    /// register, then her question; a save from after the register picks up at the question.
    /// Your room is where you pass time: sleep for the hours you pick, which buy back hours awake,
    /// two an hour for six hours or more and one for a nap (Mike, 2026-12-14; <see cref="Rest"/>), or
    /// the TV or the internet, which wait like any place's: an hour, or until the next slot or opening.
    /// Night one you can't sleep, which is how you end up at Kasia's (A1.2).
    /// On night one, once you've lain awake, Dot tells you about Kasia's Tap and sends you to
    /// your phone, which glows on the lot and in your room until you open it or you've met Kasia.
    /// While you hold Raffy's envelope and haven't looked, the room is where you can open it; once
    /// Ray's asking (A1.5), where you can keep the cash; and once it's settled, where you can plug
    /// in the drive.
    /// </summary>
    public sealed class SlackWaterMotel : IPlace
    {
        /// <summary>Also the default <c>PlayerState.Place</c>, since you start here.</summary>
        public const string PlaceId = "slack-water";

        readonly IPlaceHost _host;
        readonly RegisterCard _register;

        public SlackWaterMotel(IPlaceHost host, RegisterCard register)
        {
            _host = host;
            _register = register;
        }

        public string Id => PlaceId;
        public string Name => "Slack Water Motel";
        public PhoneMap.Place Pin => new PhoneMap.Place(PlaceId, Name, 0.45f, 0.32f);
        public bool OnMap => true;

        /// <summary>You live here: never shut to you.</summary>
        public Schedule OpenHours => Hours.Motel;

        public void Arrive()
        {
            if (_host.Story.Flag(StoryContract.CheckedIn)) ShowLot();
            else CheckIn();
        }

        public void Leave() { }

        /// <summary>Arrival, the register, then Dot's question. Picks up after the register if you'd signed it.</summary>
        void CheckIn()
        {
            if (_host.State.HasSigned) _host.PlayScene(StoryContract.Knots.CheckingIn, ShowLot);
            else _host.PlayScene(StoryContract.Knots.Arrival, () =>
                _register.Show(Art.PlateAt("motel_office", _host.State.Clock), SignRegister));
        }

        void SignRegister(string name, RegisterBox box)
        {
            _host.State.SignRegister(name, box);
            _host.PlayScene(StoryContract.Knots.CheckingIn, ShowLot);
        }

        /// <summary>Dot has sent you to the phone's map, and you haven't found the Tap yet (A1.2).</summary>
        bool SentToTheTap =>
            _host.Story.Flag(StoryContract.AskedDotAboutTheBar) && !_host.Story.Met(StoryContract.People.Kasia);

        void ShowLot()
        {
            _host.PointAtPhone(SentToTheTap);
            _host.ShowPlace("motel_lot",
                ("Step into the office", () => _host.PlayScene(StoryContract.Knots.Office, ShowLot)),
                ("Go to your room", GoToRoom),
                ("Start over (wipe save)", _host.StartOver));
        }

        void GoToRoom()
        {
            if (!_host.Story.Met(StoryContract.People.Kasia)) _host.PlayScene(StoryContract.Knots.TurnIn, ShowLot);
            else ShowRoom();
        }

        void ShowRoom()
        {
            if (TeachWaiting()) return;
            _host.PointAtPhone(SentToTheTap);
            var actions = new List<(string, UnityAction)>
            {
                ("Sleep", ChooseHours),
                ("Watch TV", () => _host.ShowWait("motel_room", "Watch TV", 0, StoryContract.WaitPools.Tv, ShowRoom)),
                ("Browse the internet", () => _host.ShowWait("motel_room", "Browse the internet", 0, StoryContract.WaitPools.Internet, ShowRoom)),
            };
            if (_host.Story.Flag(StoryContract.HasEnvelope) && !_host.Story.Flag(StoryContract.OpenedEnvelope))
                actions.Add(("Open Raffy's envelope", () => _host.PlayScene(StoryContract.Knots.OpenEnvelope, ShowRoom)));
            if (RaffysEnvelope.CanKeepIt(_host.Story))
                actions.Add(("Keep Raffy's cash", () => _host.PlayScene(StoryContract.Knots.KeepEnvelope, ShowRoom)));
            if (RaffysEnvelope.CanPlugInTheDrive(_host.Story))
                actions.Add(("Plug in the thumb drive", () => _host.PlayScene(StoryContract.Knots.PlugInDrive, ShowRoom)));
            actions.Add((UiKit.WayOut("Step outside"), ShowLot));
            _host.ShowPlace("motel_room", actions.ToArray());
        }

        /// <summary>
        /// The first daytime in your room with nothing on your map open (usually the morning after
        /// night one, before Kasia's opens at noon): the room says when the next place opens and
        /// that the TV or the internet will pass the time, whose waits run "until" it opens.
        /// Never after dark, when the answer is sleep.
        /// </summary>
        bool TeachWaiting()
        {
            if (_host.Story.Flag(StoryContract.TaughtWaiting) || _host.State.Clock.AfterDark) return false;
            if (!(_host.NextOpening is string next)) return false;
            _host.Story.Set(StoryContract.NextOpen, next);
            _host.PlayScene(StoryContract.Knots.NothingOpen, ShowRoom);
            return true;
        }

        /// <summary>How long you sleep: the clock moves on that many hours, and you're back in the room at the new time.</summary>
        void ChooseHours()
        {
            var hours = _host.State.Rest.SleepChoices;
            var actions = new (string, UnityAction)[hours.Length + 1];
            for (int i = 0; i < hours.Length; i++)
            {
                int h = hours[i];
                actions[i] = ($"Sleep, {h} {(h == 1 ? "hour" : "hours")}", () =>
                {
                    _host.State.Sleep(h);
                    ShowRoom();
                });
            }
            actions[hours.Length] = (UiKit.WayOut("Never mind"), ShowRoom);
            _host.ShowPlace("motel_room", actions);
        }
    }
}
