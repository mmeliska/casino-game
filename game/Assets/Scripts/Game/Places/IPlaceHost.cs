using System;
using Starflare.State;
using Starflare.Ui;
using UnityEngine.Events;

namespace Starflare.Game
{
    /// <summary>What a place sees of the city: the state and story, and the shared screens and scenes.</summary>
    public interface IPlaceHost
    {
        PlayerState State { get; }
        StoryBridge Story { get; }

        /// <summary>How fast play moves the clock; the debug panel tunes it.</summary>
        ClockPace Pace { get; }

        /// <summary>This visit, for who's in: the same people behind a scene, a game and the place screen.</summary>
        RoomVisit Visit { get; }

        /// <summary>Plays one knot with the shared variables up to date, then calls back; the playthrough saves as it ends.</summary>
        void PlayScene(string knot, Action then);

        /// <summary>
        /// Steps away from a game into a scene (Mike, 2026-12-02: asking Juan mid-game shows the
        /// lanes, his portrait and the choices): <paramref name="away"/> runs in the dark as the
        /// scene comes up, the knot plays, then <paramref name="then"/> in the dark going back.
        /// </summary>
        void PlaySceneAway(string knot, Action away, Action then);

        /// <summary>
        /// Plays one knot over a game the player can still see, so a teacher can coach it
        /// ("# point:" lines), then calls back; the playthrough saves as it ends.
        /// </summary>
        void PlaySceneOver(string knot, ICoachable game, Action then);

        /// <summary>
        /// The place screen: the view's plate for the time of day, with these actions under the top
        /// bar. An action that's null is shown faint and can't be taken: something you can see but
        /// can't have yet, such as a ball you're short for (Mike, 2026-12-22).
        /// </summary>
        void ShowPlace(string view, params (string label, UnityAction action)[] actions);

        /// <summary>
        /// The place screen with someone standing in it, drawn as a scene's last panel left them:
        /// the clerk at a desk while you choose what to ask for (Mike, 2026-12-02).
        /// </summary>
        void ShowPlaceWith(string view, string pose, params (string label, UnityAction action)[] actions);

        /// <summary>
        /// A place's Games menu (Mike, 2026-12-17): its games as tiles, an icon with the name and
        /// a line about each, from the top left under the top bar, in a grid in landscape and a
        /// list in portrait, over the view's plate with no one standing there (the Lanes' clerk
        /// steps out of it). The back button goes to <paramref name="back"/>.
        /// </summary>
        void ShowGames(string view, Action back, params GameTile[] games);

        /// <summary>
        /// A shut place's front: the view's plate, a line saying when <paramref name="hours"/> next
        /// opens, and no way in; only these actions (round the back to the dice).
        /// </summary>
        void ShowClosed(string view, Schedule hours, params (string label, UnityAction action)[] actions);

        /// <summary>
        /// Dips to black, hides the place screen and top bar, and opens the module that fills the
        /// screen (<paramref name="then"/>) while it's dark.
        /// </summary>
        void LeavePlaceScreen(Action then);

        /// <summary>
        /// Passing time without playing, the place's own way (a beer, the TV): an hour, or until the
        /// next slot or the next opening of a place on the map, whichever comes first ("until the
        /// Lanes open"), for <paramref name="price"/> each time. The wait ends on a piece from
        /// <paramref name="pool"/> (one of <see cref="StoryContract.WaitPools"/>): the city talks
        /// while you wait. Then <paramref name="then"/>, at the new time, which is a break point;
        /// or straight back if you don't.
        /// </summary>
        void ShowWait(string view, string how, int price, string pool, Action then);

        /// <summary>
        /// When the next place on your map opens, as a line ("Kasia's Tap opens at 12:00 PM"), or
        /// null if one besides this one is open now. For teaching waiting when nothing is.
        /// </summary>
        string NextOpening { get; }

        /// <summary>Opens the map on your phone.</summary>
        void OpenMap();

        /// <summary>
        /// Pulses the phone button on the top bar, for when a scene has just told you to use it.
        /// It stays on across screens until a place turns it off or you open the map; on the
        /// phone's home screen the Map's tile pulses with it.
        /// </summary>
        void PointAtPhone(bool on);

        /// <summary>Asks the playthrough to wipe the save and start the game again.</summary>
        void StartOver();
    }
}
