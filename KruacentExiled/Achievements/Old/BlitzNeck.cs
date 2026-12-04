using Exiled.API.Features;
using Exiled.Events.EventArgs.Player;
using KE.Utils.API.Interfaces;
using PlayerRoles;
using ServerAchievementFramework.API.Feature;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace KruacentExiled.Achievements.Old
{
    public sealed class BlitzNeck : Achievement, IUsingEvents
    {
        public override string Name => "BlitzNeck";
        public override string Description => "As SCP-173, kill 5 people in 20 seconds";
        public override bool IsHidden => false;
        private readonly Dictionary<string, Queue<float>> _kills = new Dictionary<string, Queue<float>>();

        public const byte NumberKill = 5;
        public const int IntervalNeeded = 20;

        public void SubscribeEvents()
        {
            Exiled.Events.Handlers.Player.Died += OnDied;
            Exiled.Events.Handlers.Server.WaitingForPlayers += OnWaitingForPlayers;
        }

        public void UnsubscribeEvents()
        {
            Exiled.Events.Handlers.Player.Died -= OnDied;
            Exiled.Events.Handlers.Server.WaitingForPlayers -= OnWaitingForPlayers;
        }

        private void OnWaitingForPlayers()
        {
            _kills.Clear();
        }

        private bool CheckRole(Player player)
        {
            return player.Role == RoleTypeId.Scp173;
        }

        public void OnDied(DiedEventArgs ev)
        {
            Player attacker = ev.Attacker;

            if (attacker == null || attacker == ev.Player) return;
            if (!CheckRole(attacker)) return;
            if (HasUnlockedIt(attacker)) return;

            if (!_kills.TryGetValue(attacker.UserId, out Queue<float> kills))
            {
                kills = new Queue<float>();
                _kills[attacker.UserId] = kills;
            }

            float now = Time.time;
            kills.Enqueue(now);
            while (now - kills.Peek() > IntervalNeeded)
            {
                kills.Dequeue();
            }

            if (kills.Count >= NumberKill)
            {
                GiveAchievement(attacker);
            }
        }
    }
}
