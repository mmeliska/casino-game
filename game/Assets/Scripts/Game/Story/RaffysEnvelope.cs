using Starflare.State;

namespace Starflare.Game
{
    /// <summary>
    /// Raffy and his envelope, read off the story's flags, so each place asks one question and the
    /// rules sit in one place: meeting him on the lanes and his friendly game, the envelope a couple
    /// of days later (both at Millstone Lanes; Mike, 2026-12-14), then when it comes due (A1.5):
    /// Ray at Kasia's Tap, Raffy hiding at the Lanes, Ray at the Flare's bar, the lie found out,
    /// Raffy's payments, and Kasia's word about his mother. The scenes are in <c>envelope.ink</c>.
    /// </summary>
    public static class RaffysEnvelope
    {
        /// <summary>Days after you meet Raffy before he comes back with the envelope: "a couple of days" (to tune).</summary>
        public const int DaysTillHandOff = 2;

        /// <summary>"Weeks later": Ray starts asking two weeks after Raffy leaves you the envelope (proposed, to tune).</summary>
        public const int DaysTillRayAsks = 14;

        /// <summary>Ray finds Raffy "within days" of the lie (proposed).</summary>
        public const int DaysTillRayFindsRaffy = 3;

        static bool Holding(StoryBridge story) => story.Has(StoryContract.Items.RaffyEnvelope);
        static string Settled(StoryBridge story) => story.Text(StoryContract.EnvelopeSettled);

        /// <summary>
        /// Your first time out on the lanes after the day you brought Juan the coupons, with the
        /// lanes free for a game (not while the league has them): Raffy's on the next lane.
        /// </summary>
        public static bool MeetsRaffyToday(StoryBridge story, GameClock clock) =>
            story.Met(StoryContract.People.Juan) && !story.Met(StoryContract.People.Raffy)
            && story.Int(StoryContract.CouponsDay) != clock.Day && !MillstoneLanes.LeagueOn(clock);

        /// <summary>
        /// Back at the Lanes a couple of days after you met: he leaves you the envelope. Never twice,
        /// and never on a save from before, where he left it on night one.
        /// </summary>
        public static bool HandsOffToday(StoryBridge story, int day) =>
            story.Met(StoryContract.People.Raffy) && !Holding(story) && Settled(story) == ""
            && story.Int(StoryContract.EnvelopeDay) == 0
            && day >= story.Int(StoryContract.MetRaffyDay) + DaysTillHandOff;

        /// <summary>The day Ray starts asking: two weeks after Raffy left it with you.</summary>
        public static int DueDay(StoryBridge story) => story.Int(StoryContract.EnvelopeDay) + DaysTillRayAsks;

        /// <summary>
        /// Walking into the Tap from the due day, still holding it: Ray, first on screen. He sends
        /// you to his spot at the Starflare's bar, so it waits until the Flare is on your map.
        /// </summary>
        public static bool RayAsksToday(StoryBridge story, int day) =>
            Holding(story) && !story.Flag(StoryContract.RayAsking) && day >= DueDay(story) && story.Met(StoryContract.People.Mitch);

        /// <summary>Raffy, hiding at the Lanes, the first time you go in after Ray's been asking.</summary>
        public static bool RaffyHidingToday(StoryBridge story) =>
            Holding(story) && story.Flag(StoryContract.RayAsking) && !story.Flag(StoryContract.FoundRaffy);

        /// <summary>Ray's at the Flare's bar to hand it back to, while you hold it.</summary>
        public static bool RayAtTheBar(StoryBridge story) => Holding(story) && story.Flag(StoryContract.RayAsking);

        /// <summary>Your room offers keeping the cash once Ray's been asking.</summary>
        public static bool CanKeepIt(StoryBridge story) => RayAtTheBar(story);

        /// <summary>The lie found out: a few days on, Ray comes to your table at the Flare.</summary>
        public static bool RayNamesYouToday(StoryBridge story, int day) =>
            Settled(story) == "lied" && !story.Flag(StoryContract.RayNamedYou)
            && day >= story.Int(StoryContract.EnvelopeSettledDay) + DaysTillRayFindsRaffy;

        /// <summary>
        /// A payment a visit to the Lanes, a day after the last: on the help path until he's paid
        /// off; on the lie path, "a payment or two at most", until Ray finds him (raffy.md).
        /// </summary>
        public static bool RaffyPaysToday(StoryBridge story, int day)
        {
            if (day <= story.Int(StoryContract.RaffyPaidDay) || story.Flag(StoryContract.RaffyPaidOff)) return false;
            string settled = Settled(story);
            return settled == "helped" || (settled == "lied" && !story.Flag(StoryContract.RayNamedYou));
        }

        /// <summary>
        /// Raffy's gone (kept, given up, or the lie found out): on a later day, Kasia tells you his
        /// mother called the bar.
        /// </summary>
        public static bool KasiaHeardFromHisMother(StoryBridge story, int day)
        {
            if (story.Flag(StoryContract.KasiaMomCalled) || day <= story.Int(StoryContract.EnvelopeSettledDay)) return false;
            string settled = Settled(story);
            return settled == "kept" || story.Flag(StoryContract.GaveUpRaffy)
                || (settled == "lied" && story.Flag(StoryContract.RayNamedYou));
        }

        /// <summary>The drive is in your pocket and you haven't plugged it in yet.</summary>
        public static bool CanPlugInTheDrive(StoryBridge story) =>
            story.Has(StoryContract.Items.RaffyDrive) && !story.Flag(StoryContract.DrivePluggedIn);
    }
}
