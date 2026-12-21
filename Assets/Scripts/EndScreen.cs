using UnityEngine;
using TMPro;

public class EndScreen : MonoBehaviour
{
    [Header("Texts")]
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI rankText;
    [SerializeField] private TextMeshProUGUI waveText;
    [SerializeField] private TextMeshProUGUI killsText;
    [SerializeField] private TextMeshProUGUI accuracyText;
    [SerializeField] private TextMeshProUGUI headshotsText;

    [Header("Colors")]
    [SerializeField] private Color victoryColor = new Color(1f, 0.84f, 0f);
    [SerializeField] private Color gameOverColor = Color.red;

    void OnEnable()
    {
        if (GameManager.Instance == null) return;
        
        bool victory = GameManager.Instance.CurrentState == GameManager.GameState.Victory;

        if (titleText != null)
        {
            titleText.text = victory ? "VICTORY" : "GAME OVER";
            titleText.color = victory ? victoryColor : gameOverColor;
        }

        if (scoreText != null)
        {
            scoreText.text = $"SCORE: {GameManager.Instance.TotalScore}";
        }

        if (rankText != null)
        {
            rankText.text = $"RANK: {GameManager.Instance.FinalRank}";
        }

        if (waveText != null)
        {
            waveText.text = $"WAVE: {GameManager.Instance.CurrentWave}";
        }

        var pt = PerformanceTracker.Instance;
        if (pt != null)
        {
            int totalKills = pt.AgainstMelee.Kills + pt.AgainstRanged.Kills;
            int totalHits = pt.AgainstMelee.Hits + pt.AgainstRanged.Hits;
            int totalHeadshots = pt.AgainstMelee.Headshots + pt.AgainstRanged.Headshots;
            float accuracy = pt.TotalShotsFired > 0 ? (float)totalHits / pt.TotalShotsFired * 100f : 0f;
            float headshotPercentage = totalHits > 0 ? (float)totalHeadshots / totalHits * 100f : 0f;
            
            if (killsText != null) 
            {
                killsText.text = $"KILLS: {totalKills}";
            }
            if (accuracyText != null) 
            {
                accuracyText.text = $"ACCURACY: {accuracy:F0}%";
            }
            if (headshotsText != null) 
            {
                headshotsText.text = $"HEADSHOTS: {headshotPercentage:F0}%";
            }
        }
    }

    public void OnRestartClicked() => GameManager.Instance.Restart();

    public void OnQuitToMainMenuClicked() => GameManager.Instance.QuitToMainMenu();

    public void OnQuitToDesktopClicked() => GameManager.Instance.QuitToDesktop();
}