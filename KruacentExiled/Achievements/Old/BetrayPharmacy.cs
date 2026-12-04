using Exiled.API.Extensions;
using Exiled.API.Features;
using Exiled.Events.EventArgs.Player;
using KE.Utils.API.Interfaces;
using PlayerRoles;
using ServerAchievementFramework.API.Feature;
using System.Collections.Generic;

namespace KruacentExiled.Achievements.Old
{
    public class BetrayPharmacy : Achievement, IUsingEvents
    {
        public override string Name => "Betray pills? More like Betray pharmacy";
        public override string Description => "Be all of the role in game (Guard,Scientist,Class-D,NTF,Chaos) in one life";
        public override bool IsHidden => false;
        private readonly string[] roles = { "Guard", "Scientist", "ClassD", "NTF", "Chaos" };
        private readonly Dictionary<string, HashSet<string>> _roles = new Dictionary<string, HashSet<string>>();
        public uint RequiredCount  => (uint)roles.Length;

        public void SubscribeEvents()
        {
            Exiled.Events.Handlers.Player.ChangingRole += OnChangingRole;
            Exiled.Events.Handlers.Server.WaitingForPlayers += OnWaitingForPlayers;
        }

        public void UnsubscribeEvents()
        {
            Exiled.Events.Handlers.Player.ChangingRole -= OnChangingRole;
            Exiled.Events.Handlers.Server.WaitingForPlayers -= OnWaitingForPlayers;
        }

        private void OnWaitingForPlayers()
        {
            _roles.Clear();
        }

        private void OnChangingRole(ChangingRoleEventArgs ev)
        {
            if (!ev.IsAllowed) return;

            Player player = ev.Player;
            if (!_roles.TryGetValue(player.UserId, out HashSet<string> roleDone))
            {
                roleDone = new HashSet<string>();
                _roles[player.UserId] = roleDone;
            }

            if (ev.NewRole == RoleTypeId.None || ev.NewRole == RoleTypeId.Spectator)
            {
                roleDone.Clear();
                return;
            }


            if (VerifyRole(roleDone, ev.NewRole))
            {
                Log.Debug($"did {_roles[player.UserId].Count} roles ");
                if (roleDone.Count == RequiredCount)
                {
                    GiveAchievement(player);
                }
            }
        }

        private bool VerifyRole(HashSet<string> roleList, RoleTypeId role)
        {
            if (role.IsNtf())
            {
                return roleList.Add(roles[3]);
            }

            if (role.IsChaos())
            { 
                return roleList.Add(roles[4]);
            }
            switch (role)
            {
                case RoleTypeId.FacilityGuard:
                    return roleList.Add(roles[0]);
                case RoleTypeId.Scientist:
                    return roleList.Add(roles[1]);
                case RoleTypeId.ClassD:
                    return roleList.Add(roles[2]);
                default:
                    break;
            }
            return false;
        }
    }
}
