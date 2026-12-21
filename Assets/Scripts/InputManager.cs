using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    private InputSystem_Actions inputActions;

    public Vector2 MoveInput { get; private set; }
    public Vector2 LookInput { get; private set; }
    public bool JumpInput { get; private set; }
    public bool DashInput { get; private set; }
    public bool CrouchInputHeld { get; private set; }
    public bool SlideInputHeld { get; private set; }

    public bool PrimaryActionInputPressed { get; private set; }
    public bool PrimaryActionInputHeld { get; private set; }
    public bool NextWeaponInputPressed { get; private set; }
    public bool PreviousWeaponInputPressed { get; private set; }
    public bool ReloadInputPressed { get; private set; }
    public bool PauseInputPressed { get; private set; }

    void Awake()
    {
        inputActions = new InputSystem_Actions();
    }

    void OnEnable() => inputActions.Enable();
    void OnDisable() => inputActions.Disable();

    void Update()
    {
        MoveInput = inputActions.Player.Move.ReadValue<Vector2>();
        LookInput = inputActions.Player.Look.ReadValue<Vector2>();
        JumpInput = inputActions.Player.Jump.WasPressedThisFrame();
        DashInput = inputActions.Player.Dash.WasPressedThisFrame();
        CrouchInputHeld = inputActions.Player.Crouch.IsPressed();
        SlideInputHeld = inputActions.Player.Slide.IsPressed();

        PrimaryActionInputPressed = inputActions.Player.PrimaryAction.WasPressedThisFrame();
        PrimaryActionInputHeld = inputActions.Player.PrimaryAction.IsPressed();
        NextWeaponInputPressed = inputActions.Player.NextWeapon.WasPressedThisFrame();
        PreviousWeaponInputPressed = inputActions.Player.PreviousWeapon.WasPressedThisFrame();
        ReloadInputPressed = inputActions.Player.Reload.WasPressedThisFrame();
        PauseInputPressed = inputActions.Player.Pause.WasPressedThisFrame();
    }
}
