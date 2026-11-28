using Exiled.Events.EventArgs.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KruacentExiled.CustomRoles.Events.EventArgs.SCP049C
{
    public class LeveledUpEventArgs : IExiledEvent
    {


        public ReferenceHub Hub { get; }
        public int NewLevel { get; }

        public LeveledUpEventArgs(ReferenceHub hub, int newLevel)
        {
            Hub = hub;
            NewLevel = newLevel;
        }

    }
}
