using System.Collections;
using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    public Animator animator;
    InputManager inputManager;
    PlayerMovement playerMovement;

    public bool isInteracting;

    private void Awake()
    {
        inputManager = GetComponent<InputManager>();
        playerMovement = GetComponent<PlayerMovement>(); 

    }

    private void Update()
    {
        inputManager.HandleAllInputs();
    }

    private void FixedUpdate()
    {
        playerMovement.HandleAllMovement();
    }

    private void LateUpdate()
    {
        isInteracting = animator.GetBool("isInteracting");
        playerMovement.isJumping = animator.GetBool("isJumping");
        animator.SetBool("isGrounded", playerMovement.isGrounded);
        animator.SetBool("isInCombat", playerMovement.isInCombat);
    }
}
