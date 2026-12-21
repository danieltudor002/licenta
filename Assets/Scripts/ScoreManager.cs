using UnityEngine;
using System;
using System.Collections.Generic;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }

    [Header("Flawless Bonuses")]
    [SerializeField] private float flawlessWaveMultiplier = 1.2f;
    [SerializeField] private float flawlessRunMultiplier = 1.5f;

    [Header("References")]
    [SerializeField] private WaveManager waveManager;
    [SerializeField] private Health playerHealth;

    public int TotalScore { get; private set; }
    public bool AllWavesFlawless => allWaveFlawless.Count > 0 && !allWaveFlawless.Contains(false);
    public static event Action<int> OnScoreChanged;

    private int waveScore;
    private bool waveFlawless = true;
    private float lastPlayerHealth;
    
    private readonly List<int> allWaveScores = new List<int>();
    private readonly List<string> allWaveRanks = new List<string>();
    private readonly List<bool> allWaveFlawless = new List<bool>();

    public string FinalRank
    {
        get
        {
            if (allWaveRanks.Count == 0 && StyleMeter.Instance != null) 
            {
                return StyleMeter.Instance.CurrentRank;
            }
            
            float weightedSum = 0f, totalWeight = 0f;
            for (int i = 0; i < allWaveRanks.Count; i++)
            {
                float weight = i + 1f;
                weightedSum += RankToNumber(allWaveRanks[i]) * weight;
                totalWeight += weight;
            }
            return NumberToRank(Mathf.RoundToInt(weightedSum / totalWeight));
        }
    }

    void Awake()
    {
        if (Instance == null) 
        {
            Instance = this;
        }
        else 
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        lastPlayerHealth = playerHealth != null && playerHealth.CurrentHealth > 0f ? playerHealth.CurrentHealth
            : playerHealth != null ? playerHealth.MaxHealth : 0f;
    }

    void OnEnable()
    {
        ComboTracker.OnComboUpdated += HandleComboUpdated;
        if (playerHealth != null) 
        {
            playerHealth.OnHealthChanged += HandleHealthChanged;
            playerHealth.OnDeath += HandlePlayerDeath;
        }
        
        if (waveManager != null)
        {
            waveManager.OnWaveComplete += HandleWaveComplete;
            waveManager.OnAllWavesComplete += HandleAllWavesComplete;
        }
    }

    void OnDisable()
    {
        if (Instance == this)
        {
            Instance = null;
        }

        ComboTracker.OnComboUpdated -= HandleComboUpdated;
        
        if (playerHealth != null) 
        {
            playerHealth.OnHealthChanged -= HandleHealthChanged;
            playerHealth.OnDeath -= HandlePlayerDeath;
        }
        
        if (waveManager != null)
        {
            waveManager.OnWaveComplete -= HandleWaveComplete;
            waveManager.OnAllWavesComplete -= HandleAllWavesComplete;
        }
    }

    private void HandleComboUpdated(int points, string label)
    {
        TotalScore += points;
        waveScore += points;
        OnScoreChanged?.Invoke(TotalScore);
    }

    private void HandleHealthChanged(float current)
    {
        if (current < lastPlayerHealth)
        {
            waveFlawless = false;
        }
        lastPlayerHealth = current;
    }

    private void HandlePlayerDeath()
    {
        if (StyleMeter.Instance != null)
        {
            allWaveRanks.Add(StyleMeter.Instance.CurrentRank);
        }
    }


    private void HandleWaveComplete(int waveNumber)
    {
        if (waveFlawless)
        {
            int bonus = Mathf.RoundToInt(waveScore * flawlessWaveMultiplier) - waveScore;
            TotalScore += bonus;
            waveScore += bonus;
            OnScoreChanged?.Invoke(TotalScore);
        }

        allWaveScores.Add(waveScore);
        if (StyleMeter.Instance != null)
        {
            allWaveRanks.Add(StyleMeter.Instance.CurrentRank);
        }
        allWaveFlawless.Add(waveFlawless);

        waveScore = 0;
        waveFlawless = true;
    }

    private void HandleAllWavesComplete()
    {
        if (AllWavesFlawless)
        {
            TotalScore = Mathf.RoundToInt(TotalScore * flawlessRunMultiplier);
            OnScoreChanged?.Invoke(TotalScore);
        }
    }

    private static int RankToNumber(string rank) => rank switch { "SSS" => 6, "S" => 5, "A" => 4, "B" => 3, "C" => 2, _ => 1 };
    private static string NumberToRank(int n)
    {
        n = Mathf.Clamp(n, 1, 6);
        return n switch { 6 => "SSS", 5 => "S", 4 => "A", 3 => "B", 2 => "C", _ => "D" };
    }

}
