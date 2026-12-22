using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Starflare.Phone;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace Starflare.Tests
{
    /// <summary>
    /// The phone's home screen opens its apps, the pointed-at one pulsing; the Calendar lists the
    /// days it's handed, yours first, and Back goes home (Mike, 2026-12-13).
    /// </summary>
    public class PhoneHomeAndCalendarTests
    {
        GameObject _go;

        /// <summary>A named piece of an app's tile, wherever it sits in it, or null.</summary>
        static Transform Part(Button tile, string name) =>
            tile.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name == name);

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
            var texture = new Texture2D(8, 8);
            var mapIcon = Sprite.Create(texture, new Rect(0, 0, 8, 8), Vector2.one / 2);
            home.Show(new[]
            {
                new PhoneHome.App("map", "Map", () => opened = "map", mapIcon),
                new PhoneHome.App("calendar", "Calendar", () => opened = "calendar"),
            }, "Wed 9:00 PM", pointAt: "map");

            Assert.That(home.Showing, Is.True);
            Assert.That(home.Clock, Is.EqualTo("Wed 9:00 PM"), "the day and time are in the status bar");
            Assert.That(home.Tiles.Keys, Is.EquivalentTo(new[] { "map", "calendar" }));
            Assert.That(Part(home.Tiles["map"], "Glow"), Is.Not.Null, "the map pulses while someone's pointing at the phone");
            Assert.That(Part(home.Tiles["calendar"], "Glow"), Is.Null);
            Assert.That(Part(home.Tiles["map"], "Icon").GetComponent<UnityEngine.UI.Image>().sprite, Is.SameAs(mapIcon), "a drawn icon shows on its tile");
            Assert.That(Part(home.Tiles["calendar"], "Initial"), Is.Not.Null, "an app with no icon yet shows its initial");
            Assert.That(home.Tiles["map"].GetComponentsInChildren<TMPro.TMP_Text>().Select(t => t.text), Does.Contain("Map"), "every tile is named");

            home.Tiles["calendar"].onClick.Invoke();
            Assert.That(opened, Is.EqualTo("calendar"));
            Object.Destroy(texture);
        }

        [Test]
        public void AnAppNotBuiltYet_ShowsItsTile_AndATapDoesNothing()
        {
            _go = new GameObject("Phone");
            var home = _go.AddComponent<PhoneHome>();
            home.Show(new[] { new PhoneHome.App("map", "Map", () => { }), new PhoneHome.App("jobs", "Jobs") }, "Wed 9:00 PM");

            Assert.That(home.Tiles.Keys, Is.EquivalentTo(new[] { "map", "jobs" }));
            Assert.DoesNotThrow(() => home.Tiles["jobs"].onClick.Invoke());
            Assert.That(home.Showing, Is.True, "the phone stays on the home screen");
        }

        [UnityTest]
        public IEnumerator EightApps_FitBetweenTheSpadeAndTheCloseButton()
        {
            _go = new GameObject("Phone");
            var home = _go.AddComponent<PhoneHome>();
            home.Show(Enumerable.Range(0, 8).Select(i => new PhoneHome.App($"app{i}", $"App {i}")), "Wed 9:00 PM");
            yield return null;

            var grid = _go.GetComponentInChildren<GridLayoutGroup>();
            var rect = (RectTransform)grid.transform;
            int rows = Mathf.CeilToInt(8f / grid.constraintCount);
            float tall = grid.padding.vertical + rows * grid.cellSize.y + (rows - 1) * grid.spacing.y;
            Assert.That(tall, Is.LessThanOrEqualTo(rect.rect.height + 0.5f), "every row is on the screen");
            Assert.That(grid.cellSize.y, Is.GreaterThan(0));
        }

        [Test]
        public void TheHomeScreensCloseButton_PutsThePhoneAway()
        {
            _go = new GameObject("Phone");
            var home = _go.AddComponent<PhoneHome>();
            home.Show(new[] { new PhoneHome.App("map", "Map", () => { }) }, "Wed 9:00 PM");

            var close = _go.GetComponentsInChildren<UnityEngine.UI.Button>(true).First(b => b.name == "Close Button");
            close.onClick.Invoke();
            Assert.That(home.Showing, Is.False);
        }

        [Test]
        public void ATapOffTheHomeScreen_PutsThePhoneAway()
        {
            _go = new GameObject("Phone");
            var home = _go.AddComponent<PhoneHome>();
            home.Show(new[] { new PhoneHome.App("map", "Map", () => { }) }, "Wed 9:00 PM");

            _go.GetComponentsInChildren<UnityEngine.UI.Button>(true).First(b => b.name == "Shade").onClick.Invoke();
            Assert.That(home.Showing, Is.False);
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
                    new PhoneCalendar.Entry("7:00 PM – 10:00 PM", "League night at Millstone Lanes"),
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
