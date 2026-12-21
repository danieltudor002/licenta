using UnityEngine;
using System;

public class Health : MonoBehaviour, IDamageable
{
    [field: SerializeField] public float MaxHealth { get; private set; } = 100f;

    public float CurrentHealth { get; private set; }

    public event Action OnDeath;
    public event Action<float> OnHealthChanged;

    void Awake()
    {
        CurrentHealth = MaxHealth;
    }
    
    public void InitHealth(float value)
    {
        MaxHealth = value;
        CurrentHealth = value;
    }

    public void TakeDamage(float amount)
    {
        if (CurrentHealth <= 0f) return;

        CurrentHealth = Mathf.Max(0f, CurrentHealth - amount);
        OnHealthChanged?.Invoke(CurrentHealth);

        if (CurrentHealth <= 0f)
        {
            OnDeath?.Invoke();
        }
    }

    public void Heal(float amount)
    {
        if (CurrentHealth <= 0f) return;
        
        CurrentHealth = Mathf.Min(MaxHealth, CurrentHealth + amount);
        OnHealthChanged?.Invoke(CurrentHealth);
    }
}
