using UnityEngine;

[CreateAssetMenu(fileName = "New Melee Weapon", menuName = "Game/Weapon/Melee")]
public class MeleeWeaponData : WeaponData
{
    [field: Header("Basic Attack")]
    [field: SerializeField] public float BasicAttackDamage { get; private set; } = 50f;
    [field: SerializeField] public float BasicAttackRange { get; private set; } = 2f;
    [field: SerializeField] public float BasicAttackRate { get; private set; } = 1.5f;

    [field: Header("Dash Attack")]
    [field: SerializeField] public float DashAttackDamage { get; private set; } = 80f;
    [field: SerializeField] public float DashAttackRange { get; private set; } = 3f;

    [field: Header("Ground Slam")]
    [field: SerializeField] public float GroundSlamDamage { get; private set; } = 100f;
    [field: SerializeField] public float GroundSlamRadius { get; private set; } = 4f;
    [field: SerializeField] public float GroundSlamDownforce { get; private set; } = 30f;
}
