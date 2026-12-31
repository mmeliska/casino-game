using System;
using System.Collections.Generic;
using Starflare.Bowling;
using Starflare.Phone;
using Starflare.Regulars;
using Starflare.Slots;
using Starflare.State;
using Starflare.Ui;
using Starflare.VideoPoker;
using UnityEngine;
using UnityEngine.Events;

namespace Starflare.Game
{
    /// <summary>
    /// Millstone Lanes, Juan's bowling alley. Kasia's coupons put it on the map and are how you
    /// first walk in (A1.3); after that you walk in to the front desk, where Jeff or Kristi,
    /// whoever's on shift, greets you and asks what they can do for you: a lane, the betting
    /// games, a chat, equipment, just watching, or nothing (Mike, 2026-12-02). Out on
    /// the lanes Juan comes over, once a visit; the lanes are open for bowling (bowling spec),
    /// and the steel door opens on the back lot and his late game (<see cref="MillstoneBackLot"/>). The licensed machines by the
    /// counter pay real money, like Kasia's (Mike, 2026-11-20): 8/5 video poker and the Lucky Lanes
    /// slot, about 90% back (Mike, 2026-12-02; Lucky Lanes replaced the Ten Pin, 2026-12-08).
    ///
    /// The lanes: open bowling any time but league night (Tuesdays 7 to 10, when you watch),
    /// unless a short team has asked you to sub. The venue does everything the lane can't know:
    /// tonight's oil from the clock, who's on the lanes, the ball and shoes you own, the sub ask,
    /// Juan's counter, and what the night means to Juan.
    /// </summary>
    public sealed class MillstoneLanes : MonoBehaviour, IPlace
    {
        public const string PlaceId = "millstone-lanes";

        /// <summary>Chuy, the league bowler from the back-lot circle: the lanes' main opponent.</summary>
        public const string Chuy = "avatars-7_r1c1";

        /// <summary>A short team asks between 6:30 and 7:30, at a break point.</summary>
        public const int SubAskFrom = 18 * 60 + 30, SubAskTo = 19 * 60 + 30;

        /// <summary>About one Tuesday in three a team's short (proposed).</summary>
        public const int SubAskOdds = 3;

        /// <summary>The lane's advice button while Juan's around to ask (Mike, 2026-12-02).</summary>
        public const string AskJuan = "Ask Juan for advice";

        /// <summary>Juan's warmer greeting opens at this standing, and he's easy with you at the next.</summary>
        public const int Warmer = 2, Easy = 6;

        /// <summary>The clerks, by their cast ids, so a clerk is also who you have or haven't met.</summary>
        public const string Jeff = StoryContract.People.Jeff, Kristi = StoryContract.People.Kristi;

        /// <summary>What you can ask the clerk about (Mike, 2026-12-02).</summary>
        public enum DeskTalk { Bowling, Games, Gossip }

        /// <summary>The averages of tonight's two other faces on the lanes, besides Chuy's 185.</summary>
        static readonly int[] OtherAverages = { 160, 135 };

        const int ChuysAverage = 185;
        const string Lanes = "lanes_lanes";
        const string League = "lanes_league";
        const string Counter = "lanes_counter";
        const string YourTeam = "Millstone Parts", TheirTeam = "Lane Six";

        IPlaceHost _host;
        MillstoneBackLot _backLot;
        BowlingLane _lane;

        /// <summary>The ball you last picked or bought this visit, or null: you start with your best.</summary>
        BowlingBall _ballInHand;
        /// <summary>Tonight's challenges and the night they're for, kept while you're in and out; not saved.</summary>
        Challenges<Bowler> _challenges;
        int _challengesNight;

        VideoPokerMachine _poker;
        SlotMachine _slots;
        readonly BowlingRules _rules = new BowlingRules();

        /// <summary>How the machine you last got up from went, for the line after.</summary>
        Func<int> _lastNet;

        /// <summary>Juan's been in a scene this visit: his news, if he has any, waits till you come back.</summary>
        bool _juanCameOver;

        /// <summary>You sat down to sub tonight: the get-up plays the league's word, not Juan's.</summary>
        bool _subbing;

        /// <summary>The clerks who've greeted you at the desk this visit.</summary>
        readonly HashSet<string> _greeted = new HashSet<string>();

        /// <summary>The lane the clerk put you on this visit, 1 to 20; 0 until you've asked for one.</summary>
        int _laneNumber;

        /// <summary>Whose friendly game you said yes to, Raffy's or Juan's, or null: the next sit-down is on his lane, for nothing.</summary>
        Bowler _friend;

        /// <summary>Raffy's average: a big hook he's proud of, and not much else yet (to tune).</summary>
        public const int RaffysAverage = 150;

        /// <summary>Juan's: thirty-five years round these lanes, though not Chuy's 185 (proposed, to tune).</summary>
        public const int JuansAverage = 175;

        public string Id => PlaceId;
        public string Name => "Millstone Lanes";
        public PhoneMap.Place Pin => new PhoneMap.Place(PlaceId, Name, 0.22f, 0.44f);

        /// <summary>Opens once Kasia's given you the box to carry.</summary>
        public bool OnMap => OnMapFor(_host.Story);

        public static bool OnMapFor(StoryBridge story) =>
            story.Has(StoryContract.Items.CouponBox) || story.Met(StoryContract.People.Juan);

        /// <summary>9:00 a.m. to midnight; the back lot, round the side, keeps the dice's hours.</summary>
        public Schedule OpenHours => Hours.Lanes;

