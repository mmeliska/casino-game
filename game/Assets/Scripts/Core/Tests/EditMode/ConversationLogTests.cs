using System.Linq;
using NUnit.Framework;
using Starflare.State;

namespace Starflare.Tests
{
    /// <summary>The conversations behind the phone's Contacts (Mike, 2026-12-18).</summary>
    public class ConversationLogTests
    {
        static Conversation Talk(int stamp, params string[] people)
        {
            var talk = new Conversation { Stamp = stamp, Place = "kasias-tap", Knot = "kasia_stool" };
            talk.People.AddRange(people);
            talk.Lines.Add(SaidLine.Said("KASIA", "You look like you need a drink."));
            return talk;
        }

        [Test]
        public void ConversationsWithAPerson_ComeNewestFirst()
        {
            var log = new ConversationLog();
            log.Add(Talk(100, "kasia"));
            log.Add(Talk(200, "juan"));
            log.Add(Talk(300, "kasia", "rosa"));

            Assert.That(log.With("kasia").Select(t => t.Stamp), Is.EqualTo(new[] { 300, 100 }));
            Assert.That(log.With("rosa").Select(t => t.Stamp), Is.EqualTo(new[] { 300 }));
            Assert.That(log.With("gus"), Is.Empty);
        }

        [Test]
        public void AConversationWithNobodyYouveMet_IsNotFiled()
        {
            var log = new ConversationLog();
            log.Add(Talk(100));
            log.Add(null);
            Assert.That(log.Conversations, Is.Empty);
            Assert.That(log.Dirty, Is.False);
        }

        [Test]
        public void EachPersonKeepsTheirNewest_AndTheOldestGo()
        {
            var log = new ConversationLog();
            for (int i = 1; i <= 5; i++) log.Add(Talk(i, "kasia"), mostKeptPerPerson: 3);
            Assert.That(log.With("kasia").Select(t => t.Stamp), Is.EqualTo(new[] { 5, 4, 3 }));
        }

        [Test]
        public void ARegularsSmallTalk_NeverPushesOutSomeoneElsesTalk()
        {
            var log = new ConversationLog();
            log.Add(Talk(1, "gus"), mostKeptPerPerson: 2);
            for (int i = 2; i <= 10; i++) log.Add(Talk(i, "kasia"), mostKeptPerPerson: 2);
            Assert.That(log.With("gus").Select(t => t.Stamp), Is.EqualTo(new[] { 1 }));
            Assert.That(log.With("kasia").Count(), Is.EqualTo(2));
        }

        [Test]
        public void ASharedConversation_StaysWhileItsNewEnoughForAnyoneInIt()
        {
            var log = new ConversationLog();
            log.Add(Talk(1, "kasia", "rosa"), mostKeptPerPerson: 2);
            log.Add(Talk(2, "kasia"), mostKeptPerPerson: 2);
            log.Add(Talk(3, "kasia"), mostKeptPerPerson: 2);
            Assert.That(log.With("rosa").Select(t => t.Stamp), Is.EqualTo(new[] { 1 }), "it's still Rosa's only talk, so it stays");
            Assert.That(log.With("kasia").Select(t => t.Stamp), Is.EqualTo(new[] { 3, 2, 1 }), "and it's still a talk with Kasia too");

            log.Add(Talk(4, "rosa"), mostKeptPerPerson: 2);
            log.Add(Talk(5, "rosa"), mostKeptPerPerson: 2);
            Assert.That(log.Conversations.Select(t => t.Stamp), Is.EqualTo(new[] { 2, 3, 4, 5 }), "past both caps, it goes");
        }

        [Test]
        public void Dirty_UntilSaved()
        {
            var log = new ConversationLog();
            Assert.That(log.Dirty, Is.False);
            log.Add(Talk(1, "dot"));
            Assert.That(log.Dirty, Is.True);
            log.MarkSaved();
            Assert.That(log.Dirty, Is.False);
            log.Clear();
            Assert.That(log.Dirty, Is.True);
            Assert.That(log.Conversations, Is.Empty);
        }
    }
}
