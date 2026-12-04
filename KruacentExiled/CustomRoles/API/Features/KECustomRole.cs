using Exiled.API.Enums;
using Exiled.API.Extensions;
using Exiled.API.Features;
using Exiled.API.Features.Items;
using Exiled.API.Features.Pickups;
using Exiled.API.Features.Pools;
using Exiled.CustomItems.API.Features;
using Exiled.CustomRoles.API.Features;
using Exiled.Events.EventArgs.Player;
using Exiled.Events.EventArgs.Server;
using InventorySystem.Configs;
using InventorySystem.Items;
using InventorySystem.Items.Firearms.Attachments;
using KE.Utils.API.Displays.DisplayMeow;
using KE.Utils.API.Displays.DisplayMeow.Placements;
using KE.Utils.API.Features;
using KE.Utils.API.Translations;
using KruacentExiled.CustomItems.API.Features;
using KruacentExiled.CustomItems.API.Interface;
using KruacentExiled.CustomRoles.API.HintPositions;
using KruacentExiled.CustomRoles.API.Interfaces;
using KruacentExiled.CustomRoles.Events.EventArgs;
using KruacentExiled.CustomRoles.Extensions;
using KruacentExiled.Extensions;
using KruacentExiled.Misc.Events.EventsArgs;
using KruacentExiled.Misc.Utils;
using MEC;
using PlayerRoles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Xml.Linq;
using UnityEngine;

namespace KruacentExiled.CustomRoles.API.Features
{
    public abstract class KECustomRole : CustomRole
    {
        public const float TimeAttributingInventory = .25f;
        public sealed override uint Id { get; set; } = 0;
        public override string Name
        {
            get
            {
                return Role.ToString().ToUpper() + "_" + InternalName.RemoveSpaces();
            }
            set
            {

            }
        }

        public sealed override bool RemovalKillsPlayer
        {
            get
            {
                return false;
            }
            set
            {

            }
        }

        public virtual string InternalName => GetType().Name;

        public sealed override string Description { get; set; } = string.Empty;

        public static new HashSet<KECustomRole> Registered { get; } = new HashSet<KECustomRole>();

        public sealed override string CustomInfo { get; set; }

        /// <summary>
        /// the max number of people who can have this role in a round
        /// </summary>
        public virtual int Limit { get; set; } = 1;
        /// <summary>
        /// the number of people who had this role in a round
        /// </summary>
        public int CurrentNumberOfSpawn { get; set; } = 0;

        public static void ResetNumberOfSpawn()
        {

            foreach(KECustomRole cr in Registered)
            {
                cr.CurrentNumberOfSpawn = 0;
            }
            RareCustomRoleSpawned = false;
        }


        public static bool RareCustomRoleSpawned { get; private set; } = false;

        protected abstract Dictionary<string, Dictionary<string, string>> SetTranslation();



        public abstract override RoleTypeId Role { get; }

        /// <summary>
        /// <see cref="KEAbilities.Name"/>
        /// </summary>
        public virtual HashSet<string> Abilities { get; }

        public sealed override bool IgnoreSpawnSystem { get; set; } = true;
        public sealed override List<CustomAbility> CustomAbilities { get; set; } = null;
        protected override void ShowMessage(Player player)
        {
            //string msg = MainPlugin.Translations.GettingNewRole;
            //msg = msg.Replace("%Name%", PublicName).Replace("%Desc%",Description);
            StringBuilder sb =StringBuilderPool.Pool.Get();
            sb.Append("<b>");
            IColor color = this as IColor;
            if (color != null)
            {
                sb.Append("<color=#");
                sb.Append(ColorUtility.ToHtmlStringRGB(color.Color));
                sb.Append(">");
            }
            
            sb.Append(GetTranslation(player,TranslationKeyName));

            if (color != null)
            {
                sb.Append("</color>");
            }
            sb.AppendLine("</b>");

            if (MainPlugin.SettingHandler.GetDescriptionsSettings(player))
            {
                sb.AppendLine(GetTranslation(player, TranslationKeyDesc));

                if(this is IHealable heal)
                {
                    sb.AppendLine(GetTranslation(player, TranslationHealable));
                }

            }


            float delay = MainPlugin.SettingHandler.GetTime(player);

            DisplayHandler.Instance.AddHint(MainPlugin.CRHint, player, sb.ToString(), delay);
            StringBuilderPool.Pool.Return(sb);
        }

