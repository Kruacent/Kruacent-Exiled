using Exiled.API.Enums;
using Exiled.API.Extensions;
using Exiled.API.Features;
using Exiled.API.Features.Pools;
using Exiled.CustomRoles.API.Features;
using Exiled.Events.EventArgs.Player;
using InventorySystem.Configs;
using KE.Utils.API.Displays.DisplayMeow;
using KE.Utils.API.Features;
using KruacentExiled.CustomRoles.API.Interfaces;
using PlayerRoles;
using System.Text;
using UnityEngine;

namespace KruacentExiled.CustomRoles.API.Features
{

    public abstract class GlobalCustomRole : KECustomRole
    {
        public sealed override RoleTypeId Role { get; set; } = RoleTypeId.None;
        public abstract SideEnum Side { get; set; }
        public override bool KeepInventoryOnSpawn { get; set; } = true;

        public override string Name
        {
            get
            {
                return Side.ToString().ToUpper() + "_" + InternalName.RemoveSpaces();
            }
        }
        
        public override void AddRole(Player player)
        {
            SideEnum side = SideClass.Get(player.Role.Side);
            
            if (side != Side)
            {
                Log.Error($"tried to give a global custom role to a player in the wrong side ({side} instead of {Side})");
                return;
            }
            base.AddRole(player);
        }

        protected override void AttributeHealth(Player player)
        {
            player.MaxHealth *= MaxHealthMultiplicator;
            player.Health = player.MaxHealth;
        }

        public sealed override int MaxHealth { get; set; }
        public virtual float MaxHealthMultiplicator { get; set; } = 1;



        public override void GetName(Player player, StringBuilder sb)
        {
            base.GetName(player, sb);
            if (player.IsScp)
            {
                sb.Append(player.Role.Name);
            }
        }

        public override bool RoleCheck(RoleTypeId role)
        {
            return SideClass.Get(role.GetSide()) == Side;
        }
    }

    public enum SideEnum
    {
        Human,
        SCP,
        None,
    }

    public static class SideClass
    {
        public static SideEnum Get(Side side)
        {
            return side switch
            {
                Side.Scp => SideEnum.SCP,
                Side.Tutorial => SideEnum.Human,
                Side.Mtf  => SideEnum.Human,
                Side.ChaosInsurgency => SideEnum.Human,
                Side.None => SideEnum.None,
                _ => SideEnum.None,
            };
        }
    }

}
