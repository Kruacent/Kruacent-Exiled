using Exiled.API.Enums;
using Exiled.API.Features;
using Exiled.API.Features.Attributes;
using Exiled.API.Features.Pickups;
using Exiled.CustomRoles.API.Features;
using Exiled.Events.EventArgs.Player;
using InventorySystem.Items;
using KruacentExiled.CustomRoles.API.Features;
using KruacentExiled.CustomRoles.API.Interfaces;
using MEC;
using PlayerRoles;
using System.Collections.Generic;
using UnityEngine;
using Utils.NonAllocLINQ;

namespace KruacentExiled.CustomRoles.CR.Human
{
    public class Asthmatique : GlobalCustomRole, IColor, IHealable, IEffectImmunity
    {
        public override SideEnum Side { get; set; } = SideEnum.Human;
        protected override Dictionary<string, Dictionary<string, string>> SetTranslation()
        {
            return new Dictionary<string, Dictionary<string, string>>()
            {
                ["en"] = new Dictionary<string, string>()
                {
                    [TranslationKeyName] = "Asthmatic",
                    [TranslationKeyDesc] = "Stamina halfed\nbut better accuracy",
                },
                ["fr"] = new Dictionary<string, string>()
                {
                    [TranslationKeyName] = "Asthmatique",
                    [TranslationKeyDesc] = "T'as stamina est réduit de moitié\nMais tu vises mieux",
                },
                ["legacy"] = new Dictionary<string, string>()
                {
                    [TranslationKeyName] = "Asthmatique",
                    [TranslationKeyDesc] = "T'as stamina est réduit de moitié\nMais tu vises mieux",
                }
            };
        }
        public override bool KeepRoleOnDeath { get; set; } = false;
        public override bool KeepRoleOnChangingRole { get; set; } = false;
        public override float SpawnChance { get; set; } = 100;
        public Color32 Color => new Color32(191, 255, 0, 0);
        public HashSet<ItemType> HealItem => new HashSet<ItemType>() { ItemType.SCP500 };

        public HashSet<EffectType> ImmuneEffects => new HashSet<EffectType>() {EffectType.Poisoned};




        protected override void RoleAdded(Player player)
        {


            Timing.CallDelayed(TimeAttributingInventory, () =>
            {
                if (player.IsInventoryFull)
                {
                    Pickup.CreateAndSpawn(ItemType.Adrenaline, player.Position);
                }
                else
                {
                    player.AddItem(ItemType.Adrenaline);
                }

            });



            player.EnableEffect(EffectType.Scp1853, -1, true);
            player.EnableEffect(EffectType.Exhausted, -1, true);
        }

        protected override void RoleRemoved(Player player)
        {
            player.DisableEffect(EffectType.Scp1853);
            player.DisableEffect(EffectType.Exhausted);
        }
    }
}
