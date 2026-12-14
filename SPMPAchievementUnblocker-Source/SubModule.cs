using System.IO;
using HarmonyLib;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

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

        protected override void OnBeforeInitialModuleScreenSetAsRoot()
        {
            InformationManager.DisplayMessage(new InformationMessage("SP & MP Achievement Unblocker loaded"));
        }
    }
}