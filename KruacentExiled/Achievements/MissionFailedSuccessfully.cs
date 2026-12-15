using Exiled.API.Features;
using Exiled.Events.EventArgs.Player;
using KE.Utils.API.Interfaces;
using KruacentExiled.CustomRoles.CustomSCPTeam;
using ServerAchievementFramework.API.Feature;
using System.Collections.Generic;
using UnityEngine.Pool;

namespace KruacentExiled.Achievements
{
    public class MissionFailedSuccessfully : Achievement, IUsingEvents
    {
        public override string Name => "Mission Failed Successfully";
        public override string Description => "As a human, kill every other human";
        public override bool IsHidden => true;


        private Dictionary<int, string> victimskiller;
        private HashSet<int> _dyingHumans;

        public void SubscribeEvents()
        {
            victimskiller = DictionaryPool<int, string>.Get();
            _dyingHumans = HashSetPool<int>.Get();

            Exiled.Events.Handlers.Server.WaitingForPlayers += OnWaitingForPlayers;
            Exiled.Events.Handlers.Player.Dying += OnDying;
            Exiled.Events.Handlers.Player.Died += OnDied;
        }

        public void UnsubscribeEvents()
        {
            Exiled.Events.Handlers.Server.WaitingForPlayers -= OnWaitingForPlayers;
            Exiled.Events.Handlers.Player.Dying -= OnDying;
            Exiled.Events.Handlers.Player.Died -= OnDied;

            DictionaryPool<int, string>.Release(victimskiller);
            HashSetPool<int>.Release(_dyingHumans);
        }

        private void OnWaitingForPlayers()
        {
            _dyingHumans.Clear();
            victimskiller.Clear();
        }

        private void OnDying(DyingEventArgs ev)
        {
            if (!ev.IsAllowed) return;
            if (IsAliveHuman(ev.Player))
            {
                _dyingHumans.Add(ev.Player.Id);
            }
            else
            {
                _dyingHumans.Remove(ev.Player.Id);

            }
        }
        
        private static bool IsAliveHuman(Player p)
        {
            bool flag = false;
            if (p.IsAlive && p.IsHuman && !p.IsNPC && !SCPTeam.IsSCP(p.ReferenceHub))
            {
                flag = true;
            }

            return flag;
        }


        private void OnDied(DiedEventArgs ev)
        {
            if (!_dyingHumans.Remove(ev.Player.Id)) return;

            Player killer = ev.Attacker;
            if (killer != null && killer != ev.Player)
            {
                victimskiller[ev.Player.Id] = killer.UserId;
            } else
            {
                victimskiller[ev.Player.Id] = "";
            }

            if (SCPTeam.IsSCP(killer.ReferenceHub) || HasUnlockedIt(killer)) return;

            if (HasKillEveryPlayer(killer))
            {
                GiveAchievement(killer);
            }
        }

        private bool HasKillEveryPlayer(Player killer)
        {
            int killCount = 0;
            foreach(Player p in Player.Enumerable)
            {
                if (p == killer || p.Role.Type == PlayerRoles.RoleTypeId.Overwatch) continue;

                if (p.IsAlive)
                {
                    if (IsAliveHuman(p)) return false;
                    continue;
                }

                if (victimskiller.TryGetValue(p.Id, out string lastKiller))
                {
                    if (lastKiller != killer.UserId) return false;
                    killCount++;
                }
            }

            Log.Debug($"killnumer {killCount}");
            return true;
        }
    }
}