        public BowlingLane Lane => _lane;

        public void Init(IPlaceHost host, MillstoneBackLot backLot, BowlingLane lane)
        {
            _host = host;
            _backLot = backLot;
            _backLot.Init(host, ShowInside, ShowOutside);
            _lane = lane;
            _lane.Init(_rules, Art.Plate(Art.PlateAt(Lanes, host.State.Clock)), LaneTextures());
            _lane.BreakPointReached += OnGetUp;
            _lane.AdviceAsked += JuanShowsYou;

            string plate = Art.PlateAt(Counter, host.State.Clock);
            _poker = gameObject.AddComponent<VideoPokerMachine>();
            _poker.Init(Art.Plate(plate), Art.Focus(plate), VideoPokerRules.EightFive(), Art.WithArt("lanes", VideoPokerLook.Lanes()));
            _poker.BreakPointReached += _ => OffTheMachine();
            _slots = gameObject.AddComponent<SlotMachine>();
            var reels = SlotRules.LuckyLanes();
            _slots.Init(reels, Art.Plate(plate), Art.Focus(plate), Art.WithArt(reels, SlotLook.LuckyLanes()));
            _slots.BreakPointReached += _ => OffTheMachine();
        }

        /// <summary>You arrive in the lot, under the sign.</summary>
        public void Arrive()
        {
            _juanCameOver = false;
            _friend = null;
            _ballInHand = null;
            _laneNumber = 0;
            _greeted.Clear();
            ShowOutside();
        }

        public void Leave() { }

        // ---- The calendar ----

        /// <summary>The league has every lane: Tuesday, 7 to 10 (<see cref="Hours.League"/>).</summary>
        public static bool LeagueOn(GameClock clock) => Hours.League.IsOn(clock);

        /// <summary>
        /// A team's short this Tuesday: one in three, by the date, so a reload asks the same.
        /// The ask comes between 6:30 and 7:30.
        /// </summary>
        public static bool ShortTonight(GameClock clock) =>
            clock.Weekday == Hours.LeagueDay && clock.MinuteOfDay >= SubAskFrom && clock.MinuteOfDay < SubAskTo &&
            ShortTuesday(clock.Day);

        public static bool ShortTuesday(int day) => unchecked((uint)(day * 2654435761u) >> 7) % SubAskOdds == 0;

        /// <summary>The Lanes' hours as lane wear reads them (<see cref="Hours"/>).</summary>
        static readonly LaneHours LaneHoursHere =
            new LaneHours(Hours.LanesOpen, Hours.LanesClose, Hours.LeagueDay, Hours.LeagueFrom, Hours.LeagueTo);

        /// <summary>Millstone's lanes (Mike, 2026-12-02).</summary>
        public const int LaneCount = 20;

        /// <summary>Chuy's team bowls on lane four (Juan: "Lane four. Don't make him look bad.").</summary>
        public const int SubLane = 4;

        /// <summary>
        /// The lane the clerk puts you on, 1 to 20 at random (Mike, 2026-12-02): by the minute you
        /// ask, so a reload gives the same one. Lane six plays its own oil.
        /// </summary>
        public static int LaneFor(GameClock clock) =>
            (int)((unchecked((uint)(clock.Day * GameClock.MinutesPerDay + clock.MinuteOfDay) * 2654435761u) >> 13) % LaneCount) + 1;

        /// <summary>The clerk on what a game costs, then your answer: take the lane or not.</summary>
        public static string LaneCostKnot(string clerk) =>
            clerk == Jeff ? StoryContract.Knots.LaneCostJeff : StoryContract.Knots.LaneCostKristi;

        /// <summary>The clerk out on the lanes with you, telling you your lane.</summary>
        public static string YourLaneKnot(string clerk) =>
            clerk == Jeff ? StoryContract.Knots.YourLaneJeff : StoryContract.Knots.YourLaneKristi;

        /// <summary>
        /// The lanes as you see them from the seats: full of bowlers while the league has them,
        /// in a style that's drawn it, else the everyday lanes.
        /// </summary>
        public static string LanesView(GameClock clock) => LeagueOn(clock) ? Art.ViewOr(League, Lanes, clock) : Lanes;

        /// <summary><see cref="LanesView(GameClock)"/> with the plates that exist given, for tests.</summary>
        public static string LanesView(GameClock clock, Func<string, bool> hasPlate) =>
            LeagueOn(clock) ? Art.ViewOr(League, Lanes, clock, hasPlate) : Lanes;

        /// <summary>
        /// Who's at the front desk: two back-to-back shifts, the night one from 4 p.m. to close
        /// (<see cref="Hours.MorningDesk"/>). Jeff opens on even days and Kristi closes them, and
        /// the next day they swap, so whoever closed last night opens this morning (Mike,
        /// 2026-12-02). Late night belongs to the night before's shift.
        /// </summary>
        public static string ClerkOn(GameClock clock)
        {
            bool morning = Hours.MorningDesk.IsOn(clock);
            bool jeffOpens = clock.Night % 2 == 0;
            return morning == jeffOpens ? Jeff : Kristi;
        }

        /// <summary>The clerk's greeting at the desk, ending on "What can I do for you?"</summary>
        public static string DeskKnot(string clerk) =>
            clerk == Jeff ? StoryContract.Knots.DeskJeff : StoryContract.Knots.DeskKristi;

        /// <summary>The clerk standing at the desk while you choose (Mike, 2026-12-02), as the greeting's question left them.</summary>
        public static string DeskPose(string clerk) => clerk + "_neutral";

