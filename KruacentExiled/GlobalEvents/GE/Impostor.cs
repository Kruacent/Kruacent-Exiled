using Exiled.API.Extensions;
using Exiled.API.Features;
using GlobalEventFramework.API.Enums;
using GlobalEventFramework.API.Features;
using GlobalEventFramework.API.Interfaces;
using KruacentExiled.Audio;
using LabApi.Features.Wrappers;
using MEC;
using System.Collections.Generic;
using System.Linq;
using Player = Exiled.API.Features.Player;

namespace KruacentExiled.GlobalEvents.GE
{
    public class Impostor : GlobalEvent, IAsyncStart
    {
        public override string Name { get; set; } = "Impostor";
        public override string Description { get; } = "Ne vous fiez pas aux apparences !";
        public override string[] AltDescription => new string[]
        {
            "sussy"
        };

        private const string NoiseChange = "impostor_change";

        public override int DefaultWeightedChance { get; } = 2;

        public override ImpactLevel ImpactLevel => ImpactLevel.High;

        public IEnumerator<float> Start()
        {
            while (!Exiled.API.Features.Round.IsEnded)
            {
                yield return Timing.WaitForSeconds(UnityEngine.Random.Range(180, 300));

                ChangingHumanApparence();
                ChangingSCPApparence();
            }
        }

        private void ChangingHumanApparence()
        {
            // Liste des joueurs vivants
            List<Player> playerInServer = Player.List.Where(p => !p.IsNPC && p.IsAlive && !p.IsScp).ToList();

            if (playerInServer.Count < 2)
            {
                Log.Warn("Pas assez de joueurs vivants pour effectuer un échange !");
                return;
            }

            // Debug : afficher la liste initiale des joueurs avec leurs rôles
            Log.Debug("===== Liste des joueurs avant permutation =====");

            playerInServer.ForEach(p => Log.Debug($"{p.Nickname} ({p.Role})"));

            // Mélanger la liste des joueurs
            playerInServer.ShuffleList();

            // Copier les données actuelles des joueurs
            var originalNicknames = playerInServer.Select(p => p.Nickname).ToList();
            var originalRoles = playerInServer.Select(p => p.Role).ToList();

            // Permutation circulaire des rôles et pseudonymes
            for (int i = 0; i < playerInServer.Count; i++)
            {
                int nextIndex = (i + 1) % playerInServer.Count;
                playerInServer[i].ChangeAppearance(originalRoles[nextIndex], true);
                playerInServer[i].DisplayNickname = originalNicknames[nextIndex];

                AudioHandler.Instance.Play(playerInServer[i], SoundType.Noise, NoiseChange, 50f);

            }

            // Debug : afficher les correspondances après permutation
            Log.Debug("===== Correspondances après permutation =====");
            for (int i = 0; i < playerInServer.Count; i++)
            {
                int nextIndex = (i + 1) % playerInServer.Count;
                Log.Debug($"{originalNicknames[i]} ({originalRoles[i]}) -> {originalNicknames[nextIndex]} ({originalRoles[nextIndex]})");
            }
        }

        private void ChangingSCPApparence()
        {
            Player randomHumanPlayer = Player.List.Where(p => !p.IsNPC && p.IsAlive && !p.IsScp).ToList().GetRandomValue();

            Player randomScpPlayer = Player.List.Where(p => !p.IsNPC && p.IsAlive && p.IsScp).ToList().GetRandomValue();

            randomScpPlayer.ChangeAppearance(randomHumanPlayer.Role);
        }
    }
}