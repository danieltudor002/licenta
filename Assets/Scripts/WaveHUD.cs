using UnityEngine;
using TMPro;
using System.Collections;

public class WaveHUD : MonoBehaviour
{
    [Header("Wave Label")]
    [SerializeField] private WaveManager waveManager;
    [SerializeField] private TextMeshProUGUI waveText;
    [SerializeField] private CanvasGroup waveTextCanvasGroup;
    [SerializeField] private float fadeDuration = 0.3f;

    private bool isShowingCountdown;
    private Coroutine textTransition;

    void Awake()
    {
        if (waveTextCanvasGroup != null)
        {
            waveTextCanvasGroup.alpha = 0f;
        }
    }

    void OnEnable()
    {
        if (waveManager != null)
        {
            waveManager.OnWaveStarted += HandleWaveStarted;
            waveManager.OnWaveCountdown += HandleWaveCountdown;
        }
    }

    void OnDisable()
    {
        if (waveManager != null)
        {
            waveManager.OnWaveStarted -= HandleWaveStarted;
            waveManager.OnWaveCountdown -= HandleWaveCountdown;
        }
    }

    private void HandleWaveStarted(int waveIndex)
    {
        isShowingCountdown = false;

        if (textTransition != null)
        {
            StopCoroutine(textTransition);
        }
        textTransition = StartCoroutine(TransitionText($"WAVE {waveIndex}"));
    }

    private void HandleWaveCountdown(int waveNumber, int secondsRemaining)
    {
        if (!isShowingCountdown)
        {
            isShowingCountdown = true;

            if (textTransition != null)
            {
                StopCoroutine(textTransition);
            }
            textTransition = StartCoroutine(TransitionText($"WAVE {waveNumber} STARTING IN {secondsRemaining}"));
        }
        else
        {
            if (waveText != null)
            {
                waveText.text = $"WAVE {waveNumber} STARTING IN {secondsRemaining}";
            }
        }
    }

    private IEnumerator TransitionText(string newText)
    {
        if (waveTextCanvasGroup != null)
        {
            float elapsed = 0f;
            float startAlpha = waveTextCanvasGroup.alpha;

            while (elapsed < fadeDuration)
            {
                elapsed += Time.deltaTime;
                waveTextCanvasGroup.alpha = Mathf.Lerp(startAlpha, 0f, elapsed / fadeDuration);
                yield return null;
            }

            waveTextCanvasGroup.alpha = 0f;
        }

        if (waveText != null)
        {
            waveText.text = newText;
        }

        if (waveTextCanvasGroup != null)
        {
            float elapsed = 0f;

            while (elapsed < fadeDuration)
            {
                elapsed += Time.deltaTime;
                waveTextCanvasGroup.alpha = elapsed / fadeDuration;
                yield return null;
            }

            waveTextCanvasGroup.alpha = 1f;
        }
    }
}