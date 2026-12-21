using UnityEngine;

public class HealthPickup : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && other.TryGetComponent(out Health health))
        {
            float healAmount = DifficultyManager.Instance != null ? DifficultyManager.Instance.HealthPerPickup : 25f;
            health.Heal(healAmount);
            Destroy(gameObject);
        }
    }
}