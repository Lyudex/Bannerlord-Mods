using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using StoryMode;
using StoryMode.GameComponents.CampaignBehaviors;

namespace SPMPAchievementUnblocker
{
    /// <summary>
    /// Three methods of the achievements behaviour read StoryModeManager.Current, which is null in a
    /// sandbox campaign. One of them (ProgressImperialBarbarianVictory) runs on every completed quest.
    /// Skip them when there is no story mode. Story mode itself is untouched.
    /// </summary>
    [HarmonyPatch]
    internal static class Patch_StoryOnlyChecks
    {
        static IEnumerable<MethodBase> TargetMethods()
        {
            var t = typeof(AchievementsCampaignBehavior);
            yield return AccessTools.Method(t, "ProgressImperialBarbarianVictory");
            yield return AccessTools.Method(t, "CheckTutorialFinished");
            yield return AccessTools.Method(t, "ProgressAssembledDragonBanner");
        }

        // false = skip the original method
        static bool Prefix() => StoryModeManager.Current != null;
    }
}
