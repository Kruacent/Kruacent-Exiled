using DisplayKit.Elements;
using KruacentExiled.Display;
using UnityEngine;
using UnityEngine.UIElements;

namespace KruacentExiled.Misc.Features.LastHuman
{
    internal class DisplayLastHumanElement : TimedDisplayElement
    {
        protected override DisplayCanvas CreateCanvas(string message)
        {
            DisplayCanvas canvas = DisplayCanvas.Create();
            canvas.Position.Position = Position.Absolute;
            canvas.Position.Top = Length.Percent(15f);
            canvas.Size.Width = Length.Percent(100f);

            DisplayText text = canvas.AddText(message);
            text.Text.Align = TextAnchor.MiddleCenter;
            text.Text.Color = Color.white;
            text.Text.FontSize = 20f;

            return canvas;
        }
    }
}
