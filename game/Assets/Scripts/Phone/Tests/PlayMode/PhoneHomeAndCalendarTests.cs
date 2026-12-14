using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Starflare.Phone;
using UnityEngine;

namespace Starflare.Tests
{
    /// <summary>
    /// The phone's home screen opens its apps, the pointed-at one pulsing; the Calendar lists the
    /// days it's handed, yours first, and Back goes home (Mike, 2026-12-13).
    /// </summary>
    public class PhoneHomeAndCalendarTests
    {
        GameObject _go;

        [TearDown]
        public void CleanUp()
        {
            if (_go != null) Object.Destroy(_go);
        }

        [Test]
        public void TheHomeScreen_ShowsEachApp_AndATapOpensIt()
        {
            _go = new GameObject("Phone");
            var home = _go.AddComponent<PhoneHome>();
            string opened = null;
            home.Show(new[]
            {
                new PhoneHome.App("map", "Map", () => opened = "map"),
                new PhoneHome.App("calendar", "Calendar", () => opened = "calendar"),
            }, "Wednesday 9:00 PM", pointAt: "map");

            Assert.That(home.Showing, Is.True);
            Assert.That(home.Tiles.Keys, Is.EquivalentTo(new[] { "map", "calendar" }));
            Assert.That(home.Tiles["map"].transform.parent.Find("Glow"), Is.Not.Null, "the map pulses while someone's pointing at the phone");
            Assert.That(home.Tiles["calendar"].transform.parent.Find("Glow"), Is.Null);

            home.Tiles["calendar"].onClick.Invoke();
            Assert.That(opened, Is.EqualTo("calendar"));
        }

        [Test]
        public void TheCalendar_ListsItsDays_AndBackGoesHome()
        {
            _go = new GameObject("Phone");
            var calendar = _go.AddComponent<PhoneCalendar>();
            bool home = false;
            calendar.Show(new List<PhoneCalendar.Day>
            {
                new PhoneCalendar.Day("Today · Wed, May 6, Year 1", new[]
                {
                    new PhoneCalendar.Entry("8:00 PM", "Bar-back shift at Kasia's Tap", yours: true),
                    new PhoneCalendar.Entry("12:00 PM – 12:00 AM", "Kasia's Tap is open"),
                }),
                new PhoneCalendar.Day("Tomorrow · Thu, May 7, Year 1", new PhoneCalendar.Entry[0]),
            }, () => home = true);

            var lines = calendar.Lines.ToList();
            Assert.That(lines, Does.Contain("Bar-back shift at Kasia's Tap"));
            Assert.That(lines, Does.Contain("Nothing you know of."), "an empty day says so");
            Assert.That(lines.IndexOf("Today · Wed, May 6, Year 1"), Is.LessThan(lines.IndexOf("Tomorrow · Thu, May 7, Year 1")));

            calendar.Show(new List<PhoneCalendar.Day> { new PhoneCalendar.Day("Today", new PhoneCalendar.Entry[0]) }, () => home = true);
            Assert.That(calendar.Lines.ToList(), Does.Not.Contain("Bar-back shift at Kasia's Tap"), "showing again starts fresh");

            var back = _go.GetComponentsInChildren<UnityEngine.UI.Button>(true).First(b => b.name == "Back Button");
            back.onClick.Invoke();
            Assert.That(home, Is.True);
            Assert.That(calendar.Showing, Is.False);
        }
    }
}
