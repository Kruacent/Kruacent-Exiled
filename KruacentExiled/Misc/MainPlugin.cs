using Exiled.API.Enums;
using Exiled.API.Features;
using ServerHandle = Exiled.Events.Handlers.Server;
using PlayerRoles;
using System;
using HarmonyLib;
using LabApi.Events.Arguments.ServerEvents;
using KE.Utils.API.Settings.GlobalSettings;
using KE.Utils.API.Translations;
using Exiled.Events.EventArgs.Server;
using KruacentExiled;
using Exiled.API.Interfaces;
using KruacentExiled.Misc.Features;
using KruacentExiled.Misc.Features.GamblingCoin;
using KruacentExiled.Misc.Features.Spawn;
using KruacentExiled.Misc.Features.LobbyHints;
using KruacentExiled.Misc.Features.VoteStart;
using KruacentExiled.Misc.Features.PostNuke;
using KruacentExiled.Misc.Handlers;
using KruacentExiled.Misc.Features.LastHuman;
using KruacentExiled.Misc.Features.SCPRebalance;
using KruacentExiled.Misc.Features.DisplayPluginVersion;
using KruacentExiled.Misc.Features.ScpProximityChat;

namespace KruacentExiled.Misc
{

    public class MainPlugin : KEPlugin, ILocalizable
    {
        public override string Name => "KE.Misc";
        public override string Prefix => "KE.Misc";


        internal static MainPlugin Instance { get; private set; }
        private ServerHandler ServerHandler;
        internal _914 _914 { get; private set; }
        internal AutoElevator AutoElevator { get; private set; }
        internal ClassDDoor ClassDDoor { get; private set; }
        internal Candy Candy { get; private set; }
        internal SCPBuff SCPBuff { get; private set; }
        internal Spawn Spawn { get; private set; }
        internal FriendlyFire FriendlyFire { get; private set; }
        internal AutoTesla AutoTesla { get; private set; }
        internal TeslaDeathRedMist DeathRedMist { get; private set; }
        internal NtfSpawn NtfSpawnMusic { get; private set; }
        internal EventHandlers _gamblingCoinHandler {  get; private set; }
        internal LastHumanHandler LastHuman { get; private set; }

        internal VoteStart vote { get; private set; }
        internal DisplayPluginVersion PluginVersion { get; private set; }
        internal PostNukeHandler postnuke { get; private set; }
        internal LobbyHint LobbyHint { get; private set; }
        internal ScpProximityChatHandler ScpProximityChat { get; private set; }
        internal VaporizeYourself VaporizeYourself { get; private set; }
        internal DeactivateOptout DeactivateOptout { get; private set; }

        public string LocalizationId => Prefix;

        public override IConfig Config => config;
        public static Config Configs => Instance?.config;
        private Config config;

        private LimitedSCP0492 LimitedSCP0492 { get; set; }
        public override void OnEnabled()
        {
            Instance = this;

            config = KruacentExiled.MainPlugin.Instance.Config.MiscConfig;

            _914 = new _914();
            AutoElevator = new AutoElevator();
            ClassDDoor = new ClassDDoor();
            LimitedSCP0492 = new LimitedSCP0492();
            //SurfaceLight = new SurfaceLight(); messes with the nuke light
            ServerHandler = new ServerHandler();
            Spawn = new Spawn();
            SCPBuff = new SCPBuff();
            FriendlyFire = new FriendlyFire();
            AutoTesla = new AutoTesla();
            DeathRedMist = new TeslaDeathRedMist();
            NtfSpawnMusic = new NtfSpawn();
            LastHuman = new LastHumanHandler();
            Candy = new Candy();
            vote = new VoteStart();
            PluginVersion = new DisplayPluginVersion();
            postnuke = new PostNukeHandler();
            LobbyHint = new LobbyHint();
            ScpProximityChat = new ScpProximityChatHandler();
            VaporizeYourself = new VaporizeYourself();
            DeactivateOptout = new DeactivateOptout();


            //SpawnLcz = new();
            
            GlobalSettingsHandler.Instance.TryLoad();
            GlobalSettingsHandler.Instance.SubscribeEvents();
            RegisterTranslations();

            ClassDDoor.SubscribeEvents();
            ServerHandle.RoundEnded += OnRoundEnded;
            MiscFeature.SubscribeAllEvents();
            DeathRedMist.RegisterEvents();
            NtfSpawnMusic.RegisterEvents();
            if (Configs.GamblingCoin)
            {
                GamblingCoinManager.RegisterAll();
                _gamblingCoinHandler = new EventHandlers();
                Exiled.Events.Handlers.Player.FlippingCoin += _gamblingCoinHandler.OnCoinFlip;
            }
            LastHuman.SubscribeEvents();
            SCPBuff.SubscribeEvents();

            if(Configs.DeactivateScpOptout)
            {
                DeactivateOptout.SubscribeEvents();
            }
            
            ServerHandle.RoundStarted += ServerHandler.OnRoundStarted;
            LabApi.Events.Handlers.ServerEvents.CassieQueuingScpTermination += NoeDeath;
            
        }

        

