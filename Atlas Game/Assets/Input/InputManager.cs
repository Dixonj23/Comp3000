using UnityEngine;
using static ThirdPersonCam;

public class InputManager : MonoBehaviour
{
    PlayerControls playerControls;
    public ThirdPersonCam thirdPersonCam;

    PlayerMovement playerMovement;
    AnimatorManager animatorManager;
    AttackController attackController;
    TargetingController targetingController;
    DefenseController defenseController;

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

        attackController = GetComponent<AttackController>();
        targetingController = GetComponent<TargetingController>();
        defenseController = GetComponent<DefenseController>();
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

            // ===== Combat =====

            // Light Attack
            playerControls.PlayerCombat.LightAttack.performed += _ =>
            {
                attackController?.OnLightAttack();
            };

            // Block (hold)
            playerControls.PlayerCombat.Block.performed += _ =>
            {
                defenseController?.OnBlock(true);
            };
            playerControls.PlayerCombat.Block.canceled += _ =>
            {
                defenseController?.OnBlock(false);
            };

            // Parry (tap)
            playerControls.PlayerCombat.Parry.performed += _ =>
            {
                defenseController?.OnParry();
            };

            // Dodge
            playerControls.PlayerCombat.Dodge.performed += _ =>
            {
                defenseController?.OnDodge();
            };

            // Limb Targeting Modifier (hold)
            playerControls.PlayerCombat.TargetModifier.performed += _ =>
            {
                targetingController?.OnTargetModifier(true);
            };
            playerControls.PlayerCombat.TargetModifier.canceled += _ =>
            {
                targetingController?.OnTargetModifier(false);
            };

            // Limb Direction (right stick / mouse)
            playerControls.PlayerCombat.TargetDirection.performed += i =>
            {
                targetingController?.OnTargetDirection(i.ReadValue<Vector2>());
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
        HandleMovementInput();
        HandleSprintingInput();
        HandleJumpInput();
        //HandleStanceInput();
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
