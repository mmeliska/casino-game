using System;
using System.Collections.Generic;

namespace Starflare.State
{
    /// <summary>
    /// Every conversation you've had with the people you've met, as the phone's Contacts shows
    /// them (Mike, 2026-12-18). A conversation is one scene, kept as the text that was on screen:
    /// a scene can't be played back the same way twice, since the money, the clock and the
    /// story's shuffles have all moved on.
    ///
    /// It's game state, saved in its own file beside the player save so the history isn't
    /// copied out after every settled round; it only changes when a scene ends.
    /// </summary>
    [Serializable]
    public sealed class ConversationLog
    {
        /// <summary>The schema this code writes; a newer file is refused, never reset.</summary>
        public const int CurrentVersion = 1;

        /// <summary>
        /// How many conversations each person keeps (starting value, to tune). One is let go only
        /// once it's older than the newest this many for everyone in it, so a regular's small talk
        /// never pushes out the one talk you had with someone else.
        /// </summary>
        public const int MostKeptPerPerson = 40;

        public int Version = CurrentVersion;

        /// <summary>Oldest first. Public for the JSON save; add through <see cref="Add"/>.</summary>
        public List<Conversation> Conversations = new List<Conversation>();

        // Not saved: whether there's anything the file doesn't have yet.
        [NonSerialized] bool _dirty;

        /// <summary>Changed since it was last written; the owner saves it, then calls <see cref="MarkSaved"/>.</summary>
        public bool Dirty => _dirty;

        public void MarkSaved() => _dirty = false;

        /// <summary>Files a conversation, if anyone you've met took part, and lets go of the oldest past the cap.</summary>
        public void Add(Conversation talk, int mostKeptPerPerson = MostKeptPerPerson)
        {
            if (talk == null || talk.People.Count == 0) return;
            Conversations.Add(talk);
            Trim(mostKeptPerPerson);
            _dirty = true;
        }

        /// <summary>Every conversation with this person, newest first.</summary>
        public IEnumerable<Conversation> With(string person)
        {
            for (int i = Conversations.Count - 1; i >= 0; i--)
                if (Conversations[i].People.Contains(person)) yield return Conversations[i];
        }

        public void Clear()
        {
            Conversations.Clear();
            _dirty = true;
        }

        /// <summary>
        /// Counting back from the newest, a conversation stays while it's within the newest
        /// <paramref name="most"/> for at least one person in it.
        /// </summary>
        void Trim(int most)
        {
            var seen = new Dictionary<string, int>();
            var kept = new List<Conversation>(Conversations.Count);
            for (int i = Conversations.Count - 1; i >= 0; i--)
            {
                var talk = Conversations[i];
                bool keep = false;
                foreach (string who in talk.People)
                {
                    seen.TryGetValue(who, out int newer);
                    seen[who] = newer + 1;
                    if (newer < most) keep = true;
                }
                if (keep) kept.Add(talk);
            }
            kept.Reverse();
            Conversations = kept;
        }
    }

    /// <summary>One scene, as you saw it.</summary>
    [Serializable]
    public sealed class Conversation
    {
        /// <summary>When the scene opened (<see cref="GameClock.Stamp"/>).</summary>
        public int Stamp;

        /// <summary>The place id where it happened.</summary>
        public string Place = "";

        /// <summary>The knot that played it, for debugging.</summary>
        public string Knot = "";

        /// <summary>The cast ids of everyone you've met who spoke in it, in the order they first spoke.</summary>
        public List<string> People = new List<string>();

        public List<SaidLine> Lines = new List<SaidLine>();
    }

    /// <summary>What a line was: someone speaking, the narration, or a choice you took.</summary>
    public enum LineKind { Said, Narration, Choice }

    /// <summary>One line of a conversation, as it showed: numbers and names already filled in.</summary>
    [Serializable]
    public sealed class SaidLine
    {
        public LineKind Kind;

        /// <summary>The name over the line ("KASIA", "TRUCKER"); empty for narration and choices.</summary>
        public string Speaker = "";

        public string Text = "";

        public static SaidLine Said(string speaker, string text) => new SaidLine { Kind = LineKind.Said, Speaker = speaker, Text = text };

        public static SaidLine Narration(string text) => new SaidLine { Kind = LineKind.Narration, Text = text };

        public static SaidLine Choice(string text) => new SaidLine { Kind = LineKind.Choice, Text = text };
    }
}
