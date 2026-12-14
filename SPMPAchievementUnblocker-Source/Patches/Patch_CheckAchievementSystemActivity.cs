using HarmonyLib;
using StoryMode.GameComponents.CampaignBehaviors;

namespace SPMPAchievementUnblocker
{
    /// <summary>
    /// The story mode achievements behaviour asks CheckAchievementSystemActivity on new game,
    /// on load and on config change. If it returns false it calls DeactivateAchievements, which
    /// switches off all tracking and stat writes. Forcing true keeps achievements active with mods.
    /// </summary>
    [HarmonyPatch(typeof(AchievementsCampaignBehavior), "CheckAchievementSystemActivity")]
    internal static class Patch_CheckAchievementSystemActivity
    {
        static void Postfix(ref bool __result)
        {
            if (!__result) Log.Write("Forced CheckAchievementSystemActivity -> true");
            __result = true;
        }
    }
}
