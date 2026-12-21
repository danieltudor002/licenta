using UnityEngine;
using System.Collections.Generic;
using System.IO;
using System.Linq;

public static class Leaderboard
{
    private const string FILE_NAME = "leaderboard.json";
    private const int MAX_ENTRIES = 10;

    private static string FilePath => Path.Combine(Application.persistentDataPath, FILE_NAME);

    public static void Save(LeaderboardEntry entry)
    {
        LeaderboardData data = Load();
        data.entries.Add(entry);
        data.entries = data.entries
            .OrderByDescending(e => e.score)
            .Take(MAX_ENTRIES)
            .ToList();

        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(FilePath, json);
    }

    public static LeaderboardData Load()
    {
        if (!File.Exists(FilePath))
        {
            return new LeaderboardData();
        }

        string json = File.ReadAllText(FilePath);
        LeaderboardData data = JsonUtility.FromJson<LeaderboardData>(json);
        return data ?? new LeaderboardData();
    }

    public static List<LeaderboardEntry> GetTopScores()
    {
        return Load().entries;
    }

    public static void Clear()
    {
        if (File.Exists(FilePath))
        {
            File.Delete(FilePath);
        }
    }
}

[System.Serializable]
public class LeaderboardEntry
{
    public string name;
    public int score;
    public int wave;
    public string rank;
    public string date;
}

[System.Serializable]
public class LeaderboardData
{
    public List<LeaderboardEntry> entries = new List<LeaderboardEntry>();
}