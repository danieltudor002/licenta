using UnityEngine;

public class WeaponSway : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private InputManager inputManager;
    [SerializeField] private Transform orientation;

    [Header("Running")]
    [SerializeField] private float runSwayFrequency = 7f;
    [SerializeField] private float runSwayAmplitude = 0.02f;

    [Header("Air")]
    [SerializeField] private float airSwayFrequency = 1.5f;
    [SerializeField] private float airSwayAmplitude = 0.015f;

    [Header("Dash")]
    [SerializeField] private float dashShiftAmplitude = 0.06f;

    [Header("Recoil")]
    [SerializeField] private WeaponController weaponController;
    [SerializeField] private Vector2 recoilAmount = new Vector2(4f, -2f); 

    [Header("Reloading")]
    [SerializeField] private float reloadDipAmount = 0.8f; 
    private bool isReloading;

    [Header("Smoothing")]
    [SerializeField] private float returnSpeed = 8f;

    private Vector3 initialLocalPosition;
    private Vector3 targetOffset;
    private Vector3 currentOffset;
    private float runSwayTimer;
    private float airSwayTimer;
    private bool initialized = false;

    void OnEnable()
    {
        if (weaponController != null) 
        {
            weaponController.OnFired += HandleWeaponFired;
            weaponController.OnReloadStarted += HandleReloadStarted;
            weaponController.OnReloadFinished += HandleReloadFinished;
        }
    }

    void OnDisable()
    {
        if (weaponController != null) 
        {
            weaponController.OnFired -= HandleWeaponFired;
            weaponController.OnReloadStarted -= HandleReloadStarted;
            weaponController.OnReloadFinished -= HandleReloadFinished;
        }
    }

    void LateUpdate()
    {
        if (!initialized)
        {
            initialLocalPosition = transform.localPosition;
            initialized = true;
            return;
        }

        targetOffset = Vector3.zero;
        bool isMoving = inputManager.MoveInput.magnitude > 0.1f;

        if (playerMovement.IsGrounded && isMoving && !playerMovement.IsSliding && !playerMovement.IsDashing)
        {
            runSwayTimer += Time.deltaTime * runSwayFrequency;
            targetOffset.x += Mathf.Sin(runSwayTimer) * runSwayAmplitude;
        }
        else if (!playerMovement.IsDashing)
        {
            runSwayTimer = Mathf.Lerp(runSwayTimer, 0f, Time.deltaTime * runSwayFrequency);
        }

        if (!playerMovement.IsGrounded && !playerMovement.IsDashing)
        {
            airSwayTimer += Time.deltaTime * airSwayFrequency;
            targetOffset.y += Mathf.Sin(airSwayTimer) * airSwayAmplitude;
        }
        else
        {
            airSwayTimer = 0f;
        }

        if (playerMovement.IsDashing)
        {
            float localX = Vector3.Dot(playerMovement.DashDirection, orientation.right);
            
            if (Mathf.Abs(localX) > 0.2f)
            {
                targetOffset.x -= Mathf.Sign(localX) * dashShiftAmplitude;
            }
        }

        if (isReloading)
        {
            targetOffset.y -= reloadDipAmount;
        }

        currentOffset = Vector3.Lerp(currentOffset, targetOffset, returnSpeed * Time.deltaTime);

        if ((currentOffset - targetOffset).sqrMagnitude < 0.00001f)
        {
            currentOffset = targetOffset;
        }

        transform.localPosition = initialLocalPosition + currentOffset;
    }

    private void HandleWeaponFired(HitscanWeaponData weapon)
    {
        currentOffset += new Vector3(recoilAmount.x, recoilAmount.y, 0f);
    }

    private void HandleReloadStarted(float reloadTime)
    {
        isReloading = true;
    }
    
    private void HandleReloadFinished()
    {
        isReloading = false;
    }
}