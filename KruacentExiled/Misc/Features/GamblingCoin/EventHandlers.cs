using System;
using System.Collections.Generic;
using Exiled.API.Features;
using Exiled.API.Features.Items;
using Exiled.CustomItems.API.Features;
using Exiled.Events.EventArgs.Player;
using KE.Utils.API.Features;
using KE.Utils.API.Interfaces;
using KruacentExiled.CustomItems.Items;
using KruacentExiled.Extensions;
using KruacentExiled.Misc;
using KruacentExiled.Misc.Events.EventsArgs.GamblingCoinsEventArgs;
using KruacentExiled.Misc.Features.GamblingCoin.Interfaces;
using KruacentExiled.Misc.Features.GamblingCoin.Types;
using KruacentExiled.Misc.Utils;
using MEC;
using UnityEngine.Pool;

namespace KruacentExiled.Misc.Features.GamblingCoin
{
    public class EventHandlers : IUsingEvents
    {
        private static Config Config => MainPlugin.Configs;

        private readonly Dictionary<string, DateTime> _cooldowns = new Dictionary<string, DateTime>();
        public static Dictionary<ushort, int> CoinUses = new Dictionary<ushort, int>();

        public void OnCoinFlip(FlippingCoinEventArgs ev)
        {
            Player player = ev.Player;
            Item item = ev.Item;

            bool isCompressedCoin = item.GetName() == "CompressedCoin";
            if (CustomItem.TryGet(item, out _) && !isCompressedCoin) return;


            GamblingEventArgs ev1 = new GamblingEventArgs(player, item, true);

            Events.Handlers.GamblingCoins.OnGambling(ev1);

            if (!ev1.IsAllowed) return;

            if (_cooldowns.TryGetValue(player.UserId, out var lastFlip) &&
                (DateTime.UtcNow - lastFlip).TotalSeconds < Config.GamblingCoinCooldown)
            {
                ev.IsAllowed = false;
                PlayerUtils.SendBroadcast(player, "You must wait before flipping again");
                return;
            }

            _cooldowns[player.UserId] = DateTime.UtcNow;

            if (isCompressedCoin)
            {
                ushort serial = item.Serial;

                int flipCount = CompressedCoin.GetCoinUses(serial);
                player.RemoveHeldItem();
                CompressedCoin.RemoveCoinUses(serial);

                Timing.RunCoroutine(CompressedFlips(player, flipCount));
                return;
            }

            ushort itemSerial = player.CurrentItem.Serial;

            if (!CoinUses.ContainsKey(itemSerial))
            {
                CoinUses[itemSerial] = UnityEngine.Random.Range(Config.GamblingCoinMinUse, Config.GamblingCoinMaxUse);

                KELog.Debug($"Registered new coin: {CoinUses[itemSerial]} uses left.");
            }

            CoinUses[itemSerial]--;


            bool finalResult = RandomNumberGenerator.RollChance(50, player, true);

            EffectType type = EffectType.Negative;
            if (finalResult)
            {
                type = EffectType.Positive;
            }

            ICoinEffect effect = GamblingCoinManager.GetRandomEffect(type);

            if (effect == null)
            {
                Log.Warn($"No {type} effect found in GamblingCoinManager!");
                player.Broadcast(5, "This coin is empty.");
                return;
            }

            try
            {
                effect.ExecuteEffect(player);
            }
            catch(Exception e)
            {
                Log.Error(e);
            }
            

            if (!string.IsNullOrEmpty(effect.Message))
            {
                PlayerUtils.SendBroadcast(player, effect.Message);
            }

            int remainingUses = CoinUses[itemSerial];
            bool shouldBreak = remainingUses <= 0;
            if (shouldBreak)
            {
                CoinUses.Remove(itemSerial);
                player.RemoveHeldItem();
                player.Broadcast(5, "no more coin");
                item = null;
            }
            GambledEventArgs ev2 = new GambledEventArgs(player, item, effect, remainingUses, shouldBreak);

            Events.Handlers.GamblingCoins.OnGambled(ev2);

            CoinUses[itemSerial] = ev2.RemainingUses;
        }

        public static IEnumerator<float> CompressedFlips(Player player, int count)
        {
            for (int i = 0; i < count; i++)
            {
                if (player == null || !player.IsConnected || !player.IsAlive) yield break;

                bool finalResult = RandomNumberGenerator.RollChance(50, player, true);
                EffectType type = EffectType.Negative;
                if (finalResult)
                {
                    type = EffectType.Positive;
                }

                ICoinEffect effect = GamblingCoinManager.GetRandomEffect(type);
                if (effect != null)
                {
                    try
                    {
                        effect.ExecuteEffect(player);
                        {
                            PlayerUtils.SendBroadcast(player, $"[{i + 1}/{count}] {effect.Message}");
                        }
                    }
                    catch (Exception e)
                    {
                        Log.Error(e);
                    }
                }

                yield return Timing.WaitForOneFrame;
            }
        }

        public void SubscribeEvents()
        {
            _canvas = DictionaryPool<Player, CoinElement>.Get();
            Exiled.Events.Handlers.Player.FlippingCoin += OnCoinFlip;
            Exiled.Events.Handlers.Player.Left += OnLeft;
            Exiled.Events.Handlers.Player.Verified += OnVerified;
        }

        public void UnsubscribeEvents()
        {
            Exiled.Events.Handlers.Player.FlippingCoin -= OnCoinFlip;
            Exiled.Events.Handlers.Player.Left -= OnLeft;
            Exiled.Events.Handlers.Player.Verified -= OnVerified;
            DictionaryPool<Player, CoinElement>.Release(_canvas);
            _canvas = null;
        }

        internal static Dictionary<Player, CoinElement> _canvas;
        private void OnLeft(LeftEventArgs ev)
        {
            Player player = ev.Player;
            if(_canvas.TryGetValue(player,out var element))
            {
                element.Dispose();
                _canvas.Remove(player);
            }
        }

        private void OnVerified(VerifiedEventArgs ev)
        {
            Player player = ev.Player;
            _canvas[player] = CoinElement.Create(player);
        }


    
    }
}