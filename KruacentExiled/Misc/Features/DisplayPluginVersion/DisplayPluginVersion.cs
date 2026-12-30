using Exiled.API.Features;
using Exiled.API.Features.Pools;
using MEC;
using System.Collections.Generic;
using System.Text;

namespace KruacentExiled.Misc.Features.DisplayPluginVersion
{
    internal class DisplayPluginVersion : MiscFeature
    {
        private readonly DisplayServerInformationElement display = new DisplayServerInformationElement();
        private CoroutineHandle timer;

        public override void SubscribeEvents()
        {
            Exiled.Events.Handlers.Server.RoundStarted += OnRoundStarted;
            Exiled.Events.Handlers.Server.WaitingForPlayers += OnWaitingForPlayers;

            base.SubscribeEvents();
        }

        public override void UnsubscribeEvents()
        {
            Exiled.Events.Handlers.Server.RoundStarted -= OnRoundStarted;
            Exiled.Events.Handlers.Server.WaitingForPlayers -= OnWaitingForPlayers;
            RemoveDisplay();

            base.UnsubscribeEvents();
        }

        private void OnWaitingForPlayers()
        {
            RemoveDisplay();
            display.CreateCanva();
            display.SetVersion(KruacentExiled.MainPlugin.Instance.Version.ToString());
            display.SetDebug(KruacentExiled.MainPlugin.Instance.Config.Debug);
            display.Spawn();
            timer = Timing.RunCoroutine(TimerUpdate());
        }

        private IEnumerator<float> TimerUpdate()
        {
            StringBuilder stringBuilder;
            stringBuilder = StringBuilderPool.Pool.Get();
            ulong elapsedTime = 0;
            
            while (Round.IsLobby)
            {
                stringBuilder.Clear();

                stringBuilder.Append("Lobby time : ")
                    .Append(elapsedTime.ToString())
                    .Append(" minute");

                if (elapsedTime != 1)
                {
                    stringBuilder.Append('s');
                }

                display.SetTimer(stringBuilder.ToString());
                elapsedTime++;

                yield return Timing.WaitForSeconds(60);
            }

            StringBuilderPool.Pool.Return(stringBuilder);
        }

        private void OnRoundStarted()
        {
            RemoveDisplay();
        }

        private void RemoveDisplay()
        {
            Timing.KillCoroutines(timer);
            display.Dispose();
        }
    }
}
