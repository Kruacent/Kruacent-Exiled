using Exiled.Events.EventArgs.Interfaces;
using LabApi.Events.Arguments.Interfaces;
using LabApi.Features.Wrappers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KruacentExiled.CustomItems.Events.CustomItem.EventArgs
{
    public class RevivedByDefibrillatorArgs : IExiledEvent, LabApi.Events.Arguments.Interfaces.IPlayerEvent, ITargetEvent
    {

        /// <summary>
        /// The player using the <see cref="Items.Defibrillator"/>
        /// </summary>
        public Player Target { get; }
        /// <summary>
        /// The player revived
        /// </summary>
        public Player Player { get; }


        public RevivedByDefibrillatorArgs(Player player, Player target)
        {
            Target = target;
            Player = player;
        }
    }
}
