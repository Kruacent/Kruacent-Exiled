using DisplayKit.Elements;
using Exiled.API.Features;
using KE.Utils.API.Features;
using KruacentExiled.Display;
using UnityEngine;
using UnityEngine.UIElements;

namespace KruacentExiled.CustomRoles.CR.CustomSCPs.SCP035
{
    internal class HumanCounterElement : IElement, IUpdatable
    {
        public Player Player { get; }

        public DisplayCanvas Canvas { get; }
        public DisplayText Logo { get; }
        public DisplayText Number { get; }

        private int _currentTargetNumber;

        public static HumanCounterElement Create(Player player)
        {
            DisplayCanvas canvas = DisplayCanvas.Create();
            canvas.Position.Position = Position.Absolute;
            canvas.Position.Left = Length.Percent(95);
            canvas.Position.Top = Length.Percent(2);
            canvas.Flex.Direction = FlexDirection.Row;


            DisplayText logo = canvas.AddText("👤"); //need to change with a non emoji
            logo.Text.FontSize = 40;
            logo.Text.Color = Color.white;

            DisplayText number = canvas.AddText("0");
            number.Text.FontSize = 40;
            number.Text.Color = Color.white;

            canvas.Spawn(player.ReferenceHub);


            return new HumanCounterElement(player, canvas,logo,number);
        }


        private HumanCounterElement(Player player, DisplayCanvas canvas, DisplayText logo, DisplayText number)
        {
            Player = player;
            Canvas = canvas;
            Logo = logo;
            Number = number;
        }


        public bool NeedUpdate()
        {
            KELog.Debug($"{RoundSummary.singleton.TargetCount} {RoundSummary.singleton.ExtraTargets} {_currentTargetNumber}");


            return RoundSummary.singleton.TargetCount + RoundSummary.singleton.ExtraTargets != _currentTargetNumber;
        }

        public void Update()
        {
            int targetCount = RoundSummary.singleton.TargetCount + RoundSummary.singleton.ExtraTargets;

            Number.Content = targetCount.ToString();
            _currentTargetNumber = targetCount;
        }


        public void Dispose()
        {
            Canvas?.Destroy();
        }
    }
}
