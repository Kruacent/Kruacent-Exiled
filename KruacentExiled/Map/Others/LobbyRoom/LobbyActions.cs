using Exiled.API.Features;
using LabApi.Events.Arguments.PlayerEvents;
using System.Collections.Generic;
using InteractableToy = LabApi.Features.Wrappers.InteractableToy;

namespace KruacentExiled.Map.Others.LobbyRoom
{
    internal static class LobbyActions
    {
        private static readonly Dictionary<InteractableToy, string> _buttons = new Dictionary<InteractableToy, string>();

        public static void AddButton(InteractableToy toy, string name)
        {
            _buttons.Add(toy, name);
        }

        public static void ClearButton()
        {
            _buttons.Clear();
        }

        public static void OnSearched(PlayerSearchedToyEventArgs ev)
        {
            if (_buttons.TryGetValue(ev.Interactable, out string action))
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
