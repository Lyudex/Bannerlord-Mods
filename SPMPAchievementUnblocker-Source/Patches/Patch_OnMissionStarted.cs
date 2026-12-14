using HarmonyLib;
using StoryMode.GameComponents.CampaignBehaviors;
using TaleWorlds.MountAndBlade;

namespace SPMPAchievementUnblocker
{
    /// <summary>
    /// The story mode achievements behaviour calls OnMissionStarted for every campaign mission
    /// and adds its own mission logic there. We add ours right after it.
    /// Because the behaviour only exists in story mode, and removes its listeners if achievements
    /// are genuinely deactivated, this keeps the new logic story-mode only.
    /// </summary>
    [HarmonyPatch(typeof(AchievementsCampaignBehavior), "OnMissionStarted")]
    internal static class Patch_OnMissionStarted
    {
        static void Postfix()
        {
            if (!Settings.Multiplayer) return;

            var mission = Mission.Current;
            if (mission == null) return;
            if (mission.GetMissionBehavior<SpMultiplayerStatLogic>() != null) return;

            mission.AddMissionBehavior(new SpMultiplayerStatLogic());
            Log.Write("Added SpMultiplayerStatLogic to mission");
        }
    }
}
