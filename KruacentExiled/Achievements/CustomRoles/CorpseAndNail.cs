using Exiled.API.Features;
using Exiled.Events.EventArgs.Player;
using KE.Utils.API.Interfaces;
using KruacentExiled.CustomRoles.Abilities;
using KruacentExiled.CustomRoles.API.Features;
using KruacentExiled.CustomRoles.CR.ClassD;
using KruacentExiled.CustomRoles.CR.CustomSCPs;
using KruacentExiled.CustomRoles.CR.CustomSCPs.SCP049C;
using KruacentExiled.CustomRoles.CR.Human;
using KruacentExiled.CustomRoles.Events.EventArgs.SCP049C;
using KruacentExiled.CustomRoles.Events.EventArgs.Thief;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KruacentExiled.Achievements.CustomRoles
{
    internal class CorpseAndNail : CustomRoleAchievement<SCP049CRole>, IUsingEvents
    {
        public override string Name => "Corpse And Nail";
        public override bool IsHidden => true;
        public override string Description => "Reach tier 3 with SCP-049-C";
        public void SubscribeEvents()
        {
            SCP049CLevelSystem.LeveledUp += OnLeveledUp;
        }

        public void UnsubscribeEvents()
        {
            SCP049CLevelSystem.LeveledUp -= OnLeveledUp;
        }


        private void OnLeveledUp(LeveledUpEventArgs ev)
        {
            if (ev.NewLevel == 3)
            {
                GiveAchievement(Player.Get(ev.Hub));
            }
        }

    }
}