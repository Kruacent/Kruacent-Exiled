using Exiled.API.Features;
using Exiled.Events.EventArgs.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KruacentExiled.CustomRoles.Events.EventArgs.Pacifist
{
    public class SpawnedReinforcementEventArgs : IExiledEvent, IPlayerEvent
    {

        /// <summary>
        /// The pacifist
        /// </summary>
        public Player Player { get; }

        /// <summary>
        /// The player respawned by the pacifist
        /// </summary>
        public Player Respawned { get; }

        public SpawnedReinforcementEventArgs(Player player, Player respawned)
        {
            Player = player;
            Respawned = respawned;
        }
    }
}
