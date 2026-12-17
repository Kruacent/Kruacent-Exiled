using Exiled.API.Extensions;
using Exiled.API.Features;
using Exiled.API.Features.Items;
using Exiled.API.Features.Pickups;
using InventorySystem.Items;
using KruacentExiled.CustomSpawnPoint;
using KruacentExiled.CustomSpawnPoint.Spawned;
using GlobalEventFramework.API.Features;
using GlobalEventFramework.API.Interfaces;
using MEC;
using System;
using System.Collections.Generic;
using KruacentExiled.Misc.Utils;
using System.Linq;
using UnityEngine;
using KruacentExiled.CustomItems.API.Features;
using KruacentExiled.CustomItems.API.Enum;

namespace KruacentExiled.GlobalEvents.GE
{
    /// <summary>
    /// Randomly item will fall from the sky
    /// </summary>
    public class ItemRain : GlobalEvent, IAsyncStart
    {
        ///<inheritdoc/>
        public override string Name { get; set; } = "ItemRain";
        ///<inheritdoc/>
        public override string Description { get; } = "Il pleut des items !!";

        public override string[] AltDescription => new string[]
        {
            "Ça tombe bien, littéralement",
            "C'est noël avant l'heure !!",
        };

        ///<inheritdoc/>
        public override int DefaultWeightedChance => 1;

        public int Cooldown { get; } = 90;
        public int NbItemSpawned { get; } = 50;
        private readonly int _chanceToBeCustomItem = 25;

        private readonly ItemRank[] _authorizedRank = { ItemRank.Basic, ItemRank.Good, ItemRank.Epic };

        public IEnumerator<float> Start()
        {
            while (!Round.IsEnded)
            {
                Log.Debug("waiting");
                Array values = Enum.GetValues(typeof(ItemType));
                yield return Timing.WaitForSeconds(Cooldown);

                List<Room> rooms = Room.List.Where(r => RoomCustomPointHandler.HasASpawnedPoint(r, RoomCustomPointType.Teleport)).ToList();

                if (rooms.Count == 0)
                {
                    continue;
                }

                for (int i = 0; i < NbItemSpawned; i++)
                {
                    Room randomRoom = rooms.GetRandomValue();
                    RoomSpawnedCustomPoint point = RoomCustomPointHandler.GetRandomPoint(RoomCustomPointType.Teleport, randomRoom);

                    if (UnityEngine.Random.Range(0, 100) < _chanceToBeCustomItem && KECustomItemPicker.TryGetRandom(_authorizedRank, out KECustomItem item))
                    {
                        item.Spawn(point.Position);
                    }
                    else
                    {
                        ItemType itemType = BlacklistItemTypeManager.GetRandom();
                        Pickup.CreateAndSpawn(itemType, point.Position);
                    }
                    
                }
            }
        }
    }
}