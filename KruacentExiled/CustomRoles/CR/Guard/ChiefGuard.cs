using Exiled.API.Enums;
using Exiled.API.Features.Attributes;
using InventorySystem.Items;
using KruacentExiled.CustomRoles.API.Features;
using KruacentExiled.CustomRoles.API.Interfaces;
using PlayerRoles;
using System.Collections.Generic;
using UnityEngine;

namespace KruacentExiled.CustomRoles.CR.Guard
{
    public class ChiefGuard : KECustomRole, IColor
    {
        protected override Dictionary<string, Dictionary<string, string>> SetTranslation()
        {
            return new Dictionary<string, Dictionary<string, string>>()
            {
                ["en"] = new Dictionary<string, string>()
                {
                    [TranslationKeyName] = "Chief Guard",
                    [TranslationKeyDesc] = "you got a private card and a crossvec",
                },
                ["fr"] = new Dictionary<string, string>()
                {
                    [TranslationKeyName] = "Chef des gardes",
                    [TranslationKeyDesc] = "T'as une carte de private \net un crossvec",
                }
                ,["legacy"] = new Dictionary<string, string>()
                {
                    [TranslationKeyName] = "Chef des gardes",
                    [TranslationKeyDesc] = "T'as une carte de private \net un crossvec",
                }
            };
        }
        public override int MaxHealth { get; set; } = 100;
        public override RoleTypeId Role { get; set; } = RoleTypeId.FacilityGuard;
        public override bool KeepRoleOnDeath { get; set; } = false;
        public override bool KeepRoleOnChangingRole { get; set; } = false;

        public override float SpawnChance { get; set; } = 100;

        public override List<string> Inventory { get; set; } = new List<string>()
       {
          $"{ItemType.Radio}",
          $"{ItemType.ArmorLight}",
          $"{ItemType.GunCrossvec}",
          $"{ItemType.Medkit}",
          $"{ItemType.Flashlight}",
          $"{ItemType.KeycardMTFPrivate}"
        };

        public override Dictionary<AmmoType, ushort> Ammo { get; set; } = new Dictionary<AmmoType, ushort>()
       {
          { AmmoType.Nato9, 70},
          { AmmoType.Nato556, 40}
       };

        public Color32 Color => new Color32(112, 195, 255, 0);
    }
}
