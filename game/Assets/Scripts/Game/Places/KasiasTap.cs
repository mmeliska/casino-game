using System;
using System.Collections.Generic;
using Starflare.Darts;
using Starflare.Phone;
using Starflare.PullTabs;
using Starflare.State;
using Starflare.VideoPoker;
using Starflare.Ui;
using UnityEngine;
using UnityEngine.Events;

namespace Starflare.Game
{
    /// <summary>
    /// Kasia's Tap, the first playable venue. You arrive on the sidewalk across from the mill
    /// gate; inside, night one's scene (A1.2), one of her two jobs (A1.3), her nod toward the
    /// back door once both are done, or her hello plays as you walk in, then you're at the bar,
    /// where her games (video poker, pull tabs and the dartboard) are one item, "Games", and you can take a stool and talk with her (any
    /// time she's open; Mike, 2026-12-14), or nurse a beer from it, or, once she's let you in, go through to Rosa's table (<see cref="KasiasBackRoom"/>). On the Saturday night she's booked you for,
    /// the bar has a way up to the wedding in the hall (A1.4). Getting up from the machine is a break
    /// point, where Kasia's scene for the moment plays (her book when you're broke, settling up
    /// when you're flush), and then you're back at the bar. The machine never sees the story.
    /// She keeps hours (<see cref="Hours.Kasias"/>): shut, the sidewalk says when she opens, and on
    /// one of your mornings (<see cref="KasiasMornings"/>) you can knock;
    /// closing with you inside, she puts you out at the next break point.
    /// She isn't always in (<see cref="Hours.KasiasShifts"/>; Mike, 2026-12-19): when she's off, Sam or Chris has
    /// the bar, with a hello, a stool and closing time of their own. They'll take what you owe her, but only
    /// she lends. Any scene of hers brings her in, and she stays till you leave. On Friday and Saturday
    /// nights one of them works alongside her: either might greet you, and from the stool you can ask for the other.
    /// </summary>
    public sealed class KasiasTap : MonoBehaviour, IPlace
    {
        public const string PlaceId = "kasias-tap";

        IPlaceHost _host;
        VideoPokerMachine _machine;
        PullTabCounter _tabs;
        DartsTable _darts;
        readonly DartsRules _dartsRules = new DartsRules();

        /// <summary>Tonight's players and how you've done against them, kept while you're in and out; not saved.</summary>
        DartsNight _dartsNight;
        int _dartsNightOf;

        KasiasBackRoom _backRoom;

        /// <summary>The story needed Kasia as you walked in, so she's here till you leave, whatever her shift.</summary>
        bool _kasiaStays;

        /// <summary>Who's looking after you this visit (<see cref="Rosters.Kasia"/>, Sam or Chris); null till you're in.</summary>
        string _serving;

        readonly System.Random _random = new System.Random();

        /// <summary>With two behind the bar, whether it's Kasia who greets you: a coin toss each visit (Mike, 2026-12-19), fixed by tests.</summary>
        public Func<bool> KasiaGreets { get; set; }

        public void Init(IPlaceHost host)
        {
            _host = host;
            KasiaGreets ??= () => _random.Next(2) == 0;
            _machine = gameObject.AddComponent<VideoPokerMachine>();
            _machine.Init(Art.Plate("kasia_bar_night"), Art.Focus("kasia_bar_night"), look: Art.WithArt("kasia", VideoPokerLook.Classic));
            _machine.BreakPointReached += OnBreakPoint;
            _tabs = gameObject.AddComponent<PullTabCounter>();
            var tabs = PullTabGame.LastCall();
            _tabs.Init(tabs, PlaceId, Art.Plate("kasia_bar_night"), Art.Focus("kasia_bar_night"), Art.WithArt(tabs, PullTabLook.LastCall()));
            // The bar's in layers. The machine's cabinet is drawn with the bar round it, so only the counter shows it.
            RoomView.Over(_tabs.Backdrop, host.Visit, alone: true);
            _tabs.BreakPointReached += OnBreakPoint;
            _darts = gameObject.AddComponent<DartsTable>();
            _darts.Init(_dartsRules, Art.Plate("kasia_bar_night"), Art.Focus("kasia_bar_night"));
            RoomView.Over(_darts.Backdrop, host.Visit, alone: true);
            _darts.BreakPointReached += OnBreakPoint;
            _backRoom = gameObject.AddComponent<KasiasBackRoom>();
            _backRoom.Init(host, ShowBar);
        }

