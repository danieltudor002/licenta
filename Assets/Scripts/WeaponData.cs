using UnityEngine;

public abstract class WeaponData : ScriptableObject
{
    [field: Header("General")]
    [field: SerializeField] public string WeaponName { get; private set; }
    [field: SerializeField] public float SwapTime { get; private set; } = 0.5f;
    [field: SerializeField] public GameObject WeaponPrefab { get; private set; }
    [field: SerializeField] public Sprite Crosshair { get; private set; }
}