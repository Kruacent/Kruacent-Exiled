using HarmonyLib;
using PlayerRoles.PlayableScps.Trackers;

namespace KruacentExiled.Misc.Patches
{
    public static class LastHumanTrackerPatches
    {
        [HarmonyPatch(typeof(LastHumanTracker), nameof(LastHumanTracker.LateUpdate))]
        public static class LateUpdatePatch
        {

            public static bool Prefix()
            {
                return false;
            }

        }
    }
}
