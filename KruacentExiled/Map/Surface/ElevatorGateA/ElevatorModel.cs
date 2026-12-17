using AdminToys;
using Exiled.API.Features.Toys;
using KE.Utils.API.Features.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UserSettings.ServerSpecific;

namespace KruacentExiled.Map.Surface.ElevatorGateA
{
    public class ElevatorModel : ModelBase, IContainPanel
    {
        public InteractableToy I_button { get; private set; }
        public PrimitiveObjectToy button { get; private set; }
        protected override void CreateModel(Transform parent)
        {
            // This code was auto-generated

            var ElevatorCabin = CreatePrimitive(
                parent,
                AdminToys.PrimitiveToyType.Sphere,
                new Vector3(0f, 0f, 0f),
                new Quaternion(0f, 0f, 0f, 1f),
                new Vector3(1f, 1f, 1f),
                new Color32(0, 0, 0, 0),
                0
            );
            ElevatorCabin.PrimitiveFlags = PrimitiveFlags.None;

            var panel = CreatePrimitive(
                ElevatorCabin.transform,
                AdminToys.PrimitiveToyType.Sphere,
                new Vector3(0f, 0f, 1.663f),
                new Quaternion(0f, 0f, 0f, 1f),
                new Vector3(1f, 1f, 1f),
                new Color32(0, 0, 0, 0),
                0
            );
            panel.PrimitiveFlags = PrimitiveFlags.None;

            var poteau = CreatePrimitive(
            panel.transform,
            AdminToys.PrimitiveToyType.Cube,
            new Vector3(0f, 0.757f, 0f),
            new Quaternion(0f, 0f, 0f, 1f),
            new Vector3(0.15f, 1.3f, 0.15f),
            new Color32(255, 255, 255, 255),
            0

        );

            var panneau = CreatePrimitive(
            panel.transform,
            AdminToys.PrimitiveToyType.Cube,
            new Vector3(0f, 1.397f, 0f),
            new Quaternion(0.3775984f, 0f, 0f, 0.9259695f),
            new Vector3(1f, 1f, 0.15f),
            new Color32(255, 255, 255, 255),
            0

        );

            button = CreatePrimitive(
            panel.transform,
            AdminToys.PrimitiveToyType.Cube,
            new Vector3(0f, 1.419f, 0f),
            new Quaternion(0.3775984f, 0f, 0f, 0.9259695f),
            new Vector3(0.8f, 0.8f, 0.15f),
            new Color32(255, 255, 255, 255),
            0

        );

            I_button = CreateInteractable(
            panel.transform,
            new Vector3(0f, 1.46f, -0.042f),
            new Quaternion(0.3775984f, 0f, 0f, 0.9259695f),
            new Vector3(0.8f, 0.8f, 0.15f),
            InvisibleInteractableToy.ColliderShape.Box
        );

            var top = CreatePrimitive(
                ElevatorCabin.transform,
                AdminToys.PrimitiveToyType.Sphere,
                new Vector3(0f, 5f, 0f),
                new Quaternion(0f, 0f, 0f, 1f),
                new Vector3(1f, 1f, 1f),
                new Color32(0, 0, 0, 0)
            );
            top.PrimitiveFlags = PrimitiveFlags.None;

            var right = CreatePrimitive(
            top.transform,
            AdminToys.PrimitiveToyType.Cube,
            new Vector3(1.666667f, 0f, 0f),
            new Quaternion(0f, 0f, 0f, 1f),
            new Vector3(1.666667f, 0.2f, 5f),
            new Color32(255, 255, 255, 255),
            0

        );

            var left = CreatePrimitive(
            top.transform,
            AdminToys.PrimitiveToyType.Cube,
            new Vector3(-1.666667f, 0f, 0f),
            new Quaternion(0f, 0f, 0f, 1f),
            new Vector3(1.666667f, 0.2f, 5f),
            new Color32(255, 255, 255, 255),
            0

        );

            var up = CreatePrimitive(
            top.transform,
            AdminToys.PrimitiveToyType.Cube,
            new Vector3(0f, 0f, 1.666667f),
            new Quaternion(0f, 0f, 0f, 1f),
            new Vector3(1.666667f, 0.2f, 1.666667f),
            new Color32(255, 255, 255, 255),
            0

        );

            var down = CreatePrimitive(
            top.transform,
            AdminToys.PrimitiveToyType.Cube,
            new Vector3(0f, 0f, -1.666667f),
            new Quaternion(0f, 0f, 0f, 1f),
            new Vector3(1.666667f, 0.2f, 1.666667f),
            new Color32(255, 255, 255, 255),
            0

        );

            var Spot_Light = CreatePrimitive(
                top.transform,
                AdminToys.PrimitiveToyType.Sphere,
                new Vector3(0f, -0.18f, 1.57f),
                new Quaternion(0.7071068f, 0f, 0f, 0.7071068f),
                new Vector3(1f, 1f, 1f),
                new Color32(0, 0, 0, 0)
            );
            Spot_Light.PrimitiveFlags = PrimitiveFlags.None;

            var bottom = CreatePrimitive(
                ElevatorCabin.transform,
                AdminToys.PrimitiveToyType.Sphere,
                new Vector3(0f, 0f, 0f),
                new Quaternion(0f, 0f, 0f, 1f),
                new Vector3(1f, 1f, 1f),
                new Color32(0, 0, 0, 0)
            );
            bottom.PrimitiveFlags = PrimitiveFlags.None;

            var floor = CreatePrimitive(
            bottom.transform,
            AdminToys.PrimitiveToyType.Cube,
            new Vector3(0f, 0f, 0f),
            new Quaternion(0f, 0f, 0f, 1f),
            new Vector3(5f, 0.2f, 5f),
            new Color32(255, 255, 255, 255),
            0

        );

            var fence = CreatePrimitive(
                bottom.transform,
                AdminToys.PrimitiveToyType.Sphere,
                new Vector3(0f, 0f, 0f),
                new Quaternion(0f, 0f, 0f, 1f),
                new Vector3(1f, 1f, 1f),
                new Color32(0, 0, 0, 0)
            );
            fence.PrimitiveFlags = PrimitiveFlags.None;

            var pillar1 = CreatePrimitive(
            fence.transform,
            AdminToys.PrimitiveToyType.Cube,
            new Vector3(-2.3f, 2.5f, -2.3f),
            new Quaternion(0f, 0f, 0f, 1f),
            new Vector3(0.1f, 4.9f, 0.1f),
            new Color32(255, 255, 255, 255),
            0

        );

            var pillar2 = CreatePrimitive(
            fence.transform,
            AdminToys.PrimitiveToyType.Cube,
            new Vector3(-2.3f, 0.79f, -0.9f),
            new Quaternion(0f, 0f, 0f, 1f),
            new Vector3(0.1f, 1.4798f, 0.1f),
            new Color32(255, 255, 255, 255),
            0

        );

            var pillar3 = CreatePrimitive(
            fence.transform,
            AdminToys.PrimitiveToyType.Cube,
            new Vector3(-2.3f, 0.79f, 0.9f),
            new Quaternion(0f, 0f, 0f, 1f),
            new Vector3(0.1f, 1.4798f, 0.1f),
            new Color32(255, 255, 255, 255),
            0

        );

            var pillar4 = CreatePrimitive(
            fence.transform,
            AdminToys.PrimitiveToyType.Cube,
            new Vector3(-2.3f, 2.5f, 2.3f),
            new Quaternion(0f, 0f, 0f, 1f),
            new Vector3(0.1f, 4.9f, 0.1f),
            new Color32(255, 255, 255, 255),
            0

        );

            var pillar5 = CreatePrimitive(
            fence.transform,
            AdminToys.PrimitiveToyType.Cube,
            new Vector3(2.3f, 2.5f, -2.3f),
            new Quaternion(0f, 0f, 0f, 1f),
            new Vector3(0.1f, 4.9f, 0.1f),
            new Color32(255, 255, 255, 255),
            0

        );

            var pillar6 = CreatePrimitive(
            fence.transform,
            AdminToys.PrimitiveToyType.Cube,
            new Vector3(2.3f, 0.79f, 0f),
            new Quaternion(0f, 0f, 0f, 1f),
            new Vector3(0.1f, 1.4798f, 0.1f),
            new Color32(255, 255, 255, 255),
            0

        );

            var pillar8 = CreatePrimitive(
            fence.transform,
            AdminToys.PrimitiveToyType.Cube,
            new Vector3(2.3f, 2.5f, 2.3f),
            new Quaternion(0f, 0f, 0f, 1f),
            new Vector3(0.1f, 4.9f, 0.1f),
            new Color32(255, 255, 255, 255),
            0

        );

            var pillar9 = CreatePrimitive(
            fence.transform,
            AdminToys.PrimitiveToyType.Cube,
            new Vector3(0f, 0.79f, 2.3f),
            new Quaternion(0f, 0f, 0f, 1f),
            new Vector3(0.1f, 1.4798f, 0.1f),
            new Color32(255, 255, 255, 255),
            0

        );

            var pillar10 = CreatePrimitive(
            fence.transform,
            AdminToys.PrimitiveToyType.Cube,
            new Vector3(-0.9f, 0.79f, -2.3f),
            new Quaternion(0f, 0f, 0f, 1f),
            new Vector3(0.1f, 1.4798f, 0.1f),
            new Color32(255, 255, 255, 255),
            0

        );

            var pillar11 = CreatePrimitive(
            fence.transform,
            AdminToys.PrimitiveToyType.Cube,
            new Vector3(0.9f, 0.79f, -2.3f),
            new Quaternion(0f, 0f, 0f, 1f),
            new Vector3(0.1f, 1.4798f, 0.1f),
            new Color32(255, 255, 255, 255),
            0

        );

            var fenceback = CreatePrimitive(
            fence.transform,
            AdminToys.PrimitiveToyType.Cube,
            new Vector3(0f, 1.439f, 2.3f),
            new Quaternion(0f, 0f, 0f, 1f),
            new Vector3(5f, 0.2f, 0.2f),
            new Color32(255, 255, 255, 255),
            0

        );

            var fenceright = CreatePrimitive(
            fence.transform,
            AdminToys.PrimitiveToyType.Cube,
            new Vector3(2.3f, 1.439f, 0f),
            new Quaternion(0f, 0f, 0f, 1f),
            new Vector3(0.2f, 0.2f, 5f),
            new Color32(255, 255, 255, 255),
            0

        );

            var fenceleft1 = CreatePrimitive(
            fence.transform,
            AdminToys.PrimitiveToyType.Cube,
            new Vector3(-2.3f, 1.439f, 1.6f),
            new Quaternion(0f, 0f, 0f, 1f),
            new Vector3(0.2f, 0.2f, 1.7f),
            new Color32(255, 255, 255, 255),
            0

        );

            var fenceleft2 = CreatePrimitive(
            fence.transform,
            AdminToys.PrimitiveToyType.Cube,
            new Vector3(-2.3f, 1.439f, -1.6f),
            new Quaternion(0f, 0f, 0f, 1f),
            new Vector3(0.2f, 0.2f, 1.7f),
            new Color32(255, 255, 255, 255),
            0

        );

            var fencefront1 = CreatePrimitive(
            fence.transform,
            AdminToys.PrimitiveToyType.Cube,
            new Vector3(1.6f, 1.439f, -2.35f),
            new Quaternion(0f, 0f, 0f, 1f),
            new Vector3(1.7f, 0.2f, 0.2f),
            new Color32(255, 255, 255, 255),
            0

        );

            var fencefront2 = CreatePrimitive(
            fence.transform,
            AdminToys.PrimitiveToyType.Cube,
            new Vector3(-1.6f, 1.439f, -2.3f),
            new Quaternion(0f, 0f, 0f, 1f),
            new Vector3(1.7f, 0.2f, 0.2f),
            new Color32(255, 255, 255, 255),
            0

        );

            var waypoint = CreateWaypoint(
            ElevatorCabin.transform,
            new Vector3(0f, 3.96f, 0f),
            new Quaternion(0f, 0f, 0f, 1f),
            new Vector3(4.9f, 7.870179f, 4.9f)
        );
            waypoint.VisualizeBounds = false;
            I_button.Base.OnInteracted += Base_OnInteracted;
        }

        public override void Destroy(Transform parent)
        {
            I_button.Base.OnInteracted -= Base_OnInteracted;
            base.Destroy(parent);
        }


        public event Action SendingElevator = delegate { };

        private void Base_OnInteracted(ReferenceHub obj)
        {
            SendingElevator?.Invoke();
        }

        public void ChangeColor(Color newColor)
        {
            button.NetworkMaterialColor = newColor;
        }
    }
}
