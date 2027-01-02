using Exiled.API.Features;
using Exiled.API.Features.Core.UserSettings;
using KE.Utils.API.Settings.SettingsCategories;
using System;
using System.Collections.Generic;
using UserSettings.ServerSpecific;

namespace KruacentExiled.Misc.Features
{
    internal class VaporizeYourself : MiscFeature
    {
        private const int _headerId = 8010;
        private const int _syncId = 8011;

        private readonly SettingsCategory _setCategory;

        public VaporizeYourself()
        {
            HeaderSetting header = new HeaderSetting(_headerId, "Vaporize Yourself");

            List<SettingBase> settings = new List<SettingBase>()
            {
                new ButtonSetting(_syncId, "The name is self-explanatory", "Vaporize Yourself"),
            };

            _setCategory = new SettingsCategory(header, 1000, settings);
        }

        public override void SubscribeEvents()
        {
            ServerSpecificSettingsSync.ServerOnSettingValueReceived += SafeOnSettingValueReceived;
        }

        public override void UnsubscribeEvents()
        {
            ServerSpecificSettingsSync.ServerOnSettingValueReceived -= SafeOnSettingValueReceived;
        }

        private void SafeOnSettingValueReceived(ReferenceHub hub, ServerSpecificSettingBase settingBase)
        {
            try
            {
                if (settingBase is SSButton buttonSetting && buttonSetting.SettingId == _syncId)
                {
                    Player.Get(hub).Vaporize();
                }
            } catch (Exception e)
            {
                Log.Error(e);
            }
        }
    }
}
