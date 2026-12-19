using System;
using System.Collections.Generic;

namespace Starflare.State
{
    /// <summary>
    /// The texts on your phone (Mike, 2026-12-18), and how far the post has got: everything due up
    /// to <see cref="CheckedAt"/> has come, so each look at the clock only asks what's come due since.
    /// A text is kept as the words that came, since the money, the day and the story move on.
    ///
    /// It's game state, saved in its own file beside the player save as the conversations are. It
    /// doesn't know who'd write or when: the city works that out from the story and delivers here.
    /// </summary>
    [Serializable]
    public sealed class Inbox
    {
        /// <summary>The schema this code writes; a newer file is refused, never reset.</summary>
        public const int CurrentVersion = 1;

        /// <summary>How many texts each person's thread keeps (starting value, to tune).</summary>
        public const int MostKeptPerPerson = 40;

        public int Version = CurrentVersion;

        /// <summary>Everything due up to this moment (<see cref="GameClock.Stamp"/>) has come.</summary>
        public int CheckedAt;

        /// <summary>Oldest first. Public for the JSON save; add through <see cref="Deliver"/>.</summary>
        public List<TextMessage> Messages = new List<TextMessage>();

        [NonSerialized] bool _dirty;

        /// <summary>Raised when texts come, are read or are answered, so the owner saves.</summary>
        [field: NonSerialized]
        public event Action Changed;

        /// <summary>Changed since it was last written; the owner saves it, then calls <see cref="MarkSaved"/>.</summary>
        public bool Dirty => _dirty;

        public void MarkSaved() => _dirty = false;

        /// <summary>A phone first switched on at this moment: nothing from before it ever comes.</summary>
        public static Inbox StartingAt(int stamp) => new Inbox { CheckedAt = stamp };

        public int Unread
        {
            get
            {
                int count = 0;
                foreach (var message in Messages)
                    if (!message.Read) count++;
                return count;
            }
        }

        /// <summary>Puts these texts in, oldest first, and moves the post on to <paramref name="now"/>.</summary>
        public void Deliver(IEnumerable<TextMessage> texts, int now, int mostKeptPerPerson = MostKeptPerPerson)
        {
            var coming = new List<TextMessage>(texts);
            coming.Sort((a, b) => a.Stamp.CompareTo(b.Stamp));
            foreach (var text in coming)
            {
                Messages.Add(text);
                Trim(text.From, mostKeptPerPerson);
            }
            if (now > CheckedAt)
            {
                CheckedAt = now;
                _dirty = true;
            }
            if (coming.Count > 0) Change();
        }

        /// <summary>Their texts, oldest first, as a thread reads.</summary>
        public List<TextMessage> From(string person) => Messages.FindAll(m => m.From == person);

        /// <summary>The last text of this kind that came, or null.</summary>
        public TextMessage LastOf(string id) => Messages.FindLast(m => m.Id == id);

        /// <summary>You've opened their thread.</summary>
        public void MarkRead(string person)
        {
            bool any = false;
            foreach (var message in Messages)
            {
                if (message.From != person || message.Read) continue;
                message.Read = any = true;
            }
            if (any) Change();
        }

        /// <summary>Your answer to an invitation, and what they text back. Once each, and only in time.</summary>
        public void Reply(TextMessage text, bool yes, string answer, int now)
        {
            if (!Messages.Contains(text)) throw new ArgumentException("That text isn't in the inbox.", nameof(text));
            if (!text.CanReply(now)) throw new InvalidOperationException("That text can't be answered now.");
            text.Answered = yes ? Answer.Yes : Answer.No;
            text.AnsweredAt = now;
            text.TheirAnswer = answer ?? "";
            Change();
        }

        void Trim(string person, int most)
        {
            int kept = 0;
            for (int i = Messages.Count - 1; i >= 0; i--)
                if (Messages[i].From == person && ++kept > most) Messages.RemoveAt(i);
        }

        void Change()
        {
            _dirty = true;
            Changed?.Invoke();
        }
    }

    /// <summary>What you said to an invitation, if you've said anything.</summary>
    public enum Answer { None, Yes, No }

    /// <summary>One text, as it came, and your answer if it was an invitation.</summary>
    [Serializable]
    public sealed class TextMessage
    {
        /// <summary>Which text it is, by its id in the story.</summary>
        public string Id = "";

        /// <summary>The cast id of whoever sent it.</summary>
        public string From = "";

        /// <summary>When it came (<see cref="GameClock.Stamp"/>).</summary>
        public int Stamp;

        public string Text = "";
        public bool Read;

        /// <summary>The two replies an invitation offers; empty on a text that isn't one.</summary>
        public string Yes = "", No = "";

        /// <summary>An invitation lapses at this moment, with no harm done (Mike, 2026-12-18).</summary>
        public int ReplyBy;

        /// <summary>The place it's about, or empty, and the moment after which there's no point going.</summary>
        public string Place = "";
        public int GoBy;

        public Answer Answered;
        public int AnsweredAt;

        /// <summary>What they texted back.</summary>
        public string TheirAnswer = "";

        public bool IsInvitation => !string.IsNullOrEmpty(Yes);

        public bool CanReply(int now) => IsInvitation && Answered == Answer.None && now < ReplyBy;

        /// <summary>There's somewhere to go for it, in time; for an invitation, once you've said yes.</summary>
        public bool CanGo(int now) => !string.IsNullOrEmpty(Place) && now < GoBy && (!IsInvitation || Answered == Answer.Yes);

        /// <summary>What you texted, or empty.</summary>
        public string YourAnswer => Answered == Answer.Yes ? Yes : Answered == Answer.No ? No : "";
    }
}
