using System;
using System.Collections.Generic;
using Starflare.Phone;

namespace Starflare.Game
{
    /// <summary>
    /// What the phone's Objectives shows (Mike, 2026-12-21): the story's goals, the things you've got to
    /// do that have no date or time, each something a person has pointed you at (objectives.ink). Anything
    /// with a time is the Calendar's, and work is Jobs', so neither is here. Goals still to do come
    /// first, in story order; goals seen through under Done, the latest first.
    /// </summary>
    public static class ObjectiveBook
    {
        /// <param name="placeName">A place id's name.</param>
        public static List<PhoneObjectives.Entry> Build(StoryBridge story, Func<string, string> placeName)
        {
            var open = new List<PhoneObjectives.Entry>();
            var done = new List<PhoneObjectives.Entry>();
            foreach (string id in StoryContract.Objectives.All)
            {
                var (stands, name, about) = story.Objective(id);
                if (stands.Length == 0) continue;
                if (stands == Done) done.Insert(0, new PhoneObjectives.Entry(id, name, PhoneObjectives.Group.Done, "", "", about));
                else
                {
                    string place = stands == Open ? "" : stands;
                    open.Add(new PhoneObjectives.Entry(id, name, PhoneObjectives.Group.Open, place, place.Length > 0 ? placeName(place) : "", about));
                }
            }
            open.AddRange(done);
            return open;
        }

        /// <summary>What objectives.ink's functions return for a goal with nowhere to go, and one seen through.</summary>
        public const string Open = "open", Done = "done";
    }
}
