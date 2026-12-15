using Exiled.API.Enums;
using Exiled.API.Features;
using KE.Utils.API.Interfaces;
using KruacentExiled.Misc.Events.EventsArgs.GamblingCoinsEventArgs;
using KruacentExiled.Misc.Events.Handlers;
using KruacentExiled.Misc.Features.GamblingCoin.Effect.NegativeEffect;
using ServerAchievementFramework.API.Feature;
using System.Linq;

namespace KruacentExiled.Achievements.Coins
{
    public class SpringCleaning : Achievement, IUsingEvents
    {
        public override string Name => "Spring Cleaning";
        public override string Description => "Obtain Instant decontamination effect when at least 2 people are at Light Containment Zone.";
        public override bool IsHidden => true;

        public void SubscribeEvents()
        {
            GamblingCoins.Gambled += OnGambled;
        }

        public void UnsubscribeEvents()
        {
            GamblingCoins.Gambled -= OnGambled;
        }

        private void OnGambled(GambledEventArgs ev)
        {
            if (!(ev.Effect is InstantDecontamination)) return;

            if (Player.List.Count(p => p.IsAlive && p.Zone == ZoneType.LightContainment) >= 2)
            {
                GiveAchievement(ev.Player);
            }
        }
    }
}
