using UnityEngine;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] private InputManager inputManager;
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject settingsPanel;

    private bool isPaused;

    void Start()
    {
        if (pausePanel != null)
        {
            pausePanel.SetActive(false);
        }
    }

    void Update()
    {
        if (GameManager.Instance != null && 
            GameManager.Instance.CurrentState != GameManager.GameState.Playing && 
            GameManager.Instance.CurrentState != GameManager.GameState.Paused)
            return;

        if (inputManager.PauseInputPressed)
        {
            if (isPaused)
            {
                Resume();
            }
            else
            {
                Pause();
            }
        }
    }

    public void Pause()
    {
        isPaused = true;
        pausePanel?.SetActive(true);
        GameManager.Instance?.Pause();
    }

    public void Resume()
    {
        isPaused = false;
        pausePanel?.SetActive(false);
        settingsPanel?.SetActive(false);
        GameManager.Instance?.Resume();
    }

    public void OnResumeClicked() => Resume();

    public void OnRestartClicked()
    {
        Resume();
        GameManager.Instance?.Restart();
    }

    public void OnSettingsClicked()
    {
        if (pausePanel != null)
        {
            pausePanel.SetActive(false);
        }

        if (settingsPanel != null)
        {
            settingsPanel?.SetActive(true);
        }
    } 

    public void OnQuitToMainMenuClicked() => GameManager.Instance?.QuitToMainMenu();

    public void OnQuitToDesktopClicked() => GameManager.Instance?.QuitToDesktop();
}