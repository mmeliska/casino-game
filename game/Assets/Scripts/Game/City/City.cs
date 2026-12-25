using System;
using System.Collections.Generic;
using Starflare.Phone;
using Starflare.State;
using Starflare.Ui;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using static Starflare.Ui.UiKit;

namespace Starflare.Game
{
    /// <summary>
    /// The city layer of the core loop: Northlight's places, the phone's map between them and
    /// the trip there, and the place screen and scenes they share. Each place owns its own
    /// screens and scene triggers (<see cref="IPlace"/>, listed in <see cref="PlaceList"/>) and
    /// sees the city as an <see cref="IPlaceHost"/>. Every change of screen goes through the
    /// <see cref="ScreenFader"/>, so nothing cuts. The city never saves: the
    /// <see cref="Playthrough"/> hands it the state and story and saves them, on the state's
    /// Changed event and on <see cref="SceneEnded"/>.
    /// </summary>
    public sealed class City : MonoBehaviour, IPlaceHost
    {
        /// <summary>
        /// A trip on the map. Every place built so far is in Backwater, a trip across one district
        /// (starting value, Mike 2026-11-05); the districts get their own once the Levee is built.
        /// </summary>
        const int TravelMinutes = 30;

        /// <summary>After a trip, the place's plate shows on its own this long before its actions fade in.</summary>
        const float ArrivalHoldSeconds = 0.6f;
        const float ActionsFadeSeconds = 0.2f;

        /// <summary>A scene has ended: the story may have moved on, so its owner saves.</summary>
        public event Action SceneEnded;

        /// <summary>A place's "start over": the owner wipes the save and boots a new playthrough.</summary>
        public event Action StartOverRequested;

        public PlayerState State { get; private set; }
        public StoryBridge Story { get; private set; }
        public ClockPace Pace { get; private set; }
        public RoomVisit Visit { get; } = new RoomVisit();

        /// <summary>Every conversation so far, for the phone's Contacts; the playthrough saves it.</summary>
        public ConversationLog Log { get; private set; }

        /// <summary>The texts on your phone (<see cref="TextBook"/> says who sends what); the playthrough saves them.</summary>
        public Inbox Inbox { get; private set; }

        /// <summary>Every place built so far, open on the map or not; the open ones' pins are the map's.</summary>
        public IReadOnlyList<IPlace> Places => _places;

        IPlace[] _places;
        IPlace _current;

        ScreenFader _fader;
        StoryPlayer _player;
        readonly SceneRecorder _recorder = new SceneRecorder();
        PhoneMap _map;
        PhoneHome _home;
        PhoneCalendar _calendar;
        PhoneContacts _contacts;
        PhoneItems _items;
        PhoneJobs _jobs;
        PhoneWallet _wallet;
        PhoneMessages _messages;
        PhoneObjectives _objectives;
        MessageBanner _banner;
        Hud _hud;

        GameObject _placeScreen;
        Image _plate;
        CoverFit _plateFit;
        LookAround _look;
        RectTransform _actions;
        (string, UnityAction)[] _shownActions;
        /// <summary>The games on the place screen, when it's a Games menu, or null.</summary>
        GameTile[] _shownGames;
        bool _noticeShown;
        BackButton _back;
        /// <summary>The actions' inset from the screen's sides.</summary>
        const int ActionsInset = 60;
        /// <summary>The place's back button, while its actions have a way out; for tests.</summary>
        public BackButton Back => _back;
        GameObject _notice;
        Reveal _actionsReveal;
        SceneStage _stage;
        string _view, _shownPlate, _figure;

        /// <summary>The wait pieces in the story, read once.</summary>
        List<WaitPieces.Piece> _waitPieces;
        bool _arriving;

