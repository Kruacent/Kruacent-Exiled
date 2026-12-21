using CommandSystem;
using Effects.Outlines;
using Exiled.API.Features;
using Exiled.API.Features.Pickups;
using KE.Utils.API.Commands;
using KE.Utils.API.Features;
using KruacentExiled.CustomRoles.API.Features;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace KruacentExiled.Commands.DebugCommands.Outline
{
    [CommandHandler(typeof(RemoteAdminCommandHandler))]
    internal class OutlinePickup : KECommand
    {
        public override string Command => "OutlinePickup";

        public override string[] Aliases => new string[0];

        public override string Description => "create a pickup with an outline";

        public override string[] Usage => new string[0];

        public override bool ExecuteCommand(ArraySegment<string> arguments, ICommandSender sender, out string response)
        {

            if (!Player.TryGet(sender, out Player player))
            {
                response = "no player";
                return false;
            }


            Pickup pickup = Pickup.CreateAndSpawn(InventorySystem.Items.ItemType.Painkillers, player.Position);
            OutlineEffect effect = new OutlineEffect(0,50, Color.green, 5, 0, true, false, null);

            if (pickup.Base.OutlineController == null)
            {
                pickup.Base.OutlineController = pickup.GameObject.AddComponent<OutlineEffectController>();
                pickup.Base.OutlineController.RegisterRenderers(pickup.Base.Renderers);
            }



            if(pickup.GameObject.TryGetComponent<OutlineEffectController>(out var comp))
            {
                KELog.Debug("found controller");
            }




            response = "ok";
            return pickup.Base.TryAddOutlineEffect(effect);

        }
    }
}
