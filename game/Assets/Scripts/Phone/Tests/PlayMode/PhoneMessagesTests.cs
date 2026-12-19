using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Starflare.Phone;
using Starflare.Ui;
using UnityEngine;
using UnityEngine.TestTools;

namespace Starflare.Tests
{
    /// <summary>The Messages app and its banner (Mike, 2026-12-18): threads, what's unread, answering an invitation, the way there, and Back to the list, then home.</summary>
    public class PhoneMessagesTests
    {
        GameObject _go;

        [TearDown]
        public void CleanUp()
        {
            if (_go != null) Object.Destroy(_go);
        }

        PhoneMessages Make()
        {
            _go = new GameObject("Phone");
            return _go.AddComponent<PhoneMessages>();
        }

        static PhoneMessages.Thread Juan(int unread = 0, string yours = "", string theirs = "") =>
            new PhoneMessages.Thread("juan", "Juan", null, new[]
            {
                new PhoneMessages.Text("Yesterday 12:00 PM", "Stop by.", placeId: "lanes", place: "Millstone Lanes"),
                new PhoneMessages.Text("Today 3:00 PM", "Do you want to bowl one?", yours, theirs, yours == "" ? ("I'll be there.", "Not tonight.") : default,
                    yours == "" ? "" : "lanes", "Millstone Lanes"),
            }, unread);

        static readonly PhoneMessages.Thread Kasia = new PhoneMessages.Thread("kasia", "Kasia", null,
            new[] { new PhoneMessages.Text("Mon 2:00 PM", "Eight tonight.") });

        [Test]
        public void NoTexts_ItSaysSo()
        {
            var messages = Make();
            messages.Show(null, "motel", "", _ => { }, null, _ => { }, () => { });
            Assert.That(messages.Lines, Is.EqualTo(new[] { "No messages yet." }));
        }

        [Test]
        public void TheList_ShowsTheLastOfEachThread_AndWhatsUnread_TillItsOpened()
        {
            var messages = Make();
            var read = new List<string>();
            bool home = false;
            messages.Show(new[] { Juan(unread: 2), Kasia }, "motel", "", read.Add, null, _ => { }, () => home = true);
            Assert.That(messages.Rows, Has.Count.EqualTo(2));
            Assert.That(messages.Lines, Has.Member("Do you want to bowl one?").And.Member("2").And.No.Member("Stop by."));

            messages.Rows[0].onClick.Invoke();
            Assert.That(messages.Title, Is.EqualTo("Juan"));
            Assert.That(read, Is.EqualTo(new[] { "juan" }));
            var lines = messages.Lines.ToList();
            Assert.That(lines.IndexOf("Stop by."), Is.LessThan(lines.IndexOf("Do you want to bowl one?")), "oldest first");

            messages.GoBack();
            Assert.That(messages.Open, Is.Null);
            Assert.That(messages.Lines, Has.No.Member("2"), "read now");
            messages.GoBack();
            Assert.That(home, Is.True);
            Assert.That(messages.Showing, Is.False);
        }

        [Test]
        public void AnInvitation_IsAnsweredOnce_ThenTakesYouThere()
        {
            var messages = Make();
            (string who, int text, bool yes)? answered = null;
            string gone = null;
            messages.Show(new[] { Kasia, Juan() }, "motel", "Forty minutes.", _ => { }, (who, text, yes) =>
            {
                answered = (who, text, yes);
                return new[] { Juan(yours: "I'll be there.", theirs: "Good."), Kasia };
            }, id => gone = id, () => { }, open: "juan");
            Assert.That(messages.Open, Is.EqualTo("juan"), "a banner opens straight on the thread");
            Assert.That(messages.Replies, Has.Count.EqualTo(2));
            Assert.That(messages.GoButton, Is.Null, "only the newest text takes you anywhere");

            messages.Replies[0].onClick.Invoke();

            Assert.That(answered, Is.EqualTo(("juan", 1, true)));
            Assert.That(messages.Replies, Is.Empty);
            Assert.That(messages.Lines, Has.Member("I'll be there.").And.Member("Good."));
            messages.GoButton.onClick.Invoke();
            Assert.That(gone, Is.EqualTo("lanes"));
        }

        [Test]
        public void ABubble_IsOnlyAsWideAsItsWords()
        {
            var messages = Make();
            messages.Show(new[] { Juan(yours: "I'll be there.", theirs: "Good.") }, "motel", "", _ => { }, null, _ => { }, () => { }, open: "juan");
            Canvas.ForceUpdateCanvases();
            var bubbles = _go.GetComponentsInChildren<UnityEngine.UI.Image>().Where(i => i.name == "Bubble").Select(i => i.rectTransform).ToList();
            Assert.That(bubbles, Has.Count.EqualTo(4));
            Assert.That(bubbles[3].rect.width, Is.LessThan(bubbles[1].rect.width), "\"Good.\" is shorter than the question");
        }

        [Test]
        public void TheSecondAnswer_IsNo()
        {
            var messages = Make();
            bool? said = null;
            messages.Show(new[] { Juan() }, "motel", "", _ => { }, (_, _, yes) => { said = yes; return null; }, _ => { }, () => { }, open: "juan");
            messages.Replies[1].onClick.Invoke();
            Assert.That(said, Is.False);
        }

        [Test]
        public void TheMessagesTile_CarriesTheCount()
        {
            _go = new GameObject("Phone");
            var home = _go.AddComponent<PhoneHome>();
            home.Show(new[] { new PhoneHome.App("messages", "Messages", () => { }, count: 3), new PhoneHome.App("map", "Map", () => { }) }, "Wed 9:00 PM");
            Assert.That(home.Tiles["messages"].GetComponentInChildren<CountBadge>().Count, Is.EqualTo(3));
            Assert.That(home.Tiles["map"].GetComponentInChildren<CountBadge>(), Is.Null);
        }

        [UnityTest]
        public IEnumerator TheBanner_OpensOnATap_AndGoesByItself()
        {
            _go = new GameObject("Screen");
            var canvas = UiKit.MakeCanvas(_go.transform, "Place Canvas", 0);
            var banner = _go.AddComponent<MessageBanner>();
            banner.Init((RectTransform)canvas.transform, canvas);
            Assert.That(banner.Showing, Is.False);

            bool opened = false;
            banner.Show("Juan", null, "Do you want to bowl one?", () => opened = true);
            yield return null;
            Assert.That(banner.Showing, Is.True);
            banner.Button.onClick.Invoke();
            Assert.That(opened, Is.True);
            Assert.That(banner.Showing, Is.False);

            banner.Show("Juan", null, "Do you want to bowl one?", () => { });
            float until = Time.realtimeSinceStartup + MessageBanner.Seconds * 4;
            while (banner.Showing && Time.realtimeSinceStartup < until) yield return null;
            Assert.That(banner.Showing, Is.False);
        }
    }
}
