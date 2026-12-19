using System;
using System.Linq;
using NUnit.Framework;
using Starflare.State;

namespace Starflare.Tests
{
    /// <summary>The phone's texts (Mike, 2026-12-18): what's come, what you've read and what you've answered.</summary>
    public class InboxTests
    {
        static TextMessage Text(string from, int stamp, string id = "hello") =>
            new TextMessage { Id = id, From = from, Stamp = stamp, Text = $"{from} at {stamp}" };

        static TextMessage Invitation(int stamp, int replyBy) =>
            new TextMessage { Id = "game", From = "juan", Stamp = stamp, Text = "Bowl a game?", Yes = "Sure.", No = "No.", ReplyBy = replyBy, Place = "lanes", GoBy = replyBy + 60 };

        [Test]
        public void Delivering_PutsTextsInOrder_AndMovesThePostOn()
        {
            var inbox = Inbox.StartingAt(100);
            int changes = 0;
            inbox.Changed += () => changes++;
            inbox.Deliver(new[] { Text("juan", 180), Text("kasia", 150) }, 200);

            Assert.That(inbox.Messages.Select(m => m.From), Is.EqualTo(new[] { "kasia", "juan" }));
            Assert.That(inbox.CheckedAt, Is.EqualTo(200));
            Assert.That(inbox.Unread, Is.EqualTo(2));
            Assert.That(changes, Is.EqualTo(1), "one save for the lot");
        }

        [Test]
        public void NothingDue_StillMovesThePostOn_WithoutASaveOfItsOwn()
        {
            var inbox = Inbox.StartingAt(100);
            int changes = 0;
            inbox.Changed += () => changes++;
            inbox.Deliver(Array.Empty<TextMessage>(), 100);
            Assert.That(inbox.Dirty, Is.False, "no time has passed");
            inbox.Deliver(Array.Empty<TextMessage>(), 160);
            Assert.That((inbox.CheckedAt, inbox.Dirty, changes), Is.EqualTo((160, true, 0)), "written with the next save");
        }

        [Test]
        public void ReadingSomeonesThread_LeavesTheOthersUnread()
        {
            var inbox = Inbox.StartingAt(0);
            inbox.Deliver(new[] { Text("juan", 10), Text("kasia", 20), Text("juan", 30) }, 40);
            inbox.MarkRead("juan");
            Assert.That(inbox.Unread, Is.EqualTo(1));
            inbox.MarkSaved();
            inbox.MarkRead("juan");
            Assert.That(inbox.Dirty, Is.False, "nothing new to read");
        }

        [Test]
        public void AnInvitation_IsAnsweredOnce_AndThenHasSomewhereToGo()
        {
            var inbox = Inbox.StartingAt(0);
            var text = Invitation(10, replyBy: 100);
            inbox.Deliver(new[] { text }, 20);
            Assert.That((text.CanReply(20), text.CanGo(20)), Is.EqualTo((true, false)));

            inbox.Reply(text, true, "Good.", 30);
            Assert.That((text.YourAnswer, text.TheirAnswer, text.AnsweredAt), Is.EqualTo(("Sure.", "Good.", 30)));
            Assert.That((text.CanReply(40), text.CanGo(40), text.CanGo(160)), Is.EqualTo((false, true, false)));
            Assert.Throws<InvalidOperationException>(() => inbox.Reply(text, false, "", 40));
        }

        [Test]
        public void AnInvitation_LapsesUnanswered_AndSayingNoLeavesNowhereToGo()
        {
            var inbox = Inbox.StartingAt(0);
            var late = Invitation(10, replyBy: 100);
            var no = Invitation(11, replyBy: 100);
            inbox.Deliver(new[] { late, no }, 20);
            Assert.That(late.CanReply(100), Is.False);
            Assert.Throws<InvalidOperationException>(() => inbox.Reply(late, true, "", 100));
            inbox.Reply(no, false, "Another time.", 30);
            Assert.That((no.YourAnswer, no.CanGo(40)), Is.EqualTo(("No.", false)));
        }

        [Test]
        public void EachThread_KeepsItsNewest()
        {
            var inbox = Inbox.StartingAt(0);
            inbox.Deliver(new[] { Text("gus", 1) }, 1);
            for (int i = 2; i < 8; i++) inbox.Deliver(new[] { Text("kasia", i) }, i, mostKeptPerPerson: 3);
            Assert.That(inbox.From("kasia").Select(m => m.Stamp), Is.EqualTo(new[] { 5, 6, 7 }));
            Assert.That(inbox.From("gus"), Has.Count.EqualTo(1), "nobody else's texts push his out");
        }
    }
}
