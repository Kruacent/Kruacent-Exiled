using Exiled.Events.EventArgs.Player;
using KE.Utils.API.Interfaces;
using KruacentExiled.Extensions;
using ServerAchievementFramework.API.Feature;
using ServerAchievementFramework.API.Interface;

namespace KruacentExiled.Achievements.Old
{
    public class PinkCandy : Achievement, IUsingEvents
    {
        public override string Name => "Kaboom? Kaboom";
        public override string Description => "Explose yourself now!";
        public override bool IsHidden => false;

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
                GiveAchievement(ev.Attacker);
            }

        }
    }
}
