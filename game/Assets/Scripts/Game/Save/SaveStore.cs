using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using Starflare.State;
using UnityEngine;

namespace Starflare.Game
{
    /// <summary>
    /// Autosave as JSON files in one folder: the player state, the Ink story state beside it,
    /// the conversations the phone's Contacts shows (<see cref="ConversationLog"/>) and the texts
    /// in its Messages (<see cref="Inbox"/>). Only settled state is ever saved, so a phone session cut off mid-hand comes back to
    /// the table before that hand, with the bet still in the bankroll.
    ///
    /// The player save carries a <c>Version</c>; an older file is migrated step by step on the
    /// raw JSON before it's read (see <see cref="Migrate"/>), so a schema change never resets
    /// anyone. A file this code can't read at all starts the game fresh, with a warning.
    /// </summary>
    public sealed class SaveStore
    {
        readonly string _savePath;
        readonly string _storyPath;
        readonly string _logPath;
        readonly string _inboxPath;
        readonly string _snapshotsFolder;

        /// <summary>Saves under <paramref name="folder"/>, normally <c>Application.persistentDataPath</c>.</summary>
        public SaveStore(string folder)
        {
            _savePath = Path.Combine(folder, "save.json");
            _storyPath = Path.Combine(folder, "story.json");
            _logPath = Path.Combine(folder, "conversations.json");
            _inboxPath = Path.Combine(folder, "messages.json");
            _snapshotsFolder = Path.Combine(folder, "snapshots");
        }

        public PlayerState Load()
        {
            if (!File.Exists(_savePath)) return new PlayerState();
            try
            {
                return Parse(File.ReadAllText(_savePath));
            }
            catch (Exception e)
            {
                Debug.LogWarning($"Couldn't read the save, starting fresh: {e.Message}");
                return new PlayerState();
            }
        }

        public void Save(PlayerState state) => Write(_savePath, JsonUtility.ToJson(state, true));

        /// <summary>The Ink story's saved state (flags, visit counts), or null on a new game.</summary>
        public string LoadStory() => File.Exists(_storyPath) ? File.ReadAllText(_storyPath) : null;

        public void SaveStory(string storyJson) => Write(_storyPath, storyJson);

        /// <summary>
        /// The conversations so far. A save from before Contacts has none, and starts its history
        /// now; a file this code can't read starts it empty, with a warning.
        /// </summary>
        public ConversationLog LoadLog()
        {
            if (!File.Exists(_logPath)) return new ConversationLog();
            try
            {
                return ParseLog(File.ReadAllText(_logPath));
            }
            catch (Exception e)
            {
                Debug.LogWarning($"Couldn't read the conversations, starting them fresh: {e.Message}");
                return new ConversationLog();
            }
        }

        public void SaveLog(ConversationLog log) => Write(_logPath, JsonUtility.ToJson(log));

        /// <summary>Reads the conversations file. Throws on one newer than this build understands.</summary>
        public static ConversationLog ParseLog(string json)
        {
            if (string.IsNullOrWhiteSpace(json)) throw new FormatException("The conversations file is empty.");
            int version = JsonUtility.FromJson<VersionProbe>(json).Version;
            if (version > ConversationLog.CurrentVersion)
                throw new FormatException($"The conversations are version {version}; this build reads up to {ConversationLog.CurrentVersion}.");
            var log = JsonUtility.FromJson<ConversationLog>(json);
            if (log == null) throw new FormatException("The file isn't a conversation log.");
            log.Version = ConversationLog.CurrentVersion;
            return log;
        }

        /// <summary>
        /// The texts so far. A save from before Messages has none, and the post starts
        /// <paramref name="now"/>, so nothing from before it comes; nor does it from a file this code can't read.
        /// </summary>
        public Inbox LoadInbox(int now)
        {
            if (!File.Exists(_inboxPath)) return Inbox.StartingAt(now);
            try
            {
                return ParseInbox(File.ReadAllText(_inboxPath));
            }
            catch (Exception e)
            {
                Debug.LogWarning($"Couldn't read the messages, starting them fresh: {e.Message}");
                return Inbox.StartingAt(now);
            }
        }

        public void SaveInbox(Inbox inbox) => Write(_inboxPath, JsonUtility.ToJson(inbox));

