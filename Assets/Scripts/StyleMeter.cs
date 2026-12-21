using UnityEngine;
using System;
using System.Collections.Generic;

public class StyleMeter : MonoBehaviour
{
    public static StyleMeter Instance { get; private set; }

    [Header("Rank Thresholds")]
    [SerializeField] private int thresholdC = 500;
    [SerializeField] private int thresholdB = 1000;
    [SerializeField] private int thresholdA = 2500;
    [SerializeField] private int thresholdS = 4500;
    [SerializeField] private int thresholdSSS = 7000;

    [Header("Rank Decay (points / second)")]
    [SerializeField] private float decayD = 20f;
    [SerializeField] private float decayC = 30f;
    [SerializeField] private float decayB = 50f;
    [SerializeField] private float decayA = 100f;
    [SerializeField] private float decayS = 200f;
    [SerializeField] private float decaySSS = 400f;

    [Header("References")]
    [SerializeField] private Health playerHealth;

    private float lastPlayerHealth;
    private float currentStylePoints;

    public bool DecayPaused { get; set; }
    public string CurrentRank { get; private set; } = "D";
    public static event Action<string> OnRankChanged;

    public float RankMultiplier => CurrentRank switch
    {
        "SSS" => 3.0f,
        "S"   => 2.0f,
        "A"   => 1.5f,
        "B"   => 1.2f,
        "C"   => 1.1f,
        _     => 1.0f
    };

    private float DecayRate => CurrentRank switch
    {
        "SSS" => decaySSS,
        "S" => decayS,
        "A" => decayA,
        "B" => decayB,
        "C" => decayC,
        _ => decayD
    };


    private void Awake()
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
        }
    }

    void Update()
    {
        if (currentStylePoints > 0f && !DecayPaused)
        {
            currentStylePoints = Mathf.Max(0f, currentStylePoints - DecayRate * Time.deltaTime);
            UpdateRank();
        }
    }

    public void ResetMeter()
    {
        currentStylePoints = 0f;
        CurrentRank = "D";
        OnRankChanged?.Invoke(CurrentRank);
    }

    private void HandleComboUpdated(int points, string label)
    {
        currentStylePoints += points;
        UpdateRank();
    }

    private void HandleHealthChanged(float currentHealth)
    {
        if (currentHealth >= lastPlayerHealth)
        {
            lastPlayerHealth = currentHealth;
            return;
        }

        float damageTaken = lastPlayerHealth - currentHealth;
        float pointDeduction = (damageTaken / playerHealth.MaxHealth) * currentStylePoints * DifficultyManager.Instance.DamagePenaltyCoefficient;

        currentStylePoints = Mathf.Max(0f, currentStylePoints - pointDeduction);
        lastPlayerHealth = currentHealth;

        UpdateRank();
    }

    private string ComputeRank()
    {
        if (currentStylePoints >= thresholdSSS)
        {
            return "SSS";
        }
        else if (currentStylePoints >= thresholdS)
        {
            return "S";
        }
        else if (currentStylePoints >= thresholdA)
        {
            return "A";
        }
        else if (currentStylePoints >= thresholdB)
        {
            return "B";
        }
        else if (currentStylePoints >= thresholdC)
        {
            return "C";
        }
        else
        {
            return "D";
        }
    }

    private void UpdateRank()
    {
        string newRank = ComputeRank();
        if (newRank != CurrentRank)
        {
            CurrentRank = newRank;
            OnRankChanged?.Invoke(CurrentRank);
        }
    }
}