using Exiled.API.Features.Items;
using KE.Utils.API.Features;
using KE.Utils.API.Interfaces;
using KruacentExiled.CustomItems.Events.CustomItem.EventArgs.TrueDivinePills;
using KruacentExiled.CustomItems.Items;
using KruacentExiled.CustomRoles.CR.ChaosInsurgency;
using KruacentExiled.CustomRoles.Events.EventArgs.Russe;
using KruacentExiled.Extensions;
using System.Collections.Generic;

namespace KruacentExiled.Achievements.CustomRoles
{
    internal class TheLastHope : CustomRoleAchievement<Russe>, IUsingEvents
    {
        public override string Name => "The Last Hope";
        public override bool IsHidden => false;
        public override string Description => "While being the Russe drop a TrueDivinePills with your lootbox and use it while being the last human.";

        private readonly Dictionary<string, HashSet<ushort>> _tdpSpawned = new Dictionary<string, HashSet<ushort>>();

        public void SubscribeEvents()
        {
            Russe.LootboxDropped += OnLootboxDropped;
            TrueDivinePills.Used += OnUsed;
        }

        public void UnsubscribeEvents()
        {
            Russe.LootboxDropped -= OnLootboxDropped;
            TrueDivinePills.Used -= OnUsed;
        }

        private void OnLootboxDropped(LootboxDropEventArgs ev)
        {
            Item item = Item.Get(ev.Serial);
            
            if (item.GetName() == "TrueDivinePills")
            {
                if (!_tdpSpawned.TryGetValue(ev.Player.UserId, out HashSet<ushort> tdpSpawned))
                {
                    tdpSpawned = new HashSet<ushort>();
                    _tdpSpawned[ev.Player.UserId] = tdpSpawned;
                }

                if (!tdpSpawned.Add(ev.Serial)) return;
                KELog.Debug($"new TrueDivinePills is dropped with {ev.Serial}");
            }
        }

        private void OnUsed(UsedEventArgs ev)
        {
            if (!_tdpSpawned[ev.Player.UserId].Contains(ev.Serial)) return;
            if (HasUnlockedIt(ev.Player)) return;
            if (ev.Player.IsLastHuman())
            {
                GiveAchievement(ev.Player);
            }
        }
    }
}