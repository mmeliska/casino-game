using System.Linq;
using NUnit.Framework;
using Starflare.Game;
using Starflare.State;

namespace Starflare.Tests
{
    /// <summary>A scene is written down for Contacts and filed under the cast who spoke in it (Mike, 2026-12-18).</summary>
    public class SceneRecordingTests
    {
        [Test]
        public void EveryCastMember_HasAName_AndASpeakerLabel()
        {
            foreach (string id in StoryContract.People.All)
            {
                Assert.That(Cast.NameOf(id), Is.Not.Empty, id);
                Assert.That(Cast.SpeakerId(id.ToUpperInvariant()), Is.EqualTo(id), id);
            }
        }

        [Test]
        public void AWalkOnsLabel_IsNoContact()
        {
            Assert.That(Cast.SpeakerId("TRUCKER"), Is.Null);
            Assert.That(Cast.SpeakerId("MAID OF HONOR"), Is.Null);
            Assert.That(Cast.SpeakerId(""), Is.Null);
        }

        [Test]
        public void AScene_KeepsEveryLineAsShown_AndIsFiledUnderTheCastWhoSpoke()
        {
            var recorder = new SceneRecorder();
            recorder.Begin(1200, "kasias-tap", "kasia_stool");
            recorder.Line("", "She slides the ledger across.");
            recorder.Line("KASIA", "You look like you need a drink.");
            recorder.Choice("Take the stool.");
            recorder.Line("TRUCKER", "Evening.");
            recorder.Line("ROSA", "Cards at nine.");
            recorder.Line("KASIA", "Don't mind her.");

            var talk = recorder.End(id => true);

            Assert.That(talk.Stamp, Is.EqualTo(1200));
            Assert.That(talk.Place, Is.EqualTo("kasias-tap"));
            Assert.That(talk.Knot, Is.EqualTo("kasia_stool"));
            Assert.That(talk.People, Is.EqualTo(new[] { "kasia", "rosa" }), "the cast in the order they spoke, the trucker not among them");
            Assert.That(talk.Lines.Select(l => l.Kind), Is.EqualTo(new[]
                { LineKind.Narration, LineKind.Said, LineKind.Choice, LineKind.Said, LineKind.Said, LineKind.Said }));
            Assert.That(talk.Lines[3].Speaker, Is.EqualTo("TRUCKER"), "a walk-on's line stays in the transcript");
            Assert.That(talk.Lines[2].Text, Is.EqualTo("Take the stool."));
            Assert.That(recorder.Recording, Is.False);
        }

        [Test]
        public void SomeoneYouHaventMet_IsLeftOff()
        {
            var recorder = new SceneRecorder();
            recorder.Begin(0, "kasias-tap", "x");
            recorder.Line("KASIA", "Hi.");
            recorder.Line("ROSA", "Hi.");
            var talk = recorder.End(id => id == "kasia");
            Assert.That(talk.People, Is.EqualTo(new[] { "kasia" }));
        }

        [Test]
        public void ASceneWithNoCastSpeaking_IsNotFiled()
        {
            var recorder = new SceneRecorder();
            recorder.Begin(0, "slack-water", "wait_tv");
            recorder.Line("", "The weatherman points at a cold front.");
            recorder.Line("TRUCKER", "Evening.");
            Assert.That(recorder.End(id => true), Is.Null);
        }

        [Test]
        public void LinesWhenNothingIsRecording_AreIgnored()
        {
            var recorder = new SceneRecorder();
            recorder.Line("KASIA", "Hi.");
            recorder.Choice("Wave.");
            Assert.That(recorder.End(id => true), Is.Null);
        }
    }
}
