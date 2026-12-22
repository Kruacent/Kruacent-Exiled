using Exiled.API.Features;
using Exiled.Events.EventArgs.Player;
using KE.Utils.API.Features;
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
        private Dictionary<Player, CurrentRoleElement> CurrentRoleCanvas = new Dictionary<Player, CurrentRoleElement>();
        private Dictionary<Player, ShowingMessageElement> ShowingMessageCanvas = new Dictionary<Player, ShowingMessageElement>();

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

            CurrentRoleElement canvas = CurrentRoleElement.Create(player);
            CurrentRoleCanvas.Add(player, canvas);

            ShowingMessageElement showingMessage = ShowingMessageElement.Create(player);
            ShowingMessageCanvas.Add(player, showingMessage);
        }

        private void OnLeft(LeftEventArgs ev)
        {
            Player player = ev.Player;
            if (CurrentRoleCanvas.TryGetValue(player, out var canvas))
            {
                canvas.Dispose();
                CurrentRoleCanvas.Remove(player);
            }

            if (ShowingMessageCanvas.TryGetValue(player, out var showing))
            {
                showing.Dispose();
                ShowingMessageCanvas.Remove(player);
            }
        }
        private void OnChangingSpectatedPlayer(ChangingSpectatedPlayerEventArgs ev)
        {
            UpdateCurrentRole(ev.Player,ev.NewTarget);
        }


        private void OnReceivedCustomRoleEventArgs(ReceivedCustomRoleEventArgs ev)
        {
            Player player = ev.Player;
            UpdateCurrentRole(player);
            Show(player);
        }


        private void OnRemovedCustomRole(RemovedCustomRoleEventArgs ev)
        {
            Player player = ev.Player;
            UpdateCurrentRole(player);
            if (ShowingMessageCanvas.TryGetValue(player, out var canvas))
            {
                canvas.ForceHide();
            }

        }

        private void UpdateCurrentRole(Player player,Player newSpec = null)
        {
            if (CurrentRoleCanvas.TryGetValue(player, out var canvas))
            {
                if (canvas.NeedUpdate(newSpec))
                {
                    canvas.Update(newSpec);
                }
            }
        }

        public void Show(Player player)
        {
            KELog.Debug("showing");
            if (ShowingMessageCanvas.TryGetValue(player, out var canvas))
            {
                canvas.ShowAfterHide();
            }
        }


        private void OnTranslationChanged(ChangedTranslationEventArgs ev)
        {
            Player player = ev.Player;
            if (CurrentRoleCanvas.TryGetValue(player, out var canvas))
            {
                canvas.UpdateLanguage();
            }

            if (ShowingMessageCanvas.TryGetValue(player, out var showing))
            {
                showing.UpdateLanguage();
            }
        }


         


    }
}
