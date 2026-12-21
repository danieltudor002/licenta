using UnityEngine;
using System;
using System.Collections;

public class PlayerMovement : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private InputManager inputManager;
    [SerializeField] private Transform orientation;
    private Rigidbody rb;
    private CapsuleCollider col;

    [Header("Movement")]
    [SerializeField] private float runSpeed = 12f;
    [SerializeField] private float maxAirSpeed = 10f;
    [SerializeField] private float airAccel = 10f;

    [Header("Jumping")]
    [SerializeField] private float jumpForce = 12f;
    [SerializeField] private float gravity = 25f;
    [SerializeField] private float jumpCooldown = 0.2f;
    private float jumpCooldownTimer;
    private bool canJump => jumpCooldownTimer <= 0f;
    private bool justJumped;
    private bool justLanded;

    [Header("Jump Timing")]
    [SerializeField] private float coyoteTime = 0.1f;
    [SerializeField] private float jumpBufferTime = 0.2f;
    private float coyoteTimer;
    private float jumpBufferTimer;

    [Header("Sliding")]
    [SerializeField] private float slideForce = 4f;
    [SerializeField] private float slideDamping = 3f;
    [SerializeField] private float slideThreshold = 10f;
    [SerializeField] private float slideStopSpeed = 6f;
    [SerializeField] private float slideGraceDuration = 0.2f;
    public bool IsSliding { get; private set; }
    private bool wantsToSlide;
    private bool slideEnded;
    private float slideGraceTimer;

    [Header("Crouching")]
    [SerializeField] private float crouchSpeed = 6f;
    [SerializeField] private float slideDownForce = 5f;
    private bool isCrouching;

    [Header("Dashing")]
    [SerializeField] private float dashForce = 30f;
    [SerializeField] private float dashDuration = 0.15f;
    [SerializeField] private float dashEndVelocityMultiplier = 0.5f;
    [SerializeField] private float dashCooldown = 2f;
    private float dashCooldownTimer;
    public bool IsDashing { get; private set; }
    public bool CanDash => dashCooldownTimer <= 0f && !IsDashing;
    public float DashCooldownProgress => dashCooldownTimer <= 0f ? 1f : 1f - (dashCooldownTimer / dashCooldown);

    [Header("Bunny Hopping")]
    [SerializeField] private float bhopSpeedThreshold = 14f;
    private int preLandingBhopChain;
    public int BhopChain { get; private set; }
    public bool IsBhopping => BhopChain >= MIN_BHOP_CHAIN && !IsGrounded;
    private bool canDoubleJump;

    [Header("Ground Detection")]
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float groundCheckSphereRadius = 0.3f;
    public bool IsGrounded { get; private set; }
    private RaycastHit groundHit;

    [Header("Slopes")]
    [SerializeField] private float minSlopeAngle = 0.1f;
    [SerializeField] private float maxSlopeAngle = 45f;
    [SerializeField] private float slopeDownforce = 80f; 

    public Vector3 MoveDirection { get; private set; }
    public Vector3 Velocity => rb.linearVelocity;
    public Vector3 DashDirection { get; private set; }
    public event Action<float> OnLanded;
    private float lastGroundedY;

    private float standingHeight;
    private Vector3 standingCenter;

    private const float MOVEMENT_MULTIPLIER = 10f;
    private const float CROUCH_HEIGHT_MULTIPLIER = 0.5f;
    private const float SLIDE_HEIGHT_MULTIPLIER = 0.5f;
    private const float DEFAULT_HEIGHT_MULTIPLIER = 1f;
    private const float GROUND_CAST_OFFSET = 0.2f;
    private const float JUMP_BUFFER_RAYCAST_DISTANCE = 1.5f;
    private const int MIN_BHOP_CHAIN = 2;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        col = GetComponent<CapsuleCollider>();
        rb.freezeRotation = true;

        standingHeight = col.height;
        standingCenter = col.center;
    }

    void Update()
    {
        bool wasGrounded = IsGrounded;

        float castDistance = (col.height * 0.5f) - groundCheckSphereRadius + GROUND_CAST_OFFSET;
        IsGrounded = Physics.SphereCast(transform.position, groundCheckSphereRadius, Vector3.down, out groundHit, castDistance, groundLayer);

        if (!wasGrounded && IsGrounded)
        {
            justLanded = true;
            canDoubleJump = true;
            preLandingBhopChain = BhopChain;
            BhopChain = 0;

            float fallHeight = lastGroundedY - transform.position.y;
            if (fallHeight > 0f)
            {
                OnLanded?.Invoke(fallHeight);
            }
        }

        if (IsGrounded)
        {
            lastGroundedY = transform.position.y;
        }

        coyoteTimer = IsGrounded ? coyoteTime : coyoteTimer - Time.deltaTime;
        jumpBufferTimer = inputManager.JumpInput ? jumpBufferTime : jumpBufferTimer - Time.deltaTime;

        if (jumpCooldownTimer > 0f) 
        { 
            jumpCooldownTimer -= Time.deltaTime;
        }

        if (dashCooldownTimer > 0f) 
        { 
            dashCooldownTimer -= Time.deltaTime;
        }

        HandleInput();
    }

    private void FixedUpdate()
    {
        // rb.linearDamping = (IsGrounded && !IsDashing && !justJumped && !justLanded)
        //     ? (IsSliding ? slideDamping : groundDamping)
        //     : 0f;

        rb.linearDamping = (IsGrounded && !IsDashing && !justJumped && !justLanded && IsSliding) ? slideDamping : 0f;

        justJumped = false;
        justLanded = false;

        MovePlayer();

        if (wantsToSlide)
        {
            wantsToSlide = false;
            StartSlide();
        }

        if (!IsGrounded && !IsDashing)
        {
            rb.AddForce(Vector3.down * gravity, ForceMode.Acceleration);
        }
    }

    private void HandleInput()
    {
        MoveDirection = (orientation.forward * inputManager.MoveInput.y + orientation.right * inputManager.MoveInput.x).normalized;
        Vector3 flatVel = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        bool isInJumpBufferWindow = rb.linearVelocity.y < 0 && Physics.Raycast(transform.position, Vector3.down, JUMP_BUFFER_RAYCAST_DISTANCE, groundLayer);

        // Jump
        if (jumpBufferTimer > 0f && coyoteTimer > 0f && canJump)
        {
            if (IsSliding)
            {
                StopSlide();
                wantsToSlide = false;
                slideEnded = true;
            }

            float hSpeed = new Vector2(rb.linearVelocity.x, rb.linearVelocity.z).magnitude;
            BhopChain = (justLanded && hSpeed >= bhopSpeedThreshold) ? preLandingBhopChain + 1 : 0;

            jumpBufferTimer = 0f;
            coyoteTimer = 0f;
            Jump();
        }
        else if (inputManager.JumpInput && !IsGrounded && coyoteTimer <= 0f && canDoubleJump && !IsSliding && !isInJumpBufferWindow)
        {
            canDoubleJump = false;
            Jump();
        }

        // Dash
        if (inputManager.DashInput && CanDash)
        {
            StartCoroutine(Dash());
        }

        // Crouch
        if (inputManager.CrouchInputHeld && !IsSliding && !isCrouching)
        {
            isCrouching = true;
            ScaleCollider(CROUCH_HEIGHT_MULTIPLIER);
            if (IsGrounded)
            {
                rb.AddForce(Vector3.down * slideDownForce, ForceMode.Impulse);
            }
        }
        else if (!inputManager.CrouchInputHeld && isCrouching)
        {
            isCrouching = false;
            ScaleCollider(DEFAULT_HEIGHT_MULTIPLIER);
        }

        // Slide
        if (inputManager.SlideInputHeld && IsGrounded && !isCrouching && !IsSliding && !slideEnded && flatVel.magnitude >= slideThreshold)
        {
            wantsToSlide = true;
        }
        if (IsSliding)
        {
            if (!inputManager.SlideInputHeld && slideGraceTimer <= 0f)
            {
                slideGraceTimer = slideGraceDuration;
            }
            if (slideGraceTimer > 0f)
            {
                slideGraceTimer -= Time.deltaTime;
            }
            if ((inputManager.SlideInputHeld && flatVel.magnitude < slideStopSpeed) || (!inputManager.SlideInputHeld && slideGraceTimer <= 0f))
            {
                StopSlide();
                slideEnded = true;
            }
        }
        if (!inputManager.SlideInputHeld)
        {
            slideEnded = false;
        }
    }

    private void MovePlayer()
    {
        if (IsDashing) return;

        if (IsGrounded && !IsSliding)
        {
            float targetSpeed = isCrouching ? crouchSpeed : runSpeed;

            if (OnSlope())
            {
                Vector3 slopeDir = GetSlopeMoveDirection();
                Vector3 targetVel = slopeDir * targetSpeed;
                Vector3 newVel = Vector3.MoveTowards(rb.linearVelocity, targetVel, targetSpeed * MOVEMENT_MULTIPLIER * Time.fixedDeltaTime);
                rb.linearVelocity = newVel;
                rb.AddForce(Vector3.down * slopeDownforce, ForceMode.Force);
            }
            else
            {
                Vector3 flatVel = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
                Vector3 targetVel = MoveDirection * targetSpeed;
                Vector3 newVel = Vector3.MoveTowards(flatVel, targetVel, targetSpeed * MOVEMENT_MULTIPLIER * Time.fixedDeltaTime);
                rb.linearVelocity = new Vector3(newVel.x, rb.linearVelocity.y, newVel.z);
            }
        }
        else if (!IsGrounded)
        {
            Accelerate(MoveDirection, maxAirSpeed, airAccel);
        }
    }

    private bool OnSlope()
    {
        if (!IsGrounded) return false;
        float angle = Vector3.Angle(Vector3.up, groundHit.normal);
        return angle > minSlopeAngle && angle <= maxSlopeAngle;
    }

    private Vector3 GetSlopeMoveDirection()
    {
        return Vector3.ProjectOnPlane(MoveDirection, groundHit.normal).normalized;
    }

    private void Accelerate(Vector3 wishDir, float wishSpeed, float accel)
    {
        float currentSpeed = Vector3.Dot(rb.linearVelocity, wishDir);
        float addSpeed = wishSpeed - currentSpeed;
        if (addSpeed <= 0) return;

        float accelForce = accel * wishSpeed;
        if (accelForce * Time.fixedDeltaTime > addSpeed)
        {
            accelForce = addSpeed / Time.fixedDeltaTime;
        }

        rb.AddForce(wishDir * accelForce, ForceMode.Force);
    }

    private void Jump()
    {
        rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        rb.AddForce(transform.up * jumpForce, ForceMode.Impulse);
        jumpCooldownTimer = jumpCooldown;
        justJumped = true;
    }

    private IEnumerator Dash()
    {
        IsDashing = true;
        Vector3 dir = MoveDirection.magnitude > 0 ? MoveDirection : orientation.forward;
        DashDirection = dir;
        rb.linearVelocity = Vector3.zero;
        rb.AddForce(dir * dashForce, ForceMode.Impulse);

        yield return new WaitForSeconds(dashDuration);
        if (IsGrounded)
        {
            rb.linearVelocity *= dashEndVelocityMultiplier;
        }
        IsDashing = false;
        dashCooldownTimer = dashCooldown;
    }

    private void StartSlide()
    {
        IsSliding = true;
        ScaleCollider(SLIDE_HEIGHT_MULTIPLIER);
        rb.AddForce(Vector3.down * slideDownForce, ForceMode.Impulse);
        rb.AddForce(MoveDirection * slideForce, ForceMode.Impulse);
    }

    private void StopSlide()
    {
        IsSliding = false;
        ScaleCollider(DEFAULT_HEIGHT_MULTIPLIER);
    }

    private void ScaleCollider(float multiplier)
    {
        col.height = standingHeight * multiplier;
        col.center = new Vector3(standingCenter.x, standingCenter.y * multiplier, standingCenter.z);
    }
}