using Exiled.API.Features.Pickups;
using Exiled.CustomItems.API.Features;
using KE.Utils.API.Features;
using KE.Utils.API.Interfaces;
using KruacentExiled.CustomItems.Events.CustomItem.EventArgs.TrueDivinePills;
using KruacentExiled.CustomItems.Items;
using KruacentExiled.CustomRoles.CR.ChaosInsurgency;
using KruacentExiled.CustomRoles.Events.EventArgs.Russe;
using System.Collections.Generic;

namespace KruacentExiled.Achievements.CustomRoles
{
    internal class TheLastHope : CustomRoleAchievement<Russe>, IUsingEvents
    {
        public override string Name => "The Last Hope";
        public override bool IsHidden => false;
        public override string Description => "While being the Russe drop a TrueDivinePills with your lootbox and use it while being the last human.";

        private readonly Dictionary<int, HashSet<ushort>> _tdpSpawned = new Dictionary<int, HashSet<ushort>>();

        public void SubscribeEvents()
        {
            Exiled.Events.Handlers.Server.WaitingForPlayers += OnWaitingForPlayers;
            Russe.LootboxDropped += OnLootboxDropped;
            TrueDivinePills.Used += OnUsed;
        }

        public void UnsubscribeEvents()
        {
            Exiled.Events.Handlers.Server.WaitingForPlayers -= OnWaitingForPlayers;
            Russe.LootboxDropped -= OnLootboxDropped;
            TrueDivinePills.Used -= OnUsed;
        }
        
        private void OnWaitingForPlayers() {
            _tdpSpawned.Clear();
        }

        private void OnLootboxDropped(LootboxDropEventArgs ev)
        {
            Pickup pickup = Pickup.Get(ev.Serial);

            if (!CustomItem.TryGet(pickup, out CustomItem ci)) return;
            if (!(ci is TrueDivinePills)) return;

            if (!_tdpSpawned.TryGetValue(ev.Player.Id, out HashSet<ushort> serials))
            {
                serials = new HashSet<ushort>();
                _tdpSpawned[ev.Player.Id] = serials;
            }
            serials.Add(ev.Serial);
            KELog.Debug($"new TrueDivinePills is dropped with {ev.Serial}");
        }

        private void OnUsed(UsedEventArgs ev)
        {
            if (HasUnlockedIt(ev.Player)) return;
            if (!ev.WasLastHuman) return;
            if (!_tdpSpawned.TryGetValue(ev.Player.Id, out HashSet<ushort> serials)) return;
            if (!serials.Remove(ev.Serial)) return;

            GiveAchievement(ev.Player);
        }
    }
}
