using System;
using Starflare.State;

namespace Starflare.Game
{
    /// <summary>
    /// Writes down one scene as it plays, for the phone's Contacts (Mike, 2026-12-18): every
    /// line as it showed (spoken, narration, the choices you took), and who of the cast spoke.
    /// When the scene ends, it's filed under each of them you've met by then; a scene where none
    /// of them spoke (the TV, a machine's get-up line) isn't filed at all.
    /// </summary>
    public sealed class SceneRecorder
    {
        Conversation _talk;

        public bool Recording => _talk != null;

        public void Begin(int stamp, string place, string knot) =>
            _talk = new Conversation { Stamp = stamp, Place = place ?? "", Knot = knot ?? "" };

        /// <summary>A line as the player showed it: <paramref name="speaker"/> is the label over it, empty for narration.</summary>
        public void Line(string speaker, string text)
        {
            if (_talk == null) return;
            if (string.IsNullOrEmpty(speaker))
            {
                _talk.Lines.Add(SaidLine.Narration(text));
                return;
            }
            _talk.Lines.Add(SaidLine.Said(speaker, text));
            string id = Cast.SpeakerId(speaker);
            if (id != null && !_talk.People.Contains(id)) _talk.People.Add(id);
        }

        public void Choice(string label)
        {
            if (_talk != null) _talk.Lines.Add(SaidLine.Choice(label));
        }

        /// <summary>
        /// The scene as written down, kept only for the people you've <paramref name="met"/> (a
        /// scene marks the meeting as it opens), or null if none of them spoke.
        /// </summary>
        public Conversation End(Func<string, bool> met)
        {
            var talk = _talk;
            _talk = null;
            if (talk == null) return null;
            talk.People.RemoveAll(id => !met(id));
            return talk.People.Count > 0 ? talk : null;
        }
    }
}
