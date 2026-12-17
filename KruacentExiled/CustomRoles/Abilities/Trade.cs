using Exiled.API.Features;
using Exiled.API.Features.Items;
using InventorySystem.Items;
using KE.Utils.API.Features;
using KE.Utils.API.GifAnimator;
using KruacentExiled.CustomItems.API.Features;
using KruacentExiled.CustomItems.Items;
using KruacentExiled.CustomRoles.API.Features;
using KruacentExiled.CustomRoles.API.Interfaces;
using System.Collections.Generic;
using UnityEngine;

namespace KruacentExiled.CustomRoles.Abilities
{
    public class Trade : KEAbilities, ICustomIcon
    {
        public override string Name { get; } = "Trade";
        public TextImage IconName => MainPlugin.Instance.icons[Name];
        public override float Cooldown { get; } = 1f;

        public static float MaxHealthPercent = .1f;

        protected override Dictionary<string, Dictionary<string, string>> SetTranslation()
        {
            return new Dictionary<string, Dictionary<string, string>>()
            {
                ["en"] = new Dictionary<string, string>()
                {
                    [TranslationKeyName] = "Trade",
                    [TranslationKeyDesc] = "Your link with casinos permit your to gain more coins in exchange of items",
                    ["TradeNoItem"] = "No item?",
                },
                ["fr"] = new Dictionary<string, string>()
                {
                    [TranslationKeyName] = "Trade",
                    [TranslationKeyDesc] = "T'es lien avec le casino t'as permis d'avoir un peu plus de pièce en échange d'un objet",
                    ["TradeNoItem"] = "Pas d'objet",
                }
            };
        }

        protected override bool AbilityUsed(Player player)
        {
            if (player.CurrentItem != null)
            {
                player.RemoveItem(player.CurrentItem);
            }
            else
            {


                ShowEffectHint(player, "no items?");
                return false;
                /*
                float newHealth = player.MaxHealth - player.MaxHealth * MaxHealthPercent;
                if (newHealth > 0)
                {
                    player.Health = Mathf.Min(player.Health, newHealth);
                }
                else
                {
                    player.Kill("The casino always win");
                    return base.AbilityUsed(player);
                }*/
            }

            if (KruacentExiled.Misc.Utils.RandomNumberGenerator.RollChance(10, player, true))
            {
                if (KECustomItem.TryGet("CompressedCoin", out KECustomItem customItem))
                {
                    customItem.Give(player);

                    return base.AbilityUsed(player);
                }
            }

            player.AddItem(ItemType.Coin);
            return base.AbilityUsed(player);
        }

    }
}
