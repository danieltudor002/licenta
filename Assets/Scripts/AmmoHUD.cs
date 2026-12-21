using UnityEngine;
using TMPro;

public class AmmoHUD : MonoBehaviour

{
    [SerializeField] private WeaponController weaponController;
    [SerializeField] private TextMeshProUGUI ammoText;

    void OnEnable()
    {
        if (weaponController != null)
        {
            weaponController.OnAmmoChanged += HandleAmmoChanged;
        }
    }

    void OnDisable()
    {
        if (weaponController != null)
        {
            weaponController.OnAmmoChanged -= HandleAmmoChanged;
        }
    }

    void Start()
    {
        if (weaponController != null)
        {
            var (current, max) = weaponController.GetAmmo();
            if (current >= 0)
            {
                HandleAmmoChanged(current, max);
            }
        }
    }

    private void HandleAmmoChanged(int currentAmmo, int magSize)
    {
        if (ammoText != null)
        {
            ammoText.text = $"{currentAmmo}/{magSize}";
        }
    }
}