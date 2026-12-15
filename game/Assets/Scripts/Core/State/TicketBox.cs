using System;

namespace Starflare.State
{
    /// <summary>
    /// A sealed box of break-open tickets at a venue, as the save keeps it: which box it is and
    /// what's still in it. A deal has a fixed number of tickets and winners, drawn without
    /// replacement, so what's left is the truth about the next ticket's odds (Kasia's pull
    /// tabs). Only counts are kept: the game that sells from it knows its prize lines, in order.
    /// </summary>
    [Serializable]
    public sealed class TicketBox
    {
        /// <summary>Whose box: the venue's place id.</summary>
        public string Id = "";

        /// <summary>Which box this is at the venue: 1 for the first one opened, and so on.</summary>
        public int Number;

        public int TicketsLeft;

        /// <summary>Winners still in the box, one count per prize line, in the game's order.</summary>
        public int[] WinnersLeft = new int[0];

        public TicketBox Copy() => new TicketBox
        {
            Id = Id,
            Number = Number,
            TicketsLeft = TicketsLeft,
            WinnersLeft = (int[])(WinnersLeft ?? new int[0]).Clone(),
        };
    }
}
