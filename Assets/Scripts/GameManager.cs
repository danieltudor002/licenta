using UnityEngine;
using UnityEngine.SceneManagement;
using System;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("References")]
    [SerializeField] private Health playerHealth;
    [SerializeField] private WaveManager waveManager;
    [SerializeField] private GameObject endScreenRoot;

    public enum GameState { Playing, GameOver, Victory, Paused }
    public GameState CurrentState { get; private set; } 

    public event Action<GameState> OnStateChanged;

    public int CurrentWave { get; private set; }
    public int TotalScore { get; set; }
    public string FinalRank { get; set; }
    public Transform PlayerTransform { get; private set; }

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void OnEnable()
    {
        if (playerHealth != null)
        {
            playerHealth.OnDeath += HandlePlayerDeath;
            waveManager.OnWaveComplete += HandleWaveComplete;
        }

        if (waveManager != null)
        {
            waveManager.OnWaveStarted += HandleWaveStarted;
            waveManager.OnWaveComplete += HandleWaveComplete;
            waveManager.OnAllWavesComplete += HandleVictory;
        }
    }

    void OnDisable()
    {
        if (Instance == this)
        {
            Instance = null;
        }
        
        if (playerHealth != null)
        {
            playerHealth.OnDeath -= HandlePlayerDeath;
        }

        if (waveManager != null)
        {
            waveManager.OnWaveStarted -= HandleWaveStarted;
            waveManager.OnWaveComplete -= HandleWaveComplete;
            waveManager.OnAllWavesComplete -= HandleVictory;
        }
    }

    void Start()
    {
        GameObject playerObj = GameObject.FindWithTag("Player");
        if (playerObj != null)
        {
            PlayerTransform = playerObj.transform;
        }

        SetState(GameState.Playing);

        if (endScreenRoot != null)
        {
            endScreenRoot.SetActive(false);
        }
    }

    private void SetState(GameState newState)
    {
        CurrentState = newState;
        OnStateChanged?.Invoke(newState);

        switch (newState)
        {
            case GameState.Playing:
                Time.timeScale = 1f;
                HideCursor();
                break;
            case GameState.GameOver:
            case GameState.Victory:
            case GameState.Paused:
                Time.timeScale = 0f;
                ShowCursor();
                break;
        }
    }

    private void HandlePlayerDeath()
    {
        StartCoroutine(EndGame(GameState.GameOver));
    }

    private void HandleVictory()
    {
        StartCoroutine(EndGame(GameState.Victory));
    }

    private IEnumerator EndGame(GameState finalState)
    {
        yield return new WaitForEndOfFrame();
        
        SetState(finalState);
        SaveScore();
        
        if (endScreenRoot != null) 
        {
            endScreenRoot.SetActive(true);
        }
    }

    private void HandleWaveStarted(int wave)
    {
        CurrentWave = wave;

        if (StyleMeter.Instance != null)
        {
            StyleMeter.Instance.ResetMeter();
            StyleMeter.Instance.DecayPaused = false;
        }
    }

    private void HandleWaveComplete(int wave)
    {
        if (StyleMeter.Instance != null)
        {
            StyleMeter.Instance.DecayPaused = true;
        }
    }

    private void SaveScore()
    {
        TotalScore = ScoreManager.Instance?.TotalScore ?? 0;
        FinalRank = ScoreManager.Instance?.FinalRank ?? "D";

        LeaderboardEntry entry = new LeaderboardEntry
        {
            name = PlayerPrefs.GetString("PlayerName", "UNKNOWN"),
            score = TotalScore,
            wave = CurrentWave,
            rank = FinalRank,
            date = System.DateTime.Now.ToString("dd.MM.yyyy HH:mm")
        };
        Leaderboard.Save(entry);
    }
    
    public void Pause()
    {
        SetState(GameState.Paused);
    }

    public void Resume()
    {
        SetState(GameState.Playing);
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void QuitToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void QuitToDesktop()
    {
        Application.Quit();
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }

    public static void ShowCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public static void HideCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}