        /// <summary>
        /// The clerk on bowling (the fee, the challenges, the league), the machines, or the
        /// lanes' gossip. Never the back lot.
        /// </summary>
        public static string TalkKnot(string clerk, DeskTalk talk)
        {
            bool jeff = clerk == Jeff;
            return talk switch
            {
                DeskTalk.Bowling => jeff ? StoryContract.Knots.DeskBowlingJeff : StoryContract.Knots.DeskBowlingKristi,
                DeskTalk.Games => jeff ? StoryContract.Knots.DeskGamesJeff : StoryContract.Knots.DeskGamesKristi,
                _ => jeff ? StoryContract.Knots.DeskGossipJeff : StoryContract.Knots.DeskGossipKristi,
            };
        }

        /// <summary>How warm Juan is: a sub night counts two, a challenge won one, open bowling nothing (Mike, 2026-11-23). Saying you'll come and not showing costs one (2026-12-18).</summary>
        public static int Standing(int subNights, int challengesWon, int noShows = 0) => 2 * subNights + challengesWon - noShows;

        /// <summary>
        /// Juan's told you about the lane shift: you asked if he needs a hand, which you can any day
        /// after the coupons. Till then it's on no Calendar or Jobs list, and there's no shift to work
        /// (Mike, 2026-12-22, #28).
        /// </summary>
        public static bool LaneShiftKnown(StoryBridge story, GameClock clock) =>
            story.Met(StoryContract.People.Juan) && clock.Day > story.Int(StoryContract.CouponsDay)
            && story.Flag(StoryContract.AskedLaneShift);

        /// <summary>Juan's taking someone on for the afternoon (<see cref="Hours.LaneShift"/>), and you haven't worked it today.</summary>
        public static bool LaneShiftOn(StoryBridge story, GameClock clock) =>
            LaneShiftKnown(story, clock) && Hours.LaneShift.IsOn(clock) && story.Int(StoryContract.LaneShiftDay) != clock.Day;

        /// <summary>The game Juan texted you about is on: you said yes to tonight, and he's holding the lane.</summary>
        public static bool JuanGameOn(StoryBridge story, GameClock clock) =>
            story.Int(StoryContract.JuanGameDay) == clock.Day
            && clock.MinuteOfDay >= Hours.JuanGameFrom && clock.MinuteOfDay < Hours.JuanGameLatest;

        /// <summary>Whether the Calendar lists your game with Juan on this day, till he gives the lane up.</summary>
        public static bool JuanGameAhead(StoryBridge story, GameClock clock, int day) =>
            story.Int(StoryContract.JuanGameDay) == day && (day > clock.Day || (day == clock.Day && clock.MinuteOfDay < Hours.JuanGameLatest));

        /// <summary>Whether the Calendar lists your night with Chuy's team on this day, till the league's done.</summary>
        public static bool SubAhead(StoryBridge story, GameClock clock, int day) =>
            story.Int(StoryContract.SubTonightDay) == day && day == clock.Day && clock.MinuteOfDay < Hours.LeagueTo;

        /// <summary>
        /// Chuy's team has a lane waiting for you: you said yes to tonight, and it's from half past
        /// six till the league's done. You can say yes by text in the afternoon, so it isn't all day.
        /// </summary>
        public static bool SubbingNow(StoryBridge story, GameClock clock) =>
            SubAhead(story, clock, clock.Day) && clock.MinuteOfDay >= SubAskFrom;

        // ---- Screens ----

        /// <summary>
        /// The lot under the sign. Around back opens once you've met Juan, so the coupons come
        /// first; it's there with the doors shut too, as the late game starts when they close.
        /// </summary>
        void ShowOutside()
        {
            if (!Hours.Lanes.IsOn(_host.State.Clock))
            {
                if (_host.Story.Met(StoryContract.People.Juan))
                    _host.ShowClosed("lanes_front", Hours.Lanes, ("Go around back", _backLot.WalkAround));
                else _host.ShowClosed("lanes_front", Hours.Lanes);
                return;
            }
            if (!_host.Story.Met(StoryContract.People.Juan))
            {
                _host.ShowPlace("lanes_front", ("Go inside", WalkInWithTheBox));
                return;
            }
            _host.ShowPlace("lanes_front",
                ("Go inside", WalkIn),
                ("Go around back", _backLot.WalkAround));
        }

        /// <summary>
        /// The art Juan's lanes are drawn with (Bowling, "Art"): the textures for the maple, the
        /// approach, the gutter, the masking panel and the brick wall above it, and the pictures of
        /// the deck, the balls and the pins, and each ball's surface for the rolling ball. Any not in yet, the lane stands in for itself.
        /// </summary>
        static LaneArt LaneTextures() => new LaneArt
        {
            Boards = Art.Texture("lane_boards"),
            Approach = Art.Texture("lane_approach"),
            Gutter = Art.Texture("lane_gutter"),
            Masking = Art.Texture("lane_masking"),
            Wall = Art.Texture("lane_wall"),
            Deck = Art.BowlingSprite("deck_top"),
            BallHouse = Art.BowlingSprite("ball_house"),
            BallUrethane = Art.BowlingSprite("ball_urethane"),
            BallReactive = Art.BowlingSprite("ball_reactive"),
            PinUp = Art.BowlingSprite("pin_up"),
            PinDown = Art.BowlingSprite("pin_down"),
            PinTop = Art.BowlingSprite("pin_top"),
            SurfaceHouse = Art.Texture("ball_house_surface"),
            SurfaceUrethane = Art.Texture("ball_urethane_surface"),
            SurfaceReactive = Art.Texture("ball_reactive_surface"),
        };

