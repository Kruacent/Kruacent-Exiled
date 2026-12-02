using Exiled.API.Features;
using KruacentExiled.CustomRoles.CustomSCPTeam;
using PlayerRoles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KruacentExiled.Misc.Features.LastHuman
{
    public class LastHuman
    {
        /// <summary>
        /// Return the last alive human player
        /// </summary>
        /// <param name="lastHuman"></param> Null if more than 1 human is alive, contains the last player otherwise.
        /// <returns></returns> True if one human is remaining, false oterherwise
        public static bool TryGet(out Player lastHuman)
        {
            lastHuman = null;
            int numberHuman = 0;
            int numberSCP = 0;

            foreach (ReferenceHub allHub in ReferenceHub.AllHubs)
            {
                // scp first then continue to not double count SCP035 who is Tutorial
                if (SCPTeam.IsSCP(allHub))
                {
                    numberSCP++;
                    continue;
                }

                if (allHub.IsHuman())
                {
                    numberHuman++;
                    lastHuman = Player.Get(allHub);
                }
            }

            if (numberHuman == 1)
            {
                return numberSCP > 0;
            }

            lastHuman = null;
            return false;
        }
    }
}
