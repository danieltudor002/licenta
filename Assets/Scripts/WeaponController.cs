using UnityEngine;
using System.Collections;
using System;

public class WeaponController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private InputManager inputManager;
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private Transform weaponHolder;
    [SerializeField] private LayerMask hitMask;
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private PlayerCamera playerCamera;

    [Header("Loadout")]
    [SerializeField] private WeaponData[] loadout;

    public event Action<HitscanWeaponData> OnFired;
    public event Action<WeaponData> OnWeaponSwapped;

    // public event Action<MeleeWeaponData> OnMeleeAttack;
    // public event Action<MeleeWeaponData> OnDashAttack;
    // public event Action<MeleeWeaponData> OnGroundSlam;

    public event Action<float> OnReloadStarted;
    public event Action OnReloadFinished;
    public event Action<int, int> OnAmmoChanged;

    public struct KillInfo
    {
        public int WeaponSlot { get; }
        public bool IsHeadshot { get; }
        public EnemyController Enemy { get; }

        public KillInfo(int weaponSlot, bool isHeadshot, EnemyController enemy)
        {
            WeaponSlot = weaponSlot;
            IsHeadshot = isHeadshot;
            Enemy = enemy;
        }
    }

    public static event Action<KillInfo> OnKill;

    private int currentIndex;
    private WeaponData CurrentWeapon => loadout[currentIndex];
    private int[] currentAmmo;
    private bool isReloading;
    private float nextFireTime;
    private Coroutine reloadCoroutine;

    private GameObject[] weaponModels;

    void Start()
    {
        if (loadout.Length == 0) return;

        currentAmmo  = new int[loadout.Length];
        weaponModels = new GameObject[loadout.Length];

        for (int i = 0; i < loadout.Length; i++)
        {
            if (loadout[i] is HitscanWeaponData h)
            {
                currentAmmo[i] = h.MagSize;
            }

            if (loadout[i].WeaponPrefab != null)
            {
                weaponModels[i] = Instantiate(loadout[i].WeaponPrefab, weaponHolder);
                weaponModels[i].SetActive(false);
            }
        }

        EquipWeapon(0);
    }

    void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameManager.GameState.Playing) return;

        if (loadout.Length == 0) return;
        HandleSwapping();
        HandleReloading();
        HandleShooting();
    }

    private void HandleSwapping()
    {
        if (inputManager.NextWeaponInputPressed)
        {
            EquipWeapon((currentIndex + 1) % loadout.Length);
        }
        else if (inputManager.PreviousWeaponInputPressed)
        {
            EquipWeapon((currentIndex - 1 + loadout.Length) % loadout.Length);
        }
    }

    private void EquipWeapon(int index)
    {
        SetModelActive(currentIndex, false);

        if (reloadCoroutine != null)
        {
            StopCoroutine(reloadCoroutine);
            reloadCoroutine = null;
            OnReloadFinished?.Invoke();
        }

        currentIndex = index;
        isReloading = false;
        nextFireTime = Time.time + CurrentWeapon.SwapTime;

        SetModelActive(currentIndex, true);

        OnWeaponSwapped?.Invoke(CurrentWeapon);
        if (CurrentWeapon is HitscanWeaponData weapon)
        {
            OnAmmoChanged?.Invoke(currentAmmo[currentIndex], weapon.MagSize);
        }
    }

    private void SetModelActive(int index, bool active)
    {
        if (index < weaponModels.Length && weaponModels[index] != null)
        {
            weaponModels[index].SetActive(active);
        }
    }

    private void HandleReloading()
    {
        if (isReloading) return;
        if (CurrentWeapon is not HitscanWeaponData hitscan) return;
        if (currentAmmo[currentIndex] >= hitscan.MagSize) return;

        if (inputManager.ReloadInputPressed || currentAmmo[currentIndex] <= 0)
        {
            reloadCoroutine = StartCoroutine(Reload(hitscan));
        }
    }

    private IEnumerator Reload(HitscanWeaponData data)
    {
        isReloading = true;
        OnReloadStarted?.Invoke(data.ReloadTime);

        yield return new WaitForSeconds(data.ReloadTime);

        currentAmmo[currentIndex] = data.MagSize;
        isReloading = false;
        reloadCoroutine = null;
        OnReloadFinished?.Invoke();
        OnAmmoChanged?.Invoke(currentAmmo[currentIndex], data.MagSize);
    }

    private void HandleShooting()
    {
        if (isReloading || Time.time < nextFireTime) return;

        if (CurrentWeapon is HitscanWeaponData hitscanData)
        {
            bool fire = hitscanData.IsAuto
                ? inputManager.PrimaryActionInputHeld
                : inputManager.PrimaryActionInputPressed;

            if (fire) 
            {
                FireHitscan(hitscanData);
            }
        }
        // else if (CurrentWeapon is MeleeWeaponData meleeData)
        // {
        //     HandleMelee(meleeData);
        // }
    }

    private void FireHitscan(HitscanWeaponData data)
    {
        nextFireTime = Time.time + (1f / data.FireRate);
        currentAmmo[currentIndex]--;
        OnAmmoChanged?.Invoke(currentAmmo[currentIndex], data.MagSize);

        OnFired?.Invoke(data);
        PerformanceTracker.Instance?.RecordShot(data.Pellets);

        AudioManager.Instance?.PlayShoot();

        for (int i = 0; i < data.Pellets; i++)
        {
            Vector3 dir = GetShootDirection(data.Spread);

            if (Physics.Raycast(cameraTransform.position, dir, out RaycastHit hit, data.Range, hitMask) && 
            hit.collider.TryGetComponent(out IDamageable target))
            {
                    bool isEnemy = hit.collider.TryGetComponent(out EnemyController enemy);
                    bool isHeadshot = isEnemy && IsHeadshot(hit);
                    bool wasDead = isEnemy && enemy.IsDead;
                    float damage = isHeadshot ? data.Damage * data.HeadshotMultiplier : data.Damage;

                    target.TakeDamage(damage);

                    if (isEnemy)
                    {
                        PerformanceTracker.Instance?.RecordHit(enemy, isHeadshot);

                        if (enemy.IsDead && !wasDead)
                        {
                            PerformanceTracker.Instance?.RecordKill(enemy);
                            OnKill?.Invoke(new KillInfo(currentIndex, isHeadshot, enemy));
                        }
                    }
            }
        }
    }

    private bool IsHeadshot(RaycastHit hit)
    {
        float normalizedY = (hit.point.y - hit.collider.bounds.min.y) / hit.collider.bounds.size.y;
        return normalizedY >= 0.8f;
    }

    // Cone spread
    private Vector3 GetShootDirection(float spreadDegrees)
    {
        if (spreadDegrees <= 0f) return cameraTransform.forward;
        Vector2 circle = UnityEngine.Random.insideUnitCircle * Mathf.Tan(spreadDegrees * Mathf.Deg2Rad);
        return (cameraTransform.forward + cameraTransform.right * circle.x + cameraTransform.up * circle.y).normalized;
    }

    public (int current, int max) GetAmmo()
    {
        if (CurrentWeapon is HitscanWeaponData data) 
        {
            return (currentAmmo[currentIndex], data.MagSize);
        }
        return (-1, -1);
    }

    // Melee
    // private void HandleMelee(MeleeWeaponData data)
    // {
    //     if (inputManager.CrouchInputHeld && !playerMovement.IsGrounded)
    //     {
    //         GroundSlam(data);
    //         return;
    //     }

    //     if (inputManager.DashInput)
    //     {
    //         DashAttack(data);
    //         return;
    //     }

    //     if (inputManager.PrimaryActionInputPressed)
    //     {
    //         MeleeAttack(data);
    //     }
    // }

    // private void MeleeAttack(MeleeWeaponData data)
    // {
    //     nextFireTime = Time.time + (1f / data.BasicAttackRate);
    //     OnMeleeAttack?.Invoke(data);
    // }

    // private void DashAttack(MeleeWeaponData data)
    // {
    //     OnDashAttack?.Invoke(data);
    // }

    // private void GroundSlam(MeleeWeaponData data)
    // {
    //     OnGroundSlam?.Invoke(data);
    // }
}
