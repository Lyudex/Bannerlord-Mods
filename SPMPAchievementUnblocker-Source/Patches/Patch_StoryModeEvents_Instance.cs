using HarmonyLib;
using StoryMode;
using TaleWorlds.CampaignSystem;

namespace SPMPAchievementUnblocker
{
    /// <summary>
    /// StoryModeEvents.Instance is null outside story mode. AchievementsCampaignBehavior.RegisterEvents
    /// reads two story events through it, which would throw in a sandbox campaign. In that case hand
    /// back a private, never-fired instance so the registration succeeds.
    /// </summary>
    [HarmonyPatch(typeof(StoryModeEvents), "get_Instance")]
    internal static class Patch_StoryModeEvents_Instance
    {
        private static StoryModeEvents _dummy;
        private static Campaign _dummyFor;

        static void Postfix(ref StoryModeEvents __result)
        {
            if (__result != null) return;
            var campaign = Campaign.Current;
            if (campaign == null) return;

            // One dummy per campaign, so listeners from an earlier game are never carried over
            if (_dummy == null || !ReferenceEquals(_dummyFor, campaign))
            {
                _dummy = new StoryModeEvents();
                _dummyFor = campaign;
            }
            __result = _dummy;
        }
    }
}
