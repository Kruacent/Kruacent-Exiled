using Exiled.API.Extensions;
using System.Collections.Generic;

namespace KruacentExiled.Map.Others.LobbyRoom
{
    internal static class LobbyItemManager
    {
        private static List<ItemType> GunPool = new List<ItemType>()
        {
            ItemType.GunAK,
            ItemType.GunCOM18,
            ItemType.GunCom45,
            ItemType.GunCrossvec,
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
            ItemType.SCP1509
        };

        public static List<ItemType> CounterPool = new List<ItemType>()
        {
            ItemType.Ammo9x19,
            ItemType.Ammo556x45,
            ItemType.Ammo762x39,
            ItemType.Ammo44cal,
            ItemType.Ammo12gauge,
            ItemType.ArmorLight,
            ItemType.ArmorCombat,
            ItemType.ArmorHeavy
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
