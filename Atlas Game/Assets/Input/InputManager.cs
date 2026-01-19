using UnityEngine;

public class InputManager : MonoBehaviour
{
    PlayerControls playerControls;
    PlayerMovement playerMovement;
    PlayerCombatController combatController;
    AnimatorManager animatorManager;
    BlockParryController blockController;
    DodgeController dodgeController;


    public Vector2 movementInput;
    public float moveAmount;
    public float verticalInput;
    public float horizontalInput;

    public bool sprint_Input;
    public bool jump_Input;

    private void Awake()
    {
        animatorManager = GetComponent<AnimatorManager>();
        playerMovement = GetComponent<PlayerMovement>();
        combatController = GetComponent<PlayerCombatController>();
        blockController = GetComponent<BlockParryController>();
        dodgeController = GetComponent<DodgeController>();
    }

    private void OnEnable()
    {
        if (playerControls == null)
        {
            playerControls = new PlayerControls();

            playerControls.PlayerMovement.Movement.performed += i => movementInput = i.ReadValue<Vector2>();
            playerControls.PlayerActions.Sprint.performed += i => sprint_Input = true;
            playerControls.PlayerActions.Sprint.canceled += i => sprint_Input = false;
            playerControls.PlayerActions.Jump.performed += i => jump_Input = true;

            //attacks
            playerControls.PlayerCombat.LightAttack.performed +=
           i => HandleCombatInput(CombatInput.Light);

            playerControls.PlayerCombat.HeavyAttack.performed +=
                i => HandleCombatInput(CombatInput.Heavy);

            // empower/enhance
            playerControls.PlayerCombat.Empower.performed +=
                i => HandleCombatInput(CombatInput.Enhance);

            //Blocking
            playerControls.PlayerCombat.Block.performed += i =>
            {
                if (playerMovement.isInCombat && blockController)
                    blockController.StartBlock();
            };

            playerControls.PlayerCombat.Block.canceled += i =>
            {
                if (blockController)
                    blockController.EndBlock();
            };

            //dodging
            playerControls.PlayerCombat.Dodge.performed += i =>
            {
                if (!playerMovement.isInCombat || !playerMovement.isGrounded)
                    return;

                if (dodgeController && !combatController.combatController.IsAttacking)
                    dodgeController.StartDodge(movementInput);
            };

        }

        playerControls.Enable();
    }

    private void OnDisable()
    {
        playerControls.Disable();
    }

    public void HandleAllInputs()
    {
        HandleMovementInput();
        HandleSprintingInput();
        HandleJumpInput();
    }

    private void HandleMovementInput()
    {
        verticalInput = movementInput.y;
        horizontalInput = movementInput.x;
        moveAmount = Mathf.Clamp01(Mathf.Abs(horizontalInput) + Mathf.Abs(verticalInput));

        if (playerMovement.isInCombat)
        {
            animatorManager.UpdateAnimatorValues(horizontalInput, verticalInput, playerMovement.isSprinting);
        }
        else
        {
            animatorManager.UpdateAnimatorValues(0, moveAmount, playerMovement.isSprinting);
        }
    }

    private void HandleSprintingInput()
    {
        if (sprint_Input && moveAmount > 0.5f)
        {
            playerMovement.isSprinting = true;
        }
        else
        {
            playerMovement.isSprinting = false;
        }
    }

    private void HandleJumpInput()
    {
        if (jump_Input)
        {
            jump_Input = false;
            playerMovement.HandleJumping();
        }
    }

    private void HandleCombatInput(CombatInput input)
    {
        if (!playerMovement.isInCombat)
            return;

        if (blockController && blockController.isBlocking)
            return;

        //Debug.Log($"Combat input received: {input}");

        combatController.HandleInput(input);
    }
}