        /// <summary>Through the front door: the clerk on shift greets you at the desk and asks what they can do for you.</summary>
        void WalkIn()
        {
            string clerk = ClerkOn(_host.State.Clock);
            _greeted.Add(clerk);
            _host.PlayScene(DeskKnot(clerk), ShowCounter);
        }

        /// <summary>
        /// The coupons night (A1.3): the clerk on shift still greets you, sees Kasia's box and
        /// sends you out to Juan on the lanes, and says to come back to the counter after if
        /// you need anything (Mike, 2026-12-03). Juan takes the box out there, and you're left
        /// watching the lanes, with the back button to the counter.
        /// </summary>
        void WalkInWithTheBox()
        {
            string clerk = ClerkOn(_host.State.Clock);
            _greeted.Add(clerk);
            _host.PlayScene(DeskKnot(clerk), () => _host.PlayScene(StoryContract.Knots.Coupons, AfterCoupons));
        }

        /// <summary>Juan has the box and has been seen, so he doesn't come over again this visit.</summary>
        void AfterCoupons()
        {
            _juanCameOver = true;
            ShowInside();
        }

        /// <summary>
        /// Juan's scene out on the lanes, if one's due: Raffy's scenes and, on a short Tuesday
        /// between 6:30 and 7:30, the league's ask come first; any of them has Juan in it.
        /// Otherwise Juan comes over on his own only with news: the Starflare, after Kasia's wedding
        /// (A1.6), unless he's out back running the late game. The rest of the time you call him
        /// over yourself (Mike, 2026-12-17). False when there's nothing to play.
        /// </summary>
        bool JuanFirst(Action then) => StoryFirst(then) || JuanComesOver(then);

        /// <summary>
        /// Raffy's scenes, or the league's ask: they come first even on your way to a lane. Meeting
        /// Raffy (your first time out on the lanes after the coupons; Mike, 2026-12-14) ends on his
        /// friendly game if you take it, on his lane, before anything else.
        /// </summary>
        bool StoryFirst(Action then)
        {
            var clock = _host.State.Clock;
            if (RaffysEnvelope.MeetsRaffyToday(_host.Story, clock))
            {
                _juanCameOver = true;
                _host.PlayScene(StoryContract.Knots.RaffyMeets, () =>
                {
                    if (_host.Story.Flag(StoryContract.RaffyBowls)) BowlWithRaffy();
                    else then();
                });
                return true;
            }
            if (JuanGameFirst()) return true;
            string knot =
                RaffysEnvelope.HandsOffToday(_host.Story, clock.Day) ? StoryContract.Knots.RaffyHandsOff
                : RaffysEnvelope.RaffyHidingToday(_host.Story) ? StoryContract.Knots.RaffyHiding
                : RaffysEnvelope.RaffyPaysToday(_host.Story, clock.Day) ? StoryContract.Knots.RaffyPays
                : SubAskDue(_host.Story, clock)
                    ? StoryContract.Knots.LeagueSubAsk
                : null;
            if (knot == null) return false;
            _juanCameOver = true;
            _host.PlayScene(knot, then);
            return true;
        }

        /// <summary>Juan's waiting for the game you said yes to by text: he walks you to his lane (Mike, 2026-12-18).</summary>
        bool JuanGameFirst()
        {
            if (!JuanGameOn(_host.Story, _host.State.Clock)) return false;
            _juanCameOver = true;
            // Told here as well as in his scene, so it's played once however the scene ends.
            _host.Story.Set(StoryContract.JuanGameDay, 0);
            _host.PlayScene(StoryContract.Knots.JuanGame, () => BowlWith(Juan()));
            return true;
        }

        /// <summary>
        /// Chuy's team asks you to sub: a short Tuesday between 6:30 and 7:30, once a night, and
        /// never the night you brought the coupons, when they've only just seen you (Mike, 2026-12-03).
        /// </summary>
        public static bool SubAskDue(StoryBridge story, GameClock clock) =>
            story.Met(StoryContract.People.Juan) && ShortTonight(clock)
            && story.Int(StoryContract.SubAskedDay) != clock.Day
            && story.Int(StoryContract.CouponsDay) != clock.Day;

        bool JuanComesOver(Action then)
        {
            if (_juanCameOver || !JuanHasNews(_host.Story) || MillstoneBackLot.GameOn(_host.State.Clock)) return false;
            TalkToJuan(then);
            return true;
        }

        /// <summary>
        /// Juan comes over on his own only to tell you about the Starflare, once Kasia's wedding is
        /// over (A1.6): Bridgehead waits on it, so it can't hang on your thinking to ask. You met him
        /// over the coupons; otherwise "Find and talk to Juan" calls him over (Mike, 2026-12-17).
        /// </summary>
        public static bool JuanHasNews(StoryBridge story) =>
            story.Flag(StoryContract.WeddingOver) && !story.Flag(StoryContract.JuanToldFlare);

        /// <summary>Juan comes over with news, or you go and find him.</summary>
        void TalkToJuan(Action then)
        {
            _juanCameOver = true;
            _host.PlayScene(StoryContract.Knots.Juan, then);
        }