        public string Id => PlaceId;
        public string Name => "Kasia's Tap";
        public PhoneMap.Place Pin => new PhoneMap.Place(PlaceId, Name, 0.41f, 0.30f, labelLeft: true);
        /// <summary>
        /// On the map once Dot has told you about it on night one (A1.2), or once you've been
        /// (saves from before Dot sent you there).
        /// </summary>
        public bool OnMap => OnMapFor(_host.Story);

        public static bool OnMapFor(StoryBridge story) =>
            story.Flag(StoryContract.AskedDotAboutTheBar) || story.Met(StoryContract.People.Kasia);

        /// <summary>Noon to midnight, Friday and Saturday till 2:00 a.m. (<see cref="Hours.Kasias"/>).</summary>
        public Schedule OpenHours => Hours.Kasias;

        public void Arrive() => ShowOutside();

        public void Leave() { }

        /// <summary>The sidewalk across from the mill gate: the door, or when she's shut, when she opens.</summary>
        void ShowOutside()
        {
            _kasiaStays = false;
            _serving = null;
            if (KasiasMornings.KnockNow(_host.Story, _host.State.Clock))
                _host.ShowClosed("kasia_front", Hours.Kasias, ("Knock on the door", StockTheBar));
            else if (!Hours.Kasias.IsOn(_host.State.Clock)) _host.ShowClosed("kasia_front", Hours.Kasias);
            else _host.ShowPlace("kasia_front",
                ("Go inside", () => _host.LeavePlaceScreen(Enter)));
        }

        /// <summary>
        /// The bar, which every scene and game here comes back to: so if she's shut since, this is
        /// the next break point, and she puts you out (time redesign; the first time teaches her hours).
        /// </summary>
        void ShowBar()
        {
            if (!Hours.Kasias.IsOn(_host.State.Clock))
            {
                string closes = _kasiaStays ? Rosters.Kasia : Rosters.ClosedUp(_host.State.Clock);
                PlayScene(Of(closes, StoryContract.Knots.KasiaCloses, StoryContract.Knots.SamCloses, StoryContract.Knots.ChrisCloses), ShowOutside);
                return;
            }
            var actions = new List<(string, UnityAction)> { GamesMenu.Item(ShowGames) };
            if (ShiftTonight(_host.Story, _host.State.Clock)) actions.Insert(0, ("Tie on the apron", StartTheShift));
            if (WeddingTonight) actions.Add(("Go up to the hall", () => PlayScene(StoryContract.Knots.Wedding, ShowOutside)));
            if (_host.Story.Flag(StoryContract.BackRoomOpen) && Hours.RosasTable.IsOn(_host.State.Clock))
                actions.Add(("Go through the back door", _backRoom.Enter));
            actions.Add(("Take a stool at the bar", TakeAStool));
            actions.Add((UiKit.WayOut("Step back outside"), StepOutside));
            _host.ShowPlace("kasia_bar", actions.ToArray());
        }

        /// <summary>Her games, one item at the bar (Mike, 2026-12-17).</summary>
        void ShowGames() => GamesMenu.Show(_host, "kasia_bar", ShowBar,
            GamesMenu.Tile("video_poker", "Video Poker", GamesMenu.VideoPokerLine, () => _host.LeavePlaceScreen(SitDown)),
            GamesMenu.Tile("pull_tabs", "Pull Tabs", GamesMenu.PullTabsLine, () => _host.LeavePlaceScreen(BuyTabs)),
            GamesMenu.Tile("darts", "Darts", GamesMenu.DartsLine, () => _host.LeavePlaceScreen(ThrowDarts)));

