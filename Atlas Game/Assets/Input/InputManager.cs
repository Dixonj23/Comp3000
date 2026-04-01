using UnityEngine;
using static ThirdPersonCam;

public class InputManager : MonoBehaviour
{
    PlayerControls playerControls;
    public ThirdPersonCam thirdPersonCam;

    public PlayerMovement playerMovement;
    AnimatorManager animatorManager;


    public Vector2 movementInput;
    public float moveAmount;
    public float verticalInput;
    public float horizontalInput;
    public Vector2 mouseDelta;

    public bool lightAttack_Input;
    public bool heavyAttack_Input;
    public bool dodge_Input;
    public bool block_Input;

    bool sprint_Input;
    bool jump_Input;

    void Awake()
    {
        animatorManager = GetComponent<AnimatorManager>();
        playerMovement = GetComponent<PlayerMovement>();

    }

    void OnEnable()
    {
        if (playerControls == null)
        {

            playerControls = new PlayerControls();

            // Movement
            playerControls.PlayerMovement.Movement.performed +=
                i => movementInput = i.ReadValue<Vector2>();

            // Sprint / Jump
            playerControls.PlayerActions.Sprint.performed +=
                _ => sprint_Input = true;
            playerControls.PlayerActions.Sprint.canceled +=
                _ => sprint_Input = false;

            playerControls.PlayerActions.Jump.performed +=
                _ => jump_Input = true;

            //Camera
            playerControls.PlayerMovement.Look.performed +=
                 i => mouseDelta = i.ReadValue<Vector2>();

            //Combat
            // Combat attacks
            playerControls.PlayerCombat.LightAttack.performed += _ => lightAttack_Input = true;
            playerControls.PlayerCombat.HeavyAttack.performed += _ => heavyAttack_Input = true;

            // Dodge / Block
            playerControls.PlayerCombat.Dodge.performed += _ => dodge_Input = true;
            playerControls.PlayerCombat.Block.performed += _ => block_Input = true;
            playerControls.PlayerCombat.Block.canceled += _ => block_Input = false;

        }

        playerControls.Enable();
    }

    void OnDisable()
    {
        playerControls.Disable();
    }

    //frame update

    public void HandleAllInputs()
    {
        if (animatorManager.animator.GetBool("moveLock"))
        {
            return;
        }

        HandleMovementInput();
        HandleSprintingInput();
        HandleJumpInput();

    }

    //movement

    void HandleMovementInput()
    {
        verticalInput = movementInput.y;
        horizontalInput = movementInput.x;
        moveAmount = Mathf.Clamp01(Mathf.Abs(horizontalInput) + Mathf.Abs(verticalInput));

        if (playerMovement.isInCombat)
        {
            animatorManager.UpdateAnimatorValues(
                horizontalInput,
                verticalInput,
                playerMovement.isSprinting
            );
        }
        else
        {
            animatorManager.UpdateAnimatorValues(
                0,
                moveAmount,
                playerMovement.isSprinting
            );
        }
    }

    void HandleSprintingInput()
    {
        playerMovement.isSprinting =
            sprint_Input && moveAmount > 0.5f;
    }

    void HandleJumpInput()
    {
        if (!jump_Input)
            return;

        jump_Input = false;
        playerMovement.HandleJumping();
    }


}
