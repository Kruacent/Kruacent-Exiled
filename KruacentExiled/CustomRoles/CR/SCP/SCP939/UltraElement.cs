using DisplayKit.Elements;
using Exiled.API.Enums;
using Exiled.API.Features;
using KE.Utils.API.Features;
using KruacentExiled.CustomRoles.CustomSCPTeam;
using KruacentExiled.Display;
using MEC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UIElements;

namespace KruacentExiled.CustomRoles.CR.SCP.SCP939
{
    internal class UltraElement : IElement
    {
        public Player Player { get; }

        public DisplayCanvas Canvas { get; }

        private CoroutineHandle _coroutineHandle;

        private DisplayText[] Zones { get; }
        private static ZoneType[] _array = null;

        public static UltraElement Create(Player player)
        {
            DisplayCanvas canvas = DisplayCanvas.Create();
            canvas.Position.Position = Position.Absolute;
            canvas.Position.Right = Length.Percent(5);
            canvas.Position.Top = Length.Percent(30);
            canvas.Flex.Direction = FlexDirection.Column;

            if(_array == null)
            {
                _array = Enum.GetValues(typeof(ZoneType)).ToArray<ZoneType>();
            }
            DisplayText[] texts = new DisplayText[_array.Length];

            DisplayText text;
            for (int i = 0; i < texts.Length; i++)
            {
                text = canvas.AddText(GetContent(_array[i]));
                text.Text.Color = Color.white;
                text.Text.FontSize = 18;
                text.Text.Align = TextAnchor.MiddleRight;
                texts[i] = text;
            }

            canvas.Spawn(player.ReferenceHub);

            return new UltraElement(player, canvas, texts);
        }


        private UltraElement(Player player, DisplayCanvas canvas, DisplayText[] zones)
        {
            Player = player;
            Canvas = canvas;
            Zones = zones;

            _coroutineHandle = Timing.RunCoroutine(Update());
            ForceUpdate();
        }

        

        private IEnumerator<float> Update()
        {
            yield return Timing.WaitForSeconds(5);
            while (true)
            {
                ForceUpdate();
                yield return Timing.WaitForSeconds(Ultra.UpdateCooldown);
            }
        }

        public void ForceUpdate()
        {
            for (int i = 0; i < Zones.Length; i++)
            {
                DisplayText text = Zones[i];
                ZoneType zone = _array[i];

                text.Content = GetContent(zone);


            }
        }

        private static string GetContent(ZoneType zone)
        {
            return GetPlayerInZone(zone) + " " + zone.ToString();
        }
        private static int GetPlayerInZone(ZoneType zone)
        {
            return Player.Enumerable.Count(p => !SCPTeam.IsSCP(p.ReferenceHub) && p.IsAlive && p.Zone == zone);
        }

        public void Dispose()
        {
            Timing.KillCoroutines(_coroutineHandle);
            Canvas?.Destroy();
        }
    }
}
