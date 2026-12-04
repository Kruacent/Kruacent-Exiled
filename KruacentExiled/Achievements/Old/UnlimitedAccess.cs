using Exiled.API.Features.Items;
using Exiled.API.Interfaces.Keycards;
using KE.Misc.Features._914Upgrades;
using KE.Utils.API.Features;
using KE.Utils.API.Interfaces;
using ServerAchievementFramework.API.Feature;

namespace KruacentExiled.Achievements.Old
{
    public class UnlimitedAccess : AchievementItem, IUsingEvents
    {
        public override string Name => "Unlimited Access";

        public override string Description => "Get an Omni-Card";

        protected override bool CheckItem(Item item)
        {
            bool flag = false;

            if (item != null && item is ILabelKeycard labelKeycard)
            {
                KELog.Debug($"{item.Type}");
                if (labelKeycard.Label == OmniCardUpgrade.Label)
                {
                    flag = true;
                }
            }

            return flag;
        }
    }
}
