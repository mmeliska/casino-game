using System;
using System.Collections.Generic;
using Starflare.Phone;
using Starflare.State;
using UnityEngine;

namespace Starflare.Game
{
    /// <summary>
    /// What the phone's Contacts shows (Mike, 2026-12-18): everyone you've met, by name
    /// (alphabetical, as on a real phone), with their face, where they're usually found and what
    /// you know of them (contacts.ink), and every conversation you've had with them, newest first.
    /// </summary>
    public static class ContactBook
    {
        /// <param name="placeName">A place id's name; empty for one that isn't built.</param>
        /// <param name="face">The pose to cut someone's face from, by its tag; null where there's none.</param>
        public static List<PhoneContacts.Contact> Build(StoryBridge story, ConversationLog log,
            Func<string, string> placeName, Func<string, Sprite> face)
        {
            var contacts = new List<PhoneContacts.Contact>();
            foreach (string id in story.PeopleMet())
            {
                var (place, about) = story.About(id);
                var talks = new List<PhoneContacts.Talk>();
                foreach (var talk in log.With(id)) talks.Add(TalkOf(talk, placeName));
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

        static string NameOf(string place, Func<string, string> placeName) =>
            string.IsNullOrEmpty(place) ? "" : placeName(place) ?? "";
    }
}
