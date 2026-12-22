using DisplayKit.Elements;
using Exiled.API.Features;
using KE.Utils.API.Features;
using KruacentExiled.Display;
using LabApi.Features.Extensions.DisplayKit;
using MEC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UIElements;

namespace KruacentExiled.Misc.Features.ScpProximityChat
{
    internal class ScpProximityChatElement : IElement
    {
        public Player Player { get; }
        public DisplayCanvas Canvas { get; }
        public DisplayText Text { get; }
        private CoroutineHandle _coroutineHandle;
        public static ScpProximityChatElement Create(Player player)
        {
            DisplayCanvas canvas = DisplayCanvas.Create();
            canvas.Position.Absolute();
            canvas.Position.Top = Length.Percent(10);
            canvas.Position.Left = Length.Percent(10);

            DisplayText text = canvas.AddText("");
            text.Text.Color = Color.white;
            text.Text.FontSize = 20;
            text.Text.Font = DisplayKit.Enums.FontType.RobotoRegular;
            text.Text.Align = TextAnchor.MiddleCenter;


            canvas.Spawn(player.ReferenceHub);

            return new ScpProximityChatElement(player, canvas,text);
        }
        private ScpProximityChatElement(Player player,DisplayCanvas canvas,DisplayText text)
        {
            Player = player;
            Canvas = canvas;
            Text = text;
        }




        public void Show(string text)
        {
            Text.Content = text;

            Canvas.Show();
        }

        public void ShowAfterHide(string text)
        {
            Show(text);
            if (!Timing.IsRunning(_coroutineHandle))
            {
                float delay = 5;
                //delay = MainPlugin.SettingHandler.GetTime(Player);
                KELog.Debug("running hiding " + delay);
                _coroutineHandle = Timing.RunCoroutine(AutoHide(delay), Player.GameObject);
            }
        }

        private IEnumerator<float> AutoHide(float delay)
        {
            yield return Timing.WaitForSeconds(delay);
            Canvas?.Hide();
            KELog.Debug("hiding");
        }


        public void ForceHide()
        {
            KELog.Debug("force hide");
            Timing.KillCoroutines(_coroutineHandle);
            Canvas?.Hide();
        }




        public void Dispose()
        {
            Canvas?.Destroy();
        }
    }
}
