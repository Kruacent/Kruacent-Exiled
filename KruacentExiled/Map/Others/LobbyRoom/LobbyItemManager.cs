using Exiled.API.Extensions;
using System.Collections.Generic;

namespace KruacentExiled.Map.Others.LobbyRoom
{
    internal static class LobbyItemManager
    {
        private static List<ItemType> GunPool = new List<ItemType>()
        {
            ItemType.GunAK,
            ItemType.GunCom45,
            ItemType.GunE11SR,
            ItemType.GunFRMG0,
            ItemType.GunLogicer,
            ItemType.GunRevolver,
            ItemType.GunShotgun
        };

        private static List<ItemType> ScpItem = new List<ItemType>()
        {
            ItemType.SCP207,
            ItemType.AntiSCP207,
            ItemType.SCP1509,
        };

        public static IReadOnlyDictionary<string, float> _counterPool = new Dictionary<string, float>()
        {
            { $"{ItemType.Ammo9x19}", 0 },
            { $"{ItemType.Ammo556x45}", 0 },
            { $"{ItemType.Ammo762x39}", 0 },
            { $"{ItemType.Ammo44cal}", 0 },
            { $"{ItemType.Ammo12gauge}", 0 },

            { $"{ItemType.ArmorLight}", 0.2f },
            { $"{ItemType.ArmorCombat}", 0.2f },
            { $"{ItemType.ArmorHeavy}", 0.2f },

            { $"{ItemType.ParticleDisruptor}", 0 },
            { "DeployableWall", 0 },
            { "FlowerStick", 0 },
            { "CocktailMolotov", 0 },
            { "TranquilizerGun", 0 },

            { $"{ItemType.GrenadeFlash}", 0.2f },
            { $"{ItemType.GrenadeHE}", 0.2f },
            { $"SainteGrenada", 0.2f },
        };

        public static ItemType[] GetRandomPlayerInventory()
        {
            ItemType[] inventory = new ItemType[2];
            inventory[0] = GunPool.GetRandomValue();
            inventory[1] = ScpItem.GetRandomValue();

            return inventory;
        }
    }
}
