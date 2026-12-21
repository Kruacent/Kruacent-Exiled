using Exiled.API.Features;
using Exiled.Events.EventArgs.Interfaces;
using KruacentExiled.CustomRoles.API.Features;
using KruacentExiled.CustomRoles.Events.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KruacentExiled.CustomRoles.Events.EventArgs
{
    /// <summary>
    /// Call after a <see cref="Exiled.API.Features.Player"/> lost its <see cref="API.Features.KECustomRole"/>
    /// </summary>
    public class RemovedCustomRoleEventArgs : IExiledEvent, IPlayerEvent, IKECustomRole
    {
        /// <summary>
        /// The player losing its <see cref="API.Features.KECustomRole"/>
        /// </summary>
        public Player Player { get; }

        /// <summary>
        /// The old <see cref="API.Features.KECustomRole"/>
        /// </summary>
        public KECustomRole KECustomRole { get; }

        public RemovedCustomRoleEventArgs(Player player,KECustomRole kECustomRole)
        {
            Player = player;
            KECustomRole = kECustomRole;

        }



    }
}