        public void Show(Player player)
        {
            ShowMessage(player);
        }


        private static Dictionary<Type, KECustomRole> typeLookupTable = new Dictionary<Type, KECustomRole>();
        private static Dictionary<string, KECustomRole> stringLookupTable = new Dictionary<string, KECustomRole>();

        protected const string CustomRoleNameKey = "Name";
        protected const string CustomRoleDescriptionKey = "Desc";
        public string TranslationKeyName => Name + "_" + CustomRoleNameKey;
        public string TranslationKeyDesc => Name + "_" + CustomRoleDescriptionKey;

        public const string CustomRoleTranslationId = "CustomRole";
        public override void Init()
        {
            typeLookupTable.Add(GetType(), this);
            stringLookupTable.Add(Name, this);
            OneTimeInit();
            InternalSubscribeEvents();
            SubscribeEvents();

            var translate = SetTranslation();


            TranslationHub.Add(CustomRoleTranslationId, translate);

        }

        private bool activated = false;

        public const string TranslationGUI = "CustomRoleGUI";
        public const string TranslationHealable = "CustomRoleHealable";
        private static Dictionary<string, Dictionary<string, string>> SetStaticTranslation()
        {
            return new Dictionary<string, Dictionary<string, string>>()
            {
                ["en"] = new Dictionary<string, string>()
                {
                    [TranslationGUI] = "Current Role",
                    [TranslationHealable] = "This Custom Role is healable!",
                },
                ["fr"] = new Dictionary<string, string>()
                {
                    [TranslationGUI] = "Role",
                    [TranslationHealable] = "Ce custom role peut être enlevé avec un object!",
                },
            };
        }

        private void OneTimeInit()
        {
            if (activated) return;
            TranslationHub.Add(CustomRoleTranslationId, SetStaticTranslation());


            activated = true;
        }
        public static string GetTranslation(Player player, string key)
        {
            return TranslationHub.Get(player, CustomRoleTranslationId, key);
        }
        public static string GetTranslation(string lang, string key)
        {
            return TranslationHub.Get(lang, CustomRoleTranslationId, key);
        }

        public override void Destroy()
        {
            typeLookupTable.Remove(GetType());
            stringLookupTable.Remove(Name);
            InternalUnsubscribeEvents();
            foreach (Player trackedPlayer in TrackedPlayers.ToList())
            {
                RemoveRole(trackedPlayer);
            }
            UnsubscribeEvents();
        }

        public virtual string ShowConsole()
        {
            StringBuilder sb = StringBuilderPool.Pool.Get();

            string[] name = Name.Split('_');

            sb.Append("[<color=")
                .Append(Role.GetColor().ToHex())
                .Append('>')
                .Append(name[0])
                .Append("</color>")
                .Append('_')
                .Append(name[1])
                .Append(']');

            if(this is IRareCustomRole)
            {
                sb.Append(" RCR");
            }

            sb.Append(" spawn chance:")
                .Append(SpawnChance)
                .Append('%');


            return StringBuilderPool.Pool.ToStringReturn(sb);
        }

        protected virtual void InternalSubscribeEvents()
        {
            if(this is IHealable)
            {
                Exiled.Events.Handlers.Player.UsedItem += OnUsedItem;
            }

            if(this is IEffectImmunity)
            {
                Exiled.Events.Handlers.Player.ReceivingEffect += OnReceivingEffect;
            }

            if (this is ILucky)
            {
                RandomNumberGenerator.RollingChance += OnRollingChance;
            }

            if (this is INoPickupItem)
            {
                Exiled.Events.Handlers.Player.SearchingPickup += OnSearchingUpPickup;
                Exiled.Events.Handlers.Player.ItemAdded += OnItemAdded;
            }
        }


        protected virtual void InternalUnsubscribeEvents()
        {
            if (this is IHealable)
            {
                Exiled.Events.Handlers.Player.UsedItem -= OnUsedItem;
            }
            if (this is IEffectImmunity)
            {
                Exiled.Events.Handlers.Player.ReceivingEffect -= OnReceivingEffect;
            }

            if (this is ILucky)
            {
                RandomNumberGenerator.RollingChance -= OnRollingChance;
            }

            if (this is INoPickupItem)
            {
                Exiled.Events.Handlers.Player.SearchingPickup -= OnSearchingUpPickup;
                Exiled.Events.Handlers.Player.ItemAdded -= OnItemAdded;
            }
        }


