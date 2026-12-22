using System.Linq;
using NUnit.Framework;
using Starflare.Phone;
using UnityEngine;

namespace Starflare.Tests
{
    /// <summary>The Objectives app (Mike, 2026-12-21): goals to do, then done, a goal's page and its way there, and Back to the list, then home.</summary>
    public class PhoneObjectivesTests
    {
        GameObject _go;

        [TearDown]
        public void CleanUp()
        {
            if (_go != null) Object.Destroy(_go);
        }

        PhoneObjectives Make()
        {
            _go = new GameObject("Phone");
            return _go.AddComponent<PhoneObjectives>();
        }

        static readonly PhoneObjectives.Entry[] Three =
        {
            new PhoneObjectives.Entry("bar", "Find the bar you passed", PhoneObjectives.Group.Done, "", "", "It was Kasia's Tap."),
            new PhoneObjectives.Entry("hold", "Hold Raffy's envelope", PhoneObjectives.Group.Open, "", "", "Don't open it."),
            new PhoneObjectives.Entry("flare", "See the Starflare", PhoneObjectives.Group.Open, "flare", "The Flare", "Across the river."),
        };

        [Test]
        public void TheList_IsWhatsToDo_ThenDone()
        {
            var objectives = Make();
            objectives.Show(Three, "tap", "30 minutes.", _ => { }, () => { });
            Assert.That(objectives.Lines, Is.EqualTo(new[]
            {
                "Hold Raffy's envelope", "See the Starflare", "The Flare",
                "Done", "Find the bar you passed",
            }));
        }

        [Test]
        public void AGoalsPage_TakesYouThere_AndBackGoesToTheList_ThenHome()
        {
            var objectives = Make();
            string went = null;
            bool home = false;
            objectives.Show(Three, "tap", "30 minutes.", place => went = place, () => home = true);
            objectives.Rows[1].onClick.Invoke();
            Assert.That(objectives.Open, Is.EqualTo("flare"));
            Assert.That(objectives.Title, Is.EqualTo("See the Starflare"));
            Assert.That(objectives.Lines, Does.Contain("Where").And.Contain("Across the river.").And.Contain("Go to The Flare").And.Contain("30 minutes."));
            objectives.GoButton.onClick.Invoke();
            Assert.That(went, Is.EqualTo("flare"));

            objectives.GoBack();
            Assert.That(objectives.Open, Is.Null);
            Assert.That(home, Is.False);
            objectives.GoBack();
            Assert.That(home, Is.True);
            Assert.That(objectives.Showing, Is.False);
        }

        [Test]
        public void NoButton_WithNowhereToGo_WhenYoureThere_OrWhenItsDone()
        {
            var objectives = Make();
            objectives.Show(Three, "flare", "30 minutes.", _ => { }, () => { });
            objectives.Rows[0].onClick.Invoke();
            Assert.That(objectives.GoButton, Is.Null, "nowhere to go");
            objectives.GoBack();
            objectives.Rows[1].onClick.Invoke();
            Assert.That(objectives.GoButton, Is.Null);
            Assert.That(objectives.Lines, Does.Contain("You're here."));
            objectives.GoBack();
            objectives.Rows[2].onClick.Invoke();
            Assert.That(objectives.GoButton, Is.Null, "done");
            Assert.That(objectives.Lines, Does.Contain("It was Kasia's Tap.").And.Not.Contain("Where"));
        }

        [Test]
        public void WithNothingToDo_ItSaysSo()
        {
            var objectives = Make();
            objectives.Show(null, "tap", "", _ => { }, () => { });
            Assert.That(objectives.Lines.Single(), Is.EqualTo("Nothing to do. Look around town."));
        }
    }
}
