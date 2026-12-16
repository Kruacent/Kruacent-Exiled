using Exiled.API.Enums;
using Exiled.API.Features;
using Exiled.API.Features.Pickups;
using Exiled.API.Features.Toys;
using Exiled.Events.EventArgs.Player;
using GameCore;
using KE.Utils.API.Features;
using KruacentExiled.Extensions;
using MEC;
using PlayerRoles;
using PlayerRoles.RoleAssign;
using System.Collections.Generic;
using System.Linq;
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
        private static CoroutineHandle _clean;
        private static Pickup[] _counterItems = new Pickup[LobbyItemManager.CounterPool.Count];

        private static List<Pickup> _playerThrowedItem = new List<Pickup>();
        private static List<Ragdoll> _playerRagdoll = new List<Ragdoll>();

        public static void SubscribeEvents()
        {
            if (!IsActivated) return;

            Exiled.Events.Handlers.Server.WaitingForPlayers += SpawnRoom;
            Exiled.Events.Handlers.Player.Died += OnDied;
            Exiled.Events.Handlers.Player.DroppedItem += OnDroppedItem;
            RoleAssigner.OnBeforePlayersSpawned += DespawnRoom;
        }

        public static void UnsubscribeEvents()
        {
            if (!IsActivated) return;

            Exiled.Events.Handlers.Server.WaitingForPlayers -= SpawnRoom;
            Exiled.Events.Handlers.Player.Died -= OnDied;
            Exiled.Events.Handlers.Player.DroppedItem -= OnDroppedItem;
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
            _clean = Timing.RunCoroutine(Clean());
        }

        private static void OnDied(DiedEventArgs ev)
        {
            _playerRagdoll.Add(ev.Ragdoll);
        }

        private static void OnDroppedItem(DroppedItemEventArgs ev)
        {
            if (ev.WasThrown)
            {
                _playerThrowedItem.Add(ev.Pickup);
            }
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

            foreach (Pickup pickup in _playerThrowedItem)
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
                    player.ClearInventory();
                    player.Role.Set(RoleTypeId.Spectator, SpawnReason.None, RoleSpawnFlags.None);
                }
            }

            if (_room != null && _waypoint != null)
            {

                Timing.RunCoroutine(Destroy(_room, _waypoint));
            }

            _room = null;
            _waypoint = null;
        }

        private static IEnumerator<float> Clean()
        {
            while (true)
            {
                foreach (Ragdoll ragdoll in _playerRagdoll.ToList())
                {
                    ragdoll.Destroy();
                    _playerRagdoll.Remove(ragdoll);
                }

                yield return Timing.WaitForSeconds(30f);
            }
        }

        private static IEnumerator<float> Destroy(Primitive room, Waypoint waypoint)
        {
            yield return Timing.WaitForSeconds(10f);

            if (room.Base == null) yield break;

            room.Destroy();
            waypoint.Destroy();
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
                        player.Position = playerSpawnpoint;
                        GiveInventoryPlayer(player);
                    }
                    /*else if (Vector3.Distance(player.Position, playerSpawnpoint) > 50f)
                    {
                        player.Position = playerSpawnpoint;
                    }*/
                }
            }
        }

        private static IEnumerator<float> PitStop()
        {
            while (true)
            {
                yield return Timing.WaitForSeconds(0.2f);

                int i = 0;
                foreach (KeyValuePair<string, float> item in LobbyItemManager.CounterPool)
                {
                    if (_counterItems[i] == null || _counterItems[i].Base == null)
                    {
                        Vector3 position = Origin + CounterStart + new Vector3(0f, 0.5f + item.Value, i * 0.8f);
                        _counterItems[i] = item.Key.TrySpawnItem(position);
                    }

                    i++;
                }
            }
        }

        private static void GiveInventoryPlayer(Player player)
        {
            player.AddItem(LobbyItemManager.GetRandomPlayerInventory());
        }
    }
}
