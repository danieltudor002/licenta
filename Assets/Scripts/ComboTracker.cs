using UnityEngine;
using System;
using System.Collections.Generic;

public class ComboTracker : MonoBehaviour
{
    [Header("Base Point Values")]
    [SerializeField] private int baseKillPoints = 300;
    [SerializeField] private float headshotMultiplier = 1.5f;

    [Header("References")]
    [SerializeField] private PlayerMovement playerMovement;

    public static ComboTracker Instance { get; private set; }

    public static event Action<int, string> OnComboUpdated;
    public static event Action OnComboEnded;

    public float ComboTimerProgress => comboTimer > 0f ? comboTimer / DifficultyManager.Instance.ComboWindow : 0f;

    private int streakCount;
    private float lastKillTime = float.MinValue;
    
    private int comboCount;
    private float comboTimer;

    private readonly Dictionary<string, float> stalenessTracker = new Dictionary<string, float>();
    private readonly List<string> activeStalenessKeys = new List<string>();

    void OnEnable() 
    {
        Instance = this;
        WeaponController.OnKill += HandleKill;
    }
    
    void OnDisable()
    {
        if (Instance == this)
        {
            Instance = null;
        }
        WeaponController.OnKill -= HandleKill;
    }

    void Update()
    {
        DecayStaleness();

        if (comboTimer > 0f)
        {
            comboTimer -= Time.deltaTime;
            if (comboTimer <= 0f)
            {
                EndCombo();
            }
        }
    }

    private void HandleKill(WeaponController.KillInfo kill)
    {
        UpdateStreak();
        UpdateCombo();
        
        KillContext ctx = CurrentKillContext;
        
        string weaponKey = $"Weapon_{kill.WeaponSlot}";
        float weaponMult = CalculateStalenessMultiplier(weaponKey);
        IncreaseStaleness(weaponKey);
        
        float moveMult = 1f;
        if (ctx != KillContext.None)
        {
            if (ctx.HasFlag(KillContext.Bhop))
            {
                moveMult *= CalculateStalenessMultiplier("Move_Bhop");
                IncreaseStaleness("Move_Bhop");
            }
            if (ctx.HasFlag(KillContext.Dash))
            {
                moveMult *= CalculateStalenessMultiplier("Move_Dash");
                IncreaseStaleness("Move_Dash");
            }
            if (ctx.HasFlag(KillContext.Slide))
            {
                moveMult *= CalculateStalenessMultiplier("Move_Slide");
                IncreaseStaleness("Move_Slide");
            }
            if (ctx.HasFlag(KillContext.Aerial))
            {
                moveMult *= CalculateStalenessMultiplier("Move_Aerial");
                IncreaseStaleness("Move_Aerial");
            }
        }
        
        float accuracyMult = AccuracyMultiplier;
        float contextMult = CalculateContextMultiplier(ctx);
        float streakMult = StreakMultiplier;
        float headshotMult = kill.IsHeadshot ? headshotMultiplier : 1f;
        float comboMult = ComboMultiplier;
        float rankMult = StyleMeter.Instance != null ? StyleMeter.Instance.RankMultiplier : 1f;
        
        int finalKillPoints = Mathf.RoundToInt(baseKillPoints * headshotMult * weaponMult * moveMult * accuracyMult * contextMult * streakMult * comboMult * rankMult);
        
        string label = FormatStreakLabel(streakCount) ?? FormatKillLabel(kill.IsHeadshot, ctx);

        OnComboUpdated?.Invoke(finalKillPoints, label);
    }

    private KillContext CurrentKillContext
    {
        get
        {
            KillContext ctx = KillContext.None;
            
            if (playerMovement.IsBhopping)
            {
                ctx |= KillContext.Bhop;
            }
            if (playerMovement.IsDashing)
            {
                ctx |= KillContext.Dash;
            }
            if (playerMovement.IsSliding)
            {
                ctx |= KillContext.Slide;
            }
            if (!playerMovement.IsGrounded)
            {
                ctx |= KillContext.Aerial;
            }
            return ctx;
        }
    }

