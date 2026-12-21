using UnityEngine;
using TMPro;

public class LeaderboardEntryUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI rankText;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI waveText;
    [SerializeField] private TextMeshProUGUI dateText;

    public void Setup(LeaderboardEntry entry)
    {
        if (nameText != null)
        {
            nameText.text = entry.name;
        }
        
        if (rankText != null)
        {
            rankText.text = entry.rank;
        }

        if (scoreText != null)
        {
            scoreText.text = entry.score.ToString();
        }
        
        if (waveText != null)
        {
            waveText.text = entry.wave.ToString();
        }
        
        if (dateText != null)
        {
            dateText.text = entry.date;
        }
    }
}
