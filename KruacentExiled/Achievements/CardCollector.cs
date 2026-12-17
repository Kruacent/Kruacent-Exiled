using Exiled.CustomItems.API.Features;
using InventorySystem.Items;
using KE.Utils.API.Interfaces;
using ServerAchievementFramework.API.Feature;
using System.Collections.Generic;

namespace KruacentExiled.Achievements
{
    public class CardCollector : Achievement, IUsingEvents
    {
        public override string Name => "Collector";
        public override string Description => "Collect all 12 types of keycard in a round.";
        public override bool IsHidden => false;

        private readonly Dictionary<int, HashSet<ItemType>> _pickedKeycard = new Dictionary<int, HashSet<ItemType>>();

        private static readonly HashSet<ItemType> _neededKeycard = new HashSet<ItemType>()
        {
            ItemType.KeycardJanitor,
            ItemType.KeycardScientist,
            ItemType.KeycardResearchCoordinator,
            ItemType.KeycardZoneManager,
            ItemType.KeycardGuard,
            ItemType.KeycardMTFPrivate,
            ItemType.KeycardContainmentEngineer,
            ItemType.KeycardMTFOperative,
            ItemType.KeycardMTFCaptain,
            ItemType.KeycardFacilityManager,
            ItemType.KeycardChaosInsurgency,
            ItemType.KeycardO5
        };

        public void SubscribeEvents()
        {
            Exiled.Events.Handlers.Server.WaitingForPlayers += OnWaitingForPlayers;
            LabApi.Events.Handlers.PlayerEvents.PickedUpItem += OnPickedUpItem;
        }       

        public void UnsubscribeEvents()
        {
            Exiled.Events.Handlers.Server.WaitingForPlayers -= OnWaitingForPlayers;
            LabApi.Events.Handlers.PlayerEvents.PickedUpItem -= OnPickedUpItem;
        }

        private void OnWaitingForPlayers()
        {
            _pickedKeycard.Clear();
        }

        private void OnPickedUpItem(LabApi.Events.Arguments.PlayerEvents.PlayerPickedUpItemEventArgs ev)
        {
            if (!_neededKeycard.Contains(ev.Item.Type)) return;
            if(HasUnlockedIt(ev.Player)) return;
            if (CustomItem.TryGet(Exiled.API.Features.Items.Item.Get(ev.Item.Base), out _)) return;

            if (!_pickedKeycard.TryGetValue(ev.Player.PlayerId, out var cards))
            {
                cards = new HashSet<ItemType>();
                _pickedKeycard[ev.Player.PlayerId] = cards;
            }

            if (!cards.Add(ev.Item.Type)) return;

            if (cards.Count == _neededKeycard.Count)
            {
                GiveAchievement(ev.Player);
            }
        }
    }
}
