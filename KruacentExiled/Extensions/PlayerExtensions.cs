using Exiled.API.Enums;
using Exiled.API.Features;
using Exiled.Events.Patches.Generic;
using KruacentExiled.CustomRoles.API.Features;
using KruacentExiled.CustomRoles.CustomSCPTeam;
using KruacentExiled.Misc.Features.LastHuman;
using PlayerRoles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KruacentExiled.Extensions
{
    public static class PlayerExtensions
    {
        public static void ChangeRole(this Player player, RoleTypeId newRole, SpawnReason spawnReason, RoleSpawnFlags spawnFlags)
        {
            KECustomRole oldcr = null;
            bool flag = false;
            if (KECustomRole.TryGet(player, out var roles))
            {
                oldcr = (KECustomRole)roles.FirstOrDefault();
                Log.Info("found " + oldcr.Name);
                flag = oldcr.RoleCheck(newRole);
                Log.Info("flag " + flag);

            }


            player.Role.Set(newRole, spawnReason, spawnFlags);


            if (flag)
            {
                oldcr.AddRole(player);
            }

        }

        public static bool IsLastHuman(this Player player)
        {
            bool flag = false;
            LastHuman.TryGet(out Player lastHuman);
            if(lastHuman == player)
            {
                flag = true;
            }

            return flag;
        }

        /// <summary>
        /// Get the <see cref="Player"/> that the spectator is spectating
        /// </summary>
        /// <param name="spectator"></param>
        /// <returns></returns>
        public static Player GetSpectatingPlayer(this Player spectator)
        {

            foreach (Player player in Player.Enumerable)
            {
                if (player.CurrentSpectatingPlayers.Contains(spectator))
                {
                    return player;
                }
            }

            return null;


        }
    }
}