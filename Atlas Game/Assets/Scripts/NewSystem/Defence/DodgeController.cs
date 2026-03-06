using UnityEngine;
using System.Collections;

public enum DodgeType
{
    Step,
    Roll
}
public class DodgeController : MonoBehaviour
{
    public float doubleTapWindow = 0.25f;

    public float stepDistance = 1f;
    public float rollDistance = 4f;

    public float stepDuration = 0.25f;
    public float rollDuration = 0.6f;

    public float obstacleCheckRadius = 0.4f;
    public float obstaclePadding = 0.2f;

    bool awaitingSecondPress;
    Coroutine dodgeResolveRoutine;

    bool isDodging;
    int dodgeLayer;
    public LayerMask dodgeCollisionMask;

    [Header("I Frames")]
    public float stepIFrameDuration = 0.2f;
    public float rollIFrameDuration = 0.45f;

    Rigidbody rb;
    Animator animator;
    InputManager input;
    InvulnerabilityController invuln;
    CombatIntentResolver intentResolver;
    PlayerMovement playerMovement;
    CombatBrain combatBrain;
    DefensiveController defensiveController;

    CapsuleCollider col;

    public Transform orientation;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        animator = GetComponentInChildren<Animator>();
        col = GetComponentInChildren<CapsuleCollider>();
        input = GetComponent<InputManager>();
        invuln = GetComponent<InvulnerabilityController>();
        intentResolver = GetComponent<CombatIntentResolver>();
        playerMovement = GetComponent<PlayerMovement>();
        combatBrain = GetComponent<CombatBrain>();
        defensiveController = GetComponent<DefensiveController>();

        dodgeLayer = animator.GetLayerIndex("Override");
    }

    bool CanDodge()
    {
        if (isDodging)
            return false;

        if (playerMovement == null)
            return false;

        // Disallow while airborne
        if (!playerMovement.isGrounded)
            return false;

        // Disallow while jumping
        if (playerMovement.isJumping)
            return false;

        // Disallow during attacks
        if (combatBrain != null && combatBrain.isAttacking)
            return false;

        // Disallow while blocking
        if (defensiveController != null &&
            defensiveController.CurrentState == DefenseState.Blocking)
            return false;

        return true;
    }

    void Update()
    {
        if (isDodging)
            return;

        if (!input)
            return;

        if (input.dodge_Input)
        {
            HandleDodgeInput();
            input.dodge_Input = false;
        }
    }

    void HandleDodgeInput()
    {
        if (!CanDodge())
        {
            awaitingSecondPress = false;
            return;
        }
            

        if (!awaitingSecondPress)
        {
            awaitingSecondPress = true;
            dodgeResolveRoutine = StartCoroutine(DodgeTapWindow());
        }
        else
        {
            // Double press detected
            awaitingSecondPress = false;

            if (dodgeResolveRoutine != null)
                StopCoroutine(dodgeResolveRoutine);

            ExecuteDodge(DodgeType.Roll);
        }
    }

    Vector3 GetDodgeDirection()
    {
        Vector3 move =
            orientation.forward * input.verticalInput +
            orientation.right * input.horizontalInput;

        if (move.sqrMagnitude < 0.1f)
            move = -orientation.forward; // default backstep

        move.y = 0f;
        return move.normalized;
    }

    IEnumerator DodgeTapWindow()
    {
        yield return new WaitForSeconds(doubleTapWindow);

        if (awaitingSecondPress)
        {
            awaitingSecondPress = false;
            ExecuteDodge(DodgeType.Step);
        }
    }

    void ExecuteDodge(DodgeType type)
    {
        Vector3 direction = GetDodgeDirection();
        direction.y = 0f;
        direction.Normalize();

        StartCoroutine(PerformDodge(type, direction));
    }

    IEnumerator PerformDodge(DodgeType type, Vector3 direction)
    {
        isDodging = true;

        animator.SetLayerWeight(dodgeLayer, 1f);

        //i frames based on dodge type
        float iframeDuration = type == DodgeType.Step ? stepIFrameDuration : rollIFrameDuration;

        invuln.StartInvulnerability(iframeDuration);

        //animation based on dodge type
        float distance = type == DodgeType.Step ? stepDistance : rollDistance;
        float duration = type == DodgeType.Step ? stepDuration : rollDuration;

        PlayDodgeAnimation(type, direction);

        Vector3 start = col.bounds.center;

        float minDodgeDistance = 0.2f;

        if (Physics.CheckSphere(
        start + direction * minDodgeDistance,
        obstacleCheckRadius,
        dodgeCollisionMask))
        {
            EndDodge();
            yield break;
        }

        Vector3 target = start + direction * distance;
        target.y = start.y;

        RaycastHit hit;

        if (Physics.SphereCast(
        start,
        obstacleCheckRadius,
        direction,
        out hit,
        distance,
        dodgeCollisionMask))
        {
            float allowedDistance = Mathf.Max(hit.distance - obstaclePadding, 0f);

            if (allowedDistance < 0.1f)
            {
                EndDodge();
                yield break;
            }
                

            target = start + direction * allowedDistance;
        }

        float t = 0f;

        while (t < duration)
        {
            t += Time.deltaTime;

            Vector3 step = direction * (distance / duration) * Time.deltaTime;
            step.y = 0;

            rb.MovePosition(rb.position + step);

            yield return null;
        }

        intentResolver?.RegisterDodge();

        isDodging = false; 
        animator.SetLayerWeight(dodgeLayer, 0f);
    }

    void EndDodge()
    {
        isDodging = false;
        animator.SetLayerWeight(dodgeLayer, 0f);
    }

    void PlayDodgeAnimation(DodgeType type, Vector3 dir)
    {
        string anim = "";

        float forward = Vector3.Dot(orientation.forward, dir);
        float right = Vector3.Dot(orientation.right, dir);

        if (Mathf.Abs(forward) > Mathf.Abs(right))
        {
            anim = forward > 0
                ? (type == DodgeType.Step ? "Quickstep_F" : "Dodge_F")
                : (type == DodgeType.Step ? "Quickstep_B" : "Dodge_B");
        }
        else
        {
            anim = right > 0
                ? (type == DodgeType.Step ? "Quickstep_R" : "Dodge_R")
                : (type == DodgeType.Step ? "Quickstep_L" : "Dodge_L");
        }

        animator.CrossFade(anim, 0.05f, dodgeLayer, 0f);
    }

    public void TriggerAIDodge()
    {
        if (!CanDodge())
            return;

        ExecuteDodge(Random.value > 0.5f ? DodgeType.Step : DodgeType.Roll);
    }

}
