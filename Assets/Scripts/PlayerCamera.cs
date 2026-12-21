using UnityEngine;

public class PlayerCamera : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private InputManager inputManager;
    [SerializeField] private Transform orientation;
    [SerializeField] private PlayerMovement playerMovement;
    
    [Header("Sensitivity")]
    [SerializeField] private float sensX = 0.2f;
    [SerializeField] private float sensY = 0.2f;
    
    [Header("FOV")]
    [field: SerializeField] public Camera Cam { get; private set; }

    public float BaseFOV { get; private set; }

    private float xRotation;
    private float yRotation;

    public Vector3 PositionOffset { get; set; }
    public Vector3 RotationOffset { get; set; }
    
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (SettingsManager.Instance != null)
        {
            sensX = SettingsManager.Instance.CurrentSensitivity;
            sensY = SettingsManager.Instance.CurrentSensitivity;
            Cam.fieldOfView = SettingsManager.Instance.CurrentFov;

            SettingsManager.Instance.OnSensitivityChanged += UpdateSensitivity;
            SettingsManager.Instance.OnFovChanged += UpdateFov;
        }

        BaseFOV = Cam.fieldOfView;
    }

    void OnDestroy()
    {
        if (SettingsManager.Instance != null)
        {
            SettingsManager.Instance.OnSensitivityChanged -= UpdateSensitivity;
            SettingsManager.Instance.OnFovChanged -= UpdateFov;
        }
    }
    
    void LateUpdate()
    {
        if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameManager.GameState.Playing) return;
        
        float inputX = inputManager.LookInput.x * sensX; 
        float inputY = inputManager.LookInput.y * sensY;
        
        yRotation += inputX;
        xRotation -= inputY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        float finalXRotation = xRotation + RotationOffset.x;
        transform.localRotation = Quaternion.Euler(finalXRotation, yRotation + RotationOffset.y, RotationOffset.z);
        transform.localPosition = PositionOffset;
        orientation.localRotation = Quaternion.Euler(0f, yRotation, 0f);
    }

    private void UpdateSensitivity(float newSens)
    {
        sensX = newSens;
        sensY = newSens;
    }

    private void UpdateFov(float newFov)
    {
        Cam.fieldOfView = newFov;
        BaseFOV = newFov;
    }
}