using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SettingsMenu : MonoBehaviour
{
    [Header("Difficulty")]
    [SerializeField] private TMP_Dropdown difficultyDropdown;
    
    [Header("Display")]
    [SerializeField] private Toggle fullscreenToggle;

    [Header("Audio")]
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private TextMeshProUGUI volumeValueText;

    [Header("Mouse")]
    [SerializeField] private Slider sensitivitySlider;
    [SerializeField] private TextMeshProUGUI sensitivityValueText;

    [Header("FOV")]
    [SerializeField] private Slider fovSlider;
    [SerializeField] private TextMeshProUGUI fovValueText;

    private const string PREF_FULLSCREEN = "Fullscreen";
    private const string PREF_VOLUME = "MasterVolume";
    private const string PREF_SENSITIVITY = "MouseSensitivity";
    private const string PREF_FOV = "FOV";

    private const bool DEFAULT_FULLSCREEN = true;
    private const float DEFAULT_VOLUME = 0.5f;
    private const float DEFAULT_SENSITIVITY = 0.2f;
    private const float DEFAULT_FOV = 90f;

    void OnEnable()
    {
        if (SettingsManager.Instance == null) return;

        if (difficultyDropdown != null && DifficultyManager.Instance != null)
        {
            difficultyDropdown.value = (int)DifficultyManager.Instance.CurrentDifficulty;
        }

        if (fullscreenToggle != null)
        {
            fullscreenToggle.isOn = SettingsManager.Instance.IsFullscreen;
        }

        if (volumeSlider != null)
        {
            volumeSlider.value = SettingsManager.Instance.CurrentVolume;
        }

        if (sensitivitySlider != null)
        {
            sensitivitySlider.value = SettingsManager.Instance.CurrentSensitivity;
        }

        if (fovSlider != null)
        {
            fovSlider.value = SettingsManager.Instance.CurrentFov;
        }

        RefreshLabels();
    }

    public void OnDifficultyChanged(int index)
    {
        DifficultyManager.Instance?.SetDifficulty((DifficultyLevel)index);
    }

    public void OnFullscreenChanged(bool value)
    {
        SettingsManager.Instance?.SetFullscreen(value);
    }

    public void OnVolumeChanged(float value)
    {
        SettingsManager.Instance?.SetVolume(value);
        RefreshLabels();
    }

    public void OnSensitivityChanged(float value)
    {
        SettingsManager.Instance?.SetSensitivity(value);
        RefreshLabels();
    }

    public void OnFovChanged(float value)
    {
        SettingsManager.Instance?.SetFov(value);
        RefreshLabels();
    }

    public void OnBackClicked() => gameObject.SetActive(false);
    
    public void RefreshLabels() 
    {
        if (volumeValueText != null && volumeSlider != null)
        {
            volumeValueText.text = Mathf.RoundToInt(volumeSlider.value * 100) + "%";
        }

        if (sensitivityValueText != null && sensitivitySlider != null)
        {
            sensitivityValueText.text = sensitivitySlider.value.ToString("F2");
        }

        if (fovValueText != null && fovSlider != null)
        {
            fovValueText.text = Mathf.RoundToInt(fovSlider.value).ToString();
        }
    }
}