        public void Init(PlayerState state, StoryBridge story, ClockPace pace, ConversationLog log, Inbox inbox)
        {
            State = state ?? throw new ArgumentNullException(nameof(state));
            Story = story ?? throw new ArgumentNullException(nameof(story));
            Pace = pace ?? throw new ArgumentNullException(nameof(pace));
            Log = log ?? throw new ArgumentNullException(nameof(log));
            Inbox = inbox ?? throw new ArgumentNullException(nameof(inbox));

            _fader = gameObject.AddComponent<ScreenFader>();
            _player = gameObject.AddComponent<StoryPlayer>();
            _player.Init(Story.Ink, tag => Art.ScenePlate(tag, State.Clock), Visit);
            _player.LineShown += _recorder.Line;
            _player.ChoiceTaken += _recorder.Choice;
            _map = gameObject.AddComponent<PhoneMap>();
            _home = gameObject.AddComponent<PhoneHome>();
            _calendar = gameObject.AddComponent<PhoneCalendar>();
            _contacts = gameObject.AddComponent<PhoneContacts>();
            _items = gameObject.AddComponent<PhoneItems>();
            _jobs = gameObject.AddComponent<PhoneJobs>();
            _wallet = gameObject.AddComponent<PhoneWallet>();
            _messages = gameObject.AddComponent<PhoneMessages>();
            _objectives = gameObject.AddComponent<PhoneObjectives>();
            _banner = gameObject.AddComponent<MessageBanner>();
            _hud = gameObject.AddComponent<Hud>();
            _hud.Init(State, OpenPhone, () => Look(true), () => Look(false));
            _hud.Unread = Inbox.Unread;
            Inbox.Changed += () => _hud.Unread = Inbox.Unread;
            // While someone's talking in a scene, the bar's name and date step back; the cash doesn't.
            _player.ConversationChanged += on =>
                _hud.Quiet(on ? _player.Look.HudOpacity : 1f, _player.Look.Timing.Hud);
            BuildPlaceScreen();
            _places = PlaceList.Build(this, gameObject);
        }

        /// <summary>
        /// Opens on the saved place. A new game's is the Slack Water, which starts with the
        /// arrival (A1.1).
        /// </summary>
        public void Begin() => GoTo(State.Place);

        public IPlace Find(string id)
        {
            var place = Array.Find(_places, p => p.Id == id);
            if (place == null) throw new InvalidOperationException($"No place is built for '{id}'.");
            return place;
        }

        /// <summary>A quick dip into the scene; at its end, the last panel stays up for the dip back out.</summary>
        public void PlayScene(string knot, Action then) => PlaySceneAway(knot, null, then);

        public void PlaySceneAway(string knot, Action away, Action then) => PlaySceneAway(knot, away, then, null);

        /// <param name="plate">The plate it opens on, for a scene that could happen anywhere and names none.</param>
        void PlaySceneAway(string knot, Action away, Action then, string plate) => _fader.Cover(() =>
        {
            away?.Invoke();
            _placeScreen.SetActive(false);
            _hud.Show(Find(State.Place).Name, buttons: false);
            Story.Sync(State);
            Record(knot);
            _player.Play(knot, () =>
            {
                FileRecording();
                SceneEnded?.Invoke();
                _fader.Cover(() =>
                {
                    _player.Clear();
                    _hud.Hide();
                    then();
                });
            }, plate);
        });

        public void PlaySceneOver(string knot, ICoachable game, Action then)
        {
            Story.Sync(State);
            Record(knot);
            _player.PlayOver(knot, game, () =>
            {
                FileRecording();
                SceneEnded?.Invoke();
                then();
            });
        }

        /// <summary>
        /// Starts writing down a scene for Contacts. A lesson over a game can be cut off by the
        /// next scene without ending, so whatever was being written down is filed first.
        /// </summary>
        void Record(string knot)
        {
            FileRecording();
            _recorder.Begin(State.Clock.Stamp, State.Place, knot);
        }

        /// <summary>Files the scene under the people you've met who spoke in it, before the save.</summary>
        void FileRecording()
        {
            if (_recorder.Recording) Log.Add(_recorder.End(Story.Met));
        }

        public void PointAtPhone(bool on) => _hud.PointAtPhone(on);

        /// <summary>The home screen's apps, by id.</summary>
        public const string MapApp = "map", CalendarApp = "calendar",
            MessagesApp = "messages", ContactsApp = "contacts", WalletApp = "wallet", ItemsApp = "items",
            JobsApp = "jobs", ObjectivesApp = "objectives";


        /// <summary>The phone, home screen and all, for tests.</summary>
        public PhoneHome Home => _home;
        public PhoneCalendar Calendar => _calendar;
        public PhoneContacts Contacts => _contacts;
        public PhoneItems Items => _items;
        public PhoneJobs Jobs => _jobs;
        public PhoneWallet Wallet => _wallet;
        public PhoneMessages Messages => _messages;
        public PhoneObjectives Objectives => _objectives;
        public MessageBanner Banner => _banner;
        /// <summary>The unread count on the phone button, for tests.</summary>
        public int UnreadOnPhone => _hud.Unread;

