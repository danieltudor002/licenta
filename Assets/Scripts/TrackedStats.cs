using UnityEngine;

public class TrackedStats
{
    public int Hits { get; set; }
    public int Headshots { get; set; }
    public int Kills { get; set; }
    public int HitsReceived { get; set; }
    public float TotalTTK { get; set; }

    public float AverageTTK => Kills > 0 ? TotalTTK / Kills : float.MaxValue;
    public float HeadshotRate => Hits > 0 ? (float)Headshots / Hits : 0f;

    public void Reset()
    {
        Hits = 0;
        Headshots = 0;
        Kills = 0;
        HitsReceived = 0;
        TotalTTK = 0f;
    }
}
