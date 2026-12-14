using System.IO;
using HarmonyLib;
using StoryMode.GameComponents.CampaignBehaviors;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using StoryModeCampaign = StoryMode.CampaignStoryMode;

namespace SPMPAchievementUnblocker
{
    public class SubModule : MBSubModuleBase
    {
        protected override void OnSubModuleLoad()
        {
            // ...\Modules\SPMPAchievementUnblocker\bin\Win64_Shipping_Client\X.dll -> module folder
            var dllDir = Path.GetDirectoryName(typeof(SubModule).Assembly.Location);
            var moduleDir = Directory.GetParent(dllDir).Parent.FullName;
            Settings.Load(Path.Combine(moduleDir, "SubModule.xml"));

            Log.Write("OnSubModuleLoad");
            try { new Harmony("com.spmpachievementunblocker").PatchAll(); }
            catch (System.Exception e) { Log.Write("Patch failed: " + e); }
        }

        // Story mode adds AchievementsCampaignBehavior itself. A sandbox campaign does not, so add it here.
        protected override void InitializeGameStarter(Game game, IGameStarter starterObject)
        {
            try
            {
                if (!Settings.Sandbox) return;
                if (!(game.GameType is Campaign) || game.GameType is StoryModeCampaign) return;
                if (!(starterObject is CampaignGameStarter starter)) return;

                foreach (var b in starter.CampaignBehaviors)
                    if (b is AchievementsCampaignBehavior) return; // already there (another mod added it)

                starter.AddBehavior(new AchievementsCampaignBehavior());
                Log.Write("Sandbox campaign: added AchievementsCampaignBehavior");
            }
            catch (System.Exception e) { Log.Write("Sandbox setup failed: " + e); }
        }

        protected override void OnBeforeInitialModuleScreenSetAsRoot()
        {
            InformationManager.DisplayMessage(new InformationMessage("SP & MP Achievement Unblocker loaded"));
        }
    }
}
