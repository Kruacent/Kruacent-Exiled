using DisplayKit.Elements;
using DisplayKit.Enums;
using Exiled.API.Features;
using Exiled.API.Features.Pools;
using Exiled.CustomRoles.API.Features;
using KE.Utils.API.Features;
using KruacentExiled.CustomRoles.API.Features;
using KruacentExiled.CustomRoles.API.Interfaces;
using KruacentExiled.Display;
using MEC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UIElements;

namespace KruacentExiled.CustomRoles.API.HintPositions
{
    internal class ShowingMessageElement : IElement
    {
        /// <inheritdoc/>
        public Player Player { get; }
        /// <inheritdoc/>
        public DisplayCanvas Canvas { get; }

        public DisplayText RoleName { get; }
        public DisplayText RoleDescription { get; }

        private CoroutineHandle _coroutineHandle;
        public static ShowingMessageElement Create(Player player)
        {
            DisplayCanvas canvas = DisplayCanvas.Create();
            canvas.SortOrder = 100;
            canvas.Align.AlignItems = Align.Center;
            canvas.Position.Top = Length.Percent(75);
            canvas.Align.JustifyContent = Justify.Center;

            canvas.DefaultVisibility = DisplayKit.Enums.CanvasVisibility.Hidden;

            DisplayText roleName = canvas.AddText("name");
            roleName.Text.Font = FontType.RobotoMedium;
            roleName.Text.FontSize = 20;
            roleName.Text.Color = Color.white;
            roleName.Text.Align = TextAnchor.MiddleCenter;

            DisplayText roleDesc = canvas.AddText("desc");
            roleDesc.Text.Font = FontType.RobotoLight;
            roleDesc.Text.FontSize = 20;
            roleDesc.Text.Color = Color.white;
            roleDesc.Text.Align = TextAnchor.MiddleCenter;
            canvas.Spawn(player.ReferenceHub);

            return new ShowingMessageElement(player, canvas,roleName,roleDesc);
        }


        private ShowingMessageElement(Player player, DisplayCanvas canvas,DisplayText roleName, DisplayText roleDesc)
        {
            Player = player;
            Canvas = canvas;
            RoleName = roleName;
            RoleDescription = roleDesc;
        }

        private void Show()
        {
            if (Canvas == null) throw new ArgumentNullException(nameof(Canvas));


            KECustomRole role = KECustomRole.Get(Player).FirstOrDefault();
            KELog.Debug("role = "+role);
            if (role == null)
            {
                Canvas.Hide();
                return;
            }


            StringBuilder sb = StringBuilderPool.Pool.Get();
            role.GetName(Player, sb);
            RoleName.Content = sb.ToString();
            sb.Clear();

            role.GetDescription(Player, sb);

            if (RoleDescription.Content != sb.ToString())
            {
                RoleDescription.Content = sb.ToString();
            }

            StringBuilderPool.Pool.Return(sb);

            KELog.Debug("showing");
            Canvas.Show();
        }

        public void ShowAfterHide()
        {
            Show();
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


        public void UpdateLanguage()
        {
            if (Timing.IsRunning(_coroutineHandle))
            {
                Show();
            }
        }

        public void Dispose()
        {
            Canvas?.Destroy();
        }
    }
}
