using UnityEngine;

public abstract class EnemyData : ScriptableObject
{
    [field: Header("General")]
    [field: SerializeField] public float MaxHealth { get; private set; } = 100f;
    [field: SerializeField] public float MoveSpeed { get; private set; } = 5f;
    [field: SerializeField] public float AggroRange { get; private set; } = 45f;
    [field: SerializeField] public float DeAggroRange { get; private set; } = 60f;
}
