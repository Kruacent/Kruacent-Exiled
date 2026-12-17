using Exiled.API.Enums;
using Exiled.API.Extensions;
using Exiled.API.Features;
using Exiled.API.Features.Pools;
using Exiled.Events.EventArgs.Player;
using KE.Utils.API.Interfaces;
using KruacentExiled.CustomRoles.CustomSCPTeam;
using KruacentExiled.Map.Heavy;
using KruacentExiled.Map.Others.BlackoutNDoor;
using KruacentExiled.Map.Others.BlackoutNDoor.Events.EventArgs;
using KruacentExiled.Map.Others.BlackoutNDoor.Events.EventArgs.DoorStuck;
using KruacentExiled.Map.Others.BlackoutNDoor.Events.Handlers;
using KruacentExiled.Map.Others.BlackoutNDoor.Handlers;
using LabApi.Events.Arguments.PlayerEvents;
using MapGeneration;
using ServerAchievementFramework.API.Feature;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace KruacentExiled.Achievements
{
    public class TheKingOfSkill : Achievement, IUsingEvents
    {
        public override string Name => "The King Of Skill";
        public override string Description => "Be stuck in the same room non special alone with an SCP during a door malfunction and survive";
        public override bool IsHidden => false;

        private bool recordDeath = false;


        /// <summary>
        /// A dictionary of eligible player with their room when the event started
        /// </summary>
        private Dictionary<Player, Room> eligible = null;

        private RoomType[] BlacklistedRooms = new RoomType[]
        {
            //too easy
            RoomType.SurfaceExterior,
            RoomType.SurfaceCassie,
            RoomType.SurfaceGateA,
            RoomType.SurfaceGateB,
            RoomType.SurfaceGarage,
            RoomType.Hcz079,
            RoomType.HczNuke,
            

            RoomType.Unknown,
        };
        public void SubscribeEvents()
        {
            eligible = new Dictionary<Player, Room>();
            DoorStuckHandler.DoorStucking += OnDoorStucking;
            BlackoutNDoor.PostEvent += OnPostEvent;
            Exiled.Events.Handlers.Player.Died += OnDied;
        }

        public void UnsubscribeEvents()
        {
            DoorStuckHandler.DoorStucking -= OnDoorStucking;
            BlackoutNDoor.PostEvent -= OnPostEvent;
            Exiled.Events.Handlers.Player.Died -= OnDied;
            eligible = null;
        }

        private void OnDied(DiedEventArgs ev)
        {
            if (recordDeath)
            {
                Player player = ev.Player;
                if (eligible.ContainsKey(player))
                {
                    eligible.Remove(player);
                }
            }
        }

        private void OnPostEvent(PostEventEventArgs ev)
        {
            foreach(var kvp in eligible)
            {
                Player player = kvp.Key;
                Room room = kvp.Value;

                if (player.CurrentRoom != null && player.CurrentRoom == room)
                {
                    GiveAchievement(player);
                }
            }
            recordDeath = false;
            eligible.Clear();
        }
        private void OnDoorStucking(DoorStuckEventArgs ev)
        {
            List<Room> scproom = ListPool<Room>.Pool.Get();
            if (!ev.IsAllowed) return;

            if (ev.LockedOpen) return;

            recordDeath = true;

            foreach(ReferenceHub hub in SCPTeam.SCPs)
            {
                if(Player.TryGet(hub,out Player player) && player.Role.Type != PlayerRoles.RoleTypeId.Scp106)
                {
                    Room room = player.CurrentRoom;
                    if (room != null && GetMinNumberOfDoor(room.RoomShape) == room.Doors.Count) // maybe it does count elevator doors
                    {
                        scproom.Add(room);
                    }
                }
            }

            Dictionary<Room, List<Player>> playerPerRoom = new Dictionary<Room, List<Player>>();


            foreach (Player player in Player.Enumerable)
            {
                Room room = player.CurrentRoom;
                if (!SCPTeam.IsSCP(player.ReferenceHub) && player.CurrentRoom != null && scproom.Contains(room) && !BlacklistedRooms.Contains(room.Type))
                {
                    if(playerPerRoom.TryGetValue(room,out List<Player> players))
                    {
                        players.Add(player);
                    }
                    else
                    {
                        playerPerRoom[room] = new List<Player>()
                        {
                            player
                        };
                    }
                }
            }
            foreach(var kvp in playerPerRoom)
            {
                List<Player> maybeEligible = kvp.Value;
                if (maybeEligible.Count == 1)
                {
                    eligible.Add(maybeEligible.First(),kvp.Key);
                }

            }
            

            ListPool<Room>.Pool.Return(scproom);
        }

        
        internal static int GetMinNumberOfDoor(RoomShape shape)
        {
            return shape switch
            {
                RoomShape.Endroom => 1,
                RoomShape.Straight => 2,
                RoomShape.Curve => 2,
                RoomShape.TShape => 3,
                RoomShape.XShape => 3,
                _ => 0
            };

        }

    }
}
