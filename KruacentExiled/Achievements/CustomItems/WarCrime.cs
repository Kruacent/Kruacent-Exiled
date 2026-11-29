using Exiled.API.Features;
using KE.Utils.API.Interfaces;
using KruacentExiled.CustomItems.Events.CustomItem.EventArgs;
using KruacentExiled.CustomItems.Items;
using MEC;
using ServerAchievementFramework.API.Feature;
using System.Collections.Generic;
using UnityEngine.Pool;

namespace KruacentExiled.Achievements.CustomItems
{
    public class WarCrime : Achievement, IUsingEvents
    {
        public override string Name => "That's a warcrime";
        public override string Description => "Revive a SCP-049-2 instance with a Defribrillator and kill it right after";
        public override bool IsHidden => false;

        public const float Time = 5;

        private Dictionary<int, int> playerRevivedZombie;
        public void SubscribeEvents()
        {
            playerRevivedZombie = DictionaryPool<int, int>.Get();
            Defibrillator.RevivedByDefibrillator += OnRevivedByDefibrillator;
            LabApi.Events.Handlers.PlayerEvents.Death += OnDeath;
        }
        public void UnsubscribeEvents()
        {
            Defibrillator.RevivedByDefibrillator -= OnRevivedByDefibrillator;
            LabApi.Events.Handlers.PlayerEvents.Death -= OnDeath;
            DictionaryPool<int, int>.Release(playerRevivedZombie);
        }

        private void OnDeath(LabApi.Events.Arguments.PlayerEvents.PlayerDeathEventArgs ev)
        {
            

            if (ev.Attacker == null) return;
            if (ev.Player == null) return;
            Player player = ev.Attacker;
            if (playerRevivedZombie.TryGetValue(player.Id,out int zombie) && zombie == ev.Player.PlayerId) 
            {
                GiveAchievement(player);
            }
        }
        private void OnRevivedByDefibrillator(RevivedByDefibrillatorArgs ev)
        {
            if (ev.Player.Role != PlayerRoles.RoleTypeId.Scp0492) return;
            int zombie = ev.Player.PlayerId;
            int player = ev.Target.PlayerId;

            playerRevivedZombie[player] = zombie;

            Timing.CallDelayed(Time, () =>
            {
                playerRevivedZombie.Remove(player);
            });
            
        }

        
    }
}
