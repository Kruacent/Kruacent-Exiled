using DisplayKit.Elements;
using KE.Utils.API.Features;
using LabApi.Features.Extensions.DisplayKit;
using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace KruacentExiled.Misc.Features.DisplayPluginVersion
{
    internal class DisplayServerInformationElement : IDisposable
    {
        private class ServerInformation
        {
            public DisplayCanvas Canva;
            public DisplayText Version;
            public DisplayText Debug;
            public DisplayText Timer;
        }

        private ServerInformation serverInformation;

        public void CreateCanva()
        {
            DisplayCanvas canvas = DisplayCanvas.Create();
            canvas.Position.Position = Position.Absolute;
            canvas.Position.Top = Length.Percent(95f);
            canvas.Size.Width = Length.Percent(100f);
            canvas.Flex.Direction = FlexDirection.Row;
            canvas.Align.JustifyContent = Justify.Center;

            DisplayText version = canvas.AddText("");
            version.Text.Color = Color.white;
            version.Text.FontSize = 20f;

            DisplayText debug = canvas.AddText("");
            debug.Text.Color = Color.white;
            debug.Text.FontSize = 20f;
            debug.Spacing.MarginLeft = 20f;
            debug.Spacing.MarginRight = 20f;

            DisplayText timer = canvas.AddText("Lobby time : 0 minute");
            timer.Text.Color = Color.white;
            timer.Text.FontSize = 20f;


            serverInformation = new ServerInformation { Canva = canvas, Version = version, Debug = debug, Timer = timer };
        }

        public void Spawn()
        {
            serverInformation.Canva.Spawn();
        }

        public void SetVersion(string version)
        {
            if (version == null) return;

            serverInformation.Version.Content = version;
            KELog.Debug(serverInformation.Version.Content);
        }

        public void SetDebug(bool debugActive)
        {
            string debugText = "";

            if(debugActive)
            {
                debugText = "Debug";
                serverInformation.Debug.Text.Color = Color.lightGoldenRod;
            } else
            {
                serverInformation.Debug.Text.Color = Color.white;
                serverInformation.Debug.Spacing.MarginLeft = 0f;
                serverInformation.Debug.Spacing.MarginRight = 0f;
            }

            serverInformation.Debug.Content = debugText;
            KELog.Debug(serverInformation.Debug.Content);
        }

        public void SetTimer(string time)
        {
            if(time == null) return;

            serverInformation.Timer.Content = time;
            KELog.Debug(serverInformation.Timer.Content);
        }

        /// <inheritdoc />
        public void Dispose()
        {
            if (serverInformation == null) return;

            serverInformation.Canva.Destroy();
            serverInformation = null;
        }
    }
}
