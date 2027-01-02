using Exiled.API.Features;
using HintServiceMeow.Core.Enum;
using KE.Utils.API.Displays.DisplayMeow;
using KE.Utils.API.Displays.DisplayMeow.Placements;
using KruacentExiled.Map.Others.LobbyRoom;
using System.Collections.Generic;

namespace KruacentExiled.Misc.Features.LobbyHints
{
    internal class CountdownLobbyHint : LobbyHintBase
    {
        private const string Players = "LobbyPlayers";
        private const string Waiting = "LobbyWaiting";
        private const string Voting = "LobbyVoting";
        private const string Starting = "LobbyStarting";
        private const string ScpEnabled = "LobbyScpEnabled";
        private const string ScpDisabled = "LobbyScpDisabled";

        public static Dictionary<string, Dictionary<string, string>> LangToKeyToTranslation = new Dictionary<string, Dictionary<string, string>>()
        {
            ["en"] = new Dictionary<string, string>()
            {
                [Players] = "players",
                [Waiting] = "Waiting for players",
                [Voting] = "Waiting for votes",
                [Starting] = "Starting in",
                [ScpEnabled] = "Opt-out of SCP : true",
                [ScpDisabled] = "Opt-out of SCP : false",
            },
            ["fr"] = new Dictionary<string, string>()
            {
                [Players] = "joueurs",
                [Waiting] = "En attente de joueurs",
                [Voting] = "En attente des votes",
                [Starting] = "Début dans",
                [ScpEnabled] = "Se désinscrire des SCP : vrai",
                [ScpDisabled] = "Se désinscrire des SCP : faux",
            },
        };

        private readonly HintPosition HintPosition = new CountdownHintPosition();

        public override void Init(Player player)
        {
            if (!LobbyRoom.IsActivated) return;

            DisplayHandler.Instance.CreateAuto(player, (args) => GetText(player), HintPosition.HintPlacement, HintSyncSpeed.Normal);
        }

        public override void Destroy()
        {
            foreach (Player player in Player.List)
            {
                DisplayHandler.Instance.RemoveHint(player, HintPosition.HintPlacement);
            }
        }

        private string GetText(Player player)
        {
            if (IsNotLobby()) return " ";

            string players = $"{Server.PlayerCount} {MainPlugin.GetTranslation(player, Players)}";
            string status = MainPlugin.GetTranslation(player, Waiting);
            int seconds = Round.LobbyWaitingTime;

            if (seconds >= 0)
            {
                status = $"{MainPlugin.GetTranslation(player, Starting)} {seconds}s";
            }
            else if (Round.IsLobbyLocked)
            {
                status = MainPlugin.GetTranslation(player, Voting);
            }

            string scp = MainPlugin.GetTranslation(player, ScpEnabled);
            if (player.ScpPreferences.OptOutOfScp)
            {
                scp = MainPlugin.GetTranslation(player, ScpDisabled);
            }

            return $"<size=20>{players}\n{status}\n{scp}</size>";
        }
    }
}
