using UnityEngine;

[CreateAssetMenu(fileName = "New Ranged Enemy", menuName = "Game/Enemy/Ranged")]
public class RangedEnemyData : EnemyData
{
    [field: Header("Attack")]
    [field: SerializeField] public float Damage { get; private set; } = 10f;
    [field: SerializeField] public float FireRate { get; private set; } = 2f;
    [field: SerializeField] public float ProjectileSpeed { get; private set; } = 10f;

    [field: Header("Positioning")]
    [field: SerializeField] public float PreferredRange { get; private set; } = 15f;
    [field: SerializeField] public float MinRange { get; private set; } = 10f;
    [field: SerializeField] public float FireRange { get; private set; } = 25f;
}