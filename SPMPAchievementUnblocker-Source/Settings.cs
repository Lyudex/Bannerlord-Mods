using System.Xml;

namespace SPMPAchievementUnblocker
{
    internal static class Settings
    {
        public static bool Multiplayer = true, Sandbox = true, Logging = true, DryRun = true;

        public static void Load(string moduleXmlPath)
        {
            try
            {
                var doc = new XmlDocument();
                doc.Load(moduleXmlPath);
                bool Get(string id, bool def)
                {
                    var v = doc.SelectSingleNode($"/Module/ModSettings/Setting[@id='{id}']")
                               ?.Attributes?["value"]?.Value;
                    return v == null ? def : v == "true";
                }
                Multiplayer = Get("EnableMultiplayerAchievements", true);
                Sandbox = Get("EnableSandbox", true);
                Logging = Get("EnableLogging", true);
                DryRun = Get("DryRun", true);
            }
            catch { /* keep defaults (DryRun stays on) */ }
        }
    }
}