        /// <summary>
        /// The phone button: the home screen, with the day and time on top. While someone has
        /// just told you to use the phone (the top bar's pulse), the Map's tile pulses too. All
        /// eight of the GDD's apps show; Objectives has Settings' old place (Mike, 2026-12-21).
        /// </summary>
        public void OpenPhone()
        {
            _banner.Hide();
            _home.Show(new[]
            {
                new PhoneHome.App(MapApp, "Map", () => { _home.Hide(); OpenMap(); }, Art.PhoneApp(MapApp)),
                new PhoneHome.App(CalendarApp, "Calendar", () => { _home.Hide(); OpenCalendar(); }, Art.PhoneApp(CalendarApp)),
                // In Mike's second mockup's order. One with no tap isn't built yet: it shows, and a
                // tap does nothing (Mike, 2026-12-16).
                new PhoneHome.App(MessagesApp, "Messages", () => { _home.Hide(); OpenMessages(); }, Art.PhoneApp(MessagesApp), Inbox.Unread),
                new PhoneHome.App(WalletApp, "Wallet", () => { _home.Hide(); OpenWallet(); }, Art.PhoneApp(WalletApp)),
                new PhoneHome.App(ItemsApp, "Items", () => { _home.Hide(); OpenItems(); }, Art.PhoneApp(ItemsApp)),
                new PhoneHome.App(JobsApp, "Jobs", () => { _home.Hide(); OpenJobs(); }, Art.PhoneApp(JobsApp)),
                new PhoneHome.App(ContactsApp, "Contacts", () => { _home.Hide(); OpenContacts(); }, Art.PhoneApp(ContactsApp)),
                new PhoneHome.App(ObjectivesApp, PhoneObjectives.AppName, () => { _home.Hide(); OpenObjectives(); }, Art.PhoneApp(ObjectivesApp)),
            }, PhoneFrame.ClockLabel(State.Clock), _hud.PointingAtPhone ? MapApp : null);
        }

        public void OpenMap()
        {
            _hud.PointAtPhone(false);
            var open = new List<PhoneMap.Place>();
            foreach (var place in _places)
                if (place.OnMap) open.Add(place.Pin);
            _map.Show(open, State.Place, State.Clock, TravelMinutes, id =>
            {
                if (id != State.Place) GoTo(id);
            }, OpenPhone);
        }

        /// <summary>The Calendar: the week ahead as far as you know it, worked out here so the app needn't read the story.</summary>
        public void OpenCalendar() =>
            _calendar.Show(CalendarBook.Build(State, Story), OpenPhone, PhoneFrame.ClockLabel(State.Clock));

        /// <summary>
        /// Jobs: the work you've said yes to, what's open and what you've done, worked out here so the
        /// app needn't read the story. A job's page takes you to its place, the same trip as the Map's
        /// (Mike, 2026-12-18).
        /// </summary>
        public void OpenJobs()
        {
            _jobs.Show(JobBook.Build(Story, State.Clock, PlaceName, Art.Pose), State.Place, TripLine, GoFromPhone,
                OpenPhone, PhoneFrame.ClockLabel(State.Clock));
        }

        /// <summary>
        /// The Wallet: your cash, what you owe and what you're owed, worked out here so the app
        /// needn't read the save or the story. You pay in person; a debt's page makes the trip, as a
        /// job's does (Mike, 2026-12-18).
        /// </summary>
        public void OpenWallet() =>
            _wallet.Show(State.BankrollNow, DebtBook.Build(State, Story, PlaceName, Art.Pose), State.Place, TripLine, GoFromPhone,
                OpenPhone, PhoneFrame.ClockLabel(State.Clock));

        /// <summary>
        /// Messages: everyone who's texted you, worked out here so the app needn't read the save or
        /// the story, opening on <paramref name="thread"/> if one is named. You can answer an
        /// invitation; a job you still agree to in person (Mike, 2026-12-18).
        /// </summary>
        public void OpenMessages(string thread = null)
        {
            _banner.Hide();
            _messages.Show(Threads(), State.Place, TripLine, Inbox.MarkRead, ReplyTo, GoFromPhone, OpenPhone,
                PhoneFrame.ClockLabel(State.Clock), thread);
        }

