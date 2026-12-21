using DisplayKit.Elements;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UIElements;

namespace KruacentExiled.Display
{
    public static class DisplayTests
    {

        private static HashSet<DisplayCanvas> canvas = new HashSet<DisplayCanvas>();
        
        public static DisplayCanvas ShowDisplay()
        {
            DisplayCanvas displayCanvas = DisplayCanvas.Create();

            displayCanvas.DefaultVisibility = DisplayKit.Enums.CanvasVisibility.Visible;
            displayCanvas.Background.Color = new Color(0,0,0,0.8f);

            


            DisplayText text = displayCanvas.AddText("soucisse");
            text.Text.Color = Color.white;
            text.Text.Align = TextAnchor.MiddleCenter;

            



            displayCanvas.Align.AlignItems = Align.Center;
            displayCanvas.Align.JustifyContent = Justify.SpaceEvenly;
            displayCanvas.Spawn();

            canvas.Add(displayCanvas);
            return displayCanvas;
        }


        public static void DestroyAll()
        {
            foreach(DisplayCanvas canva in canvas.ToList())
            {
                Destroy(canva);
            }
        }


        public static void Destroy(DisplayCanvas canva)
        {
            if (canvas.Contains(canva))
            {
                canva.Destroy();
                canvas.Remove(canva);
            }
        }
    }
}
