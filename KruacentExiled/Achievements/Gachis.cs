using Exiled.API.Enums;
using Exiled.API.Extensions;
using Exiled.API.Features;
using Exiled.Events.EventArgs.Player;
using KE.Utils.API.Interfaces;
using KruacentExiled.CustomItems.Events.CustomItem.EventArgs;
using KruacentExiled.CustomItems.Items;
using ServerAchievementFramework.API.Feature;
using System.Collections.Generic;
using UnityEngine;

namespace KruacentExiled.Achievements
{
    public class Gachis : Achievement, IUsingEvents
    {
        public override string Name => "Unoptimal resource management";
        public override string Description => "Die in 10s after being revived by a Defibrillator";
        public override bool IsHidden => false;
        public const float Interval = 10;
        private readonly Dictionary<string, float> _playerRevviedAt = new Dictionary<string, float>();
        public void SubscribeEvents()
        {
            Exiled.Events.Handlers.Server.WaitingForPlayers += OnWaitingForPlayers;
            Defibrillator.RevivedByDefibrillator += OnRevivedByDefibrillator;
            Exiled.Events.Handlers.Player.Died += OnDied;
        }       

        public void UnsubscribeEvents()
        {
            Exiled.Events.Handlers.Server.WaitingForPlayers -= OnWaitingForPlayers;
            Defibrillator.RevivedByDefibrillator -= OnRevivedByDefibrillator;
            Exiled.Events.Handlers.Player.Died -= OnDied;
        }

        private void OnWaitingForPlayers()
        {
            _playerRevviedAt.Clear();
        }

        private void OnRevivedByDefibrillator(RevivedByDefibrillatorArgs ev)
        {
            _playerRevviedAt[ev.Player.UserId] = Time.time;

        }
        private void OnDied(DiedEventArgs ev)
        {
            if (!_playerRevviedAt.TryGetValue(ev.Player.UserId, out float revivedTime)) return;
            _playerRevviedAt.Remove(ev.Player.UserId);

            if (Time.time - revivedTime <= Interval)
            {
                GiveAchievement(ev.Player);
            }
        }
    }
}
