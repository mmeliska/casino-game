namespace Starflare.Game
{
    /// <summary>
    /// What every job pays, in one place, to tune through playtests (a job pays less than a good
    /// night at the tables, so gambling stays the way up; gdd.md, "Jobs"). The repeat jobs' pay is
    /// pushed to the story (StoryBridge.Sync), so a scene pays what the phone's Jobs shows. Kasia's
    /// two one-time jobs say theirs in words, and a test checks that the scenes pay these.
    /// </summary>
    public static class Wages
    {
        /// <summary>The bar-back shift she books you for (A1.3).</summary>
        public const int BarBack = 60;

        /// <summary>The wedding (A1.4), and the tips on top by the job you took there.</summary>
        public const int Wedding = 80, ServerTips = 40, BusserTips = 15;

        /// <summary>One of Kasia's mornings, and what's left of it if you turn up tired (Mike, 2026-12-13).</summary>
        public const int Morning = 60, MorningTired = 40;

        /// <summary>Juan's lane shift (Mike, 2026-10-24).</summary>
        public const int LaneShift = 50;
    }
}
