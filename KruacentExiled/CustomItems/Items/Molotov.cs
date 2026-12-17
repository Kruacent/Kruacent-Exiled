using Exiled.API.Enums;
using Exiled.API.Features.Spawn;
using Exiled.Events.EventArgs.Map;
using Exiled.Events.EventArgs.Player;
using InventorySystem.Items;
using KruacentExiled.CustomItems.API.Core.Models;
using KruacentExiled.CustomItems.API.Core.Upgrade;
using KruacentExiled.CustomItems.API.Enum;
using KruacentExiled.CustomItems.API.Features;
using KruacentExiled.CustomItems.API.Interface;
using KruacentExiled.CustomItems.Items.ItemEffects;
using KruacentExiled.CustomItems.Items.PickupModels;
using Scp914;
using System.Collections.Generic;
using UnityEngine;

namespace KruacentExiled.CustomItems.Items
{
    public class Molotov : KECustomGrenade, ISwitchableEffect, ICustomPickupModel, IUpgradableCustomItem,IViolentItem
    {
        protected override Dictionary<string, Dictionary<string, string>> SetTranslation()
        {
            return new Dictionary<string, Dictionary<string, string>>()
            {
                ["en"] = new Dictionary<string, string>()
                {
                    [TranslationKeyName] = "Molotov Cocktail",
                    [TranslationKeyDesc] = "ARSON",
                },
                ["fr"] = new Dictionary<string, string>()
                {
                    [TranslationKeyName] = "Cocktail Molotov",
                    [TranslationKeyDesc] = "La meilleure arme contre un blindé",
                },
            };
        }
        public override ItemType ItemType => ItemType.GrenadeFlash;
        public override string Name { get; set; } = "CocktailMolotov";
        public override float Weight { get; set; } = 0.65f;
        public override float FuseTime => 5f;
        public override bool ExplodeOnCollision => true;
        public override ItemRank Rank { get; } = ItemRank.Basic;
        public Color Color { get; set; } = Color.yellow;
        public CustomItemEffect Effect { get; set; }
        public PickupModel PickupModel { get; }

        public IReadOnlyDictionary<Scp914KnobSetting, UpgradeProperties> Upgrade => new Dictionary<Scp914KnobSetting, UpgradeProperties>()
        {
            [Scp914KnobSetting.OneToOne] = new UpgradeProperties(100, "HealZone")
        };
        public override SpawnProperties SpawnProperties { get; set; } = new KESpawnProperties()
        {
            Limit = 2,
            LockerSpawnPoints = new List<LockerSpawnPoint>
            { 
                new LockerSpawnPoint() { Chance = 75, UseChamber = true, Type = LockerType.Misc, Zone = ZoneType.Entrance, },
                new LockerSpawnPoint() { Chance = 50, UseChamber = true, Type = LockerType.Misc, Zone = ZoneType.LightContainment, },
                new LockerSpawnPoint() { Chance = 50, UseChamber = true, Type = LockerType.Misc, Zone = ZoneType.HeavyContainment, },
            },

            RoomSpawnPoints = new List<RoomSpawnPoint>
            {
                new RoomSpawnPoint() { Chance = 75, Room = RoomType.LczGlassBox, },
                new RoomSpawnPoint() { Chance = 80, Room = RoomType.HczArmory, },
                new RoomSpawnPoint() { Chance = 80, Room = RoomType.Hcz049, },
            },
        };

        public bool IsViolent => true;

        public Molotov()
        {
            Effect = new MolotovEffect();
            PickupModel = new MolotovPModel(this);
        }

        protected override void SubscribeEvents()
        {
            PickupModel.SubscribeEvents();
            Exiled.Events.Handlers.Player.ReceivingEffect += ReceivedEffect;
            Exiled.Events.Handlers.Player.PickingUpItem += PickingItem;
            base.SubscribeEvents();
        }

        protected override void UnsubscribeEvents()
        {
            PickupModel.UnsubscribeEvents();
            Exiled.Events.Handlers.Player.ReceivingEffect -= ReceivedEffect;
            Exiled.Events.Handlers.Player.PickingUpItem -= PickingItem;
            base.UnsubscribeEvents();
        }

        private void ReceivedEffect(ReceivingEffectEventArgs ev)
        {
            if (Effect is MolotovEffect molotovEffect)
            {
                molotovEffect.OnReceivingEffect(ev);
            }
        }

        private void PickingItem(PickingUpItemEventArgs ev)
        {
            if (Effect is MolotovEffect molotovEffect)
            {
                molotovEffect.OnPickingUp(ev);
            }
        }

        protected override void OnExplodingGrenade(ExplodingGrenadeEventArgs ev)
        {
            Effect.Effect(ev);
            ev.TargetsToAffect.Clear();
        }
    }
}