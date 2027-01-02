using Exiled.API.Enums;
using Exiled.API.Features;
using LabApi.Features.Wrappers;
using Mirror;
using UnityEngine;

namespace KruacentExiled.Map.Others.LobbyRoom
{
    internal class LobbyBuilder
    {
        private readonly Transform _parent;
        private readonly LobbyActions _actions;
        private readonly LobbyMusic _music;
        public LobbyBuilder(Transform parent, LobbyActions actions, LobbyMusic music)
        {
            _parent = parent;
            _actions = actions;
            _music = music;
        }

        public void Primitive(PrimitiveType type, Vector3 position, Vector3 rotation, Vector3 scale, Color color, bool collidable, bool isStatic)
        {
            PrimitiveObjectToy toy = PrimitiveObjectToy.Create(position, Quaternion.Euler(rotation), scale, _parent, false);
            toy.IsStatic = isStatic;
            toy.Type = type;
            toy.Color = color;

            if (collidable)
            {
                toy.Flags = AdminToys.PrimitiveFlags.Visible | AdminToys.PrimitiveFlags.Collidable;
            }
            else
            {
                toy.Flags = AdminToys.PrimitiveFlags.Visible;
            }

            toy.Spawn();
        }

        public void Light(Vector3 position, Color color, float intensity, float range, bool isStatic)
        {
            LightSourceToy light = LightSourceToy.Create(position, Quaternion.identity, Vector3.one, _parent, false);
            light.IsStatic = isStatic;
            light.Type = LightType.Point;
            light.Color = color;
            light.Intensity = intensity;
            light.Range = range;
            light.ShadowType = LightShadows.None;
            light.Spawn();
        }

        public void Text(Vector3 position, Vector3 rotation, Vector3 scale, string text, bool isStatic)
        {
            TextToy toy = TextToy.Create(position, Quaternion.Euler(rotation), scale, _parent, false);
            toy.IsStatic = isStatic;
            toy.TextFormat = text;
            toy.Spawn();
        }

        public void Target(Vector3 position, float yaw)
        {
            AdminToys.ShootingTarget target = Object.Instantiate(Exiled.API.Features.Toys.ShootingTargetToy.DboyShootingTargetPrefab, _parent);
            target.transform.localPosition = position;
            target.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
            NetworkServer.Spawn(target.gameObject);
        }

        public void Workstation(Vector3 position, float yaw)
        {
            GameObject prefab = PrefabHelper.GetPrefab(PrefabType.WorkstationStructure);
            SpawnGameObject(prefab, position, yaw);
        }

        public void Capybara(Vector3 position, float yaw)
        {
            GameObject prefab = PrefabHelper.GetPrefab(PrefabType.CapybaraToy);
            SpawnGameObject(prefab, position, yaw);
        }

        public void Interactable(Vector3 position, Vector3 rotation, Vector3 size, string action, float duration)
        {
            InteractableToy toy = InteractableToy.Create(position, Quaternion.Euler(rotation), size, _parent, false);
            toy.InteractionDuration = duration;
            toy.Spawn();
            _actions.AddButton(toy, action);
        }

        public void Speaker(Vector3 position)
        {
            _music.AddSpeaker(_parent.TransformPoint(position));
        }

        private void SpawnGameObject(GameObject prefab, Vector3 position, float yaw)
        {
            GameObject workstation = Object.Instantiate(prefab, _parent);
            workstation.transform.localPosition = position;
            workstation.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
            NetworkServer.Spawn(workstation);
        }
    }
}
