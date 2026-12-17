using Exiled.API.Enums;
using Exiled.API.Features.Spawn;
using Exiled.Events.EventArgs.Player;
using KruacentExiled.CustomItems.API.Core.Upgrade;
using KruacentExiled.CustomItems.API.Enum;
using KruacentExiled.CustomItems.API.Features;
using KruacentExiled.CustomItems.API.Interface;
using KruacentExiled.CustomItems.Items.ItemEffects;
using Exiled.API.Features;
using System.Collections.Generic;
using Scp914;
using InventorySystem.Items;

namespace KruacentExiled.CustomItems.Items
{
    public class DivinePills : KECustomItem, ILumosItem, ISwitchableEffect, IUpgradableCustomItem, IRevivingCustomItem
    {
        public const string NoSpec = "DivinePillsNoSpect";
        protected override Dictionary<string, Dictionary<string, string>> SetTranslation()
        {
            return new Dictionary<string, Dictionary<string, string>>()
            {
                ["en"] = new Dictionary<string, string>()
                {
                    [TranslationKeyName] = "Divine Pills",
                    [TranslationKeyDesc] = "25% chance you die\n 75% you respawn someone\n",
                    [NoSpec] = "No spectators to respawn",
                },
                ["fr"] = new Dictionary<string, string>()
                {
                    [TranslationKeyName] = "Divine Pills",
                    [TranslationKeyDesc] = "25% de chance de mourrir\n 75% de ramener quelqu'un à la vie",
                    [NoSpec] = "Pas de spectateur",
                },
            };
        }
        public override ItemType ItemType => ItemType.Painkillers;

        /// <inheritdoc/>
        public override string Name { get; set; } = "Divine Pills";

        /// <inheritdoc/>
        public override float Weight { get; set; } = 0.65f;
        public UnityEngine.Color Color { get; set; } = UnityEngine.Color.yellow;
        public override ItemRank Rank { get; } = ItemRank.Epic;
        public IReadOnlyDictionary<Scp914KnobSetting, UpgradeProperties> Upgrade { get; private set; } = new Dictionary<Scp914KnobSetting, UpgradeProperties>()
        {
            { Scp914KnobSetting.VeryFine,new UpgradeProperties(10, "TrueDivinePills", 25)}
        };

        /// <inheritdoc/>
        public override SpawnProperties SpawnProperties { get; set; } = new KESpawnProperties()
        {
            RoomSpawnPoints = new List<RoomSpawnPoint>
            {
                new RoomSpawnPoint()
                {
                    Chance = 80,
                    Room = RoomType.LczGlassBox,
                },
            },

        };


        protected override List<LockerSpawnPoint> LockerSpawnPoint => new List<LockerSpawnPoint>()
        {
            new LockerSpawnPoint()
            {
                Chance = 75,
                UseChamber = true,
                Type = LockerType.Misc,
                Zone = ZoneType.Entrance,
            },
            new LockerSpawnPoint()
            {
                Chance = 25,
                UseChamber = true,
                Type = LockerType.Medkit,
                Zone = ZoneType.LightContainment,
            },
        };

        public CustomItemEffect Effect { get; set; }
        public DivinePills()
        {
            Effect = new DivinePillsEffect();
        }

        /// <inheritdoc/>
        protected override void SubscribeEvents()
        {
            Exiled.Events.Handlers.Player.UsedItem += OnUsedItem;
            base.SubscribeEvents();
        }

        /// <inheritdoc/>
        protected override void UnsubscribeEvents()
        {
            Exiled.Events.Handlers.Player.UsedItem -= OnUsedItem;
            base.UnsubscribeEvents();
        }

        private void OnUsedItem(UsedItemEventArgs ev)
        {
            if (!Check(ev.Item)) return;
            Effect.Effect(ev);
        }
    }
}