        /// <summary>Juan's afternoon job: four hours on, you're back out on the lanes.</summary>
        void WorkTheLaneShift()
        {
            _juanCameOver = true;
            _host.Story.Set(StoryContract.ShiftHours, Hours.LaneShiftHours);
            _host.PlayScene(StoryContract.Knots.LaneShift, ShowInside);
        }

        /// <summary>
        /// "Ask Juan for advice" (Mike, 2026-12-02): the game waits while you step off the lane to
        /// Juan, the lanes behind him, and ask him your questions (each step of a throw, or
        /// scoring); then back to the game as you left it. He never comes over mid-game on his
        /// own; get up without asking and you're watching the lanes, where he comes over only
        /// with news.
        /// </summary>
        void JuanShowsYou()
        {
            _juanCameOver = true;
            _host.PlaySceneAway(StoryContract.Knots.JuanAdvice, _lane.StepAway, _lane.StepBack);
        }

        /// <summary>
        /// Your first game ever, with Juan around (not on a sub night, not while he's out back):
        /// the clerk fetches him, and he walks you through a shot (Mike, 2026-12-02).
        /// </summary>
        bool FirstTimeBowling =>
            !_host.Story.Flag(StoryContract.BowledAtLanes) && !SubbingTonight() && !MillstoneBackLot.GameOn(_host.State.Clock);

        /// <summary>
        /// Out on the lanes, after Juan's scene if one's due. Bowling, unless the league has the
        /// lanes and you're not subbing.
        /// </summary>
        void ShowInside()
        {
            if (ClosedOnYou()) return;
            if (JuanFirst(ShowInside)) return;
            var clock = _host.State.Clock;
            var actions = new List<(string, UnityAction)>();
            // A lane is the desk's to give (Bowling, under its Games; Mike, 2026-12-03 and 2026-12-17), except on a sub
            // night, when Chuy's team is waiting for you out here.
            if (SubbingTonight()) actions.Add(("Bowl for Chuy's team", Bowl));
            // Juan's always there to talk to while you watch, unless he's out back running the late game.
            if (!MillstoneBackLot.GameOn(clock)) actions.Add(("Find and talk to Juan", () => TalkToJuan(ShowInside)));
            if (LaneShiftOn(_host.Story, clock)) actions.Add(("Work the lane shift", WorkTheLaneShift));
            string view = LanesView(clock);
            actions.Add(("Watch the lanes", () => _host.ShowWait(view, "Watch the lanes", 0, StoryContract.WaitPools.Lanes, ShowInside)));
            actions.Add(("Step out back", _backLot.StepOut));
            // The back button is back to the desk, the way you came in (Mike, 2026-12-17); the
            // way out of the building is the desk's "Nothing, I'm heading back outside".
            actions.Add((UiKit.WayOut("Go to the counter"), ShowCounter));
            _host.ShowPlace(view, actions.ToArray());
        }

        bool SubbingTonight() => SubbingNow(_host.Story, _host.State.Clock);

        bool CanBowl => SubbingTonight() || !LeagueOn(_host.State.Clock);

        /// <summary>
        /// The front desk, after "What can I do for you?" (Mike, 2026-12-02): ask for information,
        /// the games (bowling and the machines, <see cref="ShowGames"/>; Mike, 2026-12-17), buy
        /// equipment, go out and watch, or leave. The rest are lines you say to the clerk (Mike,
        /// 2026-12-02). A choice that opens another menu carries the arrow. Bowling is always
        /// there: while the league has the lanes and you're not subbing, the clerk says so (Mike, 2026-12-06). No
        /// equipment once there's nothing you can pay for.
        /// </summary>
        void ShowCounter()
        {
            // He sees you come in, so you needn't go looking for him out on the lanes.
            if (JuanGameFirst()) return;
            // The shift changed while you were out on the lanes, and
            // whoever's on now has never met you: they introduce themselves first (Mike, 2026-12-02).
            string clerk = ClerkOn(_host.State.Clock);
            if (!_greeted.Contains(clerk) && !_host.Story.Met(clerk))
            {
                _greeted.Add(clerk);
                _host.PlayScene(DeskKnot(clerk), ShowCounter);
                return;
            }
            var actions = new List<(string, UnityAction)>();
            actions.Add((UiKit.OpensMenu("I need some information"), ShowInformation));
            actions.Add(GamesMenu.Item(ShowGames));
            if (ForSale().Count > 0) actions.Add((UiKit.OpensMenu("I'd like to buy some equipment"), ShowEquipment));
            actions.Add(("I'm just here to watch the lanes", ShowInside));
            actions.Add((UiKit.WayOut("Nothing, I'm heading back outside"), ShowOutside));
            AtTheDesk(actions);
        }

        /// <summary>
        /// The desk's Games (Mike, 2026-12-17), the clerk out of the picture while you choose: Bowling, which is
        /// asking for a lane (<see cref="GetLane"/>; the clerk tells you what it costs), and the
        /// licensed machines by the counter, the 8/5 poker machine and the Lucky Lanes slot.
        /// </summary>
        void ShowGames()
        {
            if (ClosedOnYou()) return;
            _host.ShowGames(Counter, ShowCounter,
                GamesMenu.Tile("bowling", "Bowling", GamesMenu.BowlingLine, GetLane),
                GamesMenu.Tile("video_poker", "Video Poker", GamesMenu.VideoPokerLine, () => _host.LeavePlaceScreen(SitAtPoker)),
                GamesMenu.Tile("slots", "Slots", GamesMenu.LuckyLanesLine, () => _host.LeavePlaceScreen(SitAtSlots)));
        }

