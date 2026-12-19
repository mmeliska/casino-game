using System;
using System.Collections.Generic;
using System.Linq;
using Starflare.Phone;
using Starflare.State;
using UnityEngine;

namespace Starflare.Game
{
    /// <summary>
    /// What the phone's Contacts shows (Mike, 2026-12-18): everyone you've met, by name
    /// (alphabetical, as on a real phone), with their face, where they're usually found and what
    /// you know of them (contacts.ink), and every conversation you've had with them, newest first,
    /// their texts among them, marked as texts.
    /// </summary>
    public static class ContactBook
    {
        /// <param name="placeName">A place id's name; empty for one that isn't built.</param>
        /// <param name="face">The pose to cut someone's face from, by its tag; null where there's none.</param>
        public static List<PhoneContacts.Contact> Build(StoryBridge story, ConversationLog log, Inbox inbox,
            Func<string, string> placeName, Func<string, Sprite> face)
        {
            var contacts = new List<PhoneContacts.Contact>();
            foreach (string id in story.PeopleMet())
            {
                var (place, about) = story.About(id);
                var dated = new List<(int stamp, PhoneContacts.Talk talk)>();
                foreach (var talk in log.With(id)) dated.Add((talk.Stamp, TalkOf(talk, placeName)));
                foreach (var text in inbox.From(id)) dated.Add((text.Stamp, TalkOf(text)));
                // Two at the same minute keep the order they're in: a stable sort, newest first.
                var talks = new List<PhoneContacts.Talk>();
                foreach (var (_, talk) in dated.OrderByDescending(d => d.stamp)) talks.Add(talk);
                contacts.Add(new PhoneContacts.Contact(id, Cast.NameOf(id), NameOf(place, placeName), about,
                    face(Cast.FacePose(id)), talks));
            }
            contacts.Sort((a, b) => string.Compare(a.Name, b.Name, StringComparison.CurrentCultureIgnoreCase));
            return contacts;
        }

        /// <summary>"Wed, May 6, Year 1 · 9:40 PM".</summary>
        public static string When(int stamp)
        {
            int day = Math.DivRem(stamp, GameClock.MinutesPerDay, out int minute);
            return $"{new GameClock { Day = day }.DateLabel} · {GameClock.TimeLabelAt(minute)}";
        }

        static PhoneContacts.Talk TalkOf(Conversation talk, Func<string, string> placeName)
        {
            var lines = new List<PhoneContacts.Line>(talk.Lines.Count);
            foreach (var line in talk.Lines) lines.Add(new PhoneContacts.Line(line.Kind, line.Speaker, line.Text));
            return new PhoneContacts.Talk(When(talk.Stamp), NameOf(talk.Place, placeName), lines);
        }

        /// <summary>Where a text's row and page say it happened.</summary>
        public const string ByText = "Text message";

        /// <summary>A text and your answer to it, as a conversation of its own.</summary>
        static PhoneContacts.Talk TalkOf(TextMessage text)
        {
            string speaker = Cast.NameOf(text.From).ToUpperInvariant();
            var lines = new List<PhoneContacts.Line> { new PhoneContacts.Line(LineKind.Said, speaker, text.Text) };
            if (text.YourAnswer.Length > 0) lines.Add(new PhoneContacts.Line(LineKind.Choice, "", text.YourAnswer));
            if (text.TheirAnswer.Length > 0) lines.Add(new PhoneContacts.Line(LineKind.Said, speaker, text.TheirAnswer));
            return new PhoneContacts.Talk(When(text.Stamp), ByText, lines);
        }

        static string NameOf(string place, Func<string, string> placeName) =>
            string.IsNullOrEmpty(place) ? "" : placeName(place) ?? "";
    }
}