        List<PhoneMessages.Thread> Threads() => TextBook.Threads(Inbox, State.Clock, PlaceName, Art.Pose);

        IReadOnlyList<PhoneMessages.Thread> ReplyTo(string who, int text, bool yes)
        {
            TextBook.Reply(Story, State.Clock, Inbox, Inbox.From(who)[text], yes);
            return Threads();
        }

        /// <summary>
        /// Brings in the texts that have come due since a place's screen was last up, with a banner
        /// for the newest. Only here, so a text never lands mid-game or mid-scene (Mike, 2026-12-18).
        /// </summary>
        void BringInTexts()
        {
            if (State.Clock.Stamp <= Inbox.CheckedAt) return;
            Story.Sync(State);
            var due = TextBook.Due(Story, State.Clock, Inbox, State.Place);
            Inbox.Deliver(due, State.Clock.Stamp);
            if (due.Count == 0) return;
            var newest = Inbox.Messages[Inbox.Messages.Count - 1];
            _banner.Show(Cast.NameOf(newest.From), Art.Pose(Cast.FacePose(newest.From)), newest.Text, () => OpenMessages(newest.From));
        }

        /// <summary>How long a trip from an app's page takes, for the line under its button.</summary>
        string TripLine =>
            $"{TravelMinutes} minutes. You'd get there at {GameClock.TimeLabelAt(State.Clock.MinuteOfDay + TravelMinutes)}.";

        void GoFromPhone(string id)
        {
            _hud.PointAtPhone(false);
            GoTo(id);
        }

        string PlaceName(string id) => Array.Find(_places, p => p.Id == id)?.Name ?? "";

        /// <summary>
        /// Objectives: the story's goals, worked out here so the app needn't read the story. A goal's page
        /// makes the trip, as a job's does (Mike, 2026-12-21).
        /// </summary>
        public void OpenObjectives() =>
            _objectives.Show(ObjectiveBook.Build(Story, PlaceName), State.Place, TripLine, GoFromPhone, OpenPhone, PhoneFrame.ClockLabel(State.Clock));

        /// <summary>Contacts: everyone you've met and your conversations, worked out here so the app needn't read the story.</summary>
        public void OpenContacts()
        {
            _contacts.Show(ContactBook.Build(Story, Log, Inbox, PlaceName, Art.Pose), OpenPhone, PhoneFrame.ClockLabel(State.Clock));
        }

        /// <summary>Items: everything you're carrying, worked out here so the app needn't read the story.</summary>
        public void OpenItems() =>
            _items.Show(ItemBook.Build(Story, _view), UseItem, OpenPhone, PhoneFrame.ClockLabel(State.Clock));

        /// <summary>
        /// The button on an item's page (Mike, 2026-12-18): the phone goes away, the item's scene
        /// plays over wherever you are, and you're back on the same screen. It costs no time and
        /// changes nothing a place's actions offer, so they're as you left them.
        /// </summary>
        void UseItem(string id)
        {
            _items.Hide();
            PlaySceneAway(ItemCatalog.Of(id).Action.Knot, null, () =>
            {
                _hud.Show(_current.Name, buttons: true);
                _placeScreen.SetActive(true);
            }, _shownPlate);
        }

        /// <summary>The slow dip: the phone goes away in the dark and you arrive at the new time.</summary>
        void GoTo(string id) => _fader.Cover(() =>
        {
            _map.Hide();
            _jobs.Hide();
            _wallet.Hide();
            _messages.Hide();
            _objectives.Hide();
            _current?.Leave();
            Art.ForgetLooks();
            Visit.Begin();
            State.MoveTo(id, TravelMinutes);
            _current = Find(id);
            _arriving = true;
            try { _current.Arrive(); }
            finally { _arriving = false; }
        }, away: true);

        /// <summary>
        /// Same plate, the actions just change; a new plate (another view, or the same one at a
        /// new time of day) dips to black first.
        /// </summary>
        public void ShowPlace(string view, params (string label, UnityAction action)[] actions) =>
            ShowPlaceWith(view, null, actions);

        public void ShowPlaceWith(string view, string pose, params (string label, UnityAction action)[] actions) =>
            ShowPlace(view, pose, null, actions);

        public void ShowClosed(string view, Schedule hours, params (string label, UnityAction action)[] actions) =>
            ShowPlace(view, null, $"Closed. {Hours.OpensLine(hours, State.Clock)}.", actions);

