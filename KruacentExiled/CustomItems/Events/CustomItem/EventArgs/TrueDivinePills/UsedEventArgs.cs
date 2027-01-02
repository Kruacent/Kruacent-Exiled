using Exiled.API.Features;
using Exiled.Events.EventArgs.Interfaces;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using UnityEngine;

namespace KruacentExiled.CustomItems.Events.CustomItem.EventArgs.TrueDivinePills
{
    public class UsedEventArgs : IExiledEvent, IPlayerEvent
    {
        /// <summary>
        /// Player who used the TrueDivinePills.
        /// </summary>
        public Player Player { get; }

        /// <summary>
        /// Number of player spawned.
        /// </summary>
        public int PlayerNumber { get; }

        /// <summary>
        /// true if the players spawned at the consumer position, false otherwise.
        /// </summary>
        public bool SpawnedAtPlayer { get; }

        /// <summary>
        /// Position of the player who used the TrueDivinePills.
        /// </summary>
        public Vector3 PlayerPosition { get; }

        /// <summary>
        /// List of Player spawned.
        /// </summary>
        List<Player> SpawnedPlayer { get; }

        /// <summary>
        /// Serial of the item used.
        /// </summary>
        public ushort Serial { get; }

        /// <summary>
        /// True if the player was the last human, false otherwise
        /// </summary>
        public bool WasLastHuman { get;  }

        public UsedEventArgs(Player player, int playerNumber, bool spawnedAtPlayer, Vector3 playerPosition, List<Player> spawnedPlayer, ushort serial, bool wasLastHuman)
        {
            Player = player;
            PlayerNumber = playerNumber;
            SpawnedAtPlayer = spawnedAtPlayer;
            PlayerPosition = playerPosition;
            SpawnedPlayer = spawnedPlayer;
            Serial = serial;
            WasLastHuman = wasLastHuman;
        }
    }
}
