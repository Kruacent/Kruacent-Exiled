using Exiled.API.Enums;
using Exiled.API.Extensions;
using KE.Utils.API.Interfaces;
using KruacentExiled.Map.Heavy;
using LabApi.Events.Arguments.PlayerEvents;
using LabApi.Events.Arguments.ServerEvents;
using ServerAchievementFramework.API.Feature;
using UnityEngine;

namespace KruacentExiled.Achievements
{
    public class TheBestWayToGo : Achievement, IUsingEvents
    {
        public override string Name => "The Best Way To Go";
        public override string Description => "Die by the best door on the server";
        public override bool IsHidden => false;
        private Bounds bound;
        public void SubscribeEvents()
        {
            LabApi.Events.Handlers.PlayerEvents.Death += OnDeath;
            LabApi.Events.Handlers.ServerEvents.RoundEnded += OnRoundEnded;
        }

        public void UnsubscribeEvents()
        {
            LabApi.Events.Handlers.PlayerEvents.Death -= OnDeath;
            LabApi.Events.Handlers.ServerEvents.RoundEnded -= OnRoundEnded;
        }

        private void OnDeath(PlayerDeathEventArgs ev)
        {
            DamageType damageType = DamageTypeExtensions.GetDamageType(ev.DamageHandler);
            //BulkDoor049.DoorPosition;

            if (bound == default)
            {
                bound = new Bounds(BulkDoor049.DoorPosition, Vector3.one * 5);
            }

            if (damageType == DamageType.Crushed && bound.Contains(ev.OldPosition))
            {
                GiveAchievement(ev.Player);
            }
        }

        private void OnRoundEnded(RoundEndedEventArgs ev)
        {
            bound = default;
        }
    }
}
