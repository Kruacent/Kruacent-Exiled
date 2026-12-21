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
    internal class Remove : ICommand
    {
        public string Command => "remove";

        public string[] Aliases => new string[0];

        public string Description => "remove every display";

        public bool Execute(ArraySegment<string> arguments, ICommandSender sender, out string response)
        {


            if (!Player.TryGet(sender, out Player player))
            {
                response = "wrong player";
                return false;
            }

            DisplayTests.DestroyAll();

            response = "ok";
            return true;

        }
    }
}
