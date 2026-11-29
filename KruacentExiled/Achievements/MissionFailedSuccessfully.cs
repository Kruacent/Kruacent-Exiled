using Exiled.API.Features;
using KE.Utils.API.Interfaces;
using KruacentExiled.CustomRoles.CustomSCPTeam;
using ServerAchievementFramework.API.Feature;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.Pool;

namespace KruacentExiled.Achievements
{
    public class MissionFailedSuccessfully : Achievement, IUsingEvents
    {
        public override string Name => "Mission Failed Successfully";
        public override string Description => "As a human, kill every other human";
        public override bool IsHidden => true;


        private Dictionary<Player, Player> victimskiller; 
        public void SubscribeEvents()
        {
            victimskiller = DictionaryPool<Player, Player>.Get();
            LabApi.Events.Handlers.PlayerEvents.Death += OnDeath;
            LabApi.Events.Handlers.PlayerEvents.ChangedRole += OnChangedRole;
        }

        

        public void UnsubscribeEvents()
        {
            LabApi.Events.Handlers.PlayerEvents.Death -= OnDeath;
            LabApi.Events.Handlers.PlayerEvents.ChangedRole -= OnChangedRole;
            DictionaryPool<Player, Player>.Release(victimskiller);
        }
        private void OnChangedRole(LabApi.Events.Arguments.PlayerEvents.PlayerChangedRoleEventArgs ev)
        {
            if(ev.OldRole == PlayerRoles.RoleTypeId.Spectator && ev.NewRole.RoleTypeId != PlayerRoles.RoleTypeId.Spectator)
            {
                victimskiller[ev.Player] = null;
            }
        }
        private void OnDeath(LabApi.Events.Arguments.PlayerEvents.PlayerDeathEventArgs ev)
        {
            if (SCPTeam.IsSCP(ev.Player.ReferenceHub)) return;
            if (ev.Attacker == null) return;

            victimskiller[ev.Player] = ev.Attacker;


            int playerCount = Player.Enumerable.Count(p => p.Role.Type != PlayerRoles.RoleTypeId.Overwatch && p.Role.Type != PlayerRoles.RoleTypeId.Filmmaker);

            if (victimskiller.Count != (playerCount - SCPTeam.SCPs.Count) - 1) return;

            foreach(Player player in Player.Enumerable)
            {
                if (SCPTeam.IsSCP(player.ReferenceHub)) continue;
                if (player == ev.Attacker) continue;

                if (victimskiller.TryGetValue(player,out Player killer))
                {
                    if (killer == null || killer != ev.Attacker)
                    {
                        return;
                    }
                }
            }


            GiveAchievement(ev.Attacker);


        }

        




    }
}
