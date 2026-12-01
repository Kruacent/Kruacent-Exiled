using Interactables.Interobjects.DoorUtils;
using KE.Utils.API.Interfaces;
using MapGeneration;
using ServerAchievementFramework.API.Feature;
using System.Collections.Generic;

namespace KruacentExiled.Achievements
{
    public class OpenMostlOfThem : Achievement, IUsingEvents
    {
        public override string Name => "Open most of them";
        public override string Description => "Open 30 different doors in the Entrance Zone in a single life";
        public override bool IsHidden => true;
        private const int DoorsNeeded = 30;

        private readonly Dictionary<string, HashSet<DoorVariant>> _openedDoor = new Dictionary<string, HashSet<DoorVariant>>();

        public void SubscribeEvents()
        {
            Exiled.Events.Handlers.Server.WaitingForPlayers += OnWaitingForPlayers;
            LabApi.Events.Handlers.PlayerEvents.InteractedDoor += OnInteractedDoor;
            LabApi.Events.Handlers.PlayerEvents.Death += OnDeath;
        }       

        public void UnsubscribeEvents()
        {
            Exiled.Events.Handlers.Server.WaitingForPlayers -= OnWaitingForPlayers;
            LabApi.Events.Handlers.PlayerEvents.InteractedDoor -= OnInteractedDoor;
            LabApi.Events.Handlers.PlayerEvents.Death -= OnDeath;
        }

        private void OnWaitingForPlayers()
        {
            _openedDoor.Clear();
        }

        private void OnDeath(LabApi.Events.Arguments.PlayerEvents.PlayerDeathEventArgs ev)
        {
            _openedDoor.Remove(ev.Player.UserId);
        }

        private void OnInteractedDoor(LabApi.Events.Arguments.PlayerEvents.PlayerInteractedDoorEventArgs ev)
        {
            if (ev.Door.Zone != FacilityZone.Entrance) return;
            if (!ev.CanOpen || !ev.Door.IsOpened) return;
            if (HasUnlockedIt(ev.Player)) return;

            if (!_openedDoor.TryGetValue(ev.Player.UserId, out var doors))
            {
                doors = new HashSet<DoorVariant>();
                _openedDoor[ev.Player.UserId] = doors;
            }

            if (!doors.Add(ev.Door.Base)) return;

            if (doors.Count >= DoorsNeeded)
            {
                GiveAchievement(ev.Player);
            }
        }
    }
}
