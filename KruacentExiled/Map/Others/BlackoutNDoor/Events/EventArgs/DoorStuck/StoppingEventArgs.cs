using Exiled.Events.EventArgs.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KruacentExiled.Map.Others.BlackoutNDoor.Events.EventArgs.DoorStuck
{
    public class StoppingEventArgs : IExiledEvent
    {


        /// <summary>
        /// If the door are opened after the DoorStuck
        /// </summary>
        public bool LockedOpen { get; set; }



        public StoppingEventArgs(bool lockedOpen)
        {
            LockedOpen = lockedOpen;
        }
    }
}
