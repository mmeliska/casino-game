using System;
using System.Collections.Generic;

namespace Starflare.Game
{
    /// <summary>
    /// The cast as the phone's Contacts names them (docs/data/story.js), by their
    /// <see cref="StoryContract.People"/> ids, and how a scene's speaker labels map back to them.
    /// Design data: what each person is known for and where they're found is story-aware and
    /// lives in contacts.ink instead.
    /// </summary>
    public static class Cast
    {
        /// <summary>
        /// Display names. The rival and the three Flare regulars with two names (Chase / Brooke,
        /// Miles / Audrey, Felix / Nora, Graham / Claire) can't be met yet; their scenes pick one
        /// when they're written.
        /// </summary>
        static readonly Dictionary<string, string> Names = new Dictionary<string, string>
        {
            [StoryContract.People.Dot] = "Dot",
            [StoryContract.People.Kasia] = "Kasia",
            [StoryContract.People.Rosa] = "Rosa",
            [StoryContract.People.Mitch] = "Mitch",
            [StoryContract.People.Juan] = "Juan",
            [StoryContract.People.Raffy] = "Raffy",
            [StoryContract.People.Gus] = "Gus",
            [StoryContract.People.Stella] = "Stella",
            [StoryContract.People.Pete] = "Pete",
            [StoryContract.People.Jalen] = "Jalen",
            [StoryContract.People.Chase] = "Chase / Brooke",
            [StoryContract.People.Ray] = "Ray",
            [StoryContract.People.Wren] = "Wren",
            [StoryContract.People.Bennett] = "Bennett",
            [StoryContract.People.Richard] = "Richard",
            [StoryContract.People.Mayor] = "Mayor Dabareski",
            [StoryContract.People.Vivian] = "Vivian",
            [StoryContract.People.Tae] = "Tae",
            [StoryContract.People.Ed] = "Ed",
            [StoryContract.People.Kiran] = "Kiran",
            [StoryContract.People.Troy] = "Troy",
            [StoryContract.People.Jeff] = "Jeff",
            [StoryContract.People.Kristi] = "Kristi",
            [StoryContract.People.Miles] = "Miles / Audrey",
            [StoryContract.People.Felix] = "Felix / Nora",
            [StoryContract.People.Graham] = "Graham / Claire",
            [StoryContract.People.Sam] = "Sam",
            [StoryContract.People.Chris] = "Chris",
            [StoryContract.People.Doreen] = "Doreen",
            [StoryContract.People.Curtis] = "Curtis",
        };

        /// <summary>The name Contacts shows; throws for an id that isn't in the cast, so a typo fails loudly.</summary>
        public static string NameOf(string id) =>
            Names.TryGetValue(id, out string name) ? name : throw new ArgumentException($"'{id}' isn't in the cast.", nameof(id));

        public static bool Has(string id) => id != null && Names.ContainsKey(id);

        /// <summary>The pose Contacts cuts their face from.</summary>
        public static string FacePose(string id) => id + "_neutral";

        /// <summary>
        /// Whose line it is: a speaker label ("KASIA") is the cast id in capitals. A walk-on's
        /// ("TRUCKER", "MAID OF HONOR") gives null: they're in the transcript, not in Contacts.
        /// </summary>
        public static string SpeakerId(string label)
        {
            if (string.IsNullOrEmpty(label)) return null;
            string id = label.Trim().ToLowerInvariant().Replace(' ', '_');
            return Has(id) ? id : null;
        }
    }
}
