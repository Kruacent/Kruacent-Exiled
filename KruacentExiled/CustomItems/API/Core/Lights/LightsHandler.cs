using Exiled.API.Features;
using Exiled.CustomItems.API.Features;
using InventorySystem.Items.Pickups;
using KE.Utils.API.Features;
using KE.Utils.API.Interfaces;
using KruacentExiled.CustomItems.API.Interface;
using LabApi.Features.Wrappers;
using System;
using UnityEngine;

namespace KruacentExiled.CustomItems.API.Core.Lights
{

    /// <summary>
    /// Spawn a <see cref="LightSourceToy"/> at the pickup of any <see cref="ILumosItem"/>
    /// </summary>
    internal class LightsHandler : IUsingEvents
    {

        /// <summary>
        /// The intensity of the <see cref="LightSourceToy"/>
        /// </summary>
        public static float Intensity { get; set; } = .5f;
        public void SubscribeEvents()
        {
            ItemPickupBase.OnPickupAdded += AddPickup;
        }

        public void UnsubscribeEvents()
        {
            ItemPickupBase.OnPickupAdded -= AddPickup;
        }


        public static void AddPickup(ItemPickupBase pickup)
        {
            if (CustomItem.TryGet(Exiled.API.Features.Pickups.Pickup.Get(pickup), out CustomItem item) && item is ILumosItem li)
            {
                ForceAddLight(pickup, li.Color);
            }

        }


        internal static void ForceAddLight(ItemPickupBase pickup,Color color)
        {
            KELog.Debug("light");
            var light = LightSourceToy.Create(pickup.transform, false);
            try
            {
                light.Color = color;
                light.Parent = pickup.transform;
                light.Transform.localPosition = Vector3.zero;
                light.Intensity = Intensity;
                light.MovementSmoothing = 0;
                light.Spawn();
            }
            catch(Exception e)
            {
                Log.Error(e);
            }
            
            


            KELog.Debug("parent = " + light.Transform.parent.name);

        }
    }
}
