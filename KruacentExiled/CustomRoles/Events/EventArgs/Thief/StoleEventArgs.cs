using Exiled.API.Features;
using Exiled.Events.EventArgs.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KruacentExiled.CustomRoles.Events.EventArgs.Thief
{
    public class StoleEventArgs : IExiledEvent, IPlayerEvent
    {
        /// <summary>
        /// The player stealing
        /// </summary>
        public Player Player { get; }
        /// <summary>
        /// The player stolen from
        /// </summary>
        public Player Target { get; }


        public StoleEventArgs(Player player, Player target)
        {
            Player = player;
            Target = target;
        }
    }
}
