using KE.Utils.API.Interfaces;
using KruacentExiled.CustomItems.Events.CustomItem.EventArgs;
using KruacentExiled.CustomItems.Items.ItemEffects;

namespace KruacentExiled.Achievements.CustomItems
{
    internal class NahIQuit : ServerAchievementFramework.API.Feature.Achievement, IUsingEvents
    {
        public override string Name => "Nahh I quit";

        public override string Description => "Use the divine pills while being the last human alive and die because of it";

        public void SubscribeEvents()
        {
            DivinePillsEffect.UsedDivinePillsEffect += OnUsedDivinePillsEffect;
        }

        public void UnsubscribeEvents()
        {
            DivinePillsEffect.UsedDivinePillsEffect -= OnUsedDivinePillsEffect;
        }


        private void OnUsedDivinePillsEffect(UsedDivinePillsEffectArgs ev)
        {
            if (ev.Death && ev.IsLast)
            {
                GiveAchievement(ev.Player);
            }
        }
    }
}
