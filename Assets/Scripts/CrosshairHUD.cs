using UnityEngine;
using UnityEngine.UI;

public class CrosshairHUD : MonoBehaviour
{
    [SerializeField] private WeaponController weaponController;
    [SerializeField] private Image crosshairImage;

    void OnEnable()
    {
        if (weaponController != null)
        {
            weaponController.OnWeaponSwapped += HandleWeaponSwapped;
        }
    }

    void OnDisable()
    {
        if (weaponController != null)
        {
            weaponController.OnWeaponSwapped -= HandleWeaponSwapped;
        }
    }

    private void HandleWeaponSwapped(WeaponData weapon)
    {
        if (crosshairImage == null) return;

        if (weapon != null && weapon.Crosshair != null)
        {
            crosshairImage.sprite = weapon.Crosshair;
            crosshairImage.enabled = true;
        }
        else
        {
            crosshairImage.enabled = false;
        }
    }
}