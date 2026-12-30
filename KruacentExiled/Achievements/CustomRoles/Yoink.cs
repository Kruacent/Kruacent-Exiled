using Exiled.API.Features;
using Exiled.Events.EventArgs.Player;
using KE.Utils.API.Interfaces;
using KruacentExiled.CustomRoles.Abilities;
using KruacentExiled.CustomRoles.API.Features;
using KruacentExiled.CustomRoles.CR.ClassD;
using KruacentExiled.CustomRoles.CR.CustomSCPs.SCP035;
using KruacentExiled.CustomRoles.CR.Human;
using KruacentExiled.CustomRoles.Events.EventArgs.Thief;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KruacentExiled.Achievements.CustomRoles
{
    internal class Yoink : CustomRoleAchievement<MaladroitVoleur>, IUsingEvents
    {
        public override string Name => "Yoink!";
        public override bool IsHidden => true;
        public override string Description => "As a Butter Finger Thief, steal from SCP-035";
        protected KECustomRole SCP035 => KECustomRole.Get<SCP035Role>();
        public void SubscribeEvents()
        {
            Thief.Stole += OnStole;
        }

        public void UnsubscribeEvents()
        {
            Thief.Stole -= OnStole;
        }


        private void OnStole(StoleEventArgs ev)
        {
            Player player = ev.Player;
            if(CustomRole.Check(player) && SCP035.Check(ev.Target))
            {
                GiveAchievement(player);
            }
        }

    }
}