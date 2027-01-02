using Exiled.API.Enums;
using Exiled.API.Extensions;
using Exiled.API.Features;
using Exiled.CustomItems.API.Features;
using Exiled.Events.EventArgs.Interfaces;
using Exiled.Events.EventArgs.Map;
using Exiled.Events.EventArgs.Player;
using Exiled.Events.Features;
using KE.Utils.API.Features;
using KruacentExiled.Audio;
using KruacentExiled.CustomItems.API.Extensions;
using KruacentExiled.CustomItems.API.Features;
using KruacentExiled.CustomItems.API.Interface;
using KruacentExiled.CustomItems.Events.CustomItem.EventArgs;
using KruacentExiled.Extensions;
using KruacentExiled.Map.Others.BlackoutNDoor.Events.EventArgs;
using KruacentExiled.Misc.Utils;
using MEC;
using PlayerRoles;
using System;
using System.Linq;
using Random = UnityEngine.Random;

namespace KruacentExiled.CustomItems.Items.ItemEffects
{
    public class DivinePillsEffect : CustomItemEffect
    {

        public static Event<UsedDivinePillsEffectArgs> UsedDivinePillsEffect { get; set; } = new Event<UsedDivinePillsEffectArgs>();
        public static void OnUsedDivinePillsEffect(UsedDivinePillsEffectArgs ev)
        {
            UsedDivinePillsEffect?.InvokeSafely(ev);
        }
        public override void Effect(UsedItemEventArgs ev)
        {
            EffectItem(ev.Player);
        }
        public override void Effect(DroppingItemEventArgs ev)
        {
            EffectItem(ev.Player, ev);
        }

        public override void Effect(ExplodingGrenadeEventArgs ev)
        {
            foreach (Player p in ev.TargetsToAffect)
            {
                EffectItem(p);
            }
        }

        public const string NoiseDeath = "divinepills_death";

        private void EffectItem(Player player, IDeniableEvent _ = null)
        {
            if (Player.List.Count(x => x.Role == RoleTypeId.Spectator) == 0)
            {
                player.ItemEffectHint(KECustomItem.GetTranslation(player, DivinePills.NoSpec));
                return;
            }

            bool killPlayer = RandomNumberGenerator.RollChance(25, player, false);
            bool spawnToPlayer = RandomNumberGenerator.RollChance(33, player, true);
            bool wasLastHuman = player.IsLastHuman();
            UsedDivinePillsEffectArgs ev = new UsedDivinePillsEffectArgs(player, killPlayer, wasLastHuman);


            if (killPlayer)
            {
                AudioHandler.Instance.PlayToAll(SoundType.Noise, NoiseDeath, player.Position, 40);
                player.Kill("unlucky bro");
                OnUsedDivinePillsEffect(ev);
                return;
            }

            RoleTypeId newRole;
            switch (player.Role.Side)
            {
                case Side.ChaosInsurgency:
                    newRole = RoleTypeId.ChaosRifleman;
                    break;
                case Side.Mtf:
                    newRole = RoleTypeId.NtfPrivate;
                    break;
                default: return;
            }

            Player respawning = Player.Enumerable.GetRandomValue(x => x.Role == RoleTypeId.Spectator);
            respawning.Role.Set(newRole);

            if (spawnToPlayer)
            {
                KELog.Debug("tp");

                Timing.CallDelayed(1, () => {
                    if(respawning.IsAlive && player.IsAlive)
                    {
                        respawning.Teleport(player);
                    }
                });
                
            }
            OnUsedDivinePillsEffect(ev);
        }
    }
}