    private string FormatKillLabel(bool isHeadshot, KillContext ctx)
    {
        string state = ctx.HasFlag(KillContext.Bhop) ? "BHOP" : ctx.HasFlag(KillContext.Aerial) ? "AERIAL" : null;
        string maneuver = ctx.HasFlag(KillContext.Dash) ? "DASH" : ctx.HasFlag(KillContext.Slide) ? "SLIDE" : null;
        string modifier = isHeadshot ? "HEADSHOT" : null;

        var parts = new List<string>(4);
        if (state != null)
        {
            parts.Add(state);
        }
        if (maneuver != null)
        {
            parts.Add(maneuver);
        }
        if (modifier != null)
        {
            parts.Add(modifier);
        }
        parts.Add("KILL");

        return string.Join(" ", parts);
    }

    private void UpdateCombo()
    {
        comboCount++;
        comboTimer = DifficultyManager.Instance.ComboWindow;
    }

    private void EndCombo()
    {
        comboCount = 0;
        comboTimer = 0f;
        OnComboEnded?.Invoke();
    }

    private float ComboMultiplier => comboCount <= 1 ? 1f : Mathf.Min(1f + 0.15f * (comboCount - 1), 3f);


    private void UpdateStreak()
    {
        float window = DifficultyManager.Instance.KillStreakWindow;
        streakCount = Time.time - lastKillTime <= window ? streakCount + 1 : 1;
        lastKillTime = Time.time;
    }

    private string FormatStreakLabel(int count) => count switch
    {
        2 => "DOUBLE KILL",
        3 => "TRIPLE KILL",
        4 => "QUADRA KILL",
        5 => "PENTA KILL",
        _ when count >= 6 => "RAMPAGE",
        _ => null
    };

    private float StreakMultiplier => streakCount <= 1 ? 1f : Mathf.Min(1f + 0.2f * (streakCount - 1), 2f);

    private float CalculateStalenessMultiplier(string actionKey)
    {
        stalenessTracker.TryGetValue(actionKey, out float staleness);
        return Mathf.Lerp(1.2f, 0.3f, staleness);
    }

    private void IncreaseStaleness(string actionKey)
    {
        if (!stalenessTracker.TryGetValue(actionKey, out float staleness))
        {
            staleness = 0f;
            activeStalenessKeys.Add(actionKey);
        }

        stalenessTracker[actionKey] = Mathf.Clamp01(staleness + DifficultyManager.Instance.StalenessBuildAmount);
    }

    private void DecayStaleness()
    {
        float rate = DifficultyManager.Instance.StalenessDecayRate * Time.deltaTime;
        for (int i = 0; i < activeStalenessKeys.Count; i++)
        {
            string k = activeStalenessKeys[i];
            stalenessTracker[k] = Mathf.Max(0f, stalenessTracker[k] - rate);
        }
    }

    private float CalculateContextMultiplier(KillContext ctx)
    {
        float mult = 1f;

        if (ctx.HasFlag(KillContext.Bhop))
        {
            mult *= 1f + 0.1f * playerMovement.BhopChain;
        }
        else if (ctx.HasFlag(KillContext.Aerial))
        {
            mult *= 1.15f;
        }

        if (ctx.HasFlag(KillContext.Dash))
        {
            mult *= 1.3f;
        }

        if (ctx.HasFlag(KillContext.Slide))
        {
            mult *= 1.2f;
        }

        return mult;
    }
    
    private float AccuracyMultiplier
    {
        get
        {
            float acc = PerformanceTracker.Instance?.OverallAccuracy ?? -1f;
            if (acc < 0f)
            {
                return 1f;
            }

            var difficulty = DifficultyManager.Instance;
            if (acc < difficulty.AccuracyLowThreshold)
            {
                return Mathf.Lerp(difficulty.AccuracyPenaltyFloor, 1f, acc / difficulty.AccuracyLowThreshold);
            }
            if (acc > difficulty.AccuracyHighThreshold)
            {
                return Mathf.Lerp(1f, difficulty.AccuracyHighBonus, (acc - difficulty.AccuracyHighThreshold) / (1f - difficulty.AccuracyHighThreshold));
            }

            return 1f;
        }
    }    
}