        private void OnUsedItem(UsedItemEventArgs ev)
        {
            if (!Check(ev.Player)) return;
            IHealable healable = this as IHealable;
            if(healable.HealItem is null || healable.HealItem.Count == 0)
            {
                Log.Warn("no healable item found for" + Name);
                return;
            }


            if (healable.HealItem.Contains(ev.Item.Type))
            {
                RemoveRole(ev.Player);
            }
        }


        private void OnReceivingEffect(ReceivingEffectEventArgs ev)
        {
            if (!Check(ev.Player)) return;
            if (!ev.IsAllowed) return;

            IEffectImmunity effectImmunity = this as IEffectImmunity;

            if (effectImmunity.ImmuneEffects is null || effectImmunity.ImmuneEffects.Count == 0)
            {
                Log.Warn("no healable item found for" + Name);
                return;
            }
            if (effectImmunity.ImmuneEffects.Contains(ev.Effect.GetEffectType()))
            {
                ev.IsAllowed = false;
            }

        }

        private void OnRollingChance(RollingChanceEventArgs ev)
        {
            ILucky luckyRole = this as ILucky;

            if (ev.TargetPlayer != null)
            {
                if (TrackedPlayers.Contains(ev.TargetPlayer))
                {
                    ApplyLuck(luckyRole, ev);
                }
                return;
            }
        }

        private void ApplyLuck(ILucky luckyRole, RollingChanceEventArgs ev)
        {
            switch (luckyRole.LuckProfile)
            {
                case LuckProfile.UltimateLucky:
                    ev.ForcedResult = ev.IsBeneficial;
                    break;
                case LuckProfile.UltimateUnlucky:
                    ev.ForcedResult = !ev.IsBeneficial;
                    break;
            }
        }

        private void OnSearchingUpPickup(SearchingPickupEventArgs ev)
        {
            KELog.Debug($"The item {ev.Pickup.GetName()} is picked up");

            NoPickupItemLogic(ev.Player, ev.Pickup, () => ev.IsAllowed = false);
        }

        private void OnItemAdded(ItemAddedEventArgs ev)
        {
            Timing.CallDelayed(0.1f, () => {
                KELog.Debug($"The item {ev.Item.GetName()} is added to the inventory");

                NoPickupItemLogic(ev.Player, ev.Item, () =>
                {
                    KELog.Debug(ev.Item.GetName());
                    Timing.CallDelayed(0.1f, () =>
                    {
                        ev.Player.DropItem(ev.Item);
                    });
                });
            });
        }

        private void NoPickupItemLogic(Player player, Pickup pickup, Action onItemBanned)
        {
            if (!Check(player)) return;

            INoPickupItem noPickupRole = this as INoPickupItem;

            if (noPickupRole.IsItemBanned(pickup))
            {
                OnCantPickup(player, noPickupRole, onItemBanned);
            }
        }

        private void NoPickupItemLogic(Player player, Item item, Action onItemBanned)
        {
            if (!Check(player)) return;

            INoPickupItem noPickupRole = this as INoPickupItem;

            if (noPickupRole.IsItemBanned(item))
            {
                OnCantPickup(player, noPickupRole, onItemBanned);
            }
        }
        protected virtual void OnCantPickup(Player player, INoPickupItem noPickupRole, Action onItemBanned)
        {
            onItemBanned.Invoke();

            if (string.IsNullOrEmpty(noPickupRole.NoPickupTranslationKey)) return;

            string message = GetTranslation(player, noPickupRole.NoPickupTranslationKey);

            if (!string.IsNullOrEmpty(message))
            {
                ShowEffectHint(player, message);
            }
        }

        public static void SpawnStartRound(Misc.Features.Spawn.SpawnedEventArgs ev)
        {
            GiveRandomRole(Player.List.Except(ev.CustomRolesSCPs));
        }

        public static void RespawnCustomRole(RespawnedTeamEventArgs ev)
        {
            GiveRandomRole(ev.Players);
        }

