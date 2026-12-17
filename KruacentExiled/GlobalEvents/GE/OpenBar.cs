using Exiled.API.Enums;
using Exiled.API.Features.Doors;
using Exiled.API.Interfaces;
using KE.Utils.API.Features;
using GlobalEventFramework.API.Features;
using GlobalEventFramework.API.Interfaces;
using System.Collections.Generic;
using System.Linq;
using KruacentExiled.Map.Others.BlackoutNDoor.Events.EventArgs.DoorStuck;
namespace KruacentExiled.GlobalEvents.GE
{
    public class OpenBar : GlobalEvent, IStart, IEvent
    {
        public override string Name { get; set; } = "OpenBar";
        public override string Description { get; } = "j'espère que vous avez pas prévu de kampé";
        public override int DefaultWeightedChance { get; } = 3;

        public int NbAdditionalDoor = 3;

        public static readonly HashSet<DoorType> DoorsToUnlock = new HashSet<DoorType>()
        {
            DoorType.GateA, DoorType.GateB,
        };

        public static readonly HashSet<DoorType> DoorsToMaybeUnlock = new HashSet<DoorType>()
        {
            DoorType.HczArmory, DoorType.HIDChamber,DoorType.Intercom,DoorType.Scp049Armory,DoorType.Scp096,DoorType.Scp106Primary,DoorType.Scp106Secondary,DoorType.Scp330,DoorType.Lcz914Up
        };

        private IEnumerable<Door> doorsLocked;

        public void Start()
        {
            List<DoorType> door = DoorsToMaybeUnlock.ToList();
            List<DoorType> result = new List<DoorType>();

            for (int i = 0; i < NbAdditionalDoor; i++)
            {
                result.Add(door.PullRandomItem());
            }
            if (result.Contains(DoorType.Lcz914Up))
            {
                result.Add(DoorType.Lcz914Down);
            }
            result.AddRange(DoorsToUnlock);

            doorsLocked = Door.List.Where(d => result.Contains(d.Type));

            UnlockAndOpen(doorsLocked);

        }

        private void UnlockAndOpen(IEnumerable<Door> doors)
        {

            foreach(Door door in doors)
            {
                if(door is CheckpointDoor && door is IDamageableDoor damage)
                {
                    damage.Break(Interactables.Interobjects.DoorUtils.DoorDamageType.ServerCommand);
                }
                else
                {
                    UnlockAndOpen(door);
                }
            }
        }


        private void UnlockAndOpen(Door door)
        {
            door.IsOpen = true;
            door.ChangeLock(DoorLockType.NoPower);
        }

        public void SubscribeEvent()
        {
            Map.Others.BlackoutNDoor.Events.Handlers.DoorStuckHandler.DoorStucking += OnDoorStucking;
        }

        public void UnsubscribeEvent()
        {
            Map.Others.BlackoutNDoor.Events.Handlers.DoorStuckHandler.DoorStucking -= OnDoorStucking;
        }


        private void OnDoorStucking(DoorStuckEventArgs ev)
        {

            int result = ev.Doors.RemoveWhere(door => doorsLocked.Contains(door));

            KELog.Debug(result);
        }
    }
}
