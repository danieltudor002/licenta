using UnityEngine;
using System;

public class SettingsManager : MonoBehaviour
{
    public static SettingsManager Instance { get; private set; }

    public event Action<float> OnSensitivityChanged;
    public event Action<float> OnFovChanged;

    private const string PREF_FULLSCREEN = "Fullscreen";
    private const string PREF_VOLUME = "MasterVolume";
    private const string PREF_SENSITIVITY = "MouseSensitivity";
    private const string PREF_FOV = "FOV";

    private const bool DEFAULT_FULLSCREEN = true;
    private const float DEFAULT_VOLUME = 0.5f;
    private const float DEFAULT_SENSITIVITY = 0.2f;
    private const float DEFAULT_FOV = 90f;

    public float CurrentSensitivity { get; private set; }
    public float CurrentFov { get; private set; }
    public float CurrentVolume { get; private set; }
    public bool IsFullscreen { get; private set; }

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        LoadSettings();
    }
    
    private void LoadSettings()
    {
        CurrentSensitivity = PlayerPrefs.GetFloat(PREF_SENSITIVITY, DEFAULT_SENSITIVITY);
        CurrentFov = PlayerPrefs.GetFloat(PREF_FOV, DEFAULT_FOV);
        CurrentVolume = PlayerPrefs.GetFloat(PREF_VOLUME, DEFAULT_VOLUME);
        IsFullscreen = PlayerPrefs.GetInt(PREF_FULLSCREEN, DEFAULT_FULLSCREEN ? 1 : 0) == 1;

        AudioListener.volume = CurrentVolume;
        Screen.fullScreen = IsFullscreen;
    }

    public void SetSensitivity(float sens)
    {
        CurrentSensitivity = sens;
        PlayerPrefs.SetFloat(PREF_SENSITIVITY, sens);
        PlayerPrefs.Save();
        OnSensitivityChanged?.Invoke(sens);
    }

    public void SetFov(float fov)
    {
        CurrentFov = fov;
        PlayerPrefs.SetFloat(PREF_FOV, fov);
        PlayerPrefs.Save();
        OnFovChanged?.Invoke(fov);
    }

    public void SetVolume(float vol)
    {
        CurrentVolume = vol;
        PlayerPrefs.SetFloat(PREF_VOLUME, vol);
        PlayerPrefs.Save();
        AudioListener.volume = vol;
    }

    public void SetFullscreen(bool fullscreen)
    {
        IsFullscreen = fullscreen;
        PlayerPrefs.SetInt(PREF_FULLSCREEN, fullscreen ? 1 : 0);
        PlayerPrefs.Save();
        Screen.fullScreen = fullscreen;
    }
}