        public static void ShowCustomRole(VerifiedEventArgs ev)
        {
            Timing.CallDelayed(1, delegate
            {
                Player player = ev.Player;
                DisplayHandler.Instance.CreateAuto(player, arg => CurrentRole(player), CurrentCustomRolePosition.HintPlacement);
            });

            
        }



        /// <summary>
        /// Get the text that's shown to the <see cref="Player"/>.<br/>
        /// See also <see cref="ShowCustomRole(VerifiedEventArgs)"/>
        /// </summary>
        /// <param name="player"></param>
        /// <returns></returns>
        public static string CurrentRole(Player player)
        {
            StringBuilder sb = StringBuilderPool.Pool.Get();

            if (HasCustomRole(player))
            {
                KECustomRole kECustomRole = Get(player).First();

                sb.Append(GetTranslation(player, TranslationGUI));
                sb.AppendLine(" : ");
                sb.AppendLine();
                sb.Append("<color=#");
                sb.Append(ColorUtility.ToHtmlStringRGB(player.Role.Color));
                sb.Append(">");
                sb.Append(GetTranslation(player,kECustomRole.TranslationKeyName));
                sb.Append("</color>");
            } 
            else if (player.IsDead)
            {
                Player spectating = GetSpectatingPlayer(player);
                KECustomRole customRole = null;
                if (spectating != null)
                {
                    customRole = Get(spectating).FirstOrDefault();
                }


                if(customRole != null)
                {
                    sb.Append(GetTranslation(player, TranslationGUI));
                    sb.AppendLine(" : ");
                    sb.AppendLine();
                    sb.Append("<color=#");
                    sb.Append(ColorUtility.ToHtmlStringRGB(spectating.Role.Color));
                    sb.Append(">");
                    sb.Append(GetTranslation(player,customRole.TranslationKeyName));
                    sb.Append("</color>");
                }
            }

            string result = StringBuilderPool.Pool.ToStringReturn(sb);

            if (string.IsNullOrEmpty(result))
            {
                result = " ";
            }


            return result;
        }

        /// <summary>
        /// Get the <see cref="Player"/> that the spectator is spectating
        /// </summary>
        /// <param name="spectator"></param>
        /// <returns></returns>
        private static Player GetSpectatingPlayer(Player spectator)
        {

            foreach(Player player in Player.Enumerable)
            {
                if (player.CurrentSpectatingPlayers.Contains(spectator))
                {
                    return player;
                }
            }

            return null;


        }


        protected void ShowEffectHint(Player player, string text)
        {
            float delay = MainPlugin.SettingHandler.GetTime(player); ;
            DisplayHandler.Instance.AddHint(MainPlugin.CREffect, player, text, delay);
        }
        protected void ShowEffectHint(Player player, string text, float delay)
        {
            DisplayHandler.Instance.AddHint(MainPlugin.CREffect, player, text, delay);
        }





