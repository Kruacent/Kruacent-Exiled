using Exiled.API.Features;
using ServerAchievementFramework.API.Feature;
using System;
using System.Collections.Generic;
using System.Linq;
using MEC;
using PlayerRoles;
using KE.Utils.API.Interfaces;
using UnityEngine;
using KruacentExiled.CustomRoles.CustomSCPTeam;

namespace KruacentExiled.Achievements.Old
{
    public class ActualKGBAgent : Achievement, IUsingEvents
    {
        public override string Name => "Holy hell, Actual KGB Agent";
        public override string Description => "Stay around a SCP for 3 min in a row without dying";
        public override bool IsHidden => false;
        public float RefreshRate => 1f;

        public float RadiusToCheck = 5f;
        private Dictionary<int, uint> time = new Dictionary<int, uint>();

        public void SubscribeEvents()
        {
            Exiled.Events.Handlers.Server.RoundStarted += OnRoundStarted;
        }

        public void UnsubscribeEvents()
        {
            Exiled.Events.Handlers.Server.RoundStarted -= OnRoundStarted;
        }

        public void OnRoundStarted()
        {

            Timing.RunCoroutine(CheckAroundSCPs());
        }

        private IEnumerator<float> CheckAroundSCPs()
        {
            while (Round.InProgress)
            {
                yield return Timing.WaitForSeconds(RefreshRate);
                foreach(Player scp in Player.Enumerable.Where(player => SCPTeam.IsSCP(player.ReferenceHub) && player.Role != RoleTypeId.Scp0492 && player.Role != RoleTypeId.Scp079))
                {
                    foreach(Player human in Player.Enumerable.Where(human => human.IsAlive && !SCPTeam.IsSCP(human.ReferenceHub)))
                    {
                        if (Vector3.Distance(human.Position, scp.Position) <= Math.Pow(RadiusToCheck, 2))
                        {
                            if (!time.ContainsKey(human.Id))
                                time[human.Id] = 1;
                            else
                            {
                                //Log.Debug($"{human.Nickname} is in the scp radius  ({time[human]})");
                                time[human.Id]++;
                            }
                        }
                        else
                        {
                            time[human.Id] = 0;
                        }
                        if (time[human.Id] >= 180)
                        {
                            GiveAchievement(human);
                        }
                        
                    }
                }


            }
        }
    }
}
