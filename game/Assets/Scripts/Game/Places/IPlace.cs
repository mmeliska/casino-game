using Starflare.Phone;
using Starflare.State;

namespace Starflare.Game
{
    /// <summary>
    /// A place on Northlight's map: its pin, whether it's open to you yet, and what happens when
    /// you arrive. Each place owns its own screens and scene triggers, through the
    /// <see cref="IPlaceHost"/> it was built with (in <see cref="PlaceList"/>); the city only
    /// moves you between them.
    /// </summary>
    public interface IPlace
    {
        /// <summary>The place id, as on the docs' place pages and in <c>PlayerState.Place</c>.</summary>
        string Id { get; }

        string Name { get; }

        /// <summary>Its pin on the phone's map (from the pin table on the Northlight page).</summary>
        PhoneMap.Place Pin { get; }

        /// <summary>
        /// Whether the map shows it yet, by story (Bridgehead after the wedding). Not its hours:
        /// "open" is kept for those (time redesign, step 3).
        /// </summary>
        bool OnMap { get; }

        /// <summary>
        /// When its doors are open (<see cref="Hours"/>). Shut, you get the front and when it opens;
        /// shutting while you're in, you're put out at the next break point. A wait stops at the
        /// next opening of a place on the map.
        /// </summary>
        Schedule OpenHours { get; }

        /// <summary>You've just arrived: show the first screen.</summary>
        void Arrive();

        /// <summary>You're heading somewhere else: put away anything of your own that's up.</summary>
        void Leave();
    }
}