        #region addrole
        /// <summary>
        /// Give the <see cref="KECustomRole"/> to a <see cref="Player"/>
        /// </summary>
        /// <param name="player"></param>
        public override void AddRole(Player player)
        {
            Player player2 = player;
            Log.Debug(Name + ": Adding role to " + player2.Nickname + ".");
            Log.Debug(Name + ": old role type " + player2.Role.Type + ".");
            Log.Debug(Name + ": new role type " + Role + ".");


            ReceivingCustomRoleEventArgs ev1 = new ReceivingCustomRoleEventArgs(player2,this);

            Events.Handlers.KECustomRole.OnReceivingCustomRole(ev1);

            if (!ev1.IsAllowed)
            {
                Log.Debug(Name + ": role cancelled by plugin");
                return;
            }

            if(this is IRareCustomRole rare)
            {
                if (RareCustomRoleSpawned)
                {
                    Log.Debug("rare custom role already spawned");
                    return;
                }

                RareCustomRoleSpawned = true;

            }


            foreach(KECustomRole cr in Get(player))
            {
                cr.RemoveRole(player);
            }


            
            CurrentNumberOfSpawn++;
            



            if (Role != RoleTypeId.None)
            {
                Log.Debug("new role exist");
                if (KeepPositionOnSpawn)
                {
                    if (KeepInventoryOnSpawn)
                    {
                        player2.Role.Set(Role, SpawnReason.ForceClass, RoleSpawnFlags.None);
                    }
                    else
                    {
                        player2.Role.Set(Role, SpawnReason.ForceClass, RoleSpawnFlags.AssignInventory);
                    }
                }
                else if (KeepInventoryOnSpawn && player2.IsAlive)
                {
                    player2.Role.Set(Role, SpawnReason.ForceClass, RoleSpawnFlags.UseSpawnpoint);
                }
                else
                {
                    player2.Role.Set(Role, SpawnReason.ForceClass, RoleSpawnFlags.AssignInventory);
                }
            }
            


            TrackedPlayers.Add(player2);
            
            Timing.CallDelayed(TimeAttributingInventory, delegate
            {
                ClearInventory(player2);
                GiveInventory(player2);
                GiveAmmo(player2);
            });


            AttributeHealth(player2);
            AttributeScale(player2);

            SetCustomInfo(player2);

            SetAbilities(player2);

            SetSpawn(player2);


            ShowMessage(player2);
            
            RoleAdded(player2);
            player2.UniqueRole = Name;
            player2.TryAddCustomRoleFriendlyFire(Name, CustomRoleFFMultiplier);
            ReceivedCustomRoleEventArgs ev2 = new ReceivedCustomRoleEventArgs(player2, this);

            Events.Handlers.KECustomRole.OnReceivedCustomRole(ev2);

        }


        public static readonly HintPosition CurrentCustomRolePosition = new CurrentCustomRolePosition();



        protected virtual void ClearInventory(Player player)
        {
            if (!KeepInventoryOnSpawn)
            {
                player.ClearInventory();
            }
        }

        protected virtual void GiveInventory(Player player)
        {

            for (int i = 0; i < Inventory.Count; i++)
            {
                string itemName = Inventory[i];


                Item item = null;
                if (Enum.TryParse<ItemType>(itemName, out var result))
                {
                    if (result.IsAmmo())
                    {
                        player.Ammo[result] = 100;
                    }
                    else
                    {
                        item = player.AddItem(result);
                    }
                }


                Log.Debug(Name + ": Adding " + item + " to inventory.");
                if (item != null)
                {

                    if (CustomItem.TryGet(item, out CustomItem customItem) && customItem is CustomWeapon customWeapon && player.CurrentItem is Firearm currentFirearm && !customWeapon.Attachments.IsEmpty())
                    {
                        currentFirearm.AddAttachment(customWeapon.Attachments);
                    }
                    else if (item is Firearm firearm)
                    {
                        uint code = AttachmentsServerHandler.ServerGetReceivedPlayerPreference(firearm.Base);
                        firearm.Base.ApplyAttachmentsCode(code, reValidate: true);

                    }
                }
            }
        }


        protected virtual void GiveAmmo(Player player)
        {
            if (Ammo.Count > 0)
            {
                AmmoType[] values = EnumUtils<AmmoType>.Values;
                foreach (AmmoType ammoType in values)
                {
                    if (ammoType != 0)
                    {
                        player.SetAmmo(ammoType, (ushort)(Ammo.ContainsKey(ammoType) ? Ammo[ammoType] == ushort.MaxValue ? InventoryLimits.GetAmmoLimit(ammoType.GetItemType(), player.ReferenceHub) : Ammo[ammoType] : 0));
                    }
                }
            }
        }

        protected virtual void AttributeHealth(Player player)
        {
            player.Health = MaxHealth;
            player.MaxHealth = MaxHealth;
        }

        protected virtual void AttributeScale(Player player)
        {
            player.Scale = Scale;
        }

        protected virtual void SetSpawn(Player player)
        {
            Vector3 spawnPosition = GetSpawnPosition();
            if (spawnPosition != Vector3.zero)
            {
                player.Position = spawnPosition;
            }
        }

        protected virtual void SetCustomInfo(Player player)
        {
            //MirrorExtensions.SetPlayerInfoForTargetOnly()

            string name = GetTranslation("legacy", TranslationKeyName);

            player.CustomInfo = player.CustomName;
            if (!string.IsNullOrEmpty(name))
            {
                player.CustomInfo += "\n" + name;
            }
            player.InfoArea &= ~(PlayerInfoArea.Nickname | PlayerInfoArea.Role);
        }