        /// <summary>Asking whoever's on: bowling, the machines, or the gossip, as long as you like.</summary>
        void ShowInformation()
        {
            void Talk(DeskTalk talk) => _host.PlayScene(TalkKnot(ClerkOn(_host.State.Clock), talk), ShowInformation);
            AtTheDesk(new List<(string, UnityAction)>
            {
                ("Tell me about bowling", () => Talk(DeskTalk.Bowling)),
                ("Tell me about the betting games", () => Talk(DeskTalk.Games)),
                ("Heard any good gossip?", () => Talk(DeskTalk.Gossip)),
                (UiKit.WayOut("That's all, thanks"), ShowCounter),
            });
        }

        /// <summary>The counter's plate for now, day or night, behind the machine.</summary>
        void SitAtPoker()
        {
            string plate = Art.PlateAt(Counter, _host.State.Clock);
            _poker.SetBackdrop(Art.Plate(plate), Art.Focus(plate));
            _poker.SitDown(_host.State, _host.Pace);
            _lastNet = () => _poker.SittingNet;
        }

        void SitAtSlots()
        {
            string plate = Art.PlateAt(Counter, _host.State.Clock);
            _slots.SetBackdrop(Art.Plate(plate), Art.Focus(plate));
            _slots.SitDown(_host.State, _host.Pace);
            _lastNet = () => _slots.SittingNet;
        }

        /// <summary>Up from a machine, a break point: a line about how it went, then back to the desk.</summary>
        void OffTheMachine()
        {
            int cheapest = Math.Min(_poker.Rules.CreditValue, _slots.Rules.BetFor(1, 1));
            _host.Story.Set(StoryContract.Broke, _host.State.BankrollNow < cheapest);
            _host.Story.Set(StoryContract.SittingNet, _lastNet?.Invoke() ?? 0);
            _host.PlayScene(StoryContract.Knots.LanesMachineGetUp, ShowCounter);
        }

        /// <summary>What your first game costs: the fee, and rental shoes unless you own a pair.</summary>
        int LaneCost => _rules.OpenGameCost(!_host.Story.Has(StoryContract.Items.BowlingShoes), shoesPaid: false);

        /// <summary>
        /// Bowling, from the desk's Games (asking for a lane; Mike, 2026-12-02): the clerk tells you what it costs, and you can
        /// take it or back out to the desk; short of the cost, or while the league has the lanes
        /// and you're not subbing (Mike, 2026-12-06), there's nothing to take.
        /// </summary>
        void GetLane()
        {
            var story = _host.Story;
            bool open = CanBowl;
            story.Set(StoryContract.LaneCost, LaneCost);
            story.Set(StoryContract.TookLane, false);
            story.Set(StoryContract.LeagueHasLanes, !open);
            story.Set(StoryContract.TeamWaiting, SubbingTonight());
            _host.PlayScene(LaneCostKnot(ClerkOn(_host.State.Clock)), () =>
            {
                if (open && story.Flag(StoryContract.TookLane)) OutToTheLane();
                else ShowCounter();
            });
        }

        /// <summary>
        /// Out to the lanes: Raffy's scenes or the league's ask first if one's due, then the clerk
        /// tells you your lane, and the game starts (Mike, 2026-12-02); Juan doesn't stop you on
        /// the way, and you can ask him for advice while you bowl (<see cref="JuanShowsYou"/>). A sub night has its lane already, so it goes
        /// straight to the team; if the league's ask ends with the league on and you not
        /// subbing, you're left on the lanes to watch.
        /// </summary>
        void OutToTheLane()
        {
            if (StoryFirst(OutToTheLane)) return;
            if (SubbingTonight())
            {
                Bowl();
                return;
            }
            if (!CanBowl)
            {
                ShowInside();
                return;
            }
            _laneNumber = LaneFor(_host.State.Clock);
            _host.Story.Set(StoryContract.DeskLane, _laneNumber);
            _host.Story.Set(StoryContract.FirstFrameWithJuan, FirstTimeBowling);
            _host.PlayScene(YourLaneKnot(ClerkOn(_host.State.Clock)), Bowl);
        }

        /// <summary>
        /// The balls and shoes for sale, each gone once bought (Mike, 2026-11-23), sold by Jeff
        /// or Kristi, not Juan (Mike, 2026-12-02). Everything you don't have is on the counter
        /// with its price; what you can't pay for yet is there but faint, and can't be taken
        /// (Mike, 2026-12-22, #29). What you buy goes in Items, and you keep every ball (Mike, 2026-12-18).
        /// </summary>
        List<(string, UnityAction)> ForSale()
        {
            var items = new List<(string, UnityAction)>();
            int cash = _host.State.BankrollNow;
            foreach (var ball in _rules.BallsForSale(OwnedBalls))
            {
                int price = _rules.PriceOf(ball);
                items.Add(($"I'll take the {ball.Name.ToLowerInvariant()}, {UiKit.Money(price)}", price <= cash ? () => BuyBall(ball, price) : (UnityAction)null));
            }
            if (!_host.Story.Has(StoryContract.Items.BowlingShoes))
                items.Add(($"I'll take a pair of shoes, {UiKit.Money(_rules.ShoesPrice)}", _rules.ShoesPrice <= cash ? BuyShoes : (UnityAction)null));
            return items;
        }

        void ShowEquipment()
        {
            var actions = ForSale();
            actions.Add((UiKit.WayOut("That's all, thanks"), ShowCounter));
            AtTheDesk(actions);
        }

