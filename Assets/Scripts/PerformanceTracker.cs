using UnityEngine;
using System.Collections.Generic;

public class PerformanceTracker : MonoBehaviour
{
    public static PerformanceTracker Instance { get; private set; }
    
    public int TotalShotsFired { get; private set; }
    public TrackedStats AgainstMelee { get; } = new TrackedStats();
    public TrackedStats AgainstRanged { get; } = new TrackedStats();

    public float OverallAccuracy => TotalShotsFired >= 10 ? 
        (float)(AgainstMelee.Hits + AgainstRanged.Hits) / TotalShotsFired : 
        -1f;

    private Dictionary<EnemyController, float> engagementTimes = new Dictionary<EnemyController, float>();

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            // DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void RecordShot(int pellets = 1) => TotalShotsFired += pellets;

    public void RecordHit(EnemyController enemy, bool isHeadshot)
    {
        TrackedStats stats = GetStatsFor(enemy);
        stats.Hits++;

        if (isHeadshot) 
        {
            stats.Headshots++;
        }
        
        if (!engagementTimes.ContainsKey(enemy))
        {
            engagementTimes[enemy] = Time.time;
        }       
    }

    public void RecordDamageTaken(EnemyController enemy)
    {
        GetStatsFor(enemy).HitsReceived++;
    }

    public void RecordKill(EnemyController enemy)
    {
        TrackedStats stats = GetStatsFor(enemy);
        stats.Kills++;

        if (engagementTimes.TryGetValue(enemy, out float startTime))
        {
            stats.TotalTTK += Time.time - startTime;
            engagementTimes.Remove(enemy);
        }
    }

    public void ResetWaveStats()
    {
        TotalShotsFired = 0;
        AgainstMelee.Reset();
        AgainstRanged.Reset();
        engagementTimes.Clear();
    }

    private TrackedStats GetStatsFor(EnemyController enemy)
    {
        return enemy is MeleeEnemyController ? AgainstMelee : AgainstRanged;
    }
}