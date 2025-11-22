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

    [Header("Movement Flags")]
    public bool isSprinting;
    public bool isGrounded;
    public bool isJumping;
    public bool isInCombat;

    [Header("Movement speeds")]
    public float walkSpeed = 1.5f;
    public float strafeSpeed = 3f;
    public float runSpeed = 5f;
    public float sprintSpeed = 7f;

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
    }

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
    }

    public void HandleAllMovement()
    {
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

        MovePlayer();

    }
 

    private void MovePlayer()
    {
        // calculate movement direction
        moveDirection = orientation.forward * inputManager.verticalInput + orientation.right * inputManager.horizontalInput;
        moveDirection.Normalize();
        //moveDirection.y = 0;
        if (isInCombat)
        {
            moveDirection = moveDirection * strafeSpeed;
        }
        else
        {
            if (isSprinting)
            {
                moveDirection = moveDirection * sprintSpeed;
            }
            else
            {
                if (inputManager.moveAmount >= 0.5f)
                {
                    moveDirection = moveDirection * runSpeed;
                }
                else
                {
                    moveDirection = moveDirection * walkSpeed;
                }
            }
        }


       
        

        Vector3 movementVelocity = moveDirection;
        movementVelocity.y = rb.linearVelocity.y;
        rb.linearVelocity = movementVelocity;
        
    }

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
            rb.AddForce(transform.forward * leapingVelocity);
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
        }
        else
        {
            isGrounded = false;
        }
    }

    public void HandleJumping()
    {
        if (isGrounded)
        {
            animatorManager.animator.SetBool("isJumping", true);
            animatorManager.PlayTargetAnimation("Jump", false);

            float jumpingVelocity = Mathf.Sqrt(-2 * gravityIntensity * jumpHeight);
            Vector3 playerVelocity = moveDirection;
            playerVelocity.y = jumpingVelocity;
            rb.linearVelocity = playerVelocity;
        }
    }
}