        /// <summary>The counter, with whoever's on shift standing behind it.</summary>
        /// <summary>
        /// The doors have shut since you came in: the lanes and the desk are where everything here
        /// comes back to, so this is the next break point. Whoever's on the desk comes to tell you
        /// it's closing time (Mike, 2026-12-13), and you're out in the lot.
        /// </summary>
        bool ClosedOnYou()
        {
            var clock = _host.State.Clock;
            if (Hours.Lanes.IsOn(clock)) return false;
            _host.PlayScene(ClosingKnot(ClerkOn(clock)), ShowOutside);
            return true;
        }

        /// <summary>The clerk on shift telling you it's closing time; the first time, the hours.</summary>
        public static string ClosingKnot(string clerk) =>
            clerk == Jeff ? StoryContract.Knots.LanesClosesJeff : StoryContract.Knots.LanesClosesKristi;

        void AtTheDesk(List<(string, UnityAction)> actions)
        {
            if (ClosedOnYou()) return;
            _host.ShowPlaceWith(Counter, DeskPose(ClerkOn(_host.State.Clock)), actions.ToArray());
        }

        /// <summary>The balls you own, the better one last.</summary>
        List<BowlingBall> OwnedBalls
        {
            get
            {
                var owned = new List<BowlingBall>();
                if (_host.Story.Has(StoryContract.Items.UrethaneBall)) owned.Add(BowlingBall.Urethane);
                if (_host.Story.Has(StoryContract.Items.ReactiveBall)) owned.Add(BowlingBall.Reactive);
                return owned;
            }
        }

        static string ItemOf(BowlingBall ball) =>
            ball == BowlingBall.Reactive ? StoryContract.Items.ReactiveBall : StoryContract.Items.UrethaneBall;

        void BuyBall(BowlingBall ball, int price)
        {
            // In your hands before the money moves, which is what saves.
            _host.Story.SetHas(ItemOf(ball));
            _ballInHand = ball;
            _host.State.Spend(price);
            ShowEquipment();
        }

        void BuyShoes()
        {
            _host.Story.SetHas(StoryContract.Items.BowlingShoes);
            _host.State.Spend(_rules.ShoesPrice);
            ShowEquipment();
        }

        // ---- The lane ----

        void Bowl() => _host.LeavePlaceScreen(SitDownNow);

        void BowlWithRaffy()
        {
            _host.Story.Set(StoryContract.RaffyBowls, false);
            BowlWith(Raffy());
        }

        /// <summary>Onto a friend's lane for a game between you: it's his treat, so there's no desk and no fee.</summary>
        void BowlWith(Bowler friend)
        {
            _friend = friend;
            Bowl();
        }

        /// <summary>Raffy, for his friendly game.</summary>
        public static Bowler Raffy() => Bowler.WithAverage("Raffy", "", RaffysAverage);

        /// <summary>Juan, for the game he texts you about.</summary>
        public static Bowler Juan() => Bowler.WithAverage("Juan", "", JuansAverage);

        /// <summary>
        /// Onto the lane, with Juan to ask for advice while he's not out back running the late
        /// game. Your first game ever, he walks you through a shot first; a sub night goes
        /// straight to the team's first game.
        /// </summary>
        void SitDownNow()
        {
            _rules.Hand = BowlingHand.Current;
            bool subbing = SubbingTonight();
            if (!subbing && _laneNumber == 0) _laneNumber = LaneFor(_host.State.Clock);
            var setup = Tonight(_host.State.Clock, subbing, _rules, subbing ? SubLane : _laneNumber);
            _subbing = setup.Match != null;
            int night = _host.State.Clock.Night;
            if (_challenges == null || _challengesNight != night)
            {
                _challenges = new Challenges<Bowler>(_rules, setup.Seed);
                _challengesNight = night;
            }
            setup.Challenges = _challenges;
            // The house ball's always on the rack. You start with your best, or the one you last
            // picked or bought this visit.
            var balls = new List<BowlingBall> { BowlingBall.House };
            balls.AddRange(OwnedBalls);
            setup.Balls = balls;
            setup.Ball = _ballInHand ?? balls[balls.Count - 1];
            setup.OwnShoes = _host.Story.Has(StoryContract.Items.BowlingShoes);
            setup.Advice = MillstoneBackLot.GameOn(_host.State.Clock) ? null : AskJuan;
            if (!subbing) setup.Friendly = _friend;
            _friend = null;
            bool first = FirstTimeBowling;
            if (first)
            {
                // Juan walks you through a shot, so that's him come over.
                setup.Practice = PracticeFrame.Juans();
                _juanCameOver = true;
            }
            setup.Faces = FacesOf(setup);
            setup.EyeFt = LaneCamera.EyeFt;
            setup.Look = LaneCamera.Look();
            _lane.SitDown(_host.State, _host.Pace, setup);
            if (first) _host.PlaySceneOver(StoryContract.Knots.JuanFirstFrame, _lane, () => { });
        }

