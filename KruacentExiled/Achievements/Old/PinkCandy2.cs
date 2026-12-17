using Exiled.Events.EventArgs.Player;
using KE.Utils.API.Interfaces;
using KruacentExiled.Extensions;
using ServerAchievementFramework.API.Feature;
using ServerAchievementFramework.API.Interface;

namespace KruacentExiled.Achievements.Old
{
    public class PinkCandy2 : CounterAchievement, IUsingEvents
    {
        public override string Name => "(Kaboom? Kaboom)²";
        public override string Description => "(Explose yourself now!)²";
        public override bool IsHidden => false;
        public override uint Objective => 10;

        public void SubscribeEvents()
        {
            Exiled.Events.Handlers.Player.Dying += OnDying;
        }

        public void UnsubscribeEvents()
        {
            Exiled.Events.Handlers.Player.Dying -= OnDying;
        }

        public void OnDying(DyingEventArgs ev)
        {
            if (ev.DamageHandler.Type.IsExplosion() && ev.DamageHandler.IsSuicide)
            {
                AddProgress(ev.Player);
            }

        }
    }
}
