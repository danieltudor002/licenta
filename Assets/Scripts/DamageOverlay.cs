using UnityEngine;
using UnityEngine.UI;

public class DamageOverlay : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Health playerHealth;
    [SerializeField] private Image flashImage;
    [SerializeField] private Image vignetteImage;
    
    [Header("Flash")]
    [SerializeField] private float flashAlpha = 0.3f;
    [SerializeField] private float flashFadeSpeed = 5f;

    [Header("Low Health Vignette")]
    [SerializeField] private float lowHealthThreshold = 0.25f;
    [SerializeField] private float vignetteMaxAlpha = 0.4f;
    [SerializeField] private float vignettePulseSpeed = 3f;

    private float currentFlashAlpha;
    private float lastHealth;

    void OnEnable()
    {
        if (playerHealth != null)
        {
            playerHealth.OnHealthChanged += HandleHealthChanged;
        }
    }

    void OnDisable()
    {
        if (playerHealth != null)
        {
            playerHealth.OnHealthChanged -= HandleHealthChanged;
        }
    }

    void Start()
    {
        if (playerHealth != null)
        {
            lastHealth = playerHealth.CurrentHealth;
        }
        
        SetAlpha(flashImage, 0f);
        SetAlpha(vignetteImage, 0f);
    }

    void Update()
    {
        if (currentFlashAlpha > 0)
        {
            currentFlashAlpha = Mathf.MoveTowards(currentFlashAlpha, 0f, flashFadeSpeed * Time.deltaTime);
            SetAlpha(flashImage, currentFlashAlpha);
        }

        if (vignetteImage != null && playerHealth != null)
        {
            float healthRatio = playerHealth.CurrentHealth / playerHealth.MaxHealth;
            
            if (healthRatio <= lowHealthThreshold && healthRatio > 0f)
            {
                float pulse = (Mathf.Sin(Time.time * vignettePulseSpeed) + 1f) * 0.5f;
                float intensity = (1f - healthRatio / lowHealthThreshold) * vignetteMaxAlpha;
                SetAlpha(vignetteImage, pulse * intensity);
            }
            else
            {
                SetAlpha(vignetteImage, 0f);
            }
        }
    }

    private void HandleHealthChanged(float currentHealth)
    {
        if (currentHealth < lastHealth)
        {
            float damageRatio = (lastHealth - currentHealth) / playerHealth.MaxHealth;
            currentFlashAlpha = Mathf.Clamp(damageRatio + 0.15f, 0f, flashAlpha);
        }

        lastHealth = currentHealth;
    }

    private void SetAlpha(Image image, float alpha)
    {
        if (image == null) return;

        Color color = image.color;
        color.a = alpha;
        image.color = color;
    }
}