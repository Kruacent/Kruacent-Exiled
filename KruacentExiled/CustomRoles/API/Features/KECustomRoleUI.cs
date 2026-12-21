using Exiled.API.Features;
using Exiled.Events.EventArgs.Player;
using KE.Utils.API.Interfaces;
using KE.Utils.API.Translations.Events.EventArgs;
using KruacentExiled.CustomRoles.API.HintPositions;
using KruacentExiled.CustomRoles.Events.EventArgs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KruacentExiled.CustomRoles.API.Features
{
    public class KECustomRoleUI : IUsingEvents
    {
        private Dictionary<Player, CurrentRoleData> CurrentRoleCanvas = new Dictionary<Player, CurrentRoleData>();

        public void SubscribeEvents()
        {
            Exiled.Events.Handlers.Player.Verified += OnVerified;
            Exiled.Events.Handlers.Player.Left += OnLeft;
            Exiled.Events.Handlers.Player.ChangingSpectatedPlayer += OnChangingSpectatedPlayer;
            Events.Handlers.KECustomRole.ReceivedCustomRole += OnReceivedCustomRoleEventArgs;
            Events.Handlers.KECustomRole.RemovedCustomRole += OnRemovedCustomRole;
            KE.Utils.API.Translations.Events.Handler.TranslationChanged += OnTranslationChanged;
        }

        public void UnsubscribeEvents()
        {
            Exiled.Events.Handlers.Player.Verified -= OnVerified;
            Exiled.Events.Handlers.Player.Left -= OnLeft;
            Exiled.Events.Handlers.Player.ChangingSpectatedPlayer -= OnChangingSpectatedPlayer;
            Events.Handlers.KECustomRole.ReceivedCustomRole -= OnReceivedCustomRoleEventArgs;
            Events.Handlers.KECustomRole.RemovedCustomRole -= OnRemovedCustomRole;
            KE.Utils.API.Translations.Events.Handler.TranslationChanged -= OnTranslationChanged;
        }

        private void OnVerified(VerifiedEventArgs ev)
        {
            Player player = ev.Player;

            CurrentRoleData canvas = CurrentRoleData.Create(player);
            CurrentRoleCanvas.Add(player, canvas);
        }

        private void OnLeft(LeftEventArgs ev)
        {
            Player player = ev.Player;
            if (CurrentRoleCanvas.TryGetValue(player, out var canvas))
            {
                canvas.Destroy();
                CurrentRoleCanvas.Remove(player);
            }
        }
        private void OnChangingSpectatedPlayer(ChangingSpectatedPlayerEventArgs ev)
        {
            Update(ev.Player,ev.NewTarget);
        }


        public void OnReceivedCustomRoleEventArgs(ReceivedCustomRoleEventArgs ev)
        {
            Update(ev.Player);
        }


        private void OnRemovedCustomRole(RemovedCustomRoleEventArgs ev)
        {
            Update(ev.Player);
        }

        private void Update(Player player,Player newSpec = null)
        {
            if (CurrentRoleCanvas.TryGetValue(player, out var canvas))
            {
                if (canvas.NeedUpdate(newSpec))
                {
                    canvas.Update(newSpec);
                }
            }
        }


        public void OnTranslationChanged(ChangedTranslationEventArgs ev)
        {
            Player player = ev.Player;
            if (CurrentRoleCanvas.TryGetValue(player, out var canvas))
            {
                canvas.UpdateLanguage();
            }
        }
    }
}
