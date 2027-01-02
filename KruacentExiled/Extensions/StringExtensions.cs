using Exiled.API.Features.Pickups;
using Exiled.CustomItems.API.Features;
using System;
using System.Globalization;
using UnityEngine;

namespace KruacentExiled.Extensions
{
    public static class StringExtensions
    {

        public static Quaternion ToQuaternion(this string s)
        {
            s = s.Trim('(', ')').Replace(" ", "");
            string[] array = s.Split(',');
            float x = float.Parse(array[0], CultureInfo.InvariantCulture);
            float y = float.Parse(array[1], CultureInfo.InvariantCulture);
            float z = float.Parse(array[2], CultureInfo.InvariantCulture);
            float w = float.Parse(array[3], CultureInfo.InvariantCulture);
            return new Quaternion(x, y, z, w);
        }

        public static bool IsCustomItem(this string s)
        {
            return Enum.TryParse(s, false, out ItemType _);
        }

        public static Pickup TrySpawnItem(this string name, Vector3 position)
        {
            Pickup spawnedPickup = null;

            if (Enum.TryParse(name, true, out ItemType type))
            {
                spawnedPickup = Pickup.CreateAndSpawn(type, position);
            }
            else
            {
                CustomItem.TrySpawn(name, position, out spawnedPickup);
            }

            return spawnedPickup;
        }

    }
}
