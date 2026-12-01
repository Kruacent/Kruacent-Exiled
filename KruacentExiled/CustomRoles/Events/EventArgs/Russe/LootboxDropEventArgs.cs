using Exiled.API.Features;
using Exiled.Events.EventArgs.Interfaces;
using UnityEngine;

namespace KruacentExiled.CustomRoles.Events.EventArgs.Russe
{
    public class LootboxDropEventArgs : IExiledEvent, IPlayerEvent
    {

        /// <summary>
        /// The russe
        /// </summary>
        public Player Player { get; }

        /// <summary>
        /// The serial of the item dropped
        /// </summary>
        public ushort Serial { get; }

        /// <summary>
        /// The position of the lootbox
        /// </summary>
        public Vector3 Position { get; }

        public LootboxDropEventArgs(Player player, ushort serial, Vector3 position)
        {
            Player = player;
            Serial = serial;
            Position = position;
        }
    }
}
