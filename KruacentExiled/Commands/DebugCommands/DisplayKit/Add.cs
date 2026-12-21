using CommandSystem;
using Exiled.API.Features;
using KE.Utils.API.Commands;
using KruacentExiled.CustomRoles.CR.Human;
using KruacentExiled.Display;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KruacentExiled.Commands.DebugCommands.DisplayKit
{
    [CommandHandler(typeof(RemoteAdminCommandHandler))]
    internal class Add : KECommand
    {
        public override string Command => "add";

        public override string[] Aliases => new string[0];

        public override string Description => "add test display";

        public override string[] Usage => new string[0];

        public override bool ExecuteCommand(ArraySegment<string> arguments, ICommandSender sender, out string response)
        {


            if (!Player.TryGet(sender, out Player player))
            {
                response = "wrong player";
                return false;
            }

            DisplayTests.ShowDisplay();

            response = "ok";
            return true;

        }
    }
}