        public override void OnDisabled()
        {
            ServerHandle.RoundStarted -= ServerHandler.OnRoundStarted;
            ServerHandle.RoundEnded -= OnRoundEnded;
            LabApi.Events.Handlers.ServerEvents.CassieQueuingScpTermination -= NoeDeath;
            LastHuman.UnsubscribeEvents();
            SCPBuff.UnsubscribeEvents();
            DeathRedMist.UnregisterEvents();
            NtfSpawnMusic.UnregisterEvents();
            if (Configs.GamblingCoin)
            {
                Exiled.Events.Handlers.Player.FlippingCoin -= _gamblingCoinHandler.OnCoinFlip;
            }

            if (Configs.DeactivateScpOptout)
            {
                DeactivateOptout.UnsubscribeEvents();
            }
            AutoTesla.StopLoop();
            MiscFeature.UnsubscribeAllEvents();
            ClassDDoor.UnsubscribeEvents();
            GlobalSettingsHandler.Instance.UnsubscribeEvents();

            _914 = null;
            Candy = null;
            //SpawnLcz = null;
            ClassDDoor = null;
            ServerHandler = null;
            SCPBuff = null;
            AutoTesla = null;
            DeathRedMist = null;
            NtfSpawnMusic = null;
            Spawn = null;
            AutoElevator = null;
            vote = null;
            PluginVersion = null;
            FriendlyFire = null;
            //SurfaceLight = null;
            GamblingCoinManager.DestroyAll();
            _gamblingCoinHandler = null;
            postnuke = null;
            LobbyHint = null;
            ScpProximityChat = null;
            LimitedSCP0492 = null;
            LastHuman = null;
            Instance = null;
        }       
        
        private void OnRoundEnded(Exiled.Events.EventArgs.Server.RoundEndedEventArgs ev)
        {
            Server.FriendlyFire = true;
        }

        private void NoeDeath(CassieQueuingScpTerminationEventArgs ev)
        {
            Player player = Player.Get(ev.Player);
            if (!player.UserId.Equals("76561199066936074@steam"))
            {
                return;
            }


            if (!player.IsScp)
            {
                return;
            }

            if(player.Role == RoleTypeId.Scp0492)
            {
                return;
            }

            ev.IsAllowed = false;
            Exiled.API.Features.Cassie.MessageTranslated("SCP 69 420 has been contained successfully", "SCP-69420-NOE has been contained suscessfully");
        }

        public void RegisterTranslations()
        {
            TranslationHub.Add(LocalizationId, LastHumanTranslations.LangToKeyToTranslation);
            TranslationHub.Add(LocalizationId, WrongAspectRatioWarningLobbyHint.LangToKeyToTranslation);
            TranslationHub.Add(LocalizationId, CountdownLobbyHint.LangToKeyToTranslation);
            TranslationHub.Add(LocalizationId, ScpProximityChatTranslations.LangToKeyToTranslation);
            //TranslationHub.Add(LocalizationId, VoteStart.LangToKeyToTranslation);
        }


        public static string GetTranslation(Player player,string key)
        {
            return TranslationHub.Get(player, Instance.LocalizationId, key);
        }
    }
}
