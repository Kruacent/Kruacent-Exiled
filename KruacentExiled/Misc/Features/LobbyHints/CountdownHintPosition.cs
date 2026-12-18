using HintServiceMeow.Core.Enum;
using KE.Utils.API.Displays.DisplayMeow.Placements;

namespace KruacentExiled.Misc.Features.LobbyHints
{
    public class CountdownHintPosition : HintPosition
    {
        public override float Xposition => -350;

        public override float Yposition => 82;
        public override string Name => "LobbyCountdown";

        public override HintAlignment HintAlignment => HintAlignment.Left;
    }
}
