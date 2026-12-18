using System;
using System.Collections.Generic;
using Ink.Runtime;
using Ink.UnityIntegration;
using Starflare.State;
using UnityEngine;

namespace Starflare.Game
{
    /// <summary>
    /// The one place the Ink story and the player state meet. It loads the story, restores its
    /// saved state, binds the story's external functions to the state (so the story spends,
    /// borrows, sleeps, works and leans through the rules in <see cref="PlayerState"/>), and pushes the
    /// shared variables before a scene. Everything goes by the names in <see cref="StoryContract"/>.
    /// </summary>
    public sealed class StoryBridge
    {
        const string StoryResource = "Story/northlight";

        /// <summary>The Ink runtime story, for the player that shows it.</summary>
        public Story Ink { get; }

        /// <summary>Builds the story from its compiled JSON and binds it to <paramref name="state"/>.</summary>
        public StoryBridge(string storyJson, string savedState, PlayerState state)
        {
            if (state == null) throw new ArgumentNullException(nameof(state));
            Ink = new Story(storyJson);
            if (savedState != null)
            {
                try
                {
                    Ink.state.LoadJson(savedState);
                    CarryOverMetFlags(savedState);
                }
                catch (Exception e) { Debug.LogWarning($"Couldn't read the story save, starting it fresh: {e.Message}"); }
            }

            // These change state, so Ink must never call them during lookahead (the false).
            // Money moves now, and the story's copy of it with it, so the rest of the scene (the
            // stool's choices after borrowing or paying Kasia back) reads what you really have.
            void Money(Action move)
            {
                move();
                if (Ink.variablesState.GlobalVariableExistsWithName(StoryContract.Bankroll)) Set(StoryContract.Bankroll, state.BankrollNow);
                if (Ink.variablesState.GlobalVariableExistsWithName(StoryContract.Book)) Set(StoryContract.Book, state.KasiasBook);
            }
            Ink.BindExternalFunction(StoryContract.Externals.Spend, (int amount) => Money(() => state.Spend(amount)), false);
            Ink.BindExternalFunction(StoryContract.Externals.Earn, (int amount) => Money(() => state.Earn(amount)), false);
            Ink.BindExternalFunction(StoryContract.Externals.Borrow, (int amount) => Money(() => state.Borrow(amount)), false);
            Ink.BindExternalFunction(StoryContract.Externals.Repay, (int amount) => Money(() => state.Repay(amount)), false);
            Ink.BindExternalFunction(StoryContract.Externals.Sleep, () => state.ToNextMorning(), false);
            Ink.BindExternalFunction(StoryContract.Externals.Work, (int pay, int hours) => state.WorkShift(pay, hours), false);
            Ink.BindExternalFunction(StoryContract.Externals.Lean, (string pole) => state.Lean(pole), false);
            Ink.BindExternalFunction(StoryContract.Externals.OweRay, (int amount) => state.OweRay(amount), false);
            // Fails now, not in the middle of a scene, if the story declares an EXTERNAL we don't bind.
            Ink.ValidateExternalBindings();
        }

        /// <summary>Loads the game's story (<c>northlight.ink</c> and what it includes) from Resources.</summary>
        public static StoryBridge Load(string savedState, PlayerState state)
        {
            var file = Resources.Load<InkFile>(StoryResource);
            if (file == null || !file.isCompiled)
                throw new InvalidOperationException($"Ink story Resources/{StoryResource}.ink is missing or didn't compile.");
            return new StoryBridge(file.storyJson, savedState, state);
        }

        /// <summary>A story flag, by its <see cref="StoryContract"/> name.</summary>
        public bool Flag(string name) => (bool)Ink.variablesState[name];

        /// <summary>A story number, by its <see cref="StoryContract"/> name.</summary>
        public int Int(string name) => (int)Ink.variablesState[name];

        /// <summary>A string variable; empty if it's never been set.</summary>
        public string Text(string name) => Ink.variablesState[name] as string ?? "";

        public void Set(string name, object value) => Ink.variablesState[name] = value;

        /// <summary>Whether you've met this person, by their <see cref="StoryContract.People"/> id.</summary>
        public bool Met(string who) => MetList.ContainsItemNamed(Known(who));

        /// <summary>
        /// Marks a meeting, or unmarks it. Scenes do this themselves (<c>~ met += juan</c>); this is
        /// for the debug panel's checkpoints and switches, and for tests.
        /// </summary>
        public void SetMet(string who, bool met = true)
        {
            // A fresh list knows its origin; one loaded from a save may not, and can't add to itself.
            var list = new InkList(StoryContract.Met, Ink);
            foreach (var item in MetList) list[item.Key] = item.Value;
            if (met) list.AddItem(Known(who));
            else list.Remove(new InkListItem(StoryContract.Met, Known(who)));
            Ink.variablesState[StoryContract.Met] = list;
        }

        /// <summary>Everyone you've met, in the order the story's list names the cast.</summary>
        public IEnumerable<string> PeopleMet()
        {
            var items = new List<KeyValuePair<InkListItem, int>>(MetList);
            items.Sort((a, b) => a.Value.CompareTo(b.Value));
            foreach (var item in items) yield return item.Key.itemName;
        }