        /// <summary>Reads the messages file. Throws on one newer than this build understands.</summary>
        public static Inbox ParseInbox(string json)
        {
            if (string.IsNullOrWhiteSpace(json)) throw new FormatException("The messages file is empty.");
            int version = JsonUtility.FromJson<VersionProbe>(json).Version;
            if (version > Inbox.CurrentVersion)
                throw new FormatException($"The messages are version {version}; this build reads up to {Inbox.CurrentVersion}.");
            var inbox = JsonUtility.FromJson<Inbox>(json);
            if (inbox == null) throw new FormatException("The file isn't an inbox.");
            inbox.Version = Inbox.CurrentVersion;
            return inbox;
        }

        public void Wipe()
        {
            if (File.Exists(_savePath)) File.Delete(_savePath);
            if (File.Exists(_storyPath)) File.Delete(_storyPath);
            if (File.Exists(_logPath)) File.Delete(_logPath);
            if (File.Exists(_inboxPath)) File.Delete(_inboxPath);
        }

        /// <summary>
        /// Copies the save files, as they are now, into a named snapshot for the debug panel. Snapshots
        /// sit apart from the save, so Start over (<see cref="Wipe"/>) leaves them.
        /// </summary>
        public void TakeSnapshot(string name)
        {
            string folder = SnapshotFolder(name);
            Directory.CreateDirectory(folder);
            CopyIfThere(_savePath, Path.Combine(folder, "save.json"));
            CopyIfThere(_storyPath, Path.Combine(folder, "story.json"));
            CopyIfThere(_logPath, Path.Combine(folder, "conversations.json"));
            CopyIfThere(_inboxPath, Path.Combine(folder, "messages.json"));
        }

        /// <summary>Puts a snapshot's files back as the save. The next <see cref="Load"/> reads them, migrating as usual.</summary>
        public void RestoreSnapshot(string name)
        {
            string folder = SnapshotFolder(name);
            if (!Directory.Exists(folder)) throw new DirectoryNotFoundException($"No snapshot '{name}'.");
            Wipe();
            CopyIfThere(Path.Combine(folder, "save.json"), _savePath);
            CopyIfThere(Path.Combine(folder, "story.json"), _storyPath);
            CopyIfThere(Path.Combine(folder, "conversations.json"), _logPath);
            CopyIfThere(Path.Combine(folder, "messages.json"), _inboxPath);
        }

        public void DeleteSnapshot(string name)
        {
            string folder = SnapshotFolder(name);
            if (Directory.Exists(folder)) Directory.Delete(folder, recursive: true);
        }

        /// <summary>Snapshot names, last first when they start with the time, as the debug panel's do.</summary>
        public List<string> Snapshots()
        {
            var names = new List<string>();
            if (!Directory.Exists(_snapshotsFolder)) return names;
            foreach (string folder in Directory.GetDirectories(_snapshotsFolder)) names.Add(Path.GetFileName(folder));
            names.Sort(StringComparer.Ordinal);
            names.Reverse();
            return names;
        }

        string SnapshotFolder(string name)
        {
            if (string.IsNullOrWhiteSpace(name) || name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 || name.StartsWith("."))
                throw new ArgumentException($"'{name}' can't be a snapshot name.", nameof(name));
            return Path.Combine(_snapshotsFolder, name);
        }

        static void CopyIfThere(string from, string to)
        {
            if (File.Exists(from)) Write(to, File.ReadAllText(from));
        }

        /// <summary>Reads a player save of any version this code has known. Throws if it can't.</summary>
        public static PlayerState Parse(string json)
        {
            if (string.IsNullOrWhiteSpace(json)) throw new FormatException("The save is empty.");
            int version = JsonUtility.FromJson<VersionProbe>(json).Version;
            json = Migrate(json, version);
            var state = JsonUtility.FromJson<PlayerState>(json);
            if (state == null) throw new FormatException("The save isn't a player state.");
            state.Version = PlayerState.CurrentVersion;
            return state;
        }

        /// <summary>
        /// Brings a save forward one version at a time. Each step takes the raw JSON of version
        /// n and returns version n + 1, so a step still works after the C# type has moved on.
        /// </summary>
        static string Migrate(string json, int fromVersion)
        {
            if (fromVersion > PlayerState.CurrentVersion)
                throw new FormatException($"The save is version {fromVersion}; this build reads up to {PlayerState.CurrentVersion}.");
            for (int v = fromVersion; v < PlayerState.CurrentVersion; v++)
                json = Steps[v](json);
            return json;
        }

