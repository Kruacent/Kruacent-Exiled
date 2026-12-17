using Exiled.API.Enums;
using Exiled.API.Features;
using Exiled.API.Features.Doors;
using Interactables.Interobjects.DoorUtils;
using KE.Utils.API.Map;
using MEC;
using Mirror;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Object = UnityEngine.Object;

namespace KruacentExiled.Map.Heavy
{
    public static class BulkDoor049
    {
        private static DoorVariant door;

        public static Vector3 DoorPosition => door.transform.position;
        public static void Create()
        {


            Room room = Room.List.Where(r => r.Type == RoomType.Hcz049).First();


            Vector3 pos = new Vector3(-19.7f ,89f, 9f);
            Quaternion rot = Quaternion.identity;

            Vector3 worldpos = room.Position + room.Rotation*pos;



            door = SpawnBulkDoor(worldpos, room.Rotation * rot);
            if (door == null)
            {
                Log.Error("Couldn't spawn the 049 bulk door : the prefab doesn't exist");
                return;
            }


            door.OnStateChanged += Door_OnStateChanged;

            DoorVariant.OnInstanceRemoved += DoorVariant_OnInstanceRemoved;


            
            Log.Debug("spawn 049 bulk door at "+ worldpos);
        }

        private static DoorVariant SpawnBulkDoor(Vector3 position, Quaternion rotation)
        {
            DoorVariant spawned = PrefabHelper.Spawn<DoorVariant>(PrefabType.HCZBulkDoor, position, rotation, false);
            if (spawned == null) return null;

            if (spawned.TryGetComponent(out DoorRandomInitialStateExtension randomState))
            {
                Object.Destroy(randomState);
            }

            spawned.NetworkTargetState = false;
            spawned.ServerChangeLock(DoorLockReason.SpecialDoorFeature, false);
            spawned.RequiredPermissions = new DoorPermissionsPolicy(DoorPermissionFlags.None, false);

            NetworkServer.Spawn(spawned.gameObject);

            if (!StructureSpawner.AdditionalDoors.TryGetValue(ZoneType.HeavyContainment, out HashSet<DoorVariant> doors))
            {
                doors = new HashSet<DoorVariant>();
                StructureSpawner.AdditionalDoors.Add(ZoneType.HeavyContainment, doors);
            }
            doors.Add(spawned);

            return spawned;
        }

        private static CoroutineHandle handle;
        private static void DoorVariant_OnInstanceRemoved(DoorVariant obj)
        {
            door.OnStateChanged -= Door_OnStateChanged;
            DoorVariant.OnInstanceRemoved -= DoorVariant_OnInstanceRemoved;
            Timing.KillCoroutines(handle);
        }

        public const float IdleDuration = 20f;
        private static float duration = IdleDuration;
        public const float RefreshRate = 1f;
        private static void Door_OnStateChanged()
        {
            if (door.NetworkTargetState)
            {
                handle = Timing.RunCoroutine(AutoClose());
            }
            
        }

        private static IEnumerator<float> AutoClose()
        {
            duration = IdleDuration;

            while (duration > 0)
            {
                if (!door.NetworkTargetState)
                {
                    yield break;
                }
                if(door.NetworkActiveLocks == 0)
                {
                    duration -= RefreshRate;
                    Log.Debug(duration);
                    if (duration <= 0)
                    {
                        Log.Debug("auto close");
                        door.NetworkTargetState = false;
                        duration = IdleDuration;
                    }
                }
               
                yield return Timing.WaitForSeconds(RefreshRate);
              
            }
        }

    }
}
