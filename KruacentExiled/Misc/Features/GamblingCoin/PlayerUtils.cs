using Exiled.API.Features;
using KE.Utils.API.Displays.DisplayMeow;
using KE.Utils.API.Displays.DisplayMeow.Placements;
using System.Collections.Generic;

namespace KruacentExiled.Misc.Features.GamblingCoin
{
    internal static class PlayerUtils
    {
        

        private static HintPosition Position = new CoinHintPosition();
        public static void SendBroadcast(Player player, string message)
        {
            if (EventHandlers._canvas.TryGetValue(player, out var element))
            {
                element.ShowAfterHide(message);
            }




        }
    }
}
