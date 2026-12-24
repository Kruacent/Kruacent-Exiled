using Exiled.API.Features;
using KruacentExiled.CustomRoles.API.Features;
using PlayerRoles;
using System.Collections.Generic;
using UnityEngine.Pool;

namespace KruacentExiled.CustomRoles.CR.SCP.SCP939
{
    public class Ultra : KECustomRole
    {
        protected override Dictionary<string, Dictionary<string, string>> SetTranslation()
        {
            return new Dictionary<string, Dictionary<string, string>>()
            {
                ["en"] = new Dictionary<string, string>()
                {
                    [TranslationKeyName] = "Ultra SCP-939",
                    [TranslationKeyDesc] = "You can sense where people are located",
                },
                ["fr"] = new Dictionary<string, string>()
                {
                    [TranslationKeyName] = "Ultra SCP-939",
                    [TranslationKeyDesc] = "Tu sais où est tout le monde",
                },
                ["legacy"] = new Dictionary<string, string>()
                {
                    [TranslationKeyName] = "Ultra SCP-939",
                    [TranslationKeyDesc] = "You can sense where people are located",
                },
            };
        }
        public override bool KeepRoleOnDeath { get; set; } = false;
        public override bool KeepRoleOnChangingRole { get; set; } = false;
        public override float SpawnChance { get; set; } = 100;
        public override int MaxHealth { get; set; } = 2700;

        public override RoleTypeId Role => RoleTypeId.Scp939;

        public const float UpdateCooldown = 60f;

        private Dictionary<Player, UltraElement> _canvas;

        protected override void SubscribeEvents()
        {
            _canvas = DictionaryPool<Player, UltraElement>.Get();
            base.SubscribeEvents();
        }

        protected override void UnsubscribeEvents()
        {
            base.UnsubscribeEvents();
            DictionaryPool<Player, UltraElement>.Release(_canvas);
            _canvas = null;
        }



        protected override void RoleAdded(Player player)
        {
            _canvas[player] = UltraElement.Create(player);
        }


        protected override void RoleRemoved(Player player)
        {
            if(_canvas.TryGetValue(player,out var element))
            {
                element.Dispose();
                _canvas.Remove(player);
            }

        }
    }
}
