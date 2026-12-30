using DisplayKit.Elements;
using DisplayKit.Enums;
using Exiled.API.Features;
using Exiled.API.Features.Pools;
using KE.Utils.API.Displays.DisplayMeow;
using KE.Utils.API.Features;
using KE.Utils.API.Translations;
using KruacentExiled.CustomItems.API.Interface;
using KruacentExiled.CustomRoles.API.HintPositions;
using KruacentExiled.Display;
using MapGeneration;
using MEC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UIElements;

namespace KruacentExiled.CustomItems.API.Features
{
    public class KECustomItemUI : IElement
    {
        public Player Player { get; }

        public DisplayCanvas Canvas { get; }
        public DisplayText ItemName { get; }
        public DisplayText ItemDescription { get; }



        private CoroutineHandle _coroutineHandle;
        public static KECustomItemUI Create(Player player)
        {
            DisplayCanvas canvas = DisplayCanvas.Create();
            canvas.SortOrder = 100;
            canvas.Align.AlignItems = Align.Center;
            canvas.Position.Top = Length.Percent(50);
            canvas.Align.JustifyContent = Justify.Center;

            canvas.DefaultVisibility = DisplayKit.Enums.CanvasVisibility.Hidden;

            DisplayText itemName = canvas.AddText("name");
            itemName.Text.Font = FontType.RobotoMedium;
            itemName.Text.FontSize = 20;
            itemName.Text.Color = Color.white;
            itemName.Text.Align = TextAnchor.MiddleCenter;

            DisplayText itemDesc = canvas.AddText("desc");
            itemDesc.Text.Font = FontType.RobotoLight;
            itemDesc.Text.FontSize = 20;
            itemDesc.Text.Color = Color.white;
            itemDesc.Text.Align = TextAnchor.MiddleCenter;


            canvas.Spawn(player.ReferenceHub);



            return new KECustomItemUI(player, canvas,itemName,itemDesc);
        }

        private KECustomItemUI(Player player, DisplayCanvas canvas, DisplayText itemName, DisplayText itemDesc)
        {
            Player = player;
            Canvas = canvas;
            ItemName = itemName;
            ItemDescription = itemDesc;
        }


        private KECustomItem _currentItem = null;
        private bool _pickUp;

        protected void Show(KECustomItem item,bool pickedUp)
        {
            _currentItem = item;
            _pickUp = pickedUp;
            if (item is IHiddenName hidden)
            {
                if (hidden.IsHiddenName)
                {
                    //don't hide the canvas because it will reveal it's a CI
                    return;
                }
            }


            if (Timing.IsRunning(_coroutineHandle))
            {
                ForceHide();
            }


            StringBuilder builder = StringBuilderPool.Pool.Get();

            string lang = TranslationHub.GetLang(Player);

            if (MainPlugin.Instance.SettingsHandler.GetPrefixes(Player))
            {
                if (pickedUp)
                {
                    builder.Append("(P)");
                }
                else
                {
                    builder.Append("(I)");
                }
            }
            else
            {
                if (pickedUp)
                {
                    builder.Append(TranslationHub.Get(lang, KECustomItem.CustomItemTranslationId, KECustomItem.PickupKey));
                }
                else
                {
                    builder.Append(TranslationHub.Get(lang, KECustomItem.CustomItemTranslationId, KECustomItem.InventoryKey));
                }
            }


            builder.Append("<b>")
                .Append(TranslationHub.Get(lang, KECustomItem.CustomItemTranslationId, item.TranslationKeyName))
                .AppendLine("</b>");


            ItemName.Content = builder.ToString();

            builder.Clear();

            bool desc = MainPlugin.Instance.SettingsHandler.GetDescriptionsSettings(Player);


            if (desc)
            {
                builder.Append(TranslationHub.Get(lang, KECustomItem.CustomItemTranslationId, item.TranslationKeyDesc));
                if (this is IUpgradableCustomItem ci)
                {
                    builder.Append("<b>");
                    foreach (var a in ci.Upgrade)
                    {
                        builder.Append(a.Key)
                            .Append(" (")
                            .Append(a.Value.Chance)
                            .AppendLine("%) -> ???");

                        if (a.Value.DestroyChance > 0)
                        {
                            builder.Append("<color=red> (destruction : ")
                                .Append(a.Value.DestroyChance)
                                .Append("%) </color>");
                        }
                    }
                    builder.AppendLine("</b>");
                }
                ItemDescription.Content = builder.ToString();
            }
            else
            {
                ItemDescription.Content = string.Empty;
            }

            StringBuilderPool.Pool.Return(builder);
            Canvas.Show();
        }

        public void ShowAfterHide(KECustomItem item, bool pickedUp)
        {
            Show(item,pickedUp);
            if (!Timing.IsRunning(_coroutineHandle))
            {
                float delay = 5;
                //delay = MainPlugin.Instance.SettingsHandler.GetTime(Player);
                KELog.Debug("running hiding " + delay);
                _coroutineHandle = Timing.RunCoroutine(AutoHide(delay), Player.GameObject);
            }
        }

        private IEnumerator<float> AutoHide(float delay)
        {
            yield return Timing.WaitForSeconds(delay);
            Hide();
            
        }


        public void ForceHide()
        {
            KELog.Debug("force hide");
            Timing.KillCoroutines(_coroutineHandle);
            Hide();
        }

        private void Hide()
        {
            _currentItem = null;
            _pickUp = false;
            Canvas?.Hide();
            KELog.Debug("hiding");
        }


        public void UpdateLanguage()
        {
            if (Timing.IsRunning(_coroutineHandle) && _currentItem != null)
            {
                Show(_currentItem,_pickUp);
            }
        }

        public void Dispose()
        {
            Canvas?.Destroy();
        }
    }
}
