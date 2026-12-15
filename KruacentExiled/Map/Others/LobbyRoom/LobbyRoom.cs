using Exiled.API.Enums;
using Exiled.API.Features;
using Exiled.API.Features.Pickups;
using Exiled.API.Features.Toys;
using GameCore;
using KE.Utils.API.Features;
using MEC;
using PlayerRoles;
using PlayerRoles.RoleAssign;
using System.Collections.Generic;
using UnityEngine;

namespace KruacentExiled.Map.Others.LobbyRoom
{
    internal static class LobbyRoom
    {
        public static bool IsActivated => MainPlugin.Configs.CustomLobbyEnabled;
        public static Vector3 Origin = new Vector3(130f, 1100f, -32f);

        private static Vector3 CounterStart = new Vector3(5.6f, 1.2f, -7.5f);

        private static Primitive _room;
        private static Waypoint _waypoint;
        private static CoroutineHandle _loop;
        private static CoroutineHandle _counterLoop;
        private static Pickup[] _counterItems = new Pickup[LobbyItemManager.CounterPool.Count];

        public static void SubscribeEvents()
        {
            if (!IsActivated) return;

            Exiled.Events.Handlers.Server.WaitingForPlayers += SpawnRoom;
            RoleAssigner.OnBeforePlayersSpawned += DespawnRoom;
        }

        public static void UnsubscribeEvents()
        {
            if (!IsActivated) return;

            Exiled.Events.Handlers.Server.WaitingForPlayers -= SpawnRoom;
            RoleAssigner.OnBeforePlayersSpawned -= DespawnRoom;
            DespawnRoom();
        }

        private static void SpawnRoom()
        {
            DespawnRoom();
            KELog.Debug("lobby room spawned");

            _waypoint = Waypoint.Create(null, Origin + LobbyRoomModel.RoomCenter, Quaternion.identity, new Vector3(90f, 60f, 90f), 0f, false, true);
            _room = Primitive.Create(PrimitiveType.Cube, Origin, null, Vector3.one, true);
            _room.Flags = AdminToys.PrimitiveFlags.None;
            LobbyRoomModel.Build(new LobbyBuilder(_room.Transform));

            RoundStart.singleton.transform.localScale = Vector3.zero;
            _loop = Timing.RunCoroutine(YouShallNoEscape());
            _counterLoop = Timing.RunCoroutine(PitStop());
        }

        private static void DespawnRoom()
        {
            KELog.Debug("lobby room despawned");
            Timing.KillCoroutines(_loop);
            Timing.KillCoroutines(_counterLoop);

            foreach (Pickup pickup in _counterItems)
            {
                if (pickup != null && pickup.Base != null)
                {
                    pickup.Destroy();
                }
            }

            foreach (Player player in Player.List)
            {
                if (player.Role.Type == RoleTypeId.Tutorial)
                {
                    player.Role.Set(RoleTypeId.Spectator, SpawnReason.None, RoleSpawnFlags.None);
                }
            }

            _room.Destroy();
            _waypoint.Destroy();

            _room = null;
            _waypoint = null;
        }

        private static IEnumerator<float> YouShallNoEscape()
        {
            while (true)
            {
                yield return Timing.WaitForSeconds(1f);

                Vector3 playerSpawnpoint = _room.Transform.TransformPoint(LobbyRoomModel.SpawnPoint + Vector3.up);

                foreach (Player player in Player.List)
                {
                    if (player.Role.Type == RoleTypeId.None || player.Role.Type == RoleTypeId.Spectator)
                    {
                        player.Role.Set(RoleTypeId.Tutorial, SpawnReason.ForceClass, RoleSpawnFlags.None);
                        GiveInventoryPlayer(player);
                    }
                    else if (Vector3.Distance(player.Position, playerSpawnpoint) > 50f)
                    {
                        player.Position = playerSpawnpoint;
                    }
                }
            }
        }

        private static IEnumerator<float> PitStop()
        {
            while (true)
            {
                yield return Timing.WaitForSeconds(0.2f);

                for (int i = 0; i < _counterItems.Length; i++)
                {
                    Vector3 position = Origin + CounterStart + new Vector3(0f, 0f, i * 0.7f);
                    _counterItems[i] = Pickup.CreateAndSpawn(LobbyItemManager.CounterPool[i], position);
                }
            }
        }

        private static void GiveInventoryPlayer(Player player)
        {
            player.AddItem(LobbyItemManager.GetRandomPlayerInventory());
        }
    }
}