        /// <summary><c>Steps[n]</c> turns version n into n + 1.</summary>
        static readonly Func<string, string>[] Steps =
        {
            // 0 -> 1: the first saves had no Version field; the fields are otherwise the same.
            json => json,
            // 1 -> 2: the hidden scales arrive. A save without them reads them as level, all zero.
            json => json,
            // 2 -> 3: the clock runs through the hours (Mike, 2026-11-05).
            ClockRunsThroughTheHours,
            // 3 -> 4: heat arrives (Mike, 2026-11-20). A save without it reads as no heat.
            json => json,
            // 4 -> 5: Ray's part of what you owe (A1.5). A save without it owes Ray nothing.
            json => json,
            // 5 -> 6: the weather seed (Mike, 2026-11-25).
            WeatherSeedZero,
            // 6 -> 7: where hours awake count from, for the tired mark (time redesign, step 4).
            WokeThisMorning,
            // 7 -> 8: boxes of pull tabs (Kasia's Tap). A save without them has none open yet.
            json => json,
        };

        /// <summary>The most an old save counts you as awake, so nobody loads in with the tired mark.</summary>
        const int MostHoursAwakeOnMigrating = 12;

        /// <summary>
        /// Saves from before hours awake have you up since 6:00 that morning (the late night's
        /// morning before it), but never more than <see cref="MostHoursAwakeOnMigrating"/> hours.
        /// </summary>
        static string WokeThisMorning(string json)
        {
            var clock = JsonUtility.FromJson<ClockProbe>(json).Clock ?? new GameClock();
            int now = clock.Stamp;
            int morning = clock.Night * GameClock.MinutesPerDay + GameClock.MorningStart;
            int wokeAt = Math.Max(morning, now - MostHoursAwakeOnMigrating * 60);
            int open = json.IndexOf('{');
            if (open < 0) return json;
            return json.Substring(0, open + 1) + $" \"AwakeSince\": {wokeAt}," + json.Substring(open + 1);
        }

        [Serializable]
        sealed class ClockProbe
        {
            public GameClock Clock;
        }

        static readonly Regex ClockObject = new Regex("\"Clock\"\\s*:\\s*\\{[^}]*\\}");

        /// <summary>
        /// The old clock kept a part of the day and minutes into it, from 6:00; the new one keeps
        /// minutes since midnight. A part played to its end ("late" at night) is midnight, the next day.
        /// </summary>
        static string ClockRunsThroughTheHours(string json)
        {
            var match = ClockObject.Match(json);
            if (!match.Success) return json;
            var old = JsonUtility.FromJson<PartsClock>("{" + match.Value + "}").Clock;
            int minutes = GameClock.MorningStart + old.Part * GameClock.MinutesPerSlot + old.MinutesIntoPart;
            int day = old.Day + minutes / GameClock.MinutesPerDay;
            string clock = $"\"Clock\": {{ \"Day\": {day}, \"MinuteOfDay\": {minutes % GameClock.MinutesPerDay} }}";
            return json.Substring(0, match.Index) + clock + json.Substring(match.Index + match.Length);
        }

        /// <summary>
        /// Saves from before the weather get seed 0, as good a run of weather as any, written in
        /// so it doesn't depend on what a new clock would have picked.
        /// </summary>
        static string WeatherSeedZero(string json)
        {
            var match = ClockObject.Match(json);
            if (!match.Success) return json;
            string body = match.Value.Substring(match.Value.IndexOf('{') + 1).TrimEnd('}').Trim();
            string clock = $"\"Clock\": {{ \"WeatherSeed\": 0{(body.Length > 0 ? ", " + body : "")} }}";
            return json.Substring(0, match.Index) + clock + json.Substring(match.Index + match.Length);
        }

        /// <summary>The clock as versions 0 to 2 saved it.</summary>
        [Serializable]
        sealed class PartsClock
        {
            public OldClock Clock;

            [Serializable]
            public sealed class OldClock
            {
                public int Day = 1;
                public int Part;
                public int MinutesIntoPart;
            }
        }

        [Serializable]
        sealed class VersionProbe
        {
            public int Version;
        }

        static void Write(string path, string json)
        {
            // Write then swap, so a kill mid-write leaves the last good save.
            string temp = path + ".tmp";
            File.WriteAllText(temp, json);
            if (File.Exists(path)) File.Delete(path);
            File.Move(temp, path);
        }
    }
}