        InkList MetList => (InkList)Ink.variablesState[StoryContract.Met];

        /// <summary>
        /// What the phone's Contacts says about someone: the place they're usually found (a place
        /// id, or empty) and what you know of them, from their <c>about_&lt;id&gt;</c> function in
        /// contacts.ink. Someone with no function yet gets neither, rather than breaking the phone.
        /// </summary>
        public (string place, string about) About(string who)
        {
            string function = StoryContract.AboutFunction(who);
            if (!Ink.HasFunction(function)) return ("", "");
            // Running a function leaves a mark on the story (where it last was, which ink reads
            // to count the next visit to a knot), so opening the phone puts the story back as it was.
            string before = Ink.state.ToJson();
            object place = Ink.EvaluateFunction(function, out string text);
            Ink.state.LoadJson(before);
            return (place as string ?? "", Paragraph(text));
        }

        /// <summary>The function's lines run together as one paragraph.</summary>
        static string Paragraph(string text)
        {
            var lines = new List<string>();
            foreach (string line in (text ?? "").Split('\n'))
                if (line.Trim().Length > 0) lines.Add(line.Trim());
            return string.Join(" ", lines);
        }

        /// <summary>The id back, or a throw for a name that isn't in the cast, so a typo fails loudly.</summary>
        string Known(string who)
        {
            if (Ink.listDefinitions.TryListGetDefinition(StoryContract.Met, out var cast) && cast.ContainsItemWithName(who)) return who;
            throw new ArgumentException($"'{who}' isn't in the story's {StoryContract.Met} list (northlight.ink).", nameof(who));
        }

        /// <summary>
        /// Before the met list (Mike, 2026-12-03) each person had a <c>met_&lt;id&gt;</c> flag, and ink
        /// drops variables it no longer declares when it loads a save, so carry each one over.
        /// Checking in always meant meeting Dot, and Ray asking meant meeting Ray; neither had a
        /// flag. A save that already has the list needs none of this.
        /// </summary>
        void CarryOverMetFlags(string savedState)
        {
            SimpleJson.TextToDictionary(savedState).TryGetValue("variablesState", out var saved);
            if (!(saved is Dictionary<string, object> vars) || vars.ContainsKey(StoryContract.Met)) return;
            bool On(string name) => vars.TryGetValue(name, out var value) && value is bool on && on;
            foreach (string who in StoryContract.People.All)
                if (On("met_" + who)) SetMet(who);
            if (On(StoryContract.CheckedIn)) SetMet(StoryContract.People.Dot);
            if (On(StoryContract.RayAsking)) SetMet(StoryContract.People.Ray);
        }

        /// <summary>Every true/false variable the story declares, for the debug panel's switches.</summary>
        public IEnumerable<string> FlagNames()
        {
            foreach (string name in Ink.variablesState)
                if (Ink.variablesState[name] is bool) yield return name;
        }

        /// <summary>Brings the story's copy of the shared numbers up to date before a scene.</summary>
        public void Sync(PlayerState state)
        {
            Set(StoryContract.PlayerName, state.Name);
            Set(StoryContract.Bankroll, state.BankrollNow);
            Set(StoryContract.Book, state.KasiasBook);
            Set(StoryContract.Day, state.Clock.Day);
            Set(StoryContract.NextSaturday, state.Clock.NextSaturday);
            Set(StoryContract.Hour, state.Clock.MinuteOfDay / 60);
            Set(StoryContract.Slot, GameClock.IdOf(state.Clock.Slot));
            Set(StoryContract.HoursAwake, state.HoursAwake);
            Set(StoryContract.Tired, state.Tired);
            Set(StoryContract.RegisterBox, BoxName(state.Box));
            var weather = state.Clock.Weather;
            Set(StoryContract.Sky, SkyName(weather.Sky));
            Set(StoryContract.Temperature, weather.Temperature);
            var clock = state.Clock;
            var (sky, high) = Forecast.Outlook(clock.WeatherSeed, clock.MinuteOfDay < GameClock.MorningStart ? clock.Day : clock.Day + 1);
            Set(StoryContract.ForecastSky, SkyName(sky));
            Set(StoryContract.ForecastHigh, high);
        }

        /// <summary>The sky as the story spells it (northlight.ink's <c>sky</c>).</summary>
        public static string SkyName(Sky sky) => sky switch
        {
            Sky.PartlyCloudy => "partly_cloudy",
            _ => sky.ToString().ToLowerInvariant(),
        };

        /// <summary>The register box as the story spells it; an unticked box reads as no answer.</summary>
        static string BoxName(RegisterBox box) => box switch
        {
            RegisterBox.Mr => "mr",
            RegisterBox.Ms => "ms",
            _ => "none",
        };

        /// <summary>The story's state (flags, visit counts, where it is) for the save file.</summary>
        public string SaveJson() => Ink.state.ToJson();
    }
}