        protected virtual void SetAbilities(Player player)
        {
            KEAbilities.TryRemoveFromPlayer(player);

            if (Abilities != null && Abilities.Count > 0)
            {
                foreach (string name in Abilities)
                {
                    if(!KEAbilities.TryAddToPlayer(name, player))
                    {
                        Log.Error("couldn't find ability : " + name);
                    }
                   
                }
                KEAbilities.SelectFirstAbility(player,true);
            }
        }


#endregion


        public override void RemoveRole(Player player)
        {
            if (!TrackedPlayers.Contains(player))
            {
                return;
            }

            Log.Debug(Name + ": Removing role from " + player.Nickname);
            TrackedPlayers.Remove(player);
            player.CustomInfo = string.Empty;
            player.InfoArea |= PlayerInfoArea.Nickname | PlayerInfoArea.Role;
            ResetHeight(player);
            if (CustomAbilities != null)
            {
                foreach (CustomAbility customAbility in CustomAbilities)
                {
                    customAbility.RemoveAbility(player);
                }
            }

            RoleRemoved(player);
            player.UniqueRole = string.Empty;
            player.TryRemoveCustomeRoleFriendlyFire(Name);
            if (Abilities != null)
            {
                KEAbilities.TryRemoveFromPlayer(player);
            }
        }


