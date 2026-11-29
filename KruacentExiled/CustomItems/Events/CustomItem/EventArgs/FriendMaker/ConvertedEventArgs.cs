using Exiled.API.Features;
using Exiled.Events.EventArgs.Interfaces;
using PlayerRoles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KruacentExiled.CustomItems.Events.CustomItem.EventArgs.FriendMaker
{
    public class ConvertedEventArgs : IExiledEvent, IPlayerEvent
    {

        /// <summary>
        /// The player converting
        /// </summary>
        public Player Player { get; }

        /// <summary>
        /// The player getting convert
        /// </summary>
        public Player Target { get; }

        /// <summary>
        /// The old role of the <see cref="Target"/>
        /// </summary>
        public RoleTypeId OldRole { get; }


        public ConvertedEventArgs(Player player, Player target, RoleTypeId oldRole)
        {
            Player = player;
            Target = target;
            OldRole = oldRole;
        }
    }
}
