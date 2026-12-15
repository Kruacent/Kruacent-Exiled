using System;
using System.Collections.Generic;
using Exiled.API.Features;

namespace KruacentExiled.Misc.Events.EventsArgs.VoteStartEventArgs
{
    public class RemoveVoteEventArgs : EventArgs
    {
        /// <summary>
        /// The player who voted
        /// </summary>
        public Player Player { get; }

        public int Placement { get; }

        public RemoveVoteEventArgs(Player player, int placement)
        {
            Player = player;
            Placement = placement;
        }
    }
}