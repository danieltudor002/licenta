using UnityEngine;

public class DifficultyManager : MonoBehaviour
{
    public static DifficultyManager Instance { get; private set; }
    public DifficultyLevel CurrentDifficulty => currentDifficulty;

    [Header("Current Setting")]
    [SerializeField] private DifficultyLevel currentDifficulty = DifficultyLevel.Medium;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            currentDifficulty = (DifficultyLevel)PlayerPrefs.GetInt("GameDifficulty", 1);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void SetDifficulty(DifficultyLevel level)
    {
        currentDifficulty = level;
        PlayerPrefs.SetInt("GameDifficulty", (int)level); 
        PlayerPrefs.Save();
    }

    // Waves
    public float WaveEnemyCountMultiplier => currentDifficulty switch { DifficultyLevel.Easy => 1.5f, DifficultyLevel.Medium => 2f, DifficultyLevel.Hard => 2.5f, _ => 2f };

    // Enemies
    public float EnemyAimSmoothing         => currentDifficulty switch { DifficultyLevel.Easy => 8f,   DifficultyLevel.Medium => 5f,  DifficultyLevel.Hard => 2f,   _ => 5f };
    public float EnemyAggressionMultiplier => currentDifficulty switch { DifficultyLevel.Easy => 0.5f, DifficultyLevel.Medium => 1f,  DifficultyLevel.Hard => 1.5f, _ => 1f };
    public float EnemyPatrolRadius         => currentDifficulty switch { DifficultyLevel.Easy => 5f,   DifficultyLevel.Medium => 10f, DifficultyLevel.Hard => 15f,  _ => 10f };
    public float EnemyPatrolWaitTime       => currentDifficulty switch { DifficultyLevel.Easy => 4f,   DifficultyLevel.Medium => 2f,  DifficultyLevel.Hard => 1f,   _ => 2f };

    // Style
    public float StalenessBuildAmount => currentDifficulty switch { DifficultyLevel.Easy => 0.2f, DifficultyLevel.Medium => 0.35f, DifficultyLevel.Hard => 0.5f, _ => 0.35f };
    public float StalenessDecayRate   => currentDifficulty switch { DifficultyLevel.Easy => 0.3f, DifficultyLevel.Medium => 0.15f, DifficultyLevel.Hard => 0.1f, _ => 0.15f };
    
    public float DamagePenaltyCoefficient => currentDifficulty switch { DifficultyLevel.Easy => 0.15f, DifficultyLevel.Medium => 0.30f, DifficultyLevel.Hard => 0.60f, _ => 0.30f };
    
    public float KillStreakWindow => currentDifficulty switch { DifficultyLevel.Easy => 5f, DifficultyLevel.Medium => 3f, DifficultyLevel.Hard => 1.5f, _ => 3f };
    public float ComboWindow      => currentDifficulty switch { DifficultyLevel.Easy => 6f, DifficultyLevel.Medium => 4f, DifficultyLevel.Hard => 2f,   _ => 4f };

    // Accuracy
    public float AccuracyLowThreshold   => currentDifficulty switch { DifficultyLevel.Easy => 0.2f, DifficultyLevel.Medium => 0.3f,  DifficultyLevel.Hard => 0.4f, _ => 0.3f };
    public float AccuracyHighThreshold  => currentDifficulty switch { DifficultyLevel.Easy => 0.5f, DifficultyLevel.Medium => 0.6f,  DifficultyLevel.Hard => 0.7f, _ => 0.6f };
    public float AccuracyPenaltyFloor   => currentDifficulty switch { DifficultyLevel.Easy => 0.8f, DifficultyLevel.Medium => 0.65f, DifficultyLevel.Hard => 0.4f, _ => 0.65f };
    public float AccuracyHighBonus      => 1.2f;

    // Pickups
    public float HealthPerPickup => currentDifficulty switch { DifficultyLevel.Easy => 50f, DifficultyLevel.Medium => 25f, DifficultyLevel.Hard => 10f, _ => 25f };
}