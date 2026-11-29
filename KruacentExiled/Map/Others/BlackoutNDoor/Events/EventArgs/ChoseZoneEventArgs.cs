using Exiled.API.Enums;
using Exiled.Events.EventArgs.Interfaces;

namespace KruacentExiled.Map.Others.BlackoutNDoor.Events.EventArgs
{
    public class ChoseZoneEventArgs : IExiledEvent, IDeniableEvent
    {
        public ZoneType Zone { get; set; }
        public bool IsAllowed { get; set; }

        public ChoseZoneEventArgs(ZoneType zone,bool isAllowed)
        {
            Zone = zone;
            IsAllowed = isAllowed;
        }

    }
}
