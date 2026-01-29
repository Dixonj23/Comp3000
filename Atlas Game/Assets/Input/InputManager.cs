using UnityEngine;
using static ThirdPersonCam;

public class InputManager : MonoBehaviour
{
    PlayerControls playerControls;
    public ThirdPersonCam thirdPersonCam;

    PlayerMovement playerMovement;
    AnimatorManager animatorManager;
    TargetingController targetingController;
    TargetLock targetLock;


    public Vector2 movementInput;
    public float moveAmount;
    public float verticalInput;
    public float horizontalInput;
    public Vector2 mouseDelta;

    bool sprint_Input;
    bool jump_Input;

    void Awake()
    {
        animatorManager = GetComponent<AnimatorManager>();
        playerMovement = GetComponent<PlayerMovement>();
        targetingController = GetComponent<TargetingController>();
        targetLock = GetComponent<TargetLock>();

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

            //Targeting
            playerControls.PlayerCombat.Target.performed += _ =>
            {
                targetingController.BeginTargeting();
                //targetLock.AssignTarget();
            };

            playerControls.PlayerCombat.Target.canceled += _ =>
            {
                targetingController.EndTargeting();
            };

            playerControls.PlayerMovement.Look.performed +=
                 i => mouseDelta = i.ReadValue<Vector2>();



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
        HandleTargetingInput();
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

    void HandleTargetingInput()
    {
        if (targetingController == null)
            return;

        if (targetingController.IsTargeting)
        {
            targetingController.UpdateTargeting(mouseDelta);

            // Freeze camera rotation
            thirdPersonCam.allowRotation = false;
        }
        else
        {
            thirdPersonCam.allowRotation = true;
        }

        mouseDelta = Vector2.zero; // consume it
    }

}
