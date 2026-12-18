using System.Collections;
using System.Linq;
using NUnit.Framework;
using Starflare.Phone;
using Starflare.State;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace Starflare.Tests
{
    /// <summary>
    /// The Contacts app (Mike, 2026-12-18): the list, a person's page with what you know and
    /// their conversations, one conversation as it played, and Back up each level to home.
    /// </summary>
    public class PhoneContactsTests
    {
        GameObject _go;
        Texture2D _texture;

        [TearDown]
        public void CleanUp()
        {
            if (_go != null) Object.Destroy(_go);
            if (_texture != null) Object.Destroy(_texture);
        }

        static PhoneContacts.Talk Talk(string when, string first) => new PhoneContacts.Talk(when, "Kasia's Tap", new[]
        {
            new PhoneContacts.Line(LineKind.Narration, "", "The bar's warm."),
            new PhoneContacts.Line(LineKind.Said, "KASIA", first),
            new PhoneContacts.Line(LineKind.Choice, "", "Take the stool."),
        });

        PhoneContacts Open(out System.Func<bool> wentHome)
        {
            _go = new GameObject("Phone");
            _texture = new Texture2D(8, 40);
            var face = Sprite.Create(_texture, new Rect(0, 0, 8, 40), Vector2.one / 2);
            var contacts = _go.AddComponent<PhoneContacts>();
            bool home = false;
            wentHome = () => home;
            contacts.Show(new[]
            {
                new PhoneContacts.Contact("dot", "Dot", "Slack Water Motel", "Owns the motel.", null, null),
                new PhoneContacts.Contact("kasia", "Kasia", "Kasia's Tap", "Runs Kasia's Tap.", face, new[]
                {
                    Talk("Thu, May 7, Year 1 · 9:40 PM", "Back again."),
                    Talk("Wed, May 6, Year 1 · 9:00 PM", "Come in or stay out."),
                }),
                new PhoneContacts.Contact("ray", "Ray", "", "A big, loud man.", null, null),
            }, () => home = true, "Thu 10:00 PM");
            return contacts;
        }

        static void Tap(Button button) => button.onClick.Invoke();

        [Test]
        public void TheList_ShowsEachPerson_AndWhereTheyreFound()
        {
            var contacts = Open(out _);
            Assert.That(contacts.Showing, Is.True);
            Assert.That(contacts.ShowingPage, Is.EqualTo(PhoneContacts.Page.List));
            Assert.That(contacts.Title, Is.EqualTo("Contacts"));
            Assert.That(contacts.Rows.Count, Is.EqualTo(3));
            var lines = contacts.Lines.ToList();
            Assert.That(lines, Is.EqualTo(new[] { "D", "Dot", "Slack Water Motel", "Kasia", "Kasia's Tap", "R", "Ray" }),
                "in the order given, an initial where there's no face, and no place line for Ray");
        }

        [Test]
        public void APersonsPage_SaysWhatYouKnow_ThenTheirConversationsNewestFirst()
        {
            var contacts = Open(out _);
            Tap(contacts.Rows[1]);

            Assert.That(contacts.ShowingPage, Is.EqualTo(PhoneContacts.Page.Person));
            Assert.That(contacts.Title, Is.EqualTo("Kasia"));
            var lines = contacts.Lines.ToList();
            Assert.That(lines, Does.Contain("Runs Kasia's Tap."));
            Assert.That(lines.IndexOf("Runs Kasia's Tap."), Is.LessThan(lines.IndexOf("Conversations")));
            Assert.That(lines.IndexOf("Thu, May 7, Year 1 · 9:40 PM"), Is.LessThan(lines.IndexOf("Wed, May 6, Year 1 · 9:00 PM")));
            Assert.That(lines, Does.Contain("Kasia's Tap · Back again."), "each talk shows where and its first line");
            Assert.That(contacts.Rows.Count, Is.EqualTo(2));
            Assert.That(_go.GetComponentsInChildren<Image>().Any(i => i.name == "Face" && i.sprite != null), Is.True, "her face");
        }

        [Test]
        public void SomeoneYouHaventTalkedWith_SaysSo()
        {
            var contacts = Open(out _);
            Tap(contacts.Rows[0]);
            Assert.That(contacts.Lines, Does.Contain("No conversations yet."));
            Assert.That(contacts.Rows, Is.Empty);
        }

        [Test]
        public void AConversation_ShowsEveryLineAsItPlayed()
        {
            var contacts = Open(out _);
            Tap(contacts.Rows[1]);
            Tap(contacts.Rows[1]);

            Assert.That(contacts.ShowingPage, Is.EqualTo(PhoneContacts.Page.Talk));
            Assert.That(contacts.Title, Is.EqualTo("Kasia"));
            Assert.That(contacts.Lines.ToList(), Is.EqualTo(new[]
            {
                "Wed, May 6, Year 1 · 9:00 PM", "Kasia's Tap",
                "The bar's warm.", "KASIA", "Come in or stay out.", PhoneContacts.ChoiceMark + "Take the stool.",
            }));
        }

        [Test]
        public void Back_StepsUpALevelAtATime_ThenGoesHome()
        {
            var contacts = Open(out var wentHome);
            var back = _go.GetComponentsInChildren<Button>(true).First(b => b.name == "Back Button");
            Tap(contacts.Rows[1]);
            Tap(contacts.Rows[0]);

            Tap(back);
            Assert.That(contacts.ShowingPage, Is.EqualTo(PhoneContacts.Page.Person));
            Assert.That(contacts.Title, Is.EqualTo("Kasia"));
            Tap(back);
            Assert.That(contacts.ShowingPage, Is.EqualTo(PhoneContacts.Page.List));
            Assert.That(wentHome(), Is.False);
            Tap(back);
            Assert.That(contacts.Showing, Is.False);
            Assert.That(wentHome(), Is.True);
        }

        [Test]
        public void ATapOffThePhone_PutsItAway_FromAnyPage()
        {
            var contacts = Open(out var wentHome);
            Tap(contacts.Rows[1]);
            Assert.That(_go.GetComponentsInChildren<Button>(true).Any(b => b.name == "Close Button"), Is.False, "no close button (Mike, 2026-12-18)");
            Tap(_go.GetComponentsInChildren<Button>(true).First(b => b.name == "Shade"));
            Assert.That(contacts.Showing, Is.False);
            Assert.That(wentHome(), Is.False);
        }

        [Test]
        public void ShowingAgain_StartsAtTheList()
        {
            var contacts = Open(out _);
            Tap(contacts.Rows[1]);
            contacts.Show(new[] { new PhoneContacts.Contact("dot", "Dot", "", "", null, null) }, () => { });
            Assert.That(contacts.ShowingPage, Is.EqualTo(PhoneContacts.Page.List));
            Assert.That(contacts.Rows.Count, Is.EqualTo(1));
        }

        [UnityTest]
        public IEnumerator ALongConversation_Scrolls_AndNothingSpillsSideways()
        {
            _go = new GameObject("Phone");
            var contacts = _go.AddComponent<PhoneContacts>();
            var lines = Enumerable.Range(0, 60).Select(i => new PhoneContacts.Line(LineKind.Said, "KASIA",
                $"Line {i}, long enough that it has to wrap onto a second line on a narrow phone screen.")).ToArray();
            contacts.Show(new[]
            {
                new PhoneContacts.Contact("kasia", "Kasia", "Kasia's Tap", "", null, new[] { new PhoneContacts.Talk("Today", "Kasia's Tap", lines) }),
            }, () => { });
            Tap(contacts.Rows[0]);
            Tap(contacts.Rows[0]);
            yield return null;

            var scroll = _go.GetComponentInChildren<ScrollRect>();
            Assert.That(scroll.content.rect.height, Is.GreaterThan(scroll.viewport.rect.height), "taller than the screen, so it scrolls");
            Assert.That(scroll.content.rect.width, Is.EqualTo(scroll.viewport.rect.width).Within(0.5f));
        }
    }
}
