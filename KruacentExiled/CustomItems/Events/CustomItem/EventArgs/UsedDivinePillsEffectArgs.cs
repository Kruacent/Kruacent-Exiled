using Exiled.API.Features;
using Exiled.Events.EventArgs.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KruacentExiled.CustomItems.Events.CustomItem.EventArgs
{
    public class UsedDivinePillsEffectArgs : IExiledEvent, IPlayerEvent
    {
        public Player Player { get; }

        public bool Death { get; }

        /// <summary>
        /// True if the player is thje last human, false otherwise
        /// </summary>
        public bool IsLast { get; } 

        public UsedDivinePillsEffectArgs(Player player,bool death, bool isLast)
        {
            Player = player;
            Death = death;
            IsLast = isLast;
        }
    }
}
