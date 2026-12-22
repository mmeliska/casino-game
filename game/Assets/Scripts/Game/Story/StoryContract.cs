namespace Starflare.Game
{
    /// <summary>
    /// Everything the C# side knows the Ink story by name: the variables it reads or writes, the
    /// external functions it binds, and the knots it starts. Nowhere else spells these out, and
    /// <c>StoryContractTests</c> compiles <c>northlight.ink</c> and checks every one exists, so a
    /// rename on either side fails the tests instead of a scene.
    /// </summary>
    public static class StoryContract
    {
        // Pushed from the player state before every scene (StoryBridge.Sync).
        public const string PlayerName = "player_name";
        public const string Bankroll = "bankroll";
        public const string Book = "book";
        public const string Day = "day";
        public const string NextSaturday = "next_saturday";
        public const string Hour = "hour";
        public const string Slot = "slot";

        /// <summary>
        /// Hours since you last woke, and the tired mark (time-and-day-slots §7): people remark on
        /// it at break points, never mid-hand.
        /// </summary>
        public const string HoursAwake = "hours_awake", Tired = "tired";
        public const string RegisterBox = "register_box";

        /// <summary>Whether Kasia and Dot are in (<see cref="Rosters"/>), and when they're next on, as their stand-ins say it (Mike, 2026-12-19).</summary>
        public const string KasiaIn = "kasia_in", KasiaBack = "kasia_back", DotIn = "dot_in", DotBack = "dot_back";

        /// <summary>Who's working alongside Kasia, "sam" or "chris", or "" (<see cref="Rosters.BesideKasia"/>; Mike, 2026-12-19).</summary>
        public const string BarWith = "bar_with";

        /// <summary>Who you're talking to on the stool: set by the Tap as it starts, changed by the story when you ask for the other one.</summary>
        public const string TalkingTo = "talking_to";

        /// <summary>With Dot off, it's Curtis at the desk rather than Doreen (<see cref="Hours.CurtissShifts"/>).</summary>
        public const string CurtisIn = "curtis_in";

        // The weather right now (Forecast), for lines that notice it: the sky as
        // StoryBridge.SkyName spells it, and the temperature in °F.
        public const string Sky = "sky";
        public const string Temperature = "temperature";

        /// <summary>
        /// The next daytime's weather, as the TV gives it: today's if it's before 6:00 a.m., else
        /// tomorrow's (<c>Forecast.Outlook</c>), so a wait piece's forecast comes true.
        /// </summary>
        public const string ForecastSky = "forecast_sky", ForecastHigh = "forecast_high";

        /// <summary>
        /// The wait pieces you've had lately (newest last) and the once-only ones you've heard,
        /// each a space-separated list of knots kept by <c>WaitPieces</c> (Mike, 2026-12-13).
        /// </summary>
        public const string WaitRecent = "wait_recent", WaitHeard = "wait_heard";

        // Set by the venue before a scene at its machine.
        public const string Broke = "broke";
        public const string SittingNet = "sitting_net";

        /// <summary>"Nurse a beer" on Kasia's stool (Mike, 2026-12-17): the Tap passes the time once the scene ends.</summary>
        public const string NursingBeer = "nursing_beer";

        /// <summary>The top prizes cashed out of Kasia's pull tabs, every box together: she crosses them off the card.</summary>
        public const string TabsTopCashed = "tabs_top_cashed";

        // Story flags the city and venues read to pick a scene or open a place.
        public const string CheckedIn = "checked_in";
        public const string CantSleep = "cant_sleep";
        public const string AskedDotAboutTheBar = "asked_dot_about_bar";

        /// <summary>The room has taught waiting once; the line it says, "Kasia's Tap opens at 12:00 PM".</summary>
        public const string TaughtWaiting = "taught_waiting", NextOpen = "next_open";
        public const string DidBarBack = "did_bar_back";
        public const string BackRoomOpen = "back_room_open";
        public const string SatWithRosa = "sat_with_rosa";
        public const string RolledWithJuan = "rolled_with_juan";

        // Kasia's wedding (A1.4): the day it's booked for (0 until it is), how many times you've
        // said no or not shown up, the day she last asked, whether it's behind you, and (for the
        // romance characters later) the job you took and who you danced with.
        public const string WeddingDay = "wedding_day";
        public const string WeddingMisses = "wedding_misses";
        public const string WeddingAskedDay = "wedding_asked_day";
        public const string WorkedWedding = "worked_wedding";
        public const string WeddingOver = "wedding_over";
        /// <summary>Juan's told you about the Starflare, the first time he comes over after the wedding; Bridgehead opens with it.</summary>
        public const string JuanToldFlare = "juan_told_flare";
        public const string WeddingRole = "wedding_role";
        public const string DancedWith = "danced_with";
        public const string DanceKeen = "dance_keen";

        // Raffy's envelope (A1.3, at the Lanes): whether you've looked inside.
        public const string OpenedEnvelope = "opened_envelope";

        // Bridgehead (A1.6, S3): the day you met Mitch; the trucker's been at the pumps,
        // and whether you spotted him the twenty, with the day (the seed's reveal waits on it).
        public const string MetMitchDay = "met_mitch_day";
        public const string TruckerPassed = "trucker_passed";
        public const string HelpedTrucker = "helped_trucker";
        public const string HelpedTruckerDay = "helped_trucker_day";

        // The Flare (A1.6, A1.7, R1): the day you met Gus, the boot and the jar; visits on
        // separate days and the last one, blackjack sittings; the days you met Pete and
        // Jalen; Gus's secret (the notice, then kept or told to Pete); Pete saying your name; Gus
        // and Dot asking after each other; Gus's trust.
        public const string MetGusDay = "met_gus_day";
        public const string RubbedBoot = "rubbed_boot";
        public const string TippedJar = "tipped_jar";
        public const string FlareVisits = "flare_visits";
        public const string FlareLastDay = "flare_last_day";
        public const string FlareSittings = "flare_sittings";
        public const string MetPeteDay = "met_pete_day";
        public const string MetJalenDay = "met_jalen_day";
        public const string SawNotice = "saw_notice";
        public const string SawNoticeDay = "saw_notice_day";
        public const string KeptGusSecret = "kept_gus_secret";
        public const string ToldPete = "told_pete";
        public const string PeteSaidName = "pete_said_name";
        public const string GusAskedAfterDot = "gus_asked_after_dot";
        public const string DotAskedAfterGus = "dot_asked_after_gus";
        public const string GusTrust = "gus_trust";

        // Raffy's envelope comes due (A1.5, envelope.ink): Ray asking and the day he started,
        // Dot's warning, finding Raffy, how it was settled ("returned", "kept", "helped", "lied")
        // and the day, giving Raffy up, his payments, the lie found out, Kasia's word about his
        // mother, and whether the drive's been plugged in.
        // Raffy at the Lanes (Mike, 2026-12-14): the day you met, whether you said yes to his friendly
        // game (the Lanes seat you with him), and the day he left you the envelope, which starts Ray's count.
        public const string MetRaffyDay = "met_raffy_day", RaffyBowls = "raffy_bowls", EnvelopeDay = "envelope_day";
        public const string RayAsking = "ray_asking";
        public const string RayAskingDay = "ray_asking_day";
        public const string DotWarnedEnvelope = "dot_warned_envelope";
        public const string FoundRaffy = "found_raffy";
        public const string EnvelopeSettled = "envelope_settled";
        public const string EnvelopeSettledDay = "envelope_settled_day";
        public const string GaveUpRaffy = "gave_up_raffy";
        public const string RaffyOwes = "raffy_owes";
        public const string RaffyPaidDay = "raffy_paid_day";
        public const string RaffyStoppedPaying = "raffy_stopped_paying";
        public const string RaffyPaidOff = "raffy_paid_off";
        public const string RayNamedYou = "ray_named_you";
        public const string KasiaMomCalled = "kasia_mom_called";
        public const string DrivePluggedIn = "drive_plugged_in";
        public const string DrivePhonedHome = "drive_phoned_home";

        // Millstone Lanes' bowling (bowling spec).
        public const string BowledAtLanes = "bowled_at_lanes";
        public const string SubNights = "sub_nights";
        public const string ChallengesWon = "challenges_won";
        public const string SubAskedDay = "sub_asked_day";
        public const string SubTonightDay = "sub_tonight_day";
        /// <summary>The day you brought Juan the coupons: no sub ask that night (Mike, 2026-12-03).</summary>
        public const string CouponsDay = "coupons_day";

        /// <summary>Chuy's team is waiting for you right now; the lanes set it before the clerk's lines.</summary>
        public const string TeamWaiting = "team_waiting";

        /// <summary>
        /// Juan's texts (Mike, 2026-12-18): every game you've bowled here, the day you said yes to
        /// bowling one with him (0 when there's nothing on), and the times you said yes and didn't show.
        /// </summary>
        public const string LaneGames = "lane_games", JuanGameDay = "juan_game_day", JuanNoShows = "juan_no_shows";
        public const string ShirtsAsked = "shirts_asked";
        public const string ChippedInShirts = "chipped_in_shirts";

        // Set by the lanes at the break point, for the lines after.
        public const string GamesBowled = "games_bowled";
        public const string BestGame = "best_game";
        public const string ChallengesWonTonight = "challenges_won_tonight";
        public const string SubGamesWon = "sub_games_won";
        public const string SubFinished = "sub_finished";

        /// <summary>The regular whose challenge you walked out on as you got up ("" if none), and the stake you paid him.</summary>
        public const string WalkedOutOn = "walked_out_on";
        public const string WalkedOutStake = "walked_out_stake";

        // The desk's "I'd like a lane" (Mike, 2026-12-02): what the first game costs, whether you
        // took the lane after hearing it, and the lane the clerk puts you on, 1 to 20.
        public const string LaneCost = "lane_cost";
        public const string TookLane = "took_lane";
        public const string DeskLane = "desk_lane";

        /// <summary>
        /// Asked for a lane while the league has them and you're not subbing: the clerk says so
        /// and there's nothing to take (Mike, 2026-12-06).
        /// </summary>
        public const string LeagueHasLanes = "league_has_lanes";

        /// <summary>Juan's told you his name, the first time he comes over (Mike, 2026-12-02).</summary>
        public const string JuanIntroduced = "juan_introduced";

        /// <summary>Your first game ever: the clerk fetches Juan to walk you through a shot (Mike, 2026-12-02).</summary>
        public const string FirstFrameWithJuan = "first_frame_with_juan";

        // Set only by the debug panel's checkpoints, so a beat's "again" lines play as they would.
        public const string OfferedCoupons = "offered_coupons";
        public const string OfferedBarBack = "offered_bar_back";

        /// <summary>
        /// The bar-back shift booked for a night (Mike, 2026-12-13): the day it's booked for (0 until
        /// you say yes) and the nights you've missed; the code sets tomorrow night's day number
        /// before Kasia's scenes and the hours till she closes as the shift starts.
        /// </summary>
        public const string BarBackDay = "bar_back_day", BarBackMisses = "bar_back_misses",
            ShiftDay = "shift_day", ShiftHours = "shift_hours", ShiftMinutes = "shift_minutes";
        public const string SawLateGame = "saw_late_game";

        /// <summary>
        /// Kasia's steady mornings (Mike, 2026-12-13): the weekdays you picked, as one ink LIST (go
        /// through <c>StoryBridge.HasMorning</c>), whether she's offered, the last day counted, the
        /// ones missed in a row and (set by the code before her scenes) since she last counted,
        /// whether she gave them away, and how many you've worked. <see cref="KasiasMornings"/> reads them.
        /// </summary>
        public const string Mornings = "mornings", OfferedMornings = "offered_mornings", MorningsChecked = "mornings_checked",
            MorningsMissed = "mornings_missed", MorningsJustMissed = "mornings_just_missed", MorningsLost = "mornings_lost",
            MorningsWorked = "mornings_worked";

        /// <summary>Juan's lane shift: the last day you worked one, and how many.</summary>
        /// <summary>
        /// The lanes as you see them from the seats, full while the league has them (Tuesday 7 to
        /// 10): Juan's scenes out on the lanes show it as their plate (Mike, 2026-12-22, #27).
        /// </summary>
        public const string LanesView = "lanes_view";

        public const string LaneShiftDay = "lane_shift_day", LaneShiftsWorked = "lane_shifts_worked", AskedLaneShift = "asked_lane_shift";

        /// <summary>The repeat jobs' pay (<see cref="Wages"/>), pushed before every scene.</summary>
        public const string MorningPay = "morning_pay", MorningPayTired = "morning_pay_tired", LaneShiftPay = "lane_shift_pay";

        /// <summary>
        /// Everyone you've met, as one ink LIST (northlight.ink) of <see cref="People"/> ids
        /// (Mike, 2026-12-03). Go through <c>StoryBridge.Met</c> and <c>SetMet</c>, not this name.
        /// </summary>
        public const string Met = "met";

        /// <summary>
        /// Everything you're carrying, as one ink LIST (northlight.ink) of <see cref="Items"/> ids
        /// (Mike, 2026-12-18). Go through <c>StoryBridge.Has</c> and <c>SetHas</c>, not this name.
        /// </summary>
        public const string Carrying = "items";

        public static readonly string[] Variables =
        {
            Met, Carrying, PlayerName, Bankroll, Book, Day, NextSaturday, Hour, Slot, HoursAwake, Tired, RegisterBox, KasiaIn, KasiaBack, BarWith, TalkingTo, DotIn, DotBack, CurtisIn, Sky, Temperature, ForecastSky, ForecastHigh, WaitRecent, WaitHeard, Broke, SittingNet, TabsTopCashed, NursingBeer, CheckedIn, CantSleep, AskedDotAboutTheBar,
            TaughtWaiting, NextOpen,
            DidBarBack, BackRoomOpen, SatWithRosa, WeddingDay, WeddingMisses,
            WeddingAskedDay, WorkedWedding, WeddingOver, JuanToldFlare, WeddingRole, DancedWith, DanceKeen, OpenedEnvelope, MetMitchDay, TruckerPassed, HelpedTrucker, HelpedTruckerDay,
            Mornings, OfferedMornings, MorningsChecked, MorningsMissed, MorningsJustMissed, MorningsLost, MorningsWorked,
            LaneShiftDay, LaneShiftsWorked, AskedLaneShift, LanesView, MorningPay, MorningPayTired, LaneShiftPay,
            OfferedCoupons, OfferedBarBack, BarBackDay, BarBackMisses, ShiftDay, ShiftHours, ShiftMinutes, RolledWithJuan, SawLateGame,
            BowledAtLanes, SubNights, ChallengesWon, SubAskedDay, SubTonightDay, TeamWaiting, LaneGames, JuanGameDay, JuanNoShows, CouponsDay, ShirtsAsked, ChippedInShirts,
            GamesBowled, BestGame, ChallengesWonTonight, SubGamesWon, SubFinished, WalkedOutOn, WalkedOutStake,
            LaneCost, TookLane, DeskLane, LeagueHasLanes, JuanIntroduced, FirstFrameWithJuan,
            MetGusDay, RubbedBoot, TippedJar, FlareVisits, FlareLastDay, FlareSittings, MetPeteDay,
            MetJalenDay, SawNotice, SawNoticeDay, KeptGusSecret, ToldPete, PeteSaidName,
            GusAskedAfterDot, DotAskedAfterGus, GusTrust,
            MetRaffyDay, RaffyBowls, EnvelopeDay, RayAsking, RayAskingDay, DotWarnedEnvelope, FoundRaffy, EnvelopeSettled, EnvelopeSettledDay, GaveUpRaffy,
            RaffyOwes, RaffyPaidDay, RaffyStoppedPaying, RaffyPaidOff, RayNamedYou, KasiaMomCalled, DrivePluggedIn,
            DrivePhonedHome,
        };

        /// <summary>
        /// The cast, by their ids on the docs site (docs/data/story.js). These are also the items of
        /// the story's <see cref="Met"/> list, and <c>StoryContractTests</c> checks the two agree.
        /// </summary>
        public static class People
        {
            public const string Dot = "dot", Kasia = "kasia", Rosa = "rosa", Mitch = "mitch", Juan = "juan",
                Raffy = "raffy", Gus = "gus", Stella = "stella", Pete = "pete", Jalen = "jalen", Chase = "chase",
                Ray = "ray", Wren = "wren", Bennett = "bennett", Richard = "richard", Mayor = "mayor",
                Vivian = "vivian", Tae = "tae", Ed = "ed", Kiran = "kiran", Troy = "troy", Jeff = "jeff",
                Kristi = "kristi", Miles = "miles", Felix = "felix", Graham = "graham",
                Sam = "sam", Chris = "chris", Doreen = "doreen", Curtis = "curtis";

            public static readonly string[] All =
            {
                Dot, Kasia, Rosa, Mitch, Juan, Raffy, Gus, Stella, Pete, Jalen, Chase, Ray, Wren, Bennett,
                Richard, Mayor, Vivian, Tae, Ed, Kiran, Troy, Jeff, Kristi, Miles, Felix, Graham,
                Sam, Chris, Doreen, Curtis,
            };
        }

        /// <summary>
        /// What you can carry: the items of the story's <see cref="Carrying"/> list, and
        /// <c>StoryContractTests</c> checks the two agree. Names and pictures are <see cref="ItemCatalog"/>'s.
        /// </summary>
        public static class Items
        {
            public const string CouponBox = "coupon_box", RaffyEnvelope = "raffy_envelope", RaffyDrive = "raffy_drive",
                RaffyHelmet = "raffy_helmet", UrethaneBall = "urethane_ball", ReactiveBall = "reactive_ball",
                BowlingShoes = "bowling_shoes";

            public static readonly string[] All =
            {
                CouponBox, RaffyEnvelope, RaffyDrive, RaffyHelmet, UrethaneBall, ReactiveBall, BowlingShoes,
            };
        }

        /// <summary>
        /// The function that says what you know of someone and where they're found (contacts.ink), or
        /// of something you carry and where it came from (items.ink), by its <see cref="People"/> or
        /// <see cref="Items"/> id (Mike, 2026-12-18).
        /// </summary>
        public static string AboutFunction(string id) => "about_" + id;

        /// <summary>The function that says what a job is (jobs.ink), by its <see cref="Jobs"/> id.</summary>
        public static string JobFunction(string id) => "job_" + id;

        /// <summary>The jobs the phone's Jobs can list; each has its words in jobs.ink and its entry in <see cref="JobBook"/>.</summary>
        public static class Jobs
        {
            public const string Errand = "errand", BarBack = "bar_back", Wedding = "wedding", Mornings = "mornings",
                LaneShift = "lane_shift";

            public static readonly string[] All = { Errand, BarBack, Wedding, Mornings, LaneShift };
        }

        /// <summary>The function that says where a goal on the phone's Objectives stands, its name and its page (objectives.ink), by its <see cref="Objectives"/> id.</summary>
        public static string ObjectiveFunction(string id) => "objective_" + id;

        /// <summary>The story's goals on the phone's Objectives; each has its function in objectives.ink and its place in <see cref="ObjectiveBook"/>.</summary>
        public static class Objectives
        {
            public const string TheBar = "the_bar", SeeKasia = "see_kasia", HoldEnvelope = "hold_envelope", RayEnvelope = "ray_envelope",
                Starflare = "starflare";

            /// <summary>In story order: Objectives's Done lists them the other way, the latest first.</summary>
            public static readonly string[] All = { TheBar, SeeKasia, HoldEnvelope, RayEnvelope, Starflare };
        }

        /// <summary>The function that says how a debt came about (wallet.ink), by its <see cref="Debts"/> id.</summary>
        public static string DebtFunction(string id) => "debt_" + id;

        /// <summary>The debts the phone's Wallet can list; each has its words in wallet.ink and its entry in <see cref="DebtBook"/>.</summary>
        public static class Debts
        {
            public const string Kasia = "kasia", Ray = "ray", Raffy = "raffy";

            public static readonly string[] All = { Kasia, Ray, Raffy };
        }

        /// <summary>The functions that say a text's words and, for an invitation, your two answers (messages.ink), by its <see cref="Texts"/> id.</summary>
        public static string TextFunction(string id) => "text_" + id;
        public static string YesFunction(string id) => "yes_" + id;
        public static string NoFunction(string id) => "no_" + id;

        /// <summary>The texts people send you; each has its words in messages.ink and its entry in <see cref="TextBook"/>.</summary>
        public static class Texts
        {
            public const string ShiftToday = "shift_today", ShiftMissed = "shift_missed", WeddingToday = "wedding_today",
                WeddingMissed = "wedding_missed", MorningTomorrow = "morning_tomorrow", MorningMissed = "morning_missed",
                JuanGame = "juan_game", JuanGameMissed = "juan_game_missed", LeagueSub = "league_sub",
                LeagueSubMissed = "league_sub_missed", JuanNews = "juan_news", RaffyPays = "raffy_pays",
                RosaTonight = "rosa_tonight";
        }

        /// <summary>EXTERNAL functions the story calls; the bridge binds each to the player state.</summary>
        public static class Externals
        {
            public const string Spend = "spend";
            public const string Earn = "earn";
            public const string Borrow = "borrow";
            public const string Repay = "repay";
            public const string Sleep = "sleep";
            public const string Work = "work";
            public const string WorkMinutes = "work_minutes";
            public const string Lean = "lean";
            public const string OweRay = "owe_ray";

            public static readonly string[] All = { Spend, Earn, Borrow, Repay, Sleep, Work, WorkMinutes, Lean, OweRay };
        }

        /// <summary>Knots the code starts, by the event they play.</summary>
        /// <summary>
        /// The ways of waiting, each with its own pool of pieces in waiting.ink (Mike, 2026-12-13):
        /// a piece's <c># wait:</c> tag names one of these.
        /// </summary>
        public static class WaitPools
        {
            public const string Tv = "tv", Internet = "internet", Kasias = "kasias", Lanes = "lanes",
                Bridgehead = "bridgehead", Flare = "flare";

            public static readonly string[] All = { Tv, Internet, Kasias, Lanes, Bridgehead, Flare };
        }

        public static class Knots
        {
            // Slack Water Motel (A1.1)
            public const string Arrival = "arrival";
            public const string CheckingIn = "checking_in";
            public const string Office = "office";
            public const string TurnIn = "turn_in";
            public const string OpenEnvelope = "open_envelope";
            public const string NothingOpen = "nothing_open";

            // Kasia's Tap (A1.2, A1.3)
            public const string NightOne = "night_one";
            public const string WalkIn = "walk_in";

            /// <summary>A stool at Kasia's bar, any time she's open: she comes over and talks (Mike, 2026-12-14).</summary>
            public const string Stool = "stool";

            /// <summary>Her word as you step back outside (Mike, 2026-12-14): she no longer talks when you get up from the machine.</summary>
            public const string KasiaGoodbye = "kasia_goodbye";
            public const string CouponJob = "coupon_job";
            public const string BarBackJob = "bar_back_job";
            public const string BarBackShift = "bar_back_shift";
            public const string BarBackMissed = "bar_back_missed";
            public const string BackRoomInvite = "back_room_invite";
            public const string KasiaCloses = "kasia_closes";

            /// <summary>Sam, who shares the shifts Kasia's off with Chris (Mike, 2026-12-19): her hello, her stool, her word as you go, and closing time.</summary>
            public const string SamWalkIn = "sam_walk_in", SamStool = "sam_stool", SamGoodbye = "sam_goodbye", SamCloses = "sam_closes";

            /// <summary>Chris, who has the others (Mike, 2026-12-19): his hello, his stool, his word as you go, and closing time.</summary>
            public const string ChrisWalkIn = "chris_walk_in", ChrisStool = "chris_stool", ChrisGoodbye = "chris_goodbye", ChrisCloses = "chris_closes";

            /// <summary>Her steady mornings (Mike, 2026-12-13): the offer, her word when you've missed some, and a morning's work.</summary>
            public const string MorningsOffer = "mornings_offer", MorningsSkipped = "mornings_skipped", MorningShift = "morning_shift";

            // Kasia's back room (A1.3)
            public const string BackRoom = "back_room";
            public const string RosaFirstHand = "rosa_first_hand";
            public const string RosaGetUp = "rosa_get_up";

            // The wedding upstairs (A1.4)
            public const string WeddingAsk = "wedding_ask";
            public const string WeddingMissed = "wedding_missed";
            public const string Wedding = "wedding";

            // Millstone Lanes (A1.3)
            public const string Coupons = "coupons";
            public const string Juan = "juan_comes_over";
            public const string LaneShift = "lane_shift";
            public const string DeskJeff = "desk_jeff";
            public const string DeskKristi = "desk_kristi";
            public const string LanesClosesJeff = "lanes_closes_jeff";
            public const string LanesClosesKristi = "lanes_closes_kristi";
            public const string DeskBowlingJeff = "desk_bowling_jeff";
            public const string DeskBowlingKristi = "desk_bowling_kristi";
            public const string DeskGamesJeff = "desk_games_jeff";
            public const string DeskGamesKristi = "desk_games_kristi";
            public const string DeskGossipJeff = "desk_gossip_jeff";
            public const string DeskGossipKristi = "desk_gossip_kristi";
            public const string LanesMachineGetUp = "lanes_machine_get_up";
            public const string LaneCostJeff = "lane_cost_jeff";
            public const string LaneCostKristi = "lane_cost_kristi";
            public const string YourLaneJeff = "your_lane_jeff";
            public const string YourLaneKristi = "your_lane_kristi";

            // Millstone Lanes' back lot: the late game (street craps)
            public const string BackLot = "back_lot";
            public const string BackLotEmpty = "back_lot_empty";
            public const string BackLotPractice = "back_lot_practice";
            public const string BackLotGetUp = "back_lot_get_up";

            // Millstone Lanes' bowling
            public const string JuanFirstFrame = "juan_first_frame";
            public const string JuanAdvice = "juan_advice";
            public const string BowlGetUp = "bowl_get_up";

            /// <summary>You turned up for the game Juan texted you about (Mike, 2026-12-18).</summary>
            public const string JuanGame = "juan_game";
            public const string LeagueSubAsk = "league_sub_ask";
            public const string LeagueSubDone = "league_sub_done";
            public const string BowlShirts = "bowl_shirts";

            // Bridgehead (A1.6, S3)
            public const string BridgeheadFirst = "bridgehead_first";
            public const string Mitch = "mitch_again";
            public const string Trucker = "trucker";
            public const string BridgeheadGetUp = "bridgehead_get_up";
            public const string BridgeheadSlotsGetUp = "bridgehead_slots_get_up";
            public const string BridgeheadScratchersGetUp = "bridgehead_scratchers_get_up";

            // The Flare (A1.6, A1.7)
            public const string FlareFirst = "flare_first";
            public const string Spaceman = "spaceman";
            public const string PeteFirst = "pete_first";
            public const string JalenFirst = "jalen_first";
            public const string FlareDecline = "flare_decline";
            public const string PeteName = "pete_name";
            public const string FlareGetUp = "flare_get_up";
            public const string FlareMachineGetUp = "flare_machine_get_up";
            public const string FlareLounge = "flare_lounge";
            public const string FlareGreet = "flare_greet";

            // Raffy's envelope comes due (A1.5)
            public const string RayAsks = "ray_asks";
            public const string RaffyHiding = "raffy_hiding";

            /// <summary>
            /// Raffy at Millstone Lanes (Mike, 2026-12-14): meeting him on the lanes, with a friendly
            /// game, and a couple of days later the envelope (A1.2's drop, moved from Kasia's night one).
            /// </summary>
            public const string RaffyMeets = "raffy_meets", RaffyHandsOff = "raffy_hands_off";
            public const string KeepEnvelope = "keep_envelope";
            public const string RayReturn = "ray_return";
            public const string RayNamesYou = "ray_names_you";
            public const string RaffysMother = "raffys_mother";
            public const string RaffyPays = "raffy_pays";
            public const string PlugInDrive = "plug_in_drive";

            public static readonly string[] All =
            {
                Arrival, CheckingIn, Office, TurnIn, OpenEnvelope, NothingOpen, NightOne, WalkIn, Stool, KasiaGoodbye, CouponJob, BarBackJob, BarBackShift, BarBackMissed,
                BackRoomInvite, KasiaCloses, MorningsOffer, MorningsSkipped, MorningShift, LaneShift, BackRoom, RosaFirstHand, RosaGetUp, WeddingAsk, WeddingMissed, Wedding, Coupons, Juan, DeskJeff, DeskKristi, LanesClosesJeff, LanesClosesKristi,
                DeskBowlingJeff, DeskBowlingKristi, DeskGamesJeff, DeskGamesKristi, DeskGossipJeff, DeskGossipKristi, LanesMachineGetUp,
                LaneCostJeff, LaneCostKristi, YourLaneJeff, YourLaneKristi,
                BackLot, BackLotEmpty, BackLotPractice, BackLotGetUp,
                JuanFirstFrame, JuanAdvice, BowlGetUp, JuanGame, LeagueSubAsk, LeagueSubDone, BowlShirts,
                BridgeheadFirst, Mitch, Trucker, BridgeheadGetUp, BridgeheadSlotsGetUp, BridgeheadScratchersGetUp,
                FlareFirst, Spaceman, PeteFirst, JalenFirst, FlareDecline, PeteName, FlareGetUp, FlareMachineGetUp, FlareLounge, FlareGreet,
                RayAsks, RaffyMeets, RaffyHandsOff, RaffyHiding, KeepEnvelope, RayReturn, RayNamesYou, RaffysMother, RaffyPays, PlugInDrive,
            };
        }
    }
}
