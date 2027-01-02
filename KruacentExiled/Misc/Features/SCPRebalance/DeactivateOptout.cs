using Exiled.API.Features;
using Exiled.Events.EventArgs.Server;
using static PlayerRoles.RoleAssign.ScpSpawnPreferences;

namespace KruacentExiled.Misc.Features.SCPRebalance
{
    internal class DeactivateOptout
    {
        public void SubscribeEvents()
        {
            Exiled.Events.Handlers.Server.ChoosingStartTeamQueue += OnChoosingStartTeamQueue;
        }

        public void UnsubscribeEvents()
        {
            Exiled.Events.Handlers.Server.ChoosingStartTeamQueue -= OnChoosingStartTeamQueue;
        }


        private void OnChoosingStartTeamQueue(ChoosingStartTeamQueueEventArgs ev)
        {
            foreach (Player player in Player.List)
            {
                SpawnPreferences old = player.ScpPreferences;
                Log.Debug($"optout state for {player} : {old.OptOutOfScp}");
                if (!old.OptOutOfScp)
                {
                    continue;
                }

                SpawnPreferences newPref = new SpawnPreferences(false);
                foreach (var rolePreference in old.Preferences)
                {
                    newPref.Preferences[rolePreference.Key] = rolePreference.Value;
                }

                player.ScpPreferences = newPref;
                Log.Debug($"optout new state for {player} : {newPref.OptOutOfScp}");
            }
        }
    }
}
