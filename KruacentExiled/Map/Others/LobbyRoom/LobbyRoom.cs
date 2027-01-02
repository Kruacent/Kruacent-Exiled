using Exiled.API.Enums;
using Exiled.API.Features;
using Exiled.API.Features.Pickups;
using Exiled.API.Features.Toys;
using GameCore;
using KE.Utils.API.Features;
using KE.Utils.API.Interfaces;
using KruacentExiled.Extensions;
using MEC;
using PlayerRoles;
using PlayerRoles.RoleAssign;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace KruacentExiled.Map.Others.LobbyRoom
{
    internal class LobbyRoom : IUsingEvents
    {
        public static bool IsActivated => MainPlugin.Configs.CustomLobbyEnabled;
        private Vector3 _origin = new Vector3(130f, 1100f, -32f);

        private Vector3 CounterStart = new Vector3(5.6f, 1.2f, -7.5f);

        private Primitive _room;
        private Waypoint _waypoint;
        private CoroutineHandle _loop;
        private CoroutineHandle _counterLoop;
        private CoroutineHandle _clean;
        private Pickup[] _counterItems = new Pickup[LobbyItemManager._counterPool.Count];
        private readonly LobbyMusic _music;
        private readonly LobbyActions _actions;

        public LobbyRoom()
        {
            _music = new LobbyMusic();
            _actions = new LobbyActions(_music);
        }

        public void SubscribeEvents()
        {
            if (!IsActivated) return;

            Exiled.Events.Handlers.Server.WaitingForPlayers += SpawnRoom;
            RoleAssigner.OnBeforePlayersSpawned += DespawnRoom;
            LabApi.Events.Handlers.PlayerEvents.SearchedToy += _actions.OnSearched;
        }

        public void UnsubscribeEvents()
        {
            if (!IsActivated) return;

            Exiled.Events.Handlers.Server.WaitingForPlayers -= SpawnRoom;
            RoleAssigner.OnBeforePlayersSpawned -= DespawnRoom;
            LabApi.Events.Handlers.PlayerEvents.SearchedToy -= _actions.OnSearched;
            DespawnRoom();
        }

        private void SpawnRoom()
        {
            DespawnRoom();
            KELog.Debug("lobby room spawned");

            _waypoint = Waypoint.Create(null, _origin + LobbyRoomModel.RoomCenter, Quaternion.identity, new Vector3(90f, 60f, 90f), 0f, false, true);
            _room = Primitive.Create(PrimitiveType.Cube, _origin, null, Vector3.one, true);
            _room.Flags = AdminToys.PrimitiveFlags.None;
            LobbyRoomModel.Build(new LobbyBuilder(_room.Transform, _actions, _music));
            _music.Start();

            RoundStart.singleton.transform.localScale = Vector3.zero;
            _loop = Timing.RunCoroutine(YouShallNoEscape());
            _counterLoop = Timing.RunCoroutine(PitStop());
            _clean = Timing.RunCoroutine(Clean());
        }

        private void DespawnRoom()
        {
            KELog.Debug("lobby room despawned");
            Timing.KillCoroutines(_loop);
            Timing.KillCoroutines(_counterLoop);
            Timing.KillCoroutines(_clean);
            _music.Stop();
            _actions.ClearButton();

            foreach (Pickup pickup in _counterItems)
            {
                if (pickup != null && pickup.Base != null)
                {
                    pickup.Destroy();
                }
            }

            CleanGround();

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

        private IEnumerator<float> Clean()
        {
            while (true)
            {
                yield return Timing.WaitForSeconds(30f);

                CleanGround();
            }
        }

        private void CleanGround()
        {
            foreach (Ragdoll ragdoll in Ragdoll.List.ToList())
            {
                if (ragdoll.Base != null && Vector3.Distance(ragdoll.Position, _origin) < 50f)
                {
                    ragdoll.Destroy();
                }
            }

            foreach (Pickup pickup in Pickup.List.ToList())
            {
                if (_counterItems.Contains(pickup)) continue;

                if (pickup.Base != null && Vector3.Distance(pickup.Position, _origin) < 50f)
                {
                    pickup.Destroy();
                }
            }
        }

        private IEnumerator<float> Destroy(Primitive room, Waypoint waypoint)
        {
            yield return Timing.WaitForSeconds(10f);

            if (room.Base == null) yield break;

            room.Destroy();
            waypoint.Destroy();
        }

        private IEnumerator<float> YouShallNoEscape()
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
                    else if (Vector3.Distance(player.Position, playerSpawnpoint) > 50f)
                    {
                        player.Position = playerSpawnpoint;
                    }
                }
            }
        }

        private IEnumerator<float> PitStop()
        {
            while (true)
            {
                yield return Timing.WaitForSeconds(0.2f);

                int i = 0;
                foreach (KeyValuePair<string, float> item in LobbyItemManager._counterPool)
                {
                    if (_counterItems[i] == null || _counterItems[i].Base == null)
                    {
                        Vector3 position = _origin + CounterStart + new Vector3(0f, 0.5f + item.Value, i * 0.8f);
                        _counterItems[i] = item.Key.TrySpawnItem(position);
                    }

                    i++;
                }
            }
        }

        private void GiveInventoryPlayer(Player player)
        {
            player.AddItem(LobbyItemManager.GetRandomPlayerInventory());
        }
    }
}