        /// <summary>
        /// What the lane gets tonight: your lane's oil (lane six's own, else the house shot), worn
        /// by the balls since Juan oiled it at five; tonight's regulars (Chuy and two faces, by the night); and on a sub night the
        /// match, Chuy on your team.
        /// </summary>
        public static LaneSetup Tonight(GameClock clock, bool subbing, BowlingRules rules, int lane)
        {
            var pattern = lane == 6 ? LanePattern.LaneSix : LanePattern.House;
            int balls = LaneWear.BallsSinceOiling(clock.Weekday, clock.MinuteOfDay, LaneHoursHere);
            var faces = TonightsFaces(clock.Night, subbing ? 7 : 3);
            var setup = new LaneSetup
            {
                Oil = LaneOil.Worn(pattern, balls, rules.Hand),
                Seed = clock.Day * GameClock.MinutesPerDay + clock.MinuteOfDay,
            };
            if (!subbing)
            {
                setup.Regulars = new[]
                {
                    Bowler.WithAverage(faces[0].name, faces[0].id, ChuysAverage),
                    Bowler.WithAverage(faces[1].name, faces[1].id, OtherAverages[0]),
                    Bowler.WithAverage(faces[2].name, faces[2].id, OtherAverages[1]),
                };
                return setup;
            }
            var rng = new System.Random(clock.Day);
            var bowlers = new Bowler[faces.Length];
            for (int i = 0; i < faces.Length; i++)
                bowlers[i] = Bowler.WithAverage(faces[i].name, faces[i].id, i == 0 ? ChuysAverage : rng.Next(130, 191));
            setup.Match = new LeagueMatch(YourTeam, TheirTeam,
                new[] { bowlers[0], bowlers[1], bowlers[2] },
                new[] { bowlers[3], bowlers[4], bowlers[5], bowlers[6] },
                rules.LeagueGames, rules.SidePot);
            return setup;
        }

        /// <summary>The faces of everyone on the lanes tonight, for the challenger's card and "Leon's Turn".</summary>
        static Dictionary<string, Sprite> FacesOf(LaneSetup setup)
        {
            var bowlers = new List<Bowler>(setup.Regulars);
            if (setup.Match != null)
            {
                bowlers.AddRange(setup.Match.Mates);
                bowlers.AddRange(setup.Match.Opponents);
            }
            var faces = new Dictionary<string, Sprite>();
            foreach (var bowler in bowlers)
                if (!string.IsNullOrEmpty(bowler.Face) && !faces.ContainsKey(bowler.Face)) faces[bowler.Face] = Art.Face(bowler.Face);
            return faces;
        }

        /// <summary>Chuy first, then faces from the Lanes' crowd, by the night: (name, face id).</summary>
        static (string name, string id)[] TonightsFaces(int night, int count)
        {
            var roster = Art.Faces();
            var names = new Dictionary<string, string>();
            var patrons = new List<string>();
            foreach (var face in roster) names[face.id] = face.FirstName;
            foreach (var face in FaceRoster.PatronsAt(roster, PlaceId))
                if (face.id != Chuy) patrons.Add(face.id);
            string[] ids = patrons.Count + 1 >= count ? Crowd.Pick(night, PlaceId + "/lanes", new[] { Chuy }, patrons, count) : null;
            if (ids != null)
            {
                // Chuy's always on the lanes, and first: the main opponent, and the sub night's captain.
                int at = Array.IndexOf(ids, Chuy);
                (ids[0], ids[at]) = (ids[at], ids[0]);
            }
            var picked = new (string, string)[count];
            for (int i = 0; i < count; i++)
            {
                string id = ids != null ? ids[i] : i == 0 ? Chuy : "";
                string name = names.TryGetValue(id, out string n) && !string.IsNullOrEmpty(n) ? n : i == 0 ? "Chuy" : $"Bowler {i}";
                picked[i] = (name, id);
            }
            return picked;
        }

        /// <summary>
        /// Up from the lane: the night goes into the story (games, the best one, challenges won,
        /// a sub night finished), then the league's word or Juan's, then back inside.
        /// </summary>
        void OnGetUp(BreakPoint point)
        {
            var story = _host.Story;
            story.Set(StoryContract.Broke, _host.State.BankrollNow < _rules.LaneFee);
            _ballInHand = _lane.Picked ?? _ballInHand;
            story.Set(StoryContract.SittingNet, _lane.SittingNet);
            story.Set(StoryContract.GamesBowled, _lane.GamesBowled);
            story.Set(StoryContract.BestGame, _lane.BestGame);
            story.Set(StoryContract.ChallengesWonTonight, _lane.ChallengesWon);
            story.Set(StoryContract.WalkedOutOn, _lane.WalkedOutOn?.Name ?? "");
            story.Set(StoryContract.WalkedOutStake, _lane.WalkedOutStake);
            story.Set(StoryContract.ChallengesWon, story.Int(StoryContract.ChallengesWon) + _lane.ChallengesWon);
            if (_lane.GamesBowled > 0) story.Set(StoryContract.BowledAtLanes, true);
            story.Set(StoryContract.LaneGames, story.Int(StoryContract.LaneGames) + _lane.GamesBowled);

            if (!_subbing)
            {
                _host.PlayScene(StoryContract.Knots.BowlGetUp, ShowInside);
                return;
            }
            _subbing = false;
            story.Set(StoryContract.SubTonightDay, -1);
            story.Set(StoryContract.SubGamesWon, _lane.GamesWon);
            story.Set(StoryContract.SubFinished, _lane.FinishedNight);
            if (_lane.FinishedNight) story.Set(StoryContract.SubNights, story.Int(StoryContract.SubNights) + 1);
            bool shirts = _lane.FinishedNight && !story.Flag(StoryContract.ShirtsAsked);
            _host.PlayScene(StoryContract.Knots.LeagueSubDone,
                shirts ? () => _host.PlayScene(StoryContract.Knots.BowlShirts, ShowInside) : (Action)ShowInside);
        }
    }
}
