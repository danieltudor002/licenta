using UnityEngine;

[CreateAssetMenu(fileName = "New Hitscan Weapon", menuName = "Game/Weapon/Hitscan")]
public class HitscanWeaponData : WeaponData
{
    [field: Header("Fire")]
    [field: SerializeField] public bool IsAuto { get; private set; }
    [field: SerializeField] public float Damage { get; private set; } = 20f;
    [field: SerializeField] public float HeadshotMultiplier { get; private set; } = 2f;
    [field: SerializeField] public float FireRate { get; private set; } = 10f;
    [field: SerializeField] public float Range { get; private set; } = 100f;
    [field: SerializeField] public int MagSize { get; private set; } = 30;
    [field: SerializeField] public float ReloadTime { get; private set; } = 1.5f;

    [field: Header("Spread")]
    [field: SerializeField] public int Pellets { get; private set; } = 1;
    [field: SerializeField] public float Spread { get; private set; } = 0f;

    [field: Header("Recoil")]
    [field: SerializeField] public float CameraRecoil { get; private set; } = 2f;
    [field: SerializeField] public float RecoilSpeed { get; private set; } = 10f;
    [field: SerializeField] public float RecoilRecovery { get; private set; } = 5f;
}
