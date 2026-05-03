using System;
using System.Collections.Generic;
using System.IO;
using STS2_RunShowcase.Data;
using UnityEngine;

namespace STS2_RunShowcase.Utils
{
    public class RunHistoryManager
    {
        private static string _saveDirectory;

        static RunHistoryManager()
        {
            _saveDirectory = Path.Combine(
                Application.dataPath,
                ConfigManager.SaveDirectory.Value);

            if (!Directory.Exists(_saveDirectory))
            {
                Directory.CreateDirectory(_saveDirectory);
            }
        }

        public static void SaveRun(RunData runData)
        {
            try
            {
                string fileName = $"Run_{runData.CharacterName}_{runData.StartTime:yyyyMMdd_HHmmss}.json";
                string filePath = Path.Combine(_saveDirectory, fileName);

                string json = JsonUtility.ToJson(runData, true);
                File.WriteAllText(filePath, json);

                Plugin.Log.LogInfo($"Run saved to: {filePath}");
            }
            catch (Exception ex)
            {
                Plugin.Log.LogError($"Failed to save run: {ex.Message}");
            }
        }

        public static RunData LoadRun(string filePath)
        {
            try
            {
                if (!File.Exists(filePath))
                {
                    Plugin.Log.LogError($"Run file not found: {filePath}");
                    return null;
                }

                string json = File.ReadAllText(filePath);
                RunData runData = JsonUtility.FromJson<RunData>(json);

                Plugin.Log.LogInfo($"Run loaded from: {filePath}");
                return runData;
            }
            catch (Exception ex)
            {
                Plugin.Log.LogError($"Failed to load run: {ex.Message}");
                return null;
            }
        }

        public static List<RunData> LoadAllRuns()
        {
            List<RunData> runs = new List<RunData>();

            try
            {
                if (!Directory.Exists(_saveDirectory))
                {
                    return runs;
                }

                string[] files = Directory.GetFiles(_saveDirectory, "*.json");
                foreach (string file in files)
                {
                    RunData run = LoadRun(file);
                    if (run != null)
                    {
                        runs.Add(run);
                    }
                }

                // 按时间排序
                runs.Sort((a, b) => b.EndTime.CompareTo(a.EndTime));
            }
            catch (Exception ex)
            {
                Plugin.Log.LogError($"Failed to load runs: {ex.Message}");
            }

            return runs;
        }

        public static void DeleteRun(string filePath)
        {
            try
            {
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                    Plugin.Log.LogInfo($"Run deleted: {filePath}");
                }
            }
            catch (Exception ex)
            {
                Plugin.Log.LogError($"Failed to delete run: {ex.Message}");
            }
        }

        public static List<RunData> SearchRuns(string keyword)
        {
            List<RunData> allRuns = LoadAllRuns();
            List<RunData> filteredRuns = new List<RunData>();

            foreach (var run in allRuns)
            {
                if (run.CharacterName.Contains(keyword) ||
                    run.Seed.Contains(keyword) ||
                    (run.CustomTitle != null && run.CustomTitle.Contains(keyword)))
                {
                    filteredRuns.Add(run);
                }
            }

            return filteredRuns;
        }

        public static RunStatistics GetOverallStatistics()
        {
            List<RunData> allRuns = LoadAllRuns();
            RunStatistics totalStats = new RunStatistics();

            foreach (var run in allRuns)
            {
                totalStats.TotalDamageDealt += run.Statistics.TotalDamageDealt;
                totalStats.TotalDamageTaken += run.Statistics.TotalDamageTaken;
                totalStats.TotalCardsPlayed += run.Statistics.TotalCardsPlayed;
                totalStats.TotalGoldEarned += run.Statistics.TotalGoldEarned;
                totalStats.TotalGoldSpent += run.Statistics.TotalGoldSpent;
                totalStats.EnemiesKilled += run.Statistics.EnemiesKilled;
                totalStats.ElitesKilled += run.Statistics.ElitesKilled;
                totalStats.BossesKilled += run.Statistics.BossesKilled;
                totalStats.RestSiteVisits += run.Statistics.RestSiteVisits;
                totalStats.ShopVisits += run.Statistics.ShopVisits;
                totalStats.EventsEncountered += run.Statistics.EventsEncountered;
                totalStats.TurnsPlayed += run.Statistics.TurnsPlayed;

                if (run.Statistics.MaxDamageInOneTurn > totalStats.MaxDamageInOneTurn)
                    totalStats.MaxDamageInOneTurn = run.Statistics.MaxDamageInOneTurn;

                if (run.Statistics.MaxBlockInOneTurn > totalStats.MaxBlockInOneTurn)
                    totalStats.MaxBlockInOneTurn = run.Statistics.MaxBlockInOneTurn;
            }

            return totalStats;
        }
    }
}
