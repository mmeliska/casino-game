using System;
using System.Collections.Generic;
using Starflare.State;
using Starflare.Ui;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Starflare.Game
{
    /// <summary>
    /// The playthrough's side of the debug panel, kept out of <c>Playthrough.cs</c>. Every build
    /// opens it for now, release builds included (Mike, 2026-11-25). The playthrough owns the save, so everything that writes it whole is here:
    /// each writes the save files, then boots the scene again from them, the way a player's next
    /// launch would.
    /// </summary>
    public sealed partial class Playthrough : IDebugHost
    {
        IReadOnlyList<IPlace> IDebugHost.Places => _city.Places;

        RoomVisit IDebugHost.Visit => _city.Visit;

        IReadOnlyList<string> IDebugHost.Snapshots => _saves.Snapshots();

        partial void AddDebugPanel()
        {
            gameObject.AddComponent<DebugPanel>().Init(this);
        }

        void IDebugHost.Reload()
        {
            SaveAll();
            Boot();
        }

        void IDebugHost.Restart(Checkpoint checkpoint, RegisterBox box)
        {
            var state = new PlayerState();
            var story = StoryBridge.Load(null, state);
            checkpoint.Apply(state, story);
            state.RetickBox(box);
            _saves.Save(state);
            _saves.SaveStory(story.SaveJson());
            // A checkpoint is a new game: nobody's said anything to you yet.
            _saves.SaveLog(new ConversationLog());
            _saves.SaveInbox(Inbox.StartingAt(state.Clock.Stamp));
            Boot();
        }

        /// <summary>Named for when it was taken and where you were, so the list reads last first.</summary>
        void IDebugHost.TakeSnapshot()
        {
            SaveAll();
            _saves.TakeSnapshot($"{DateTime.Now:yyyy-MM-dd HH.mm.ss}  {_city.Find(State.Place).Name}, day {State.Clock.Day}, {UiKit.Money(State.BankrollNow)}");
        }

        void IDebugHost.LoadSnapshot(string name)
        {
            _saves.RestoreSnapshot(name);
            Boot();
        }

        void IDebugHost.DeleteSnapshot(string name) => _saves.DeleteSnapshot(name);

        /// <summary>Stops saving first, so nothing writes the old state over the files just written.</summary>
        void Boot()
        {
            State.Changed -= SaveAll;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
