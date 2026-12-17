using Exiled.API.Enums;
using Exiled.API.Features.Spawn;
using Exiled.Events.EventArgs.Map;
using InventorySystem.Items;
using KruacentExiled.CustomItems.API.Enum;
using KruacentExiled.CustomItems.API.Features;
using KruacentExiled.CustomItems.API.Interface;
using KruacentExiled.CustomItems.Items.ItemEffects;
using System.Collections.Generic;

namespace KruacentExiled.CustomItems.Items
{
    public class SmokeGrenade : KECustomGrenade, ISwitchableEffect,IViolentItem
    {
        protected override Dictionary<string, Dictionary<string, string>> SetTranslation()
        {
            return new Dictionary<string, Dictionary<string, string>>()
            {
                ["en"] = new Dictionary<string, string>()
                {
                    [TranslationKeyName] = "Smoke Grenade",
                    [TranslationKeyDesc] = "We finally put your grandma inside this thing ! Don't throw it or she will get out !",
                },
                ["fr"] = new Dictionary<string, string>()
                {
                    [TranslationKeyName] = "Fumigène",
                    [TranslationKeyDesc] = "Fait beaucoup de fumée",
                },
            };
        }
        public bool IsViolent => false;
        public override ItemType ItemType => ItemType.GrenadeFlash;
        public override string Name { get; set; } = "Smoke Grenade";
        public override float Weight { get; set; } = 0.65f;
        public override float FuseTime => 3f;
        public override bool ExplodeOnCollision => false;
        public override ItemRank Rank { get; } = ItemRank.Basic;
        public UnityEngine.Color Color { get; set; } = UnityEngine.Color.black;
        public CustomItemEffect Effect { get; set; }
        public override SpawnProperties SpawnProperties { get; set; } = new KESpawnProperties()
        {
            Limit = 2,
            RoomSpawnPoints = new List<RoomSpawnPoint>
            {
                new RoomSpawnPoint()
                {
                    Room = RoomType.HczStraightPipeRoom,
                    Chance = 35
                },

                new RoomSpawnPoint()
                {
                    Room = RoomType.SurfaceExterior,
                    Offset = new UnityEngine.Vector3(13.5f, 299.8f, -24f),
                    Chance = 35
                }
            },
        };

        public SmokeGrenade()
        {
            Effect = new SmokeGrenadeEffect();
        }

        protected override void OnExplodingGrenade(ExplodingGrenadeEventArgs ev)
        {
            Effect.Effect(ev);
            ev.TargetsToAffect.Clear();
        }

        protected override void SubscribeEvents()
        {
            base.SubscribeEvents();
        }

        protected override void UnsubscribeEvents()
        {
            base.UnsubscribeEvents();
        }
    }
}