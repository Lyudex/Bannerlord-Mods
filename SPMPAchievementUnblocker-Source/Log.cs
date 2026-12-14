using System;
using System.IO;

namespace SPMPAchievementUnblocker
{
    internal static class Log
    {
        private static readonly string File_ = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            "SPMPAchievementUnblocker.log");

        public static void Write(string msg)
        {
            if (!Settings.Logging) return;
            try { File.AppendAllText(File_, DateTime.Now.ToString("s") + " " + msg + Environment.NewLine); }
            catch { }
        }
    }
}