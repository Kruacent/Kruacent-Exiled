using Exiled.API.Extensions;
using Exiled.API.Features;
using Exiled.Events.EventArgs.Scp106;
using KE.Utils.API.Features;
using KE.Utils.API.Interfaces;
using KE.Utils.API.Translations;
using KE.Utils.Extensions;
using KruacentExiled.CustomRoles.CustomSCPTeam;
using KruacentExiled.Extensions;
using LabApi.Events.Arguments.PlayerEvents;
using PlayerRoles;
using System;
using System.Collections.Generic;

namespace KruacentExiled.Misc.Features.LastHuman
{
    public class LastHumanHandler : IUsingEvents
    {





        public static readonly IReadOnlyCollection<string> TextLast = new HashSet<string>()
        {
            "texthuman1",
            "texthuman2",
        };

        public static readonly string TextSCP = "textscp";



        private readonly DisplayLastHumanElement display = new DisplayLastHumanElement();
        private DateTime _nextPossibleHint;

        public static readonly TimeSpan Cooldown = TimeSpan.FromSeconds(5);
        public void SubscribeEvents()
        {
            LabApi.Events.Handlers.PlayerEvents.ChangedRole += OnChangedRole;
            Exiled.Events.Handlers.Scp106.Attacking += OnAttacking;
        }

        public void UnsubscribeEvents()
        {
            LabApi.Events.Handlers.PlayerEvents.ChangedRole -= OnChangedRole;
            Exiled.Events.Handlers.Scp106.Attacking -= OnAttacking;
        }



        private void OnAttacking(AttackingEventArgs ev)
        {
            if (ev.IsAllowed && ev.Target.IsLastHuman())
            {
                ev.Target.Kill(Exiled.API.Enums.DamageType.Scp106);
            }
        }
        private void OnChangedRole(PlayerChangedRoleEventArgs ev)
        {

            if (Round.ElapsedTime.TotalSeconds < 10)
                return;

            if (ev.OldRole.IsScp()) return;

            if (SCPTeam.IsSCP(ev.Player.ReferenceHub)) return;


            if (LastHuman.TryGet(out Player lastTarget))
            {
                if(lastTarget == LastTarget)
                {
                    KELog.Debug("target didn't change");
                       
                    return;
                }

                LastTarget = lastTarget;

                bool showFlag = false;

                foreach (Player player in Player.Enumerable)
                {
                    if (!display.IsShown(player))
                    {
                        string translatedZone = lastTarget.Zone.GetTranslatedName(TranslationHub.GetLang(player));
                        KELog.Debug("tra,slated zone ="+translatedZone);
                        string msg = string.Empty;
                        if (player == lastTarget)
                        {
                            msg = MainPlugin.GetTranslation(player, TextLast.GetRandomValue());
                        }
                        else if (!player.IsDead)
                        {

                            msg = MainPlugin.GetTranslation(player, TextSCP).Replace("%Zone%", translatedZone);
                        }

                        if (!player.IsDead && DateTime.Now >= _nextPossibleHint)
                        {
                            display.Show(player, msg, 10f);
                            KELog.Debug("show message to " + lastTarget.Nickname);
                            showFlag = true;
                        }
                    }
                }
                if (showFlag)
                {
                    _nextPossibleHint = DateTime.Now.Add(Cooldown);
                }

            }
            else
            {
                KELog.Debug("set target null");
                LastTarget = null;
            }
        }
        private Player last;
        private Player LastTarget
        {
            get
            {
                return last;
            }
            set
            {
                last = value;
            }
        }
    }
}