        /// <summary>
        /// Her stool: she comes over and talks. "Nurse a beer" is one of its choices (Mike,
        /// 2026-12-17): the scene ends and the Tap passes the time, then you're back at the bar.
        /// With two on, you can ask for the other; whoever you end up with looks after you from then on.
        /// </summary>
        void TakeAStool()
        {
            _host.Story.Set(StoryContract.NursingBeer, false);
            string knot = Whose(StoryContract.Knots.Stool, StoryContract.Knots.SamStool, StoryContract.Knots.ChrisStool);
            _host.Story.Set(StoryContract.TalkingTo, _serving);
            PlayScene(knot, () =>
            {
                _serving = _host.Story.Text(StoryContract.TalkingTo);
                if (_host.Story.Flag(StoryContract.NursingBeer)) NurseABeer();
                else ShowBar();
            });
        }

        /// <summary>Whoever has the bar sees you out with a line (Mike, 2026-12-14).</summary>
        void StepOutside() => PlayScene(Whose(StoryContract.Knots.KasiaGoodbye, StoryContract.Knots.SamGoodbye, StoryContract.Knots.ChrisGoodbye), ShowOutside);

        /// <summary>The scene of whoever's looking after you now.</summary>
        string Whose(string kasias, string sams, string chriss)
        {
            _serving = Serving();
            return Of(_serving, kasias, sams, chriss);
        }

        static string Of(string who, string kasias, string sams, string chriss) =>
            who == Rosters.Kasia ? kasias : who == Rosters.Sam ? sams : chriss;

        /// <summary>
        /// With one on, it's them. With two, it's who you've been talking to; walking in, or when the
        /// shift changed round you, it's either, or Kasia if the story has her here for you.
        /// </summary>
        string Serving()
        {
            string beside = Rosters.BesideKasia(_host.State.Clock);
            if (beside == null) return KasiaHere ? Rosters.Kasia : Rosters.StandIn(_host.State.Clock);
            if (_serving == Rosters.Kasia || _serving == beside) return _serving;
            return _kasiaStays || KasiaGreets() ? Rosters.Kasia : beside;
        }

        bool KasiaHere => _kasiaStays || Rosters.KasiaIn(_host.Story, _host.State.Clock);

        /// <summary>
        /// Walking in before the bar-back shift's done (A1.3): the night you were booked for came
        /// and went, so she has a word and books you again; not booked yet, she offers it for
        /// tomorrow night; booked, she says hello (and that it's tonight, if it is).
        /// </summary>
        public static string BarBackKnot(StoryBridge story, GameClock clock) =>
            ShiftMissed(story, clock) ? StoryContract.Knots.BarBackMissed
            : story.Int(StoryContract.BarBackDay) == 0 ? StoryContract.Knots.BarBackJob
            : StoryContract.Knots.WalkIn;

        /// <summary>
        /// The coupons (A1.3): she asks once, the first time you walk in after night one. Say no
        /// and she doesn't ask again; it's "Ask about the errand" on her stool (Mike, 2026-12-15).
        /// </summary>
        public static bool OffersTheCoupons(StoryBridge story, GameClock clock) =>
            clock.Day > 1 && !story.Flag(StoryContract.OfferedCoupons)
            && !story.Has(StoryContract.Items.CouponBox) && !story.Met(StoryContract.People.Juan);

        /// <summary>The night she booked you for, from half past seven till nine: "Tie on the apron" at the bar.</summary>
        public static bool ShiftTonight(StoryBridge story, GameClock clock) =>
            !story.Flag(StoryContract.DidBarBack) && story.Int(StoryContract.BarBackDay) == clock.Day
            && clock.MinuteOfDay >= Hours.BarBackFrom && clock.MinuteOfDay < Hours.BarBackLatest;

        /// <summary>The booked night's gone by without the shift: nine o'clock that night, or any later day.</summary>
        public static bool ShiftMissed(StoryBridge story, GameClock clock)
        {
            int booked = story.Int(StoryContract.BarBackDay);
            return !story.Flag(StoryContract.DidBarBack) && booked > 0
                && (clock.Day > booked || (clock.Day == booked && clock.MinuteOfDay >= Hours.BarBackLatest));
        }

