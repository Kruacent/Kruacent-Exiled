using Exiled.API.Features;
using Exiled.Events.EventArgs.Interfaces;

namespace KruacentExiled.CustomItems.Events.CustomItem.EventArgs.TrueDivinePills
{
    public class ChangedTeleportModeEventArgs : IExiledEvent, IPlayerEvent
    {
        /// <summary>
        /// Player who used the TrueDivinePills.
        /// </summary>
        public Player Player { get; }

        /// <summary>
        /// true if the spectators will spawn at the consumer position, false otherwise
        /// </summary>
        public bool NewMode { get; }

        /// <summary>
        /// Serial of the item used.
        /// </summary>
        public ushort Serial { get; }

        public ChangedTeleportModeEventArgs(Player player, bool newMode, ushort serial)
        {
            Player = player;
            NewMode = newMode;
            Serial = serial;
        }
    }
}