        /// <summary>The games' tiles where the actions go; their only action is the way back.</summary>
        public void ShowGames(string view, Action back, params GameTile[] games) =>
            ShowPlace(view, null, null, new (string, UnityAction)[] { (WayOut("Never mind"), () => back()) }, games);

        void ShowPlace(string view, string pose, string notice, (string label, UnityAction action)[] actions, GameTile[] games = null)
        {
            string plate = Art.PlateAt(view, State.Clock);
            if (_placeScreen.activeSelf && plate == _shownPlate && pose == _figure) ShowPlace(view, plate, pose, notice, actions, games);
            else _fader.Cover(() => ShowPlace(view, plate, pose, notice, actions, games));
        }

        /// <summary>A line over the actions, for what the plate can't say: when a shut place opens.</summary>
        const int NoticeSize = 44, NoticeHeight = 112;

        void ShowPlace(string view, string plate, string pose, string notice, (string label, UnityAction action)[] actions, GameTile[] games)
        {
            Look(false);
            _view = view;
            _shownGames = games;
            bool restage = plate != _shownPlate || pose != _figure;
            _shownPlate = plate;
            _figure = pose;
            _plateFit.Show(_plate, Art.Plate(plate), Art.Focus(plate));
            if (restage) Stage();
            LayOutActions(OrientationLayout.IsLandscape);
            ClearChildren(_actions);
            if (notice != null)
            {
                // On the choices' dark glass, so it reads over any plate; no stripe, as it isn't one.
                var panel = MakePanel(_actions, "Notice", ChoiceFill);
                _notice = panel.gameObject;
                var layout = panel.gameObject.AddComponent<LayoutElement>();
                layout.preferredHeight = NoticeHeight;
                layout.flexibleWidth = 1;
                Stretch(MakeText(panel.transform, notice, NoticeSize, TextAnchor.MiddleCenter, 0).rectTransform);
            }
            _shownActions = actions;
            _noticeShown = notice != null;
            LayActions();
            _actionsReveal.Play(ActionsFadeSeconds, _arriving ? ArrivalHoldSeconds : 0f);
            _hud.Show(_current.Name, buttons: true);
            _placeScreen.SetActive(true);
            BringInTexts();
        }

        public void ShowWait(string view, string how, int price, string pool, Action then)
        {
            var known = new List<(string, Schedule)>();
            foreach (var place in _places)
                if (place.OnMap && place != _current) known.Add((place.Name, place.OpenHours));
            var (minutes, until) = WaitStop(State.Clock, known);
            string cost = price > 0 ? $" ({Money(price)})" : "";
            if (State.BankrollNow < price)
            {
                ShowPlace(view, ($"{how}{cost}: not enough cash", () => then()));
                return;
            }
            ShowPlace(view,
                ($"{how}{cost}, an hour", () => Wait(price, 60, pool, then)),
                ($"{how}{cost}, until {until}", () => Wait(price, minutes, pool, then)),
                (WayOut("Never mind"), () => then()));
        }

        /// <summary>
        /// Where a wait's "until" stops: the next slot, or the next opening of a place you know of
        /// that's shut now, whichever comes first, so an opening inside a slot never means a long
        /// wait ("until Millstone Lanes opens" at 6:00 a.m.; Mike, 2026-12-13). An opening on the
        /// slot's own boundary is said as the opening ("until Kasia's Tap opens", not "the afternoon").
        /// </summary>
        public static (int minutes, string until) WaitStop(GameClock clock, IEnumerable<(string name, Schedule hours)> known)
        {
            int minutes = clock.MinutesToNextSlot;
            string until = clock.NextSlot switch
            {
                DaySlot.Morning => "morning",
                DaySlot.Afternoon => "the afternoon",
                DaySlot.Evening => "evening",
                _ => "midnight",
            };
            foreach (var (name, hours) in known)
            {
                if (hours.MinutesUntilOn(clock) is not int opens || opens == 0 || opens > minutes) continue;
                if (opens == minutes && until.EndsWith(" opens", StringComparison.Ordinal)) continue;
                minutes = opens;
                until = $"{name} opens";
            }
            return (minutes, until);
        }

        public string NextOpening
        {
            get
            {
                var known = new List<(string, Schedule)>();
                foreach (var place in _places)
                    if (place.OnMap && place != _current) known.Add((place.Name, place.OpenHours));
                return NextOpeningOf(State.Clock, known);
            }
        }

