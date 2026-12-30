using DisplayKit.Elements;
using Exiled.API.Features;
using MEC;
using System.Collections.Generic;

namespace KruacentExiled.Display
{
    public abstract class TimedDisplayElement
    {
        private class TimedDisplay
        {
            public DisplayCanvas Canva;
            public CoroutineHandle Timer;
        }

        private readonly Dictionary<Player, TimedDisplay> _playersCanvas = new Dictionary<Player, TimedDisplay>();

        protected abstract DisplayCanvas CreateCanvas(string message);

        public bool IsShown(Player p)
        {
            return _playersCanvas.ContainsKey(p);
        }

        public void Show(Player p, string message, float duration)
        {
            Hide(p);

            DisplayCanvas canvas = CreateCanvas(message);
            canvas.Spawn(p.ReferenceHub);

            _playersCanvas[p] = new TimedDisplay { Canva = canvas, Timer = Timing.RunCoroutine(HideAfter(p, duration)) };
        }

        public void Hide(Player p)
        {
            if (!_playersCanvas.TryGetValue(p, out TimedDisplay d)) return;
            Timing.KillCoroutines(d.Timer);
            d.Canva.Destroy();

            _playersCanvas.Remove(p);
        }

        private IEnumerator<float> HideAfter(Player p, float duration)
        {
            yield return Timing.WaitForSeconds(duration);
            Hide(p);
        }
    }
}
