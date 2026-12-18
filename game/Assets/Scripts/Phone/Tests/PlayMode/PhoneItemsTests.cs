using System.Linq;
using NUnit.Framework;
using Starflare.Phone;
using UnityEngine;

namespace Starflare.Tests
{
    /// <summary>The Items app (Mike, 2026-12-18): the grid, an item's page and its button, and Back to the grid, then home.</summary>
    public class PhoneItemsTests
    {
        GameObject _go;

        [TearDown]
        public void CleanUp()
        {
            if (_go != null) Object.Destroy(_go);
        }

        PhoneItems Make()
        {
            _go = new GameObject("Phone");
            return _go.AddComponent<PhoneItems>();
        }

        static readonly PhoneItems.Item[] Two =
        {
            new PhoneItems.Item("envelope", "Raffy's envelope", "From Raffy, at Millstone Lanes", "Hold it till Friday.", null, "Open it"),
            new PhoneItems.Item("shoes", "Bowling shoes", "Bought at Millstone Lanes", "Your own pair.", null),
        };

        [Test]
        public void ATile_OpensItsPage_AndBackGoesToTheGrid_ThenHome()
        {
            var items = Make();
            bool home = false;
            items.Show(Two, _ => { }, () => home = true, "Tue 9:00 PM");
            Assert.That(items.Tiles.Count, Is.EqualTo(2));
            Assert.That(items.Lines, Is.EqualTo(new[] { "R", "Raffy's envelope", "B", "Bowling shoes" }), "an initial till it's drawn");

            items.Tiles[1].onClick.Invoke();
            Assert.That(items.Open, Is.EqualTo("shoes"));
            Assert.That(items.Title, Is.EqualTo("Bowling shoes"));
            Assert.That(items.Lines, Does.Contain("Bought at Millstone Lanes").And.Contain("Your own pair."));
            Assert.That(items.ActionButton, Is.Null, "nothing to do with them here");

            items.GoBack();
            Assert.That(items.Open, Is.Null);
            Assert.That(items.Tiles.Count, Is.EqualTo(2));
            Assert.That(home, Is.False);
            items.GoBack();
            Assert.That(home, Is.True);
            Assert.That(items.Showing, Is.False);
        }

        [Test]
        public void TheButton_SaysWhichItem()
        {
            var items = Make();
            string used = null;
            items.Show(Two, id => used = id, () => { });
            items.Tiles[0].onClick.Invoke();
            Assert.That(items.ActionButton, Is.Not.Null);
            items.ActionButton.onClick.Invoke();
            Assert.That(used, Is.EqualTo("envelope"));
        }

        [Test]
        public void WithNothing_ItSaysSo()
        {
            var items = Make();
            items.Show(null, _ => { }, () => { });
            Assert.That(items.Lines.Single(), Is.EqualTo("Nothing yet."));
        }
    }
}
