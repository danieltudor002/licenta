using UnityEngine;
using UnityEngine.UI;

public class HealthHUD : MonoBehaviour
{
    [SerializeField] private Health playerHealth;
    [SerializeField] private Image healthFill;
    [SerializeField] private Image healthGhost;
    [SerializeField] private float ghostDecreaseSpeed = 2f;

    private float ghostFillTarget = 1f;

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
            HandleHealthChanged(playerHealth.CurrentHealth);
        }
    }

    void Update()
    {
        if (healthGhost == null) return;

        if (healthGhost.fillAmount > ghostFillTarget)
        {
            healthGhost.fillAmount -= ghostDecreaseSpeed * Time.deltaTime;
            if (healthGhost.fillAmount < ghostFillTarget)
            {
                healthGhost.fillAmount = ghostFillTarget;
            }
        }
        else
        {
            healthGhost.fillAmount = ghostFillTarget;
        }
    }

    private void HandleHealthChanged(float currentHealth)
    {
        if (healthFill == null || playerHealth == null) return;

        float ratio = currentHealth / playerHealth.MaxHealth;
        healthFill.fillAmount = ratio;
        ghostFillTarget = ratio;
    }
}