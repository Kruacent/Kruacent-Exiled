using CommandSystem;
using Exiled.API.Features;
using KE.Utils.API.Commands;
using KruacentExiled.CustomRoles.API.Features;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KruacentExiled.Commands.DebugCommands.Abilities
{
    [CommandHandler(typeof(RemoteAdminCommandHandler))]
    internal class MoveUp : KECommand
    {
        public override string Command => "MoveUp";

        public override string[] Aliases => new string[0];

        public override string Description => "move up on the ability wheel";

        public override string[] Usage => new string[0];

        public override bool ExecuteCommand(ArraySegment<string> arguments, ICommandSender sender, out string response)
        {

            if (!Player.TryGet(sender, out Player player))
            {
                response = "no player";
                return false;
            }

            CustomRoles.MainPlugin.SettingHandler.Up(player);

            response = "ok";
            return true;

        }
    }
}
