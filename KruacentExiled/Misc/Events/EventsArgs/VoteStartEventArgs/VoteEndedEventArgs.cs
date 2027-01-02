using System;
using System.Collections.Generic;
using Exiled.API.Features;

namespace KruacentExiled.Misc.Events.EventsArgs.VoteStartEventArgs
{
    public class VoteEndedEventArgs : EventArgs
    {
        public IReadOnlyList<Player> Voters { get; }

        public bool MinimumReached { get; }

        public VoteEndedEventArgs(IReadOnlyList<Player> voters, bool minimumReached)
        {
            Voters = voters;
            MinimumReached = minimumReached;
        }
    }
}
