using Exiled.API.Enums;
using Exiled.API.Features;
using Exiled.API.Features.Ragdoll;
using Exiled.API.Features.Roles;
using Exiled.API.Features.Spawn;
using Exiled.Events.EventArgs.Interfaces;
using Exiled.Events.EventArgs.Player;
using InventorySystem.Items;
using KruacentExiled.CustomItems.API.Enum;
using KruacentExiled.CustomItems.API.Features;
using KruacentExiled.CustomItems.API.Interface;
using MEC;
using PlayerRoles.Ragdolls;
using PlayerStatsSystem;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace KruacentExiled.CustomItems.Items
{
    public class TranquilizerGun : KECustomWeapon, IViolentItem
    {
        public const string TranslationAsleep = "TranquilizerGunAsleep";
        public const string RagdollReason = "Tranquilized";

        protected override Dictionary<string, Dictionary<string, string>> SetTranslation()
        {
            return new Dictionary<string, Dictionary<string, string>>()
            {
                ["en"] = new Dictionary<string, string>()
                {
                    [TranslationKeyName] = "Tranquilizer Gun",
                    [TranslationKeyDesc] = "Puts anyone you hit to sleep for 10 seconds",
                    [TranslationAsleep] = "You've been tranquilized",
                },
                ["fr"] = new Dictionary<string, string>()
                {
                    [TranslationKeyName] = "Pistolet tranquillisant",
                    [TranslationKeyDesc] = "Endort n'importe qui pendant 10 secondes",
                    [TranslationAsleep] = "Tu as été endormi par un tranquillisant",
                },
            };
        }

        public override ItemType ItemType => ItemType.GunCOM18;
        public override string Name { get; set; } = "TranquilizerGun";
        public override float Weight { get; set; } = 1f;
        public override ItemRank Rank { get; } = ItemRank.Epic;
        public override SpawnProperties SpawnProperties { get; set; } = null;
        public override byte ClipSize { get; } = 3;
        public bool IsViolent => false;

        public float Duration { get; } = 10f;
        public float FallImmunityAfterWake { get; } = 3f;

        private sealed class SleepState
        {
            public Ragdoll Ragdoll;
            public Vector3 Scale;
            public CoroutineHandle Coroutine;
        }

        private Dictionary<Player, SleepState> sleepers;
        private HashSet<BasicRagdoll> sleepingBodies;
        private Dictionary<Player, float> fallImmunityEnd;

        protected override void SubscribeEvents()
        {
            sleepers = new Dictionary<Player, SleepState>();
            sleepingBodies = new HashSet<BasicRagdoll>();
            fallImmunityEnd = new Dictionary<Player, float>();

            Exiled.Events.Handlers.Player.Hurting += PreventFallDamage;
            Exiled.Events.Handlers.Player.Dying += OnDying;
            Exiled.Events.Handlers.Player.ChangingRole += OnChangingRole;
            Exiled.Events.Handlers.Player.Left += OnLeft;
            Exiled.Events.Handlers.Player.ChangingItem += BlockIfAsleep;
            Exiled.Events.Handlers.Player.DroppingItem += BlockIfAsleep;
            Exiled.Events.Handlers.Player.PickingUpItem += BlockIfAsleep;
            Exiled.Events.Handlers.Player.InteractingDoor += BlockIfAsleep;
            Exiled.Events.Handlers.Player.InteractingLocker += BlockIfAsleep;
            Exiled.Events.Handlers.Player.InteractingElevator += BlockIfAsleep;
            Exiled.Events.Handlers.Server.RestartingRound += OnRestartingRound;
            Exiled.Events.Handlers.Scp049.StartingRecall += BlockIfSleepingBody;
            Exiled.Events.Handlers.Scp0492.ConsumingCorpse += BlockIfSleepingBody;
            Exiled.Events.Handlers.Scp3114.TryUseBody += BlockIfSleepingBody;
            Exiled.Events.Handlers.Scp3114.Disguising += BlockIfSleepingBody;

            base.SubscribeEvents();
        }

        protected override void UnsubscribeEvents()
        {
            Exiled.Events.Handlers.Player.Hurting -= PreventFallDamage;
            Exiled.Events.Handlers.Player.Dying -= OnDying;
            Exiled.Events.Handlers.Player.ChangingRole -= OnChangingRole;
            Exiled.Events.Handlers.Player.Left -= OnLeft;
            Exiled.Events.Handlers.Player.ChangingItem -= BlockIfAsleep;
            Exiled.Events.Handlers.Player.DroppingItem -= BlockIfAsleep;
            Exiled.Events.Handlers.Player.PickingUpItem -= BlockIfAsleep;
            Exiled.Events.Handlers.Player.InteractingDoor -= BlockIfAsleep;
            Exiled.Events.Handlers.Player.InteractingLocker -= BlockIfAsleep;
            Exiled.Events.Handlers.Player.InteractingElevator -= BlockIfAsleep;
            Exiled.Events.Handlers.Server.RestartingRound -= OnRestartingRound;
            Exiled.Events.Handlers.Scp049.StartingRecall -= BlockIfSleepingBody;
            Exiled.Events.Handlers.Scp0492.ConsumingCorpse -= BlockIfSleepingBody;
            Exiled.Events.Handlers.Scp3114.TryUseBody -= BlockIfSleepingBody;
            Exiled.Events.Handlers.Scp3114.Disguising -= BlockIfSleepingBody;

            foreach (Player player in sleepers.Keys.ToList())
            {
                WakeUp(player, false);
            }

            sleepers = null;
            sleepingBodies = null;
            fallImmunityEnd = null;

            base.UnsubscribeEvents();
        }

        private void PreventFallDamage(HurtingEventArgs ev)
        {
            if (ev.Player == null) return;
            if (ev.DamageHandler.Type != DamageType.Falldown) return;

            bool asleep = sleepers.ContainsKey(ev.Player);
            bool justWokeUp = fallImmunityEnd.TryGetValue(ev.Player, out float end) && Time.time < end;

            if (asleep || justWokeUp)
            {
                ev.IsAllowed = false;
            }
        }

        protected override void OnHurting(HurtingEventArgs ev)
        {
            if (!ev.IsAllowed) return;
            if (ev.DamageHandler.Type != DamageType.Com18) return;

            ev.IsAllowed = false;

            Player target = ev.Player;
            if (target == null || !target.IsAlive) return;
            if (!(target.Role is FpcRole)) return;
            if (sleepers.ContainsKey(target)) return;

            FallAsleep(target);
        }

        private void FallAsleep(Player player)
        {
            Ragdoll ragdoll = SpawnSleepingBody(player);
            if (ragdoll == null) return;

            SleepState state = new SleepState
            {
                Ragdoll = ragdoll,
                Scale = player.Scale,
            };
            sleepers[player] = state;
            sleepingBodies.Add(ragdoll.Base);

            player.CurrentItem = null;
            player.Scale = Vector3.one * 0.2f;
            player.EnableEffect(EffectType.Invisible, Duration);
            player.EnableEffect(EffectType.Ensnared, Duration);
            player.EnableEffect(EffectType.Blindness, Duration);
            TranslationHint(player, TranslationAsleep);

            state.Coroutine = Timing.RunCoroutine(Sleep(player, ragdoll));
        }

        private static Ragdoll SpawnSleepingBody(Player player)
        {
            Vector3 velocity = player.Velocity;
            if (velocity.y < 0f)
            {
                velocity.y = 0f;
            }

            CustomReasonDamageHandler handler = new CustomReasonDamageHandler(RagdollReason)
            {
                StartVelocity = velocity,
            };

            BasicRagdoll ragdoll = RagdollManager.ServerSpawnRagdoll(player.ReferenceHub, handler);
            if (ragdoll == null) return null;

            return Ragdoll.Get(ragdoll);
        }

        private IEnumerator<float> Sleep(Player player, Ragdoll ragdoll)
        {
            Transform head = FindHead(ragdoll);
            float elapsed = 0f;

            while (elapsed < Duration)
            {
                if (!player.IsAlive || ragdoll.Base == null)
                {
                    break;
                }

                player.Position = head.position;

                yield return Timing.WaitForOneFrame;
                elapsed += Time.deltaTime;
            }

            WakeUp(player, true);
        }

        private static Transform FindHead(Ragdoll ragdoll)
        {
            if (ragdoll.Base is DynamicRagdoll dynamicRagdoll)
            {
                foreach (Transform bodyPart in dynamicRagdoll.LinkedRigidbodiesTransforms)
                {
                    if (bodyPart.name == "Head")
                    {
                        return bodyPart;
                    }
                }
            }

            return ragdoll.Base.CenterPoint;
        }

        private void WakeUp(Player player, bool standUp)
        {
            if (sleepers == null || !sleepers.TryGetValue(player, out SleepState state)) return;

            sleepers.Remove(player);
            Timing.KillCoroutines(state.Coroutine);
            sleepingBodies.Remove(state.Ragdoll.Base);

            Vector3 standUpPosition = player.Position;
            if (state.Ragdoll.Base != null)
            {
                standUpPosition = state.Ragdoll.Base.CenterPoint.position + Vector3.up;
                state.Ragdoll.Destroy();
            }

            if (!player.IsConnected) return;

            player.Scale = state.Scale;
            player.DisableEffect(EffectType.Invisible);
            player.DisableEffect(EffectType.Ensnared);
            player.DisableEffect(EffectType.Blindness);

            if (standUp && player.IsAlive)
            {
                fallImmunityEnd[player] = Time.time + FallImmunityAfterWake;
                player.Position = standUpPosition;
            }
        }

        private void BlockIfAsleep<T>(T ev) where T : class, IPlayerEvent, IDeniableEvent
        {
            if (ev.Player != null && sleepers.ContainsKey(ev.Player))
            {
                ev.IsAllowed = false;
            }
        }

        private void BlockIfSleepingBody<T>(T ev) where T : class, IRagdollEvent, IDeniableEvent
        {
            if (ev.Ragdoll != null && ev.Ragdoll.Base != null && sleepingBodies.Contains(ev.Ragdoll.Base))
            {
                ev.IsAllowed = false;
            }
        }

        private void OnDying(DyingEventArgs ev)
        {
            if (!ev.IsAllowed) return;
            WakeUp(ev.Player, false);
        }

        private void OnChangingRole(ChangingRoleEventArgs ev)
        {
            if (!ev.IsAllowed) return;
            WakeUp(ev.Player, false);
        }

        private void OnLeft(LeftEventArgs ev)
        {
            WakeUp(ev.Player, false);
            fallImmunityEnd.Remove(ev.Player);
        }

        private void OnRestartingRound()
        {
            foreach (SleepState state in sleepers.Values)
            {
                Timing.KillCoroutines(state.Coroutine);
            }

            sleepers.Clear();
            sleepingBodies.Clear();
            fallImmunityEnd.Clear();
        }
    }
}
