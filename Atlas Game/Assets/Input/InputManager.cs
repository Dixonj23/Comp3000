using UnityEngine;
using static ThirdPersonCam;

public class InputManager : MonoBehaviour
{
    PlayerControls playerControls;
    public ThirdPersonCam thirdPersonCam;

    PlayerMovement playerMovement;
    CombatController combatController;
    AnimatorManager animatorManager;
    BlockParryController blockController;
    DodgeController dodgeController;
    StanceController stanceController;
    LockOnController lockOn;

    public Vector2 movementInput;
    public float moveAmount;
    public float verticalInput;
    public float horizontalInput;

    bool sprint_Input;
    bool jump_Input;

    void Awake()
    {
        animatorManager = GetComponent<AnimatorManager>();
        playerMovement = GetComponent<PlayerMovement>();
        combatController = GetComponent<CombatController>();
        blockController = GetComponent<BlockParryController>();
        dodgeController = GetComponent<DodgeController>();
        stanceController = GetComponent<StanceController>();
        lockOn = GetComponent<LockOnController>();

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

            //combat lock on
            playerControls.PlayerCombat.LockOn.performed += _ =>
            {
                lockOn?.ToggleLock();
            };

            //combat input

            playerControls.PlayerCombat.LightAttack.performed +=
                _ => SendCombatIntent(CombatInput.Light);

            playerControls.PlayerCombat.HeavyAttack.performed +=
                _ => SendCombatIntent(CombatInput.Heavy);

            playerControls.PlayerCombat.Empower.performed +=
                _ => SendCombatIntent(CombatInput.Enhance);

            // Blocking
            playerControls.PlayerCombat.Block.performed += _ =>
            {
                if (playerMovement.isInCombat && blockController)
                    blockController.StartBlock();
            };

            playerControls.PlayerCombat.Block.canceled += _ =>
            {
                if (blockController)
                    blockController.EndBlock();
            };

            // Dodge
            playerControls.PlayerCombat.Dodge.performed += _ =>
            {
                if (!playerMovement.isInCombat || !playerMovement.isGrounded)
                    return;

                if (dodgeController && !combatController.IsAttacking)
                    dodgeController.StartDodge(movementInput);
            };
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
        if (lockOn && lockOn.IsLockedOn)
            lockOn.UpdateFacing();

        HandleMovementInput();
        HandleSprintingInput();
        HandleJumpInput();
        HandleStanceInput();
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

    //stances

    void HandleStanceInput()
    {
        if (lockOn != null && lockOn.IsLockedOn &&
    thirdPersonCam.currentStyle == CameraStyle.Combat)
        {
            stanceController.SetStanceFromCamera(thirdPersonCam.stanceInput);
        }
    }

    //combat

    void SendCombatIntent(CombatInput input)
    {
        if (!playerMovement.isInCombat)
            return;

        if (blockController && blockController.isBlocking)
            return;

        combatController.ReceiveCombatIntent(input);
    }
}
