using KE.Utils.API.Interfaces;
using KruacentExiled.CustomRoles.CR.ClassD;
using KruacentExiled.CustomRoles.CR.Human;
using KruacentExiled.CustomRoles.CR.Scientist;
using KruacentExiled.CustomRoles.Events.EventArgs.Pacifist;
using ServerAchievementFramework.API.Feature;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KruacentExiled.Achievements.CustomRoles
{
    internal class BringInTheReinforcement : Achievement, IUsingEvents
    {

        public override string Name => "Bring in the reinforcement";
        public override string Description => "As a Pacifist, escape and make someone respawn";
        public override bool IsHidden => false;

        public void SubscribeEvents()
        {
            Pacifist.SpawnedReinforcement += OnSpawnedReinforcement;
        }

        public void UnsubscribeEvents()
        {
            Pacifist.SpawnedReinforcement -= OnSpawnedReinforcement;
        }


        private void OnSpawnedReinforcement(SpawnedReinforcementEventArgs ev)
        {
            GiveAchievement(ev.Player);
        }
    }
}
