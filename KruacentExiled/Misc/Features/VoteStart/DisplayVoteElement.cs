using System;
using System.Collections.Generic;
using DisplayKit.Elements;
using DisplayKit.Enums;
using Exiled.API.Features;
using LabApi.Events.Arguments.PlayerEvents;
using LabApi.Features.Extensions.DisplayKit;
using MEC;
using UnityEngine;
using UnityEngine.UIElements;

namespace KruacentExiled.Misc.Features.VoteStart
{
    public class DisplayVoteElement : IDisposable
    {
        private class VoteDisplay
        {
            public DisplayCanvas Canva;
            public DisplayText Text;
        }

        private Dictionary<Player, VoteDisplay> _playersCanvas = new Dictionary<Player, VoteDisplay>();

        public void CreateCanvas(Player p)
        {
            if(_playersCanvas.ContainsKey(p)) return;

            DisplayCanvas canvas = DisplayCanvas.Create();
            canvas.Position.Position = Position.Absolute;
            canvas.Position.Top = Length.Percent(75f);
            canvas.Size.Width = Length.Percent(100f);

            DisplayText text = canvas.AddText(MainPlugin.Instance.vote.GetPlayers(p));
            text.Text.Align = TextAnchor.MiddleCenter;
            text.Text.Color = Color.white;
            text.Text.FontSize = 16f;

            canvas.Spawn(p.ReferenceHub);
            _playersCanvas[p] = new VoteDisplay { Canva = canvas, Text = text };

            Update();
        }

        public void RemoveCanvas(Player p)
        {
            if (!_playersCanvas.TryGetValue(p, out VoteDisplay d)) return;
            d.Canva.Destroy();

            _playersCanvas.Remove(p);
        }

        public void Update()
        {
            foreach (var keyValue in _playersCanvas)
            {
                string content = MainPlugin.Instance.vote.GetPlayers(keyValue.Key);
                keyValue.Value.Text.Content = content;
            }
        }

        /// <inheritdoc />
        public void Dispose()
        {
            foreach (VoteDisplay vd in _playersCanvas.Values)
            {
                vd.Canva.Destroy();
            }

            _playersCanvas.Clear();
        }
    }
}