        /// <summary>
        /// The soonest of these to open, as a line ("Kasia's Tap opens at 12:00 PM"), or null if
        /// one is open now or none ever opens.
        /// </summary>
        public static string NextOpeningOf(GameClock clock, IEnumerable<(string name, Schedule hours)> known)
        {
            string next = null;
            Schedule nextHours = null;
            int soonest = int.MaxValue;
            foreach (var (name, hours) in known)
            {
                if (!(hours.MinutesUntilOn(clock) is int opens)) continue;
                if (opens == 0) return null;
                if (opens < soonest) (next, nextHours, soonest) = (name, hours, opens);
            }
            if (next == null) return null;
            string line = Hours.OpensLine(nextHours, clock);
            return $"{next} {char.ToLowerInvariant(line[0])}{line.Substring(1)}";
        }

        /// <summary>
        /// The clock jumps, then the wait's piece plays at the new time before you're back at the
        /// place, so beats due then fire after it (Mike, 2026-12-13).
        /// </summary>
        void Wait(int price, int minutes, string pool, Action then)
        {
            if (price > 0) State.Spend(price);
            State.PassTime(minutes);
            _waitPieces ??= WaitPieces.Read(Story.Ink);
            Story.Sync(State);
            string piece = WaitPieces.Choose(_waitPieces, Story, State, pool);
            if (piece == null) then();
            else PlayScene(piece, then);
        }

        public void LeavePlaceScreen(Action then) => _fader.Cover(() =>
        {
            _placeScreen.SetActive(false);
            _hud.Hide();
            then();
        });

        public void StartOver() => StartOverRequested?.Invoke();

        /// <summary>
        /// Looking around with the eye: the top bar and actions step aside so you can pan the plate
        /// clear of them (a drag on the bare backdrop pans it anyway). When you close it, the view
        /// keeps where you panned to, in scenes too (Art.KeepLook).
        /// </summary>
        void Look(bool on)
        {
            bool wasOn = _look.On;
            if (_look.On && !on)
            {
                Art.KeepLook(_view, _plateFit.KeepLook());
                Stage();
            }
            // Whoever's standing there steps aside with the actions, so the plate pans clear.
            if (!_look.On && on) _stage.Clear();
            if (on) _banner.Hide();
            _look.On = on;
            _actions.gameObject.SetActive(!on);
            if (on) _back.Hide();
            else if (wasOn && _placeScreen.activeSelf) LayActions();
            _hud.Looking(on);
        }

        void BuildPlaceScreen()
        {
            var canvas = MakeCanvas(transform, "Place Canvas", 1);
            _placeScreen = canvas.gameObject;

            var backdrop = MakeImage(canvas.transform, "Backdrop", Color.black);
            Stretch(backdrop.rectTransform);
            _plate = MakeImage(backdrop.transform, "Plate", Color.white);
            _plate.raycastTarget = false;
            _plateFit = _plate.gameObject.AddComponent<CoverFit>();
            _look = backdrop.gameObject.AddComponent<LookAround>();
            _look.Init(_plateFit);
            // A quick look under the bar: the plate pans behind whoever's standing there (the
            // stage keeps the vignette on their face), and the view is kept as the eye keeps it.
            _look.Panned += () => Art.KeepLook(_view, _plateFit.KeepLook());

            var safe = new GameObject("Safe Area", typeof(RectTransform), typeof(SafeAreaFitter));
            safe.transform.SetParent(canvas.transform, false);
            Stretch((RectTransform)safe.transform);

            // Someone standing in the place (the clerk at a desk), as a scene's stage draws them.
            var stageGo = new GameObject("Stage", typeof(RectTransform));
            stageGo.transform.SetParent(safe.transform, false);
            Stretch((RectTransform)stageGo.transform);
            _stage = stageGo.AddComponent<SceneStage>();
            _stage.Init((RectTransform)stageGo.transform, Visit, _plate);

            var actionsGo = new GameObject("Actions", typeof(RectTransform));
            actionsGo.transform.SetParent(safe.transform, false);
            _actions = AddVertical(actionsGo, 20, new RectOffset(ActionsInset, ActionsInset, 0, 0));
            _back = new BackButton(safe.transform);
            _actionsReveal = actionsGo.AddComponent<Reveal>();
            _actions.GetComponent<VerticalLayoutGroup>().childAlignment = TextAnchor.LowerCenter;

            _banner.Init((RectTransform)safe.transform, canvas);

            OnTurn(canvas, landscape =>
            {
                Look(false);
                LayOutActions(landscape);
                if (_placeScreen.activeSelf) LayActions();
            });
            _placeScreen.SetActive(false);
        }

