using System.Collections.Generic;
using System.Linq;

namespace Starflare.PullTabs
{
    /// <summary>The tickets one purchase put in your hand, all settled, and whether a new box was opened for them.</summary>
    public sealed class PullTabSale
    {
        readonly PullTabTicket[] _tickets;

        public PullTabSale(IEnumerable<PullTabTicket> tickets, int boxesOpened, int fromThisBox)
        {
            _tickets = tickets.ToArray();
            BoxesOpened = boxesOpened;
            FromThisBox = fromThisBox;
        }

        public IReadOnlyList<PullTabTicket> Tickets => _tickets;

        /// <summary>The box sold out during the sale and Kasia opened the next one (rarely more than one).</summary>
        public int BoxesOpened { get; }

        /// <summary>
        /// How many of the tickets, the last ones, came out of the box now in play: all of them
        /// unless it was opened during the sale. The prize card waits for their tabs before it
        /// crosses their prizes off.
        /// </summary>
        public int FromThisBox { get; }

        public int Cost => _tickets.Sum(t => t.Game.Price);
        public int Won => _tickets.Sum(t => t.Prize);
        public int Net => Won - Cost;
    }
}
