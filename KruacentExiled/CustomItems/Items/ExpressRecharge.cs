using Exiled.API.Enums;
using Exiled.API.Features;
using Exiled.API.Features.Items;
using Exiled.API.Features.Spawn;
using Exiled.Events.EventArgs.Player;
using InventorySystem.Items;
using InventorySystem.Items.Usables;
using KE.Utils.API.Features;
using KruacentExiled.CustomItems.API.Enum;
using KruacentExiled.CustomItems.API.Features;
using KruacentExiled.CustomItems.API.Interface;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace KruacentExiled.CustomItems.Items
{

    public class ExpressRecharge : KECustomItem, ILumosItem
    {

        protected override Dictionary<string, Dictionary<string, string>> SetTranslation()
        {
            return new Dictionary<string, Dictionary<string, string>>()
            {
                ["en"] = new Dictionary<string, string>()
                {
                    [TranslationKeyName] = "Express recharge",
                    [TranslationKeyDesc] = "Use it to reset your items cooldowns (SCP-1576 and SCP-268)",
                },
                ["fr"] = new Dictionary<string, string>()
                {
                    [TranslationKeyName] = "Recharge express",
                    [TranslationKeyDesc] = "Utilise le pour enlever le cooldown de tes items (SCP-1576 et SCP-268)",
                },
            };
        }
        
        public override ItemType ItemType => ItemType.Adrenaline;
        public override string Name { get; set; } = "ExpressRecharge";
        public override float Weight { get; set; } = 1f;
        public override ItemRank Rank { get; } = ItemRank.Good;

        public Color Color { get; set; } = Color.magenta;

        public override SpawnProperties SpawnProperties { get; set; } = new KESpawnProperties()
        {
            RoomSpawnPoints = new List<RoomSpawnPoint>
            {
                new RoomSpawnPoint()
                {
                    Chance = 50,
                    Room = RoomType.HczNuke,
                },

                new RoomSpawnPoint()
                {
                    Chance = 50,
                    Room = RoomType.LczToilets,
                },
            },
        };

        protected override void SubscribeEvents()
        {
            Exiled.Events.Handlers.Player.UsingItem += OnUsingItem;
            base.SubscribeEvents();
        }

        protected override void UnsubscribeEvents()
        {
            Exiled.Events.Handlers.Player.UsingItem -= OnUsingItem;
            base.UnsubscribeEvents();
        }

        private void OnUsingItem(UsingItemEventArgs ev)
        {
            if (!Check(ev.Item)) return;

            ResetItemCooldown(ev.Player);
        }

        public void ResetItemCooldown(Player player)
        {
            KELog.Debug($"Cooldown for player {player.Nickname}");
            PlayerHandler playerHandler = UsableItemsController.GetHandler(player.ReferenceHub);
            IEnumerable<Item> scpItemWithCooldown = Item.List.Where(item => item.Type == ItemType.SCP1576);

            foreach (Item item in scpItemWithCooldown)
            {
                KELog.Debug($"Serial : {item.Serial} - Cooldown : {UsableItemsController.GetCooldown(item.Serial, item.Base, playerHandler)}");
                UsableItemsController.GlobalItemCooldowns[item.Serial] = 0f;
            }

            playerHandler.ResetAll();
        }
    }
}
