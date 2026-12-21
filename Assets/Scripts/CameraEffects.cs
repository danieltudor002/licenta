using UnityEngine;

public class CameraEffects : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerCamera playerCamera;
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private Transform orientation;
    [SerializeField] private WeaponController weaponController;

    [Header("Head Bob")]
    [SerializeField] private float bobFrequency = 8f;
    [SerializeField] private float bobAmplitude = 0.035f;

    [Header("Landing")]
    [SerializeField] private float shakeIntensityFactor = 0.6f;
    [SerializeField] private float maxShakeIntensity = 3f;
    [SerializeField] private float shakeDecaySpeed = 15f;
    private float shakeAmplitude;
    private float shakeTimer;

    [Header("Dash")]
    [SerializeField] private float dashFovIncrease = 7f;
    [SerializeField] private float dashFovChangeSpeed = 12f;
    [SerializeField] private float maxDashTilt = 3f;
    [SerializeField] private float dashTiltSpeed = 15f;

    [Header("Slide")]
    [SerializeField] private float slideFovIncrease = 10f;
    [SerializeField] private float slideFovChangeSpeed = 10f;

    private float bobTimer;
    private float currentTilt;
    private float currentSlideFovOffset;
    private float currentDashFovOffset;

    private Vector3 recoilTarget;
    private Vector3 recoilCurrent;
    private float recoilKickSpeed;
    private float recoilRecoverySpeed;

    void OnEnable()
    {
        if (playerMovement != null)
        {
            playerMovement.OnLanded += HandleLanding;
        }
        if (weaponController != null)
        {
            weaponController.OnFired += HandleWeaponFired;
        }
    }

    void OnDisable()
    {
        if (playerMovement != null)
        {
            playerMovement.OnLanded -= HandleLanding;
        }
        if (weaponController != null)
        {
            weaponController.OnFired -= HandleWeaponFired;
        }
    }

    void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameManager.GameState.Playing) return;
        
        Vector3 posOffset = Vector3.zero;
        Vector3 rotOffset = Vector3.zero;

        bool isMoving = playerMovement.MoveDirection.magnitude > 0.1f;
        if (playerMovement.IsGrounded && isMoving && !playerMovement.IsSliding && !playerMovement.IsDashing)
        {
            bobTimer += Time.deltaTime * bobFrequency;
            posOffset.y += Mathf.Sin(bobTimer) * bobAmplitude;
        }
        else
        {
            bobTimer = Mathf.Lerp(bobTimer, 0f, Time.deltaTime * bobFrequency);
        }

        if (shakeAmplitude > 0f)
        {
            shakeTimer += Time.deltaTime;
            rotOffset.x += Mathf.Sin(shakeTimer * 10f) * shakeAmplitude;
            rotOffset.z += Mathf.Sin(shakeTimer * 7f) * shakeAmplitude * 0.5f;
            shakeAmplitude = Mathf.Lerp(shakeAmplitude, 0f, shakeDecaySpeed * Time.deltaTime);
            if (shakeAmplitude < 0.01f)
            {
                shakeAmplitude = 0f;
            }
        }

        float targetTilt = 0f;
        float dashFovTarget = 0f;
        if (playerMovement.IsDashing)
        {
            float localX = Vector3.Dot(playerMovement.DashDirection, orientation.right);
            float localZ = Vector3.Dot(playerMovement.DashDirection, orientation.forward);
            targetTilt = -localX * maxDashTilt;
            dashFovTarget = dashFovIncrease * Mathf.Abs(localZ);
        }
        currentDashFovOffset = Mathf.Lerp(currentDashFovOffset, dashFovTarget, dashFovChangeSpeed * Time.deltaTime);
        currentTilt = Mathf.Lerp(currentTilt, targetTilt, dashTiltSpeed * Time.deltaTime);
        if (Mathf.Abs(currentTilt) < 0.01f) 
        {
            currentTilt = 0f;
        }
        rotOffset.z += currentTilt;

        float slideFovTarget = playerMovement.IsSliding ? slideFovIncrease : 0f;
        currentSlideFovOffset = Mathf.Lerp(currentSlideFovOffset, slideFovTarget, slideFovChangeSpeed * Time.deltaTime);
        playerCamera.Cam.fieldOfView = playerCamera.BaseFOV + currentSlideFovOffset + currentDashFovOffset;

        playerCamera.PositionOffset = posOffset;
        playerCamera.RotationOffset = rotOffset;
    }

    private void HandleLanding(float fallHeight)
    {
        float intensity = Mathf.Clamp(fallHeight * shakeIntensityFactor, 0f, maxShakeIntensity);
        if (intensity > 0.2f)
        {
            shakeAmplitude = intensity;
            shakeTimer = 0f;
        }
    }

    private void HandleWeaponFired(HitscanWeaponData weapon)
    {
        
    }
}