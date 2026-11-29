using Exiled.API.Enums;
using Exiled.API.Extensions;
using Exiled.API.Features;
using Exiled.Events.EventArgs.Player;
using KE.Utils.API.Interfaces;
using KruacentExiled.CustomItems.Events.CustomItem.EventArgs;
using KruacentExiled.CustomItems.Items;
using KruacentExiled.CustomRoles.CustomSCPTeam;
using LabApi.Events.Arguments.PlayerEvents;
using MEC;
using ServerAchievementFramework.API.Feature;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KruacentExiled.Achievements.CustomItems
{
    public class TheRedCross : Achievement, IUsingEvents
    {
        public override string Name => "The Red Cross";
        public override string Description => "As a human, revive a SCP with a Defibrillator";
        public override bool IsHidden => false;

        public void SubscribeEvents()
        {
            Defibrillator.RevivedByDefibrillator += OnRevivedByDefibrillator;
        }       

        public void UnsubscribeEvents()
        {
            Defibrillator.RevivedByDefibrillator -= OnRevivedByDefibrillator;
        }
        private void OnRevivedByDefibrillator(RevivedByDefibrillatorArgs ev)
        {
            if (SCPTeam.IsSCP(ev.Player.ReferenceHub))
            {
                GiveAchievement(ev.Target);
            }
        }

        
    }
}
