using DisplayKit.Elements;
using DisplayKit.Enums;
using Exiled.API.Features;
using Exiled.API.Features.Pools;
using Exiled.CustomRoles.API.Features;
using KE.Utils.API.Features;
using KE.Utils.API.Translations;
using KruacentExiled.CustomRoles.API.Features;
using KruacentExiled.Display;
using KruacentExiled.Extensions;
using LabApi.Features.Extensions.DisplayKit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UIElements;
using VoiceChat;

namespace KruacentExiled.CustomRoles.API.HintPositions
{
    /// <summary>
    /// For the display of the current role on the bottom right
    /// </summary>
    internal class CurrentRoleElement : IElement
    {
        /// <inheritdoc/>
        public Player Player { get; }
        /// <inheritdoc/>
        public DisplayCanvas Canvas { get; }
        /// <summary>
        /// The gui text
        /// </summary>
        public DisplayText GUI { get; }
        /// <summary>
        /// The actual role text
        /// </summary>
        public DisplayText CustomRole { get; }
        /// <summary>
        /// the current roles showing
        /// </summary>
        private KECustomRole[] _currentRoles;
        /// <summary>
        /// the current number of role showing
        /// </summary>
        private int _currentNumberRole;

        /// <summary>
        /// Creates a new instance of <see cref="CurrentRoleData"/> and spawn the <see cref="DisplayCanvas"/> to the player
        /// </summary>
        /// <param name="player"></param>
        /// <returns></returns>
        public static CurrentRoleElement Create(Player player)
        {
            DisplayCanvas canvas = DisplayCanvas.Create();

            canvas.SortOrder = 100;
            canvas.Align.AlignItems = Align.Center;
            canvas.Position.Position = Position.Absolute;
            canvas.Position.Bottom = Length.Percent(5);
            canvas.Position.Left = Length.Percent(60);

        
            canvas.DefaultVisibility = DisplayKit.Enums.CanvasVisibility.Hidden;

            DisplayText gui = canvas.AddText("gui");
            gui.Text.Font = FontType.RobotoLight;
            gui.Text.FontSize = 25;
            gui.Text.Color = Color.white;
            gui.Text.Align = TextAnchor.MiddleCenter;


            DisplayText customRole = canvas.AddText("role");
            customRole.Text.Font = FontType.RobotoLight;
            customRole.Text.FontSize = 20;
            customRole.Text.Color = Color.white;
            customRole.Text.Align = TextAnchor.MiddleCenter;


            CurrentRoleElement result = new CurrentRoleElement(player, canvas, gui, customRole);


            canvas.Spawn(player.ReferenceHub);

            return result;
        }



        public const int numberRolePerPlayer = 1;
        private CurrentRoleElement(Player player,DisplayCanvas canvas, DisplayText gui, DisplayText customRole)
        {
            Player = player;
            Canvas = canvas;
            GUI = gui;
            CustomRole = customRole;


            _hidden = true;
            
            _currentRoles = new KECustomRole[numberRolePerPlayer];
            _checkRole = new KECustomRole[numberRolePerPlayer];
            _currentNumberRole = KECustomRole.GetNonAlloc(Player, _currentRoles);

            UpdateLanguage();
            Update(null);
        }

        private KECustomRole[] _checkRole;

        public bool NeedUpdate(Player playerPov)
        {

            int count;
            bool result = false;

            if (playerPov == null || !Player.IsDead)
            {
                count = KECustomRole.GetNonAlloc(Player, _checkRole);
            }
            else
            {
                count = KECustomRole.GetNonAlloc(playerPov, _checkRole);
            }

            KELog.Debug($"count {count} ; currentCount {count}");

            if(count != _currentNumberRole)
            {
                result = true;
            }
            else
            {
                for (int i = 0; i < numberRolePerPlayer; i++)
                {
                    if (_checkRole[i] != _currentRoles[i])
                    {
                        result = true;
                    }
                }
            }

            KELog.Debug("need update? " + result);

            return result;
        }

        private bool _hidden;
        public void Update(Player playerPov)
        {
            Player spectatingPlayer;

            if (playerPov == null || !Player.IsDead)
            {
                spectatingPlayer = Player;
            }
            else
            {
                spectatingPlayer = playerPov;
            }


            int count = KECustomRole.GetNonAlloc(spectatingPlayer, _currentRoles);
            _currentNumberRole = count;
            KELog.Debug("count : " + count);
            if (count == 0)
            {
                if (!_hidden)
                {
                    KELog.Debug("hiding");
                    Canvas.Hide();
                    _hidden = true;
                }
            }
            
            if(count > 0)
            {
                CustomRole.Content = KECustomRole.GetTranslation(Player, _currentRoles[0].TranslationKeyName);
                CustomRole.Text.Color = spectatingPlayer.Role.Color;
                if (_hidden)
                {
                    KELog.Debug("showing");
                    Canvas.Show();
                    _hidden = false;
                }
                
            }
        }


        public void UpdateLanguage()
        {
            KELog.Debug("updated language");
            StringBuilder sb = StringBuilderPool.Pool.Get();
            sb.Append(KECustomRole.GetTranslation(Player, KECustomRole.TranslationGUI))
                .Append(" : ");
            GUI.Content = StringBuilderPool.Pool.ToStringReturn(sb);
        }



        public void Dispose()
        {
            Canvas?.Destroy();
        }


    }
}
