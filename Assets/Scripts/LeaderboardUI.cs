using UnityEngine;
using System.Collections.Generic;

public class LeaderboardUI : MonoBehaviour
{
    [SerializeField] private Transform entryContainer;
    [SerializeField] private GameObject entryPrefab;

    void OnEnable()
    {
        foreach (Transform child in entryContainer)
        {
            Destroy(child.gameObject);
        }

        List<LeaderboardEntry> topScores = Leaderboard.GetTopScores();
        
        foreach (LeaderboardEntry score in topScores)
        {
            GameObject entryObj = Instantiate(entryPrefab, entryContainer);
            LeaderboardEntryUI entryUI = entryObj.GetComponent<LeaderboardEntryUI>();
            
            if (entryUI != null)
            {
                entryUI.Setup(score);
            }
        }
    }
}
