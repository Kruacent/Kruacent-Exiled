using DisplayKit.Elements;
using DisplayKit.Enums;
using Exiled.API.Features;
using KE.Utils.API.Features;
using KruacentExiled.Display;
using MapGeneration;
using MEC;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using UserSettings;

namespace KruacentExiled.Misc.Features.GamblingCoin
{
    public class CoinElement : IElement
    {
        public Player Player { get; }

        public DisplayCanvas Canvas { get; }
        public DisplayText Text { get; }
        private CoroutineHandle _coroutineHandle;
        public static CoinElement Create(Player player)
        {
            DisplayCanvas canvas = DisplayCanvas.Create();
            canvas.SortOrder = 100;
            canvas.Align.AlignItems = Align.Center;
            canvas.Position.Top = Length.Percent(80);
            canvas.Align.JustifyContent = Justify.Center;

            canvas.DefaultVisibility = DisplayKit.Enums.CanvasVisibility.Hidden;

            DisplayText text = canvas.AddText("coin");
            text.Text.Font = FontType.RobotoLight;
            text.Text.FontSize = 20;
            text.Text.Color = Color.white;
            text.Text.Align = TextAnchor.MiddleCenter;

            

            canvas.Spawn(player.ReferenceHub);

            return new CoinElement(player, canvas, text);
        }

        private CoinElement(Player player, DisplayCanvas canvas, DisplayText text)
        {
            Player = player;
            Canvas = canvas;
            Text = text;
        }


        private void Show(string message)
        {
            if(Text.Content != message)
            {
                Text.Content = message;
                Canvas.Show();
            }
        }

        public void ShowAfterHide(string message)
        {
            ForceHide();
            Show(message);
            if (!Timing.IsRunning(_coroutineHandle))
            {
                float delay = 5;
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
