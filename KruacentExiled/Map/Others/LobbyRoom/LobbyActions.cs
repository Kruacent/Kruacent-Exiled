using Exiled.API.Features;
using LabApi.Events.Arguments.PlayerEvents;
using System.Collections.Generic;
using InteractableToy = LabApi.Features.Wrappers.InteractableToy;

namespace KruacentExiled.Map.Others.LobbyRoom
{
    internal class LobbyActions
    {
        private readonly Dictionary<InteractableToy, string> _buttons = new Dictionary<InteractableToy, string>();

        private readonly LobbyMusic _music;
        public LobbyActions(LobbyMusic music)
        {
            _music = music;
        }

        public void AddButton(InteractableToy toy, string name)
        {
            _buttons.Add(toy, name);
        }

        public void ClearButton()
        {
            _buttons.Clear();
        }

        public void OnSearched(PlayerSearchedToyEventArgs ev)
        {
            if (_buttons.TryGetValue(ev.Interactable, out string action))
            {
                Run(action, ev.Player);
            }
        }

        private void Run(string action, Player player)
        {
            switch (action)
            {
                case "PauseSong":
                    _music.Pause();
                    break;

                default:
                    break;
            }
        }
    }
}
