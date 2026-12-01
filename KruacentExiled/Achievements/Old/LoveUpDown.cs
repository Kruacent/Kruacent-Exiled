using Exiled.API.Features;
using Exiled.Events.EventArgs.Player;
using KE.Utils.API.Interfaces;
using ServerAchievementFramework.API.Feature;
using System.Collections.Generic;
using System.Linq;
using Utils.NonAllocLINQ;

namespace KruacentExiled.Achievements.Old
{
    public class LoveUpDown : Achievement, IUsingEvents
    {
        public override string Name => "I love when you go up and down baby";
        public override string Description => "As any class, activate all elevator from the inside at least once in the round";
        public override bool IsHidden => false;

        public Dictionary<string, HashSet<Lift>> Counter = new Dictionary<string, HashSet<Lift>>();

        public void SubscribeEvents()
        {
            Exiled.Events.Handlers.Server.WaitingForPlayers += OnWaitingForPlayers;
            Exiled.Events.Handlers.Player.InteractingElevator += OnInteractingElevator;
        }

        public void UnsubscribeEvents()
        {
            Exiled.Events.Handlers.Server.WaitingForPlayers -= OnWaitingForPlayers;
            Exiled.Events.Handlers.Player.InteractingElevator -= OnInteractingElevator;
        }

        private void OnWaitingForPlayers()
        {
            Counter.Clear();
        }
            
        public void OnInteractingElevator(InteractingElevatorEventArgs ev)
        {
            if (!ev.IsAllowed || !ev.IsCalledFromInside) return;
            if (HasUnlockedIt(ev.Player)) return;

            if (!Counter.TryGetValue(ev.Player.UserId, out HashSet<Lift> counter))
            {
                counter = new HashSet<Lift>();
                Counter[ev.Player.UserId] = counter;
            }

            if (!counter.Add(ev.Lift)) return;
            Log.Debug($"new lift added : {ev.Lift}");

            if (Lift.List.All(v => counter.Contains(v)))
            {
                GiveAchievement(ev.Player);
            }
        }
    }
}
