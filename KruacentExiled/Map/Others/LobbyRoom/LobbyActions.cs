using Exiled.API.Features;
using LabApi.Events.Arguments.PlayerEvents;
using System.Collections.Generic;
using InteractableToy = LabApi.Features.Wrappers.InteractableToy;

namespace KruacentExiled.Map.Others.LobbyRoom
{
    internal static class LobbyActions
    {
        public static readonly Dictionary<InteractableToy, string> Buttons = new Dictionary<InteractableToy, string>();

        public static void OnSearched(PlayerSearchedToyEventArgs ev)
        {
            if (Buttons.TryGetValue(ev.Interactable, out string action))
            {
                Run(action, ev.Player);
            }
        }

        private static void Run(string action, Player player)
        {
            switch (action)
            {
                case "PauseSong":
                    LobbyMusic.Pause();
                    break;

                default:
                    break;
            }
        }
    }
}
