using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class StyleHUD : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI styleRankText;
    [SerializeField] private TextMeshProUGUI stylePointsText;
    [SerializeField] private TextMeshProUGUI comboFeedText;
    [SerializeField] private Image comboTimerBar;


    private const int FeedLength = 4;
    private readonly Queue<string> comboFeed = new Queue<string>(FeedLength);

    void OnEnable()
    {
        StyleMeter.OnRankChanged += HandleRankChanged;
        ScoreManager.OnScoreChanged += HandleScoreChanged;
        ComboTracker.OnComboUpdated += HandleComboUpdated;
        ComboTracker.OnComboEnded += HandleComboEnded;
    }

    void OnDisable()
    {
        StyleMeter.OnRankChanged -= HandleRankChanged;
        ScoreManager.OnScoreChanged -= HandleScoreChanged;
        ComboTracker.OnComboUpdated -= HandleComboUpdated;
        ComboTracker.OnComboEnded -= HandleComboEnded;
    }

    void Start()
    {
        if (StyleMeter.Instance != null)
        {
            HandleRankChanged(StyleMeter.Instance.CurrentRank);
        }
        if (ScoreManager.Instance != null)
        {
            HandleScoreChanged(ScoreManager.Instance.TotalScore);
        }
    }

    void Update()
    {
        if (comboTimerBar == null || ComboTracker.Instance == null) return;

        float progress = ComboTracker.Instance.ComboTimerProgress;
        comboTimerBar.fillAmount = progress;
        comboTimerBar.enabled = progress > 0f;
    }

    private void HandleRankChanged(string rank)
    {
        if (styleRankText != null)
        {
            styleRankText.text = rank;
            styleRankText.color = rank switch{
                "SSS" => new Color(1.00f, 0.84f, 0.00f),
                "S"   => new Color(0.75f, 0.25f, 0.90f),
                "A"   => new Color(0.85f, 0.10f, 0.10f),
                "B"   => new Color(0.20f, 0.85f, 0.20f),
                "C"   => new Color(0.10f, 0.85f, 0.95f),
                _     => new Color(0.70f, 0.70f, 0.75f)
            };
        }
    }

    private void HandleScoreChanged(int totalScore)
    {
        if (stylePointsText != null)
        {
            stylePointsText.text = totalScore.ToString();
        }
    }

    private void HandleComboUpdated(int points, string label)
    {
        if (comboFeedText == null) return;

        if (comboFeed.Count >= FeedLength)
        {
            comboFeed.Dequeue();
        }

        comboFeed.Enqueue($"{label} +{points}");
        comboFeedText.text = string.Join("\n", comboFeed);
    }

    private void HandleComboEnded()
    {
        comboFeed.Clear();
        
        if (comboFeedText != null)
        {
            comboFeedText.text = "";
        }
    }
}