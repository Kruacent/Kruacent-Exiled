using CommandSystem;
using Exiled.API.Features;
using KE.Utils.API.Commands;
using KruacentExiled.CustomRoles.API.Features;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KruacentExiled.Commands.DebugCommands
{
    [CommandHandler(typeof(RemoteAdminCommandHandler))]
    internal class UseAbility : KECommand
    {
        public override string Command => "UseAbility";

        public override string[] Aliases => new string[0];

        public override string Description => "use current ability";

        public override string[] Usage => new string[0];

        public override bool ExecuteCommand(ArraySegment<string> arguments, ICommandSender sender, out string response)
        {

            if(!Player.TryGet(sender,out Player player))
            {
                response = "no player";
                return false;
            }

            KEAbilities.UseSelected(player);

            response = "ok";
            return true;

        }
    }
}
