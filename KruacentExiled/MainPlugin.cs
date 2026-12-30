using Exiled.API.Enums;
using Exiled.API.Features;
using Exiled.API.Features.Items;
using Exiled.API.Features.Pickups;
using Exiled.API.Interfaces;
using Exiled.Events.EventArgs.Player;
using HarmonyLib;
using InventorySystem.Items;
using KE.Utils.API;
using KE.Utils.API.Displays.Feeds;
using KE.Utils.API.Features;
using KruacentExiled.Audio;
using KruacentExiled.ClientPrimitives;
using KruacentExiled.CustomSpawnPoint;
using KruacentExiled.CustomSpawnPoint.Spawned;
using KruacentExiled.DebugSettings;
using KruacentExiled.Test;
using LabApi.Events.Arguments.ServerEvents;
using MEC;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

namespace KruacentExiled
{
    internal class MainPlugin : Plugin<Config>
    {

        private KEPlugin[] plugins;
        public override string Author => "Patrique & OmerGS";
        public override Version Version { get; } = new Version(2, 2, 4);

        public static MainPlugin Instance { get; private set; }


        public static AudioHandler AudioHandler { get; private set; }

        public static TestHandler TestHandler { get; private set; }

        private static Harmony harmony;

        public override void OnEnabled()
        {
            Instance = this;

            KE.Utils.API.Sounds.SoundPlayer.Load();
            TestHandler = new TestHandler();
            plugins = new KEPlugin[]
            {
                new CustomRoles.MainPlugin(),
                new GlobalEvents.MainPlugin(),
                new CustomItems.MainPlugin(),
                new Misc.MainPlugin(),
                new Map.MainPlugin(),
                new ServerTools.MainPlugin(),
            };

            for (int i = 0; i < plugins.Length; i++)
            {
                KEPlugin plugin = plugins[i];
                try
                {
                    plugin.OnEnabled();
                }
                catch(Exception e)
                {
                    Log.Error(e);
                }

            }

            if (Config.Debug)
            {

                ReflectionHelper.GetObjects<DebugSetting>().ToList();
                foreach (DebugSetting debug in DebugSetting.settings)
                {
                    debug.Create();
                    debug.GetCategory();
                }

            }
            harmony = new Harmony("KEMainPlugin");
            harmony.PatchAll();

            AudioHandler = new AudioHandler(Config.Debug);
            AudioHandler.SubscribeEvents();


            RoomCustomPoint.Populate();

            Timing.CallDelayed(10, () =>
            {
                Loader.Load();
            });



            Exiled.Events.Handlers.Map.Generated += OnGenerated;
            LabApi.Events.Handlers.ServerEvents.RoundEnded += OnRoundEnded;
            LabApi.Events.Handlers.ServerEvents.RoundRestarted += OnRoundRestarted;
            Exiled.Events.Handlers.Player.Left += OnLeft;
            Exiled.Events.Handlers.Player.Verified += OnVerified;

            base.OnEnabled();
        }

        public override void OnDisabled()
        {

            harmony.UnpatchAll("KEMainPlugin");

            for (int i = 0; i < plugins.Length; i++)
            {
                KEPlugin plugin = plugins[i];

                plugin.OnDisabled();
                Log.Info(plugin.Name + " has been disabled!");

            }
            Exiled.Events.Handlers.Map.Generated -= OnGenerated;
            LabApi.Events.Handlers.ServerEvents.RoundEnded -= OnRoundEnded;
            LabApi.Events.Handlers.ServerEvents.RoundRestarted -= OnRoundRestarted;
            Exiled.Events.Handlers.Player.Left -= OnLeft;
            Exiled.Events.Handlers.Player.Verified -= OnVerified;
            AudioHandler.UnsubscribeEvents();

            TestHandler = null;
            DebugSetting.DestroyAll();

            Instance = null;
            AudioHandler = null;

            base.OnDisabled();
        }


        #region events

        public void OnGenerated()
        {
            Log.Warn("map generated");
            RoomSpawnedCustomPoint.SpawnAll();

            Timing.CallDelayed(.1f, () =>
            {
                try
                {
                    SpawnItems();
                }
                catch(Exception e)
                {
                    Log.Error(e);
                }
            });


        }

        private void SpawnItems()
        {
            Dictionary<Exiled.API.Enums.RoomType, ItemType> dict = new Dictionary<Exiled.API.Enums.RoomType, ItemType>()
            {
                {RoomType.EzGateA,ItemType.KeycardZoneManager },
                {RoomType.EzDownstairsPcs,ItemType.Flashlight },

            };


            foreach(var kvp in dict)
            {
                Room room = Room.Get(kvp.Key);

                RoomSpawnedCustomPoint point = RoomCustomPointHandler.GetAll(room, RoomCustomPointType.ItemSpawn).First();
                if(point == null)
                {
                    KELog.Debug("null");
                }
                Pickup pickup = Pickup.CreateAndSpawn(kvp.Value, point.Position);
                KELog.Debug("spawned " + pickup);
            }

        }

        public void OnRoundEnded(RoundEndedEventArgs ev)
        {
            RoomSpawnedCustomPoint.DestroyAll();
        }

        public void OnRoundRestarted()
        {
            RoomSpawnedCustomPoint.DestroyAll();
        }


        private void OnLeft(LeftEventArgs ev)
        {
            if(HintFeed.TryGet(ev.Player,out var feed))
            {
                feed.Dispose();
            }
        }

        private void OnVerified(VerifiedEventArgs ev)
        {
            HintFeed.GetOrCreate(ev.Player);
        }

        #endregion

    }




    public class Config : IConfig
    {
        public bool IsEnabled { get; set; } = true;
        public bool Debug { get; set; } = false;

        [Description("show when player enter or leaves the scp team")]
        public bool VerboseSCPTeam { get; set; } = true;
        public CustomRoles.Config CustomRoleConfig { get; set; } = new CustomRoles.Config();
        public Map.Config MapConfig { get; set; } = new Map.Config();
        public Misc.Config MiscConfig { get; set; } = new Misc.Config();
        public ServerTools.Config ServerToolsConfig { get; set; } = new ServerTools.Config();
        public GlobalEvents.Config GEFEConfig { get; set; } = new GlobalEvents.Config();
    }

}
