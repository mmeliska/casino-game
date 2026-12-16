using NUnit.Framework;
using Starflare.Phone;
using Starflare.State;

namespace Starflare.Tests
{
    /// <summary>The phone's status bar shows the short day and the time, as in Mike's mockup (2026-12-15).</summary>
    public class PhoneClockTests
    {
        [Test]
        public void TheStatusBar_ShowsTheShortDayAndTheTime()
        {
            // Day 1 is a Monday.
            Assert.That(PhoneFrame.ClockLabel(new GameClock { Day = 1, MinuteOfDay = 22 * 60 + 3 }), Is.EqualTo("Mon 10:03 PM"));
            Assert.That(PhoneFrame.ClockLabel(new GameClock { Day = 2, MinuteOfDay = 9 * 60 }), Is.EqualTo("Tue 9:00 AM"));
        }
    }
}