        /// <summary>
        /// The figure on the place screen, standing in at once (they were there before the dip),
        /// or an empty stage and the plate as drawn.
        /// </summary>
        void Stage()
        {
            _stage.Begin(reducedMotion: true);
            if (_figure == null) return;
            _stage.SetPlate(_shownPlate);
            _stage.Speak(_figure);
        }

        /// <summary>
        /// The top bar (Hud) is shared with the scenes. Under it, portrait puts the actions along
        /// the bottom; landscape puts them down the right half, so the plate shows beside, or with
        /// someone standing there, in the column a scene's dialogue takes beside them.
        /// </summary>
        /// <summary>
        /// The place's actions in the room under the top bar, scrolling when they don't all fit,
        /// the way out pinned under them (<see cref="ChoiceList"/>; Mike, 2026-12-15).
        /// </summary>
        void LayActions()
        {
            for (int i = _actions.childCount - 1; i >= 0; i--)
            {
                var child = _actions.GetChild(i).gameObject;
                if (_noticeShown && child == _notice) continue;
                child.SetActive(false);
                Destroy(child);
            }
            if (_shownActions == null) return;
            float spacing = _actions.GetComponent<VerticalLayoutGroup>().spacing;
            float room = _actions.rect.height - (_noticeShown ? NoticeHeight + spacing : 0);
            var group = _actions.GetComponent<VerticalLayoutGroup>();
            if (_shownGames != null)
            {
                // The back button keeps its corner, below the tiles, so they keep the usual inset.
                var wayOut = Array.Find(_shownActions, a => IsWayOut(a.Item1)).Item2;
                if (wayOut != null) _back.Show(wayOut);
                else _back.Hide();
                group.childAlignment = TextAnchor.UpperLeft;
                group.padding.left = ActionsInset;
                GameGrid.Show(_actions, _shownGames, GameColumns(OrientationLayout.IsLandscape), room, spacing);
                return;
            }
            group.childAlignment = TextAnchor.LowerCenter;
            var list = new List<(string, UnityAction)>(_shownActions);
            ChoiceList.Show(_actions, list, room, spacing, _back, ActionsInset);
        }

        /// <summary>
        /// A Games menu's columns: a grid of two across the screen in landscape; one, a list, in
        /// portrait (Mike, 2026-12-17).
        /// </summary>
        static int GameColumns(bool landscape) => landscape ? 2 : 1;

        /// <summary>
        /// Where a Games menu's tiles start, down from the top: under the top bar, and in portrait
        /// under the eye too, which sits below the phone on the right.
        /// </summary>
        const float GamesTopLandscape = 180, GamesTopPortrait = 290;

        /// <summary>Where they stop, up from the bottom: clear of the back button in its corner.</summary>
        const float GamesBottom = BackButton.Margin + BackButton.Side + 24;

        void LayOutActions(bool landscape)
        {
            if (_shownGames != null)
            {
                // From the top left under the top bar, the width of the screen (Mike, 2026-12-17).
                float top = landscape ? GamesTopLandscape : GamesTopPortrait;
                Pin(_actions, Vector2.zero, Vector2.one, new Vector2(0, GamesBottom), new Vector2(landscape ? -16 : 0, -top));
                return;
            }
            if (!landscape)
            {
                Pin(_actions, Vector2.zero, Vector2.right, new Vector2(0, 40), new Vector2(0, 780));
                return;
            }
            if (_figure == null)
            {
                Pin(_actions, new Vector2(0.5f, 0), Vector2.one, new Vector2(0, 40), new Vector2(-16, -180));
                return;
            }
            var framing = _stage.Look.Landscape;
            float left = framing.OnRight ? 1 - framing.PanelRight : framing.PanelLeft;
            float right = framing.OnRight ? 1 - framing.PanelLeft : framing.PanelRight;
            Pin(_actions, new Vector2(left, 0), new Vector2(right, 1), new Vector2(0, 40), new Vector2(-16, -180));
        }
    }
}
