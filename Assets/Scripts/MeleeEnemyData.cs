using UnityEngine;

[CreateAssetMenu(fileName = "New Melee Enemy", menuName = "Game/Enemy/Melee")]
public class MeleeEnemyData : EnemyData
{
    [field: Header("Attack")]
    [field: SerializeField] public float Damage { get; private set; } = 20f;
    [field: SerializeField] public float AttackRate { get; private set; } = 1f;
    [field: SerializeField] public float AttackRange { get; private set; } = 1.5f;
}