        /// <summary>The shift runs till she closes, whatever that is tonight: a part hour counts whole.</summary>
        void StartTheShift()
        {
            _host.Story.Set(StoryContract.ShiftHours, WholeHours(Hours.Kasias.MinutesUntilOff(_host.State.Clock)));
            PlayScene(StoryContract.Knots.BarBackShift, ShowBar);
        }

        /// <summary>One of your mornings: it runs till the doors open, to the minute, so you're at the bar after.</summary>
        void StockTheBar()
        {
            _kasiaStays = true;
            _host.Story.Set(StoryContract.ShiftMinutes, Hours.Kasias.MinutesUntilOn(_host.State.Clock) ?? 0);
            PlayScene(StoryContract.Knots.MorningShift, ShowBar);
        }

        static int WholeHours(int minutes) => (minutes + 59) / 60;

        /// <summary>The Saturday night she booked you for: the hall upstairs is open (A1.4).</summary>
        bool WeddingTonight =>
            !_host.Story.Flag(StoryContract.WeddingOver)
            && _host.Story.Int(StoryContract.WeddingDay) == _host.State.Clock.Day
            && _host.State.Clock.Slot == DaySlot.Evening;

        /// <summary>The Saturday she booked you for has come and gone without you.</summary>
        static bool WeddingMissed(StoryBridge story, GameClock clock)
        {
            int booked = story.Int(StoryContract.WeddingDay);
            return !story.Flag(StoryContract.WeddingOver) && booked > 0 && clock.Day > booked;
        }

        /// <summary>You said no once; on a later day she asks once more.</summary>
        static bool AsksAboutTheWeddingAgain(StoryBridge story, GameClock clock) =>
            !story.Flag(StoryContract.WeddingOver)
            && story.Int(StoryContract.WeddingDay) == 0
            && story.Int(StoryContract.WeddingMisses) == 1
            && clock.Day > story.Int(StoryContract.WeddingAskedDay);

        /// <summary>Kasia's way to pass the time: three dollars a beer.</summary>
        void NurseABeer() => _host.ShowWait("kasia_bar", "Nurse a beer", BeerPrice, StoryContract.WaitPools.Kasias, ShowBar);

        const int BeerPrice = 3;

        /// <summary>
        /// Walking in. Night one plays the first time. The first time after that night, Kasia
        /// asks you to run an errand, Juan's coupons (<see cref="OffersTheCoupons"/>); once he has them, the bar-back shift, booked for a night
        /// (<see cref="BarBackKnot"/>; the shift itself is "Tie on the apron" at the bar); once both jobs
        /// are done, she nods you toward the back door (A1.3) and asks you to work the wedding
        /// (A1.4). If you missed the Saturday, or said no, she has a word about it once. Weeks on,
        /// if you still hold Raffy's envelope, Ray is at the bar asking about it (A1.5), and once
        /// Raffy's gone she tells you his mother called. Then her steady mornings: a word about the ones
        /// you've missed, or, the first time in on a day after the back door, the offer. Otherwise she says hello, or
        /// Sam or Chris does if she's off or they're on together. Then you're at the bar.
        /// </summary>
        void Enter()
        {
            string scene = SceneWaiting(_host.Story, _host.State.Clock);
            // Night one or a booked night too, so she's still who closes up past midnight.
            _kasiaStays = NeedsKasia(_host.Story, _host.State.Clock);
            if (_kasiaStays) _serving = Rosters.Kasia;
            PlayScene(scene ?? Whose(StoryContract.Knots.WalkIn, StoryContract.Knots.SamWalkIn, StoryContract.Knots.ChrisWalkIn), ShowBar);
        }