        protected virtual void ResetHeight(Player player)
        {
            if(Scale != Vector3.one)
            {
                player.Scale = Vector3.one;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="player"></param>
        /// <returns>true if the player can have this <see cref="KECustomRole"/> naturally ; false otherwise</returns>
        public virtual bool IsAvailable(Player player)
        {
            if (this is IRareCustomRole && RareCustomRoleSpawned) return false;
            if (CurrentNumberOfSpawn >= Limit) return false;
            return RoleCheck(player.Role);
        }

        /// <summary>
        /// Check if the role is available to get this <see cref="KECustomRole"/>
        /// </summary>
        public virtual bool RoleCheck(RoleTypeId role)
        {
            return Role == role;
        }


        /// <summary>
        /// The chance of having this role.<br/>
        /// See also <see cref="Chance"/>
        /// </summary>
        public new virtual float SpawnChance { get; set; } = 100;

        /// <summary>
        /// Get a <see cref="KECustomRole"/> by its name <see cref="Name"/>
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public static new KECustomRole Get(string name)
        {
            return stringLookupTable[name];
        }


        public static bool TryGet(string fullinternalname,out KECustomRole customrole)
        {
            customrole = Get(fullinternalname);
            return customrole != null;
        }

        /// <summary>
        /// Get a <see cref="KECustomRole"/> by its name and <see cref="RoleTypeId"/>
        /// </summary>
        /// <param name="roleid"></param>
        /// <param name="name"></param>
        /// <returns></returns>
        public static KECustomRole Get(RoleTypeId roleid,string name)
        {
            return Get(roleid.ToString().ToUpper() + "_" + name);
        }
        public static bool TryGet(RoleTypeId roleid, string name, out KECustomRole customrole)
        {
            customrole = Get(roleid, name);
            return customrole != null;
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="player"></param>
        /// <returns>true if the Player have a <see cref="KECustomRole"/> ; false otherwise</returns>
        public static bool HasCustomRole(Player player)
        {
            if (player is null) return false;


            foreach(KECustomRole customRole in Registered)
            {
                if (customRole.Check(player))
                {
                    return true;
                }
            }
            return false;

        }

        /// <summary>
        /// Get all <see cref="KECustomRole"/> of a <see cref="Player"/>.<br/>
        /// Note : A Player should only have one KECustomRole, but can technically have multiple
        /// </summary>
        /// <param name="player"></param>
        /// <returns></returns>
        public static IEnumerable<KECustomRole> Get(Player player)
        {
            List<KECustomRole> cr = new List<KECustomRole>();
            foreach(KECustomRole ke in Registered)
            {
                if (ke.Check(player))
                {
                    cr.Add(ke);
                }
            }
            return cr;
        }

        /// <summary>
        /// Get a <see cref="KECustomRole"/> using its type
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public static T Get<T>() where T : KECustomRole
        {
            return typeLookupTable[typeof(T)] as T;
        }

        #region Spawn

        /// <summary>
        /// The chance to get a <see cref="KECustomRole"/> at the start or a respawn
        /// See also <see cref="SpawnChance"/>
        /// </summary>
        public static float Chance
        {
            get
            {
                return chance;
            }
            set
            {
                chance = Mathf.Clamp(value, 0f, 100f);
            }
        }

        private static float chance = 100;

        private static KECustomRole AssignRole(Dictionary<KECustomRole, float> roleChances)
        {
            float totalWeight = roleChances.Values.Sum();
            float randomValue = UnityEngine.Random.Range(0f, totalWeight);

            foreach (var role in roleChances)
            {
                randomValue -= role.Value;
                if (randomValue <= 0)
                    return role.Key;
            }

            return null;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="player"></param>
        /// <returns>A <see cref="DictionaryPool{TKey, TValue}"/> of all <see cref="KECustomRole"/> available to the <see cref="Player"/> and its chance</returns>
        public static Dictionary<KECustomRole, float> GetAvailableCustomRole(Player player)
        {
            return Registered.Where(cr => cr.IsAvailable(player) && cr.SpawnChance > 0).ToDictionary(c => c, c => c.SpawnChance);
        }
        /// <summary>
        /// Give a random <see cref="KECustomRole"/> to a <see cref="Player"/>. <br/>
        /// Does account for the <see cref="Chance"/>
        /// </summary>
        public static void GiveRandomRole(Player player)
        {
            if (player == null)
                return;
            if (UnityEngine.Random.Range(0f, 100f) > Chance)
            {
                Log.Debug("no luck");
                return;
            }

            if(HasCustomRole(player))
            {
                Log.Debug("already got a cr");
                return;
            }


            KECustomRole cr = AssignRole(GetAvailableCustomRole(player));
            Log.Debug($"{player.Id} : {cr?.Name}");

            cr?.AddRole(player);
        }

        
        /// <summary>
        /// Give random <see cref="KECustomRole"/> to the list of <see cref="Player"/>. <br/>
        /// Does account for the <see cref="Chance"/>
        /// </summary>
        public static void GiveRandomRole(IEnumerable<Player> players)
        {
            foreach (Player p in players)
            {
                GiveRandomRole(p);
            }
        }
        public void Restore(Player player)
        {
            TrackedPlayers.Add(player);
            AttributeHealth(player);
            AttributeScale(player);
            SetCustomInfo(player);
            SetAbilities(player);
            RoleAdded(player);
            player.UniqueRole = Name;
            player.TryAddCustomRoleFriendlyFire(Name, CustomRoleFFMultiplier);
            ShowMessage(player);
        }

        #endregion





        #region Register

        public bool TryRegister()
        {

            if (!Registered.Contains(this))
            {
                if (Registered.Any((r) => r.Name == Name))
                {
                    Log.Warn($"{Name} has tried to register with the same Name as another role: {Name}. It will not be registered!");
                    return false;
                }

                Registered.Add(this);
                Init();
                return true;
            }


            return false;
        }
        public bool TryUnregister()
        {
            try
            {
                Destroy();
            }
            catch(Exception e)
            {
                Log.Error("error unregister " + e);
                return false;
            }

            if (!Registered.Remove(this))
            {
                Log.Warn($"Cannot unregister {Name} [{Role}], it hasn't been registered yet.");
                return false;
            }

            return true;
        }

        public static IEnumerable<KECustomRole> Register()
        {
            List<KECustomRole> list = new List<KECustomRole>();
            Type[] types = Assembly.GetCallingAssembly().GetTypes();
            foreach (Type type in types)
            {
                if (!type.IsAbstract && type.IsSubclassOf(typeof(KECustomRole)))
                {
                    KECustomRole customRole = (KECustomRole)Activator.CreateInstance(type);
                    if (customRole.TryRegister())
                    {
                        list.Add(customRole);
                    }
                }
            }
            return list;
        }


        public static IEnumerable<KECustomRole> Unregister()
        {
            List<KECustomRole> list = new List<KECustomRole>();
            foreach (KECustomRole item in Registered.ToList())
            {
                item.TryUnregister();
                list.Add(item);
            }

            return list;
        }

        #endregion
    }
}
