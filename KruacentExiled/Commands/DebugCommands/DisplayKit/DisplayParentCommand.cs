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
    internal class DisplayParentCommand : KEParentCommand
    {
        public override string Command => "display";

        public override string[] Aliases => new string[0];

        public override string Description => "test the displays";

        public override void LoadGeneratedCommands()
        {
            RegisterCommand(new Remove());
            RegisterCommand(new Add());
        }
    }
}
