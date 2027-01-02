using System;
using Exiled.API.Features;

namespace KruacentExiled.Misc.Events.EventsArgs.VoteStartEventArgs
{
    public class VotedEventArgs : EventArgs
    {
        /// <summary>
        /// The player who voted
        /// </summary>
        public Player Player { get; }

        /// <summary>
        /// Placement of the player in the vote queue.
        /// </summary>
        public int Placement { get; }

        public VotedEventArgs(Player player, int placement)
        {
            Player = player;
            Placement = placement;
        }
    }
}