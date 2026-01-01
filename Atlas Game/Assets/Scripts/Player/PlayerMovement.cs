using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.InputSystem; 

public class PlayerMovement : MonoBehaviour
{
    PlayerManager playerManager;
    AnimatorManager animatorManager;
    InputManager inputManager;
    public ThirdPersonCam cam;
    DodgeController dodgeController;

    [Header("Movement Flags")]
    public bool isSprinting;
    public bool isGrounded;
    public bool isJumping;
    public bool isInCombat;

    [Header("Movement speeds")]
    public float moveSpeed = 0f;
    public float walkSpeed = 1.5f;
    public float strafeSpeed = 3f;
    public float runSpeed = 5f;
    public float sprintSpeed = 7f;

    [Header("Player Step Climb")]
    [SerializeField] GameObject stepRayUpper;
    [SerializeField] GameObject stepRayLower;
    [SerializeField] float stepSmooth = 0.1f;
    [SerializeField] LayerMask whatIsStep;

    [Header("Slope Handling")]
    public float maxSlopeAngle;
    public float playerHeight;
    private bool exitingSlope;
    private RaycastHit slopeHit;

    private bool justLanded = false;

    [Header("Jump speeds")]
    public float jumpHeight = 3f;
    public float gravityIntensity = -15f;

    [Header("Falling")]
    public float inAirTimer;
    public float leapingVelocity;
    public float fallingVelocity;

    public float raycastOriginOffset = 0.5f;
    public LayerMask whatIsGround;

    public Transform orientation;

    Vector3 moveDirection;

    Rigidbody rb;

    private void Awake()
    {
        inputManager = GetComponent<InputManager>();
        playerManager = GetComponent<PlayerManager>();
        animatorManager = GetComponent<AnimatorManager>();
        dodgeController = GetComponent<DodgeController>();
    }

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
    }

    //bags all movement into one function
    public void HandleAllMovement()
    {
        if (dodgeController != null && dodgeController.IsDodging)
        {
            HandleFallingAndLanding(); // still allow gravity / grounding
            return;
        }

        if (cam.currentStyle == ThirdPersonCam.CameraStyle.Combat)
        {
            isInCombat = true;
        }
        else
        {
            isInCombat = false;
        }

            HandleFallingAndLanding();

        if (playerManager.isInteracting)
        {
            return;
        }

        if (animatorManager.animator.GetBool("moveLock"))
        {
            return;
        }

        MovePlayer();
        SpeedControl();
        if (isGrounded && !isJumping && !OnSlope())
        {
          StepClimb();
        }


    }
 
    // player movement, handles speed and final force calculations
    private void MovePlayer()
    {
        // calculate movement direction
        moveDirection = orientation.forward * inputManager.verticalInput + orientation.right * inputManager.horizontalInput;
        moveDirection.Normalize();
        //moveDirection.y = 0;

        if (isInCombat)
        {
            moveSpeed = strafeSpeed;
        }
        else
        {
            if (isSprinting)
            {
                moveSpeed = sprintSpeed;
            }
            else
            {
                {
                    if (inputManager.moveAmount >= 0.5f)
                    {
                        moveSpeed = runSpeed;
                    }
                    else
                    {
                        moveSpeed = walkSpeed;
                    }
                }
            }
        }
        
        if (OnSlope() && !isJumping)
        {
           rb.AddForce(GetSlopeMoveDirection() * moveSpeed * 20f, ForceMode.Force);
           if(rb.linearVelocity.y > 0)
            {
                rb.AddForce(Vector3.down * 80f, ForceMode.Force);
           }
        }

        if (justLanded)
        {
            // Strong downward force for one frame to lock to slope
            rb.AddForce(Vector3.down * 200f, ForceMode.Impulse);
            justLanded = false;
        }

        moveDirection = moveDirection * moveSpeed;

        Vector3 movementVelocity = moveDirection;
        movementVelocity.y = rb.linearVelocity.y;
        rb.linearVelocity = movementVelocity;

        rb.useGravity = !OnSlope();
    }

    private void SpeedControl()
    {


        //limit speed on slope
        if (OnSlope() && !isJumping)
        {
            if(rb.linearVelocity.magnitude > moveSpeed)
                rb.linearVelocity = rb.linearVelocity.normalized * moveSpeed;
        }

        //limit speed on ground
        else
        {
            Vector3 flatVel = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);

            if (flatVel.magnitude > moveSpeed)
            {
                Vector3 limitedVel = flatVel.normalized * moveSpeed;
                rb.linearVelocity = new Vector3(limitedVel.x, rb.linearVelocity.y, limitedVel.z);
            }
        }
    }

    //handles fall and land animations as well as grounded raycasts
    private void HandleFallingAndLanding()
    {
        RaycastHit hit;
        Vector3 raycastOrigin = transform.position;
        raycastOrigin.y = raycastOrigin.y + raycastOriginOffset;


        if (!isGrounded && !isJumping)
        {
            if (!playerManager.isInteracting)
            {
                animatorManager.PlayTargetAnimation("Falling", true);
            }

            inAirTimer = inAirTimer + Time.deltaTime;
            //rb.AddForce(transform.forward * leapingVelocity);
            rb.AddForce(-Vector3.up * fallingVelocity * inAirTimer);
        }

        if (Physics.SphereCast(raycastOrigin, 0.2f, -Vector3.up, out hit, 2, whatIsGround))
        {

            if (!isGrounded && playerManager.isInteracting && inAirTimer < 1f)
            {
                animatorManager.PlayTargetAnimation("Land", true);
            }
            else if (!isGrounded && playerManager.isInteracting && inAirTimer >= 1f)
            {
                animatorManager.PlayTargetAnimation("HardLand", true);
            }

            inAirTimer = 0;
            isGrounded = true;
            if (isJumping && rb.linearVelocity.y <= 0f)
            {
                isJumping = false;
                justLanded = false;
                animatorManager.animator.SetBool("isJumping", false);
            }
            Invoke(nameof(ResetJump), 0.25f);
        }
        else
        {
            isGrounded = false;
        }
    }

    //plays jump animation and applies jump force
    public void HandleJumping()
    {
        if (isGrounded)
        {
            isJumping = true;
            animatorManager.animator.SetBool("isJumping", true);
            animatorManager.PlayTargetAnimation("Jump", false);

            Vector3 jumpDirection = moveDirection.normalized;
            rb.AddForce(jumpDirection * leapingVelocity, ForceMode.Impulse);

            float jumpingVelocity = Mathf.Sqrt(-2 * gravityIntensity * jumpHeight);
            Vector3 playerVelocity = moveDirection;
            playerVelocity.y = jumpingVelocity;
            rb.linearVelocity = playerVelocity;
        }
    }

    private void ResetJump()
    {
        isJumping = false;
    }

    //checks if player is on a slope greater than the max slope angle set
    private bool OnSlope()
    {

        if (Physics.Raycast(transform.position, Vector3.down, out slopeHit, playerHeight * 0.5f + 0.3f))
        {
            float angle = Vector3.Angle(Vector3.up, slopeHit.normal);
            return angle < maxSlopeAngle && angle != 0;
        }
    return false;
    }

    //finds direction to move along slope
    private Vector3 GetSlopeMoveDirection()
    {
        return Vector3.ProjectOnPlane(moveDirection, slopeHit.normal);
    }


    // function to step over small obstacles and walk up stairs
    void StepClimb()
    {
        

        //moveDirection = transform.TransformDirection(moveDirection).normalized;
        float stepRayLowerOffset = 0.25f;
        float stepRayUpperOffset = 0.35f;

        Debug.DrawRay(stepRayLower.transform.position, moveDirection * stepRayLowerOffset, Color.green);
        Debug.DrawRay(stepRayUpper.transform.position, moveDirection * stepRayUpperOffset, Color.red);

        if (moveDirection.sqrMagnitude > 0.1f)
        {
            if (Physics.Raycast(stepRayLower.transform.position, moveDirection, out RaycastHit hitLower, stepRayLowerOffset, whatIsStep))
            {
                Debug.Log($"Hit lower step: {hitLower.collider.name}");
                float hitLowerAngle = Vector3.Angle(transform.up, hitLower.normal);
                if (Mathf.Abs(hitLowerAngle - 90f) > 1f)
                {
                    Debug.Log("Step is not 90 degrees (probably terrain deformation / slope), not stepping up");
                    return;
                }

                if (!Physics.Raycast(stepRayUpper.transform.position, moveDirection, stepRayUpperOffset, whatIsStep))
                {
                    Debug.Log("No upper step hit, stepping up");
                    rb.position -= new Vector3(0f, -stepSmooth, 0f);
                }
            }
        }
    }
}
