using Exiled.API.Features;
using KruacentExiled.CustomRoles.CR.CustomSCPs.SCP049C.UnlockableAbilities;
using PlayerRoles.PlayableScps.HumeShield;
using PlayerStatsSystem;
using System;
using UnityEngine;
using LabPlayer = LabApi.Features.Wrappers.Player;
namespace KruacentExiled.CustomRoles.CR.CustomSCPs.SCP049C.UnlockableAbilities.Tier1
{
    internal class MoreShieldUnlockable : Unlockable
    {
        public override byte Tier => 1;
        public override string GetName(ReferenceHub hub)
        {
            return "More shield";
        }
        public const float Shield = 800f;
        public override string GetDescription(ReferenceHub hub)
        {
            return $"Set your max Shield at {Shield}\ninstead of {hub.playerStats.GetModule<HumeShieldStat>().MaxValue}";
        }
        public override void Grant(ReferenceHub hub)
        {
            LabPlayer lab = LabPlayer.Get(hub);

            lab.MaxHumeShield = Shield;
        }

        public override void Remove(ReferenceHub hub)
        {
            LabPlayer lab = LabPlayer.Get(hub);
            IHumeShieldProvider.GetForHub(hub, out _, out var hsMax, out _, out _);

            lab.MaxHumeShield = hsMax;

            lab.HumeShield = Mathf.Min(lab.HumeShield, lab.MaxHumeShield);


        }
    }
}
