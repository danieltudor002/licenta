using UnityEngine;
using UnityEngine.UI;

public class DashHUD : MonoBehaviour
{
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private Image dashIcon;

    void Update()
    {
        if (dashIcon == null || playerMovement == null) return;

        Color color = dashIcon.color;
        color.a = Mathf.Lerp(0.25f, 1f, playerMovement.DashCooldownProgress);
        dashIcon.color = color;
    }
}