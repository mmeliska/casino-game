using System.Linq;
using NUnit.Framework;
using Starflare.Phone;
using UnityEngine;

namespace Starflare.Tests
{
    /// <summary>The Jobs app (Mike, 2026-12-18): yours, open and done, a job's page and its way there, and Back to the list, then home.</summary>
    public class PhoneJobsTests
    {
        GameObject _go;

        [TearDown]
        public void CleanUp()
        {
            if (_go != null) Object.Destroy(_go);
        }

        PhoneJobs Make()
        {
            _go = new GameObject("Phone");
            return _go.AddComponent<PhoneJobs>();
        }

        static PhoneJobs.Job Job(string id, string name, PhoneJobs.Group group, string place, string when) =>
            new PhoneJobs.Job(id, name, group, "Kasia", null, place, place == "tap" ? "Kasia's Tap" : "Millstone Lanes", when, "$60", "Some work.");

        static readonly PhoneJobs.Job[] Three =
        {
            Job("coupons", "Coupons for Juan", PhoneJobs.Group.Done, "lanes", ""),
            Job("wedding", "A wedding", PhoneJobs.Group.Open, "tap", "Ask Kasia"),
            Job("shift", "Bar-back shift", PhoneJobs.Group.Yours, "tap", "Tonight, 8:00 PM"),
        };

        [Test]
        public void TheList_IsYours_ThenOpen_ThenDone()
        {
            var jobs = Make();
            jobs.Show(Three, "lanes", "30 minutes.", _ => { }, () => { });
            Assert.That(jobs.Lines, Is.EqualTo(new[]
            {
                "Yours", "Bar-back shift", "Kasia's Tap · Tonight, 8:00 PM", "$60",
                "Open", "A wedding", "Kasia's Tap · Ask Kasia", "$60",
                "Done", "Coupons for Juan", "Millstone Lanes", "$60",
            }));
        }

        [Test]
        public void AJobsPage_TakesYouThere_AndBackGoesToTheList_ThenHome()
        {
            var jobs = Make();
            string went = null;
            bool home = false;
            jobs.Show(Three, "lanes", "30 minutes.", place => went = place, () => home = true);
            jobs.Rows[0].onClick.Invoke();
            Assert.That(jobs.Open, Is.EqualTo("shift"));
            Assert.That(jobs.Title, Is.EqualTo("Bar-back shift"));
            Assert.That(jobs.Lines, Does.Contain("Kasia, at Kasia's Tap").And.Contain("Some work.").And.Contain("Go to Kasia's Tap").And.Contain("30 minutes."));
            jobs.GoButton.onClick.Invoke();
            Assert.That(went, Is.EqualTo("tap"));

            jobs.GoBack();
            Assert.That(jobs.Open, Is.Null);
            Assert.That(home, Is.False);
            jobs.GoBack();
            Assert.That(home, Is.True);
            Assert.That(jobs.Showing, Is.False);
        }

        [Test]
        public void NoWayThere_WhenYoureThere_OrItsDone()
        {
            var jobs = Make();
            jobs.Show(Three, "tap", "30 minutes.", _ => { }, () => { });
            jobs.Rows[0].onClick.Invoke();
            Assert.That(jobs.GoButton, Is.Null);
            Assert.That(jobs.Lines, Does.Contain("You're here."));
            jobs.GoBack();
            jobs.Rows[2].onClick.Invoke();
            Assert.That(jobs.GoButton, Is.Null, "done");
            Assert.That(jobs.Lines, Does.Contain("Paid").And.Not.Contain("When"));
        }

        [Test]
        public void WithNoJobs_ItSaysSo()
        {
            var jobs = Make();
            jobs.Show(null, "tap", "", _ => { }, () => { });
            Assert.That(jobs.Lines.Single(), Is.EqualTo("No work yet. Get to know some people."));
        }
    }
}