        /// <summary>The scene Kasia has for you as you walk in, in the order above; null when it's only hello.</summary>
        public static string SceneWaiting(StoryBridge story, GameClock clock)
        {
            if (!story.Met(StoryContract.People.Kasia)) return StoryContract.Knots.NightOne;
            if (OffersTheCoupons(story, clock)) return StoryContract.Knots.CouponJob;
            if (story.Met(StoryContract.People.Juan) && !story.Flag(StoryContract.DidBarBack))
            {
                string knot = BarBackKnot(story, clock);
                return knot == StoryContract.Knots.WalkIn ? null : knot;
            }
            if (story.Flag(StoryContract.DidBarBack) && !story.Flag(StoryContract.BackRoomOpen)) return StoryContract.Knots.BackRoomInvite;
            if (WeddingMissed(story, clock)) return StoryContract.Knots.WeddingMissed;
            if (AsksAboutTheWeddingAgain(story, clock)) return StoryContract.Knots.WeddingAsk;
            if (RaffysEnvelope.RayAsksToday(story, clock.Day)) return StoryContract.Knots.RayAsks;
            if (RaffysEnvelope.KasiaHeardFromHisMother(story, clock.Day)) return StoryContract.Knots.RaffysMother;
            if (KasiasMornings.JustMissed(story, clock) > 0) return StoryContract.Knots.MorningsSkipped;
            if (KasiasMornings.OfferedToday(story, clock)) return StoryContract.Knots.MorningsOffer;
            return null;
        }

        /// <summary>
        /// The story needs her in, on shift or not (Mike, 2026-12-19): night one, the day of your
        /// bar-back shift or the wedding, or a scene waiting as you walk in.
        /// </summary>
        public static bool NeedsKasia(StoryBridge story, GameClock clock) =>
            clock.Night == 1
            || (story.Int(StoryContract.BarBackDay) == clock.Day && !story.Flag(StoryContract.DidBarBack))
            || (story.Int(StoryContract.WeddingDay) == clock.Day && !story.Flag(StoryContract.WeddingOver))
            || SceneWaiting(story, clock) != null;

        void PlayScene(string knot, Action then)
        {
            _host.Story.Set(StoryContract.Broke, _host.State.BankrollNow < _machine.Rules.CreditValue);
            _host.Story.Set(StoryContract.SittingNet, _machine.SittingNet);
            _host.Story.Set(StoryContract.TabsTopCashed, _tabs.TopPrizesCashed(_host.State));
            // "Tomorrow night", as she books it: at 1:00 a.m. that's tonight's evening.
            _host.Story.Set(StoryContract.ShiftDay, _host.State.Clock.Night + 1);
            _host.Story.Set(StoryContract.MorningsJustMissed, KasiasMornings.JustMissed(_host.Story, _host.State.Clock));
            _host.PlayScene(knot, then);
        }

        void SitDown() => _machine.SitDown(_host.State, _host.Pace);

        /// <summary>
        /// Her pull tabs, from under the counter, any time she's open: illegal, but too small for Ed
        /// to care about, so no heat (gdd.md, "Heat"). Her box carries over in the save.
        /// </summary>
        void BuyTabs()
        {
            // The bar as you left it, for the time it is: the same people are in.
            _tabs.Backdrop.sprite = Art.Plate(Art.PlateAt("kasia_bar", _host.State.Clock));
            _tabs.SitDown(_host.State, _host.Pace);
        }

        /// <summary>
        /// The dartboard past the bottles (Mike, 2026-12-31): free, any time she's open. A bet with a
        /// regular is too small for Ed to care about, so no heat, like the pull tabs.
        /// </summary>
        void ThrowDarts()
        {
            var clock = _host.State.Clock;
            DartsTuning.Apply(_dartsRules);
            if (_dartsNight == null || _dartsNightOf != clock.Night)
            {
                _dartsNight = new DartsNight(_dartsRules, DartsRegulars.Tonight(clock.Night, Art.Faces()), clock.Night);
                _dartsNightOf = clock.Night;
            }
            _darts.Backdrop.sprite = Art.Plate(Art.PlateAt("kasia_bar", clock));
            _darts.SitDown(_host.State, _host.Pace, _dartsNight, DartsRegulars.Faces(_dartsNight.Present));
        }

        /// <summary>The board, for the debug panel to tune while you play.</summary>
        public DartsTable Darts => _darts;

        /// <summary>Getting up from the machine, the pull tabs or the dartboard: straight back to the bar; Kasia talks when you take a stool or leave (Mike, 2026-12-14).</summary>
        void OnBreakPoint(BreakPoint point) => ShowBar();
    }
}
