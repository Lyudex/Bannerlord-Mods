using System;
using System.Collections.Generic;
using TaleWorlds.AchievementSystem;

namespace SPMPAchievementUnblocker
{
    /// <summary>
    /// The single place where this mod writes Steam stats.
    /// Steam's SetStat stores an ABSOLUTE value, so every write is "current value + something"
    /// or "at least this value", never a blind overwrite.
    /// Runs on the main thread only (AchievementManager.GetStat completes synchronously).
    /// </summary>
    internal static class StatSink
    {
        private static readonly Dictionary<string, int> Known = new Dictionary<string, int>();

        /// <summary>Counter stat: current + amount.</summary>
        /// <param name="quiet">Skip the per-increment log line in live mode (for stats that change
        /// on every kill). Dry run still logs, and failures are always logged.</param>
        public static void Add(string statId, int amount, bool quiet = false) =>
            Apply(statId, cur => cur + amount, "add " + amount, quiet);

        /// <summary>Best-value / flag stat: raise to at least value, never lower.</summary>
        public static void Max(string statId, int value) =>
            Apply(statId, cur => Math.Max(cur, value), "raise to at least " + value, false);

        private static void Apply(string statId, Func<int, int> compute, string what, bool quiet)
        {
            if (Settings.DryRun)
            {
                Log.Write("[DRY RUN] " + statId + ": " + what);
                return;
            }

            try
            {
                if (!Known.TryGetValue(statId, out int current))
                {
                    var task = AchievementManager.GetStat(statId);
                    if (!task.IsCompleted)
                    {
                        Log.Write(statId + ": stat read not ready, skipped (" + what + ")");
                        return;
                    }

                    current = task.Result;

                    // The Steam service returns -1 when stats are not initialised yet or the
                    // stat name is unknown. Never write on top of that value.
                    if (current < 0)
                    {
                        Log.Write(statId + ": Steam returned " + current + ", skipped (" + what + ")");
                        return;
                    }
                }

                int next = compute(current);
                if (next == current)
                {
                    Known[statId] = current;
                    return;
                }

                if (AchievementManager.SetStat(statId, next))
                {
                    Known[statId] = next;
                    if (!quiet) Log.Write(statId + ": " + current + " -> " + next);
                }
                else
                {
                    Log.Write(statId + ": SetStat refused (" + current + " -> " + next + ")");
                }
            }
            catch (Exception e)
            {
                Log.Write("StatSink error on " + statId + ": " + e);
            }
        }
    }
}
