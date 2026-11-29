using Exiled.API.Features;
using Exiled.CustomRoles.API.Features;
using Exiled.Events.EventArgs.Player;
using KE.Utils.API.Interfaces;
using KruacentExiled.CustomItems.Events.CustomItem.EventArgs.FriendMaker;
using KruacentExiled.CustomItems.Items;
using KruacentExiled.CustomRoles.CR.ChaosInsurgency;
using KruacentExiled.CustomRoles.CR.ClassD;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KruacentExiled.Achievements.CustomRoles
{
    internal class ThePowerOfFriendship : CustomRoleAchievement<Negotiator>, IUsingEvents
    {
        public override string Name => "The power of Friendship™";
        public override bool IsHidden => true;
        public override string Description => "As Negotiator, collect a new zombie friend";
        public void SubscribeEvents()
        {
            FriendMaker.Converted += OnConverted;
        }
        public void UnsubscribeEvents()
        {
            FriendMaker.Converted -= OnConverted;
        }

        private void OnConverted(ConvertedEventArgs ev)
        {
            Player player = ev.Player;
            if(CustomRole.Check(player) && ev.OldRole == PlayerRoles.RoleTypeId.Scp0492)
            {
                GiveAchievement(player);
            }
        }
    }
}
