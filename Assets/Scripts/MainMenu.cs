using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class MainMenu : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject mainPanel;
    [SerializeField] private GameObject leaderboardPanel;
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject nameInputPanel;
    [SerializeField] private TMP_InputField nameInputField;

    private void Start()
    {
        ShowMainPanel();
    }

    public void ShowMainPanel()
    {
        if (mainPanel != null)
        {
            mainPanel.SetActive(true);
        }
        
        if (leaderboardPanel != null)
        {
            leaderboardPanel.SetActive(false);
        }
        
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(false);
        }

        if (nameInputPanel != null)
        {
            nameInputPanel.SetActive(false);
        }
    }

    public void OnPlayClicked()
    {
        if (mainPanel != null)
        {
            mainPanel.SetActive(false);
        }

        if (nameInputPanel != null)
        {
            nameInputPanel.SetActive(true);
        }
    }

    public void OnStartClicked()
    {
        string playerName = "NONAME";

        if (nameInputField != null && !string.IsNullOrEmpty(nameInputField.text))
        {
            playerName = nameInputField.text;
        }

        PlayerPrefs.SetString("PlayerName", playerName);
        PlayerPrefs.Save();

        SceneManager.LoadScene("Game");
    }

    public void OnSettingsClicked()
    {
        if (mainPanel != null)
        {
            mainPanel.SetActive(false);
        }

        if (settingsPanel != null)
        {
            settingsPanel.SetActive(true);
        }
    }

    public void OnLeaderboardClicked()
    {
        if (mainPanel != null)
        {
            mainPanel.SetActive(false);
        }
        if (leaderboardPanel != null)
        {
            leaderboardPanel.SetActive(true);
        }
    }

    public void OnQuitClicked()
    {
        Application.